package com.coopwallet.app.network;

import android.util.Log;

import androidx.annotation.NonNull;

import com.coopwallet.app.data.ApiMapper;
import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.data.dto.RefreshRequest;
import com.coopwallet.app.network.ApiService.RefreshService;
import com.google.gson.JsonObject;

import java.io.IOException;

import okhttp3.Authenticator;
import okhttp3.Request;
import okhttp3.Response;
import okhttp3.Route;
import retrofit2.Call;
import retrofit2.Retrofit;

/** Refreshes at most once per failed request. A second 401 expires the local session. */
public class TokenAuthenticator implements Authenticator {
    private final SessionManager session;

    public TokenAuthenticator(SessionManager session) { this.session = session; }

    @Override
    public Request authenticate(Route route, @NonNull Response response) {
        if (responseCount(response) > 1) {
            session.clearSession();
            com.coopwallet.app.data.SessionEvents.reportExpired();
            return null;
        }
        String refreshToken = session.getRefreshToken();
        if (refreshToken.isEmpty()) return null;

        synchronized (session) {
            String failedAuthorization = response.request().header("Authorization");
            String currentAuthorization = "Bearer " + session.getAccessToken();
            if (failedAuthorization != null && !failedAuthorization.equals(currentAuthorization)
                    && !session.getAccessToken().isEmpty()) {
                return response.request().newBuilder()
                        .header("Authorization", currentAuthorization).build();
            }
            try {
                Retrofit retrofit = ApiClient.refreshRetrofit(session);
                RefreshService service = retrofit.create(RefreshService.class);
                Call<JsonObject> call = service.refresh(new RefreshRequest(refreshToken));
                retrofit2.Response<JsonObject> refreshResponse = call.execute();
                if (!refreshResponse.isSuccessful() || refreshResponse.body() == null) {
                    throw new IOException("Refresh rejected");
                }
                JsonObject body = refreshResponse.body();
                String accessToken = ApiMapper.accessToken(body);
                if (accessToken.isEmpty()) throw new IOException("Missing access token");
                String rotatedRefresh = ApiMapper.refreshToken(body);
                session.updateTokens(accessToken, rotatedRefresh.isEmpty() ? refreshToken : rotatedRefresh);
                return response.request().newBuilder()
                        .header("Authorization", "Bearer " + accessToken).build();
            } catch (Exception e) {
                Log.w("TokenAuthenticator", "Session refresh failed", e);
                session.clearSession();
                com.coopwallet.app.data.SessionEvents.reportExpired();
                return null;
            }
        }
    }

    private int responseCount(Response response) {
        int count = 1;
        Response previous = response.priorResponse();
        while (previous != null) {
            count++;
            previous = previous.priorResponse();
        }
        return count;
    }
}
