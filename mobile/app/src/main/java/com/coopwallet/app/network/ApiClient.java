package com.coopwallet.app.network;

import android.util.Log;

import com.coopwallet.app.BuildConfig;
import com.coopwallet.app.data.SessionManager;

import java.util.concurrent.TimeUnit;

import okhttp3.OkHttpClient;
import okhttp3.logging.HttpLoggingInterceptor;
import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

public final class ApiClient {
    private static volatile ApiClient instance;
    private final Retrofit retrofit;
    private final OkHttpClient client;
    private final String baseUrl;

    private ApiClient(SessionManager session) {
        baseUrl = session.getBaseUrl();
        HttpLoggingInterceptor logging = new HttpLoggingInterceptor();
        logging.setLevel(BuildConfig.DEBUG ? HttpLoggingInterceptor.Level.BASIC : HttpLoggingInterceptor.Level.NONE);
        OkHttpClient.Builder builder = new OkHttpClient.Builder()
                .connectTimeout(90, TimeUnit.SECONDS)
                .readTimeout(90, TimeUnit.SECONDS)
                .writeTimeout(30, TimeUnit.SECONDS)
                .retryOnConnectionFailure(true)
                .addInterceptor(chain -> {
                    String token = session.getAccessToken();
                    okhttp3.Request request = chain.request();
                    if (!token.isEmpty()) {
                        request = request.newBuilder().header("Authorization", "Bearer " + token).build();
                    }
                    return chain.proceed(request);
                })
                .authenticator(new TokenAuthenticator(session));
        if (BuildConfig.DEBUG) builder.addInterceptor(logging);
        client = builder.build();
        retrofit = new Retrofit.Builder().baseUrl(baseUrl).client(client)
                .addConverterFactory(GsonConverterFactory.create()).build();
    }

    public static ApiClient get(SessionManager session) {
        ApiClient local = instance;
        if (local == null || !local.baseUrl.equals(session.getBaseUrl())) {
            synchronized (ApiClient.class) {
                local = instance;
                if (local == null || !local.baseUrl.equals(session.getBaseUrl())) {
                    local = new ApiClient(session);
                    instance = local;
                }
            }
        }
        return local;
    }

    public static void reset() { instance = null; }
    public ApiService service() { return retrofit.create(ApiService.class); }
    public OkHttpClient client() { return client; }

    static Retrofit refreshRetrofit(SessionManager session) {
        return new Retrofit.Builder().baseUrl(session.getBaseUrl())
                .addConverterFactory(GsonConverterFactory.create())
                .client(new OkHttpClient.Builder().connectTimeout(90, TimeUnit.SECONDS)
                        .readTimeout(90, TimeUnit.SECONDS).build()).build();
    }
}
