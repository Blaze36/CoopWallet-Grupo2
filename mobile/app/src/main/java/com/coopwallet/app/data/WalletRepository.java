package com.coopwallet.app.data;

import android.content.Context;

import com.coopwallet.app.data.dto.BlockRequest;
import com.coopwallet.app.data.dto.ForgotPasswordRequest;
import com.coopwallet.app.data.dto.LoanDecisionRequest;
import com.coopwallet.app.data.dto.LoanRequestDto;
import com.coopwallet.app.data.dto.LoginRequest;
import com.coopwallet.app.data.dto.OtpRequest;
import com.coopwallet.app.data.dto.RefreshRequest;
import com.coopwallet.app.data.dto.RegisterRequest;
import com.coopwallet.app.data.dto.ResetPasswordRequest;
import com.coopwallet.app.data.dto.SimulationRequest;
import com.coopwallet.app.data.dto.TransferRequest;
import com.coopwallet.app.data.dto.VerifyEmailRequest;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.AuthResult;
import com.coopwallet.app.data.model.LoanQuote;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.data.model.NotificationItem;
import com.coopwallet.app.data.model.OtpResult;
import com.coopwallet.app.network.ApiClient;
import com.coopwallet.app.network.ApiService;
import com.coopwallet.app.network.NetworkError;
import com.coopwallet.app.util.LoanCalculator;
import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;

import java.util.List;
import java.util.function.Function;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class WalletRepository {
    private final SessionManager session;
    private final ApiService api;

    public WalletRepository(Context context) {
        session = SessionManager.get(context);
        api = ApiClient.get(session).service();
    }

    private <T> void execute(Call<JsonObject> call, Function<JsonObject, T> mapper,
                             RepoCallback<T> callback, RepoErrorCallback errorCallback) {
        call.enqueue(new Callback<JsonObject>() {
            @Override public void onResponse(Call<JsonObject> call, Response<JsonObject> response) {
                if (response.isSuccessful()) {
                    callback.onSuccess(mapper.apply(response.body() == null ? new JsonObject() : response.body()));
                } else {
                    Throwable cause = new retrofit2.HttpException(response);
                    errorCallback.onError(NetworkError.from(cause), cause);
                }
            }
            @Override public void onFailure(Call<JsonObject> call, Throwable throwable) {
                if (!call.isCanceled()) errorCallback.onError(NetworkError.from(throwable), throwable);
            }
        });
    }

    private <T> void executeElement(Call<JsonElement> call, Function<JsonElement, T> mapper,
                                    RepoCallback<T> callback, RepoErrorCallback errorCallback) {
        call.enqueue(new Callback<JsonElement>() {
            @Override public void onResponse(Call<JsonElement> call, Response<JsonElement> response) {
                if (response.isSuccessful()) {
                    JsonElement body = response.body() == null ? new JsonArray() : response.body();
                    callback.onSuccess(mapper.apply(body));
                } else {
                    Throwable cause = new retrofit2.HttpException(response);
                    errorCallback.onError(NetworkError.from(cause), cause);
                }
            }
            @Override public void onFailure(Call<JsonElement> call, Throwable throwable) {
                if (!call.isCanceled()) errorCallback.onError(NetworkError.from(throwable), throwable);
            }
        });
    }

    public void login(String email, String password, RepoCallback<AuthResult> callback, RepoErrorCallback errorCallback) {
        execute(api.login(new LoginRequest(email, password)), body -> new AuthResult(ApiMapper.user(body),
                ApiMapper.accessToken(body), ApiMapper.refreshToken(body)), callback, errorCallback);
    }

    public void register(String name, String email, String password, String memberNumber,
                         RepoCallback<String> callback, RepoErrorCallback errorCallback) {
        execute(api.register(new RegisterRequest(name, email, password, memberNumber)),
                body -> ApiMapper.message(body).isEmpty() ? "Cuenta creada. Verifica tu correo." : ApiMapper.message(body),
                callback, errorCallback);
    }

    public void verifyEmail(String email, String code, RepoCallback<String> callback, RepoErrorCallback errorCallback) {
        execute(api.verifyEmail(new VerifyEmailRequest(email, code)),
                body -> ApiMapper.message(body).isEmpty() ? "Correo verificado correctamente." : ApiMapper.message(body),
                callback, errorCallback);
    }

    public void forgotPassword(String email, RepoCallback<String> callback, RepoErrorCallback errorCallback) {
        execute(api.forgotPassword(new ForgotPasswordRequest(email)),
                body -> ApiMapper.message(body).isEmpty() ? "Revisa tu correo para continuar." : ApiMapper.message(body),
                callback, errorCallback);
    }

    public void resetPassword(String email, String code, String password,
                              RepoCallback<String> callback, RepoErrorCallback errorCallback) {
        execute(api.resetPassword(new ResetPasswordRequest(email, code, password)),
                body -> ApiMapper.message(body).isEmpty() ? "Contraseña actualizada." : ApiMapper.message(body),
                callback, errorCallback);
    }

    public void logout(RepoCallback<String> callback, RepoErrorCallback errorCallback) {
        String refresh = session.getRefreshToken();
        if (refresh.isEmpty()) { callback.onSuccess("Sesión cerrada"); return; }
        execute(api.logout(new RefreshRequest(refresh)),
                body -> ApiMapper.message(body).isEmpty() ? "Sesión cerrada" : ApiMapper.message(body),
                callback, errorCallback);
    }

    public ApiService api() { return api; }

    public void accounts(RepoCallback<List<Account>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.accounts(), ApiMapper::accounts, callback, errorCallback);
    }

    public void movements(String accountId, String desde, String hasta,
                          RepoCallback<List<Movement>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.movements(accountId, emptyToNull(desde), emptyToNull(hasta)), ApiMapper::movements,
                callback, errorCallback);
    }

    public void requestOtp(String originId, String destinationId, double amount,
                           RepoCallback<OtpResult> callback, RepoErrorCallback errorCallback) {
        // Preserve optional DemoMode demoOtp together with the pending transferId.
        execute(api.requestOtp(new OtpRequest(originId, destinationId, amount)), body -> ApiMapper.otpResult(body),
                callback, errorCallback);
    }

    public void transfer(String originId, String destinationId, double amount, String otp, String key,
                         RepoCallback<Movement> callback, RepoErrorCallback errorCallback) {
        execute(api.transfer(new TransferRequest(originId, destinationId, amount, otp, key), key), ApiMapper::transfer,
                callback, errorCallback);
    }

    public void simulateLoan(String type, double amount, int months,
                             RepoCallback<LoanQuote> callback, RepoErrorCallback errorCallback) {
        execute(api.simulateLoan(new SimulationRequest(type, amount, months)), body -> {
            LoanQuote quote = ApiMapper.loanQuote(body);
            LoanQuote local = LoanCalculator.calculate(type, amount, months);
            if (quote.cuotaMensual.signum() == 0) quote.cuotaMensual = local.cuotaMensual;
            if (quote.totalPagar.signum() == 0) quote.totalPagar = local.totalPagar;
            if (quote.intereses.signum() == 0) quote.intereses = local.intereses;
            quote.tipo = local.tipo;
            quote.meses = local.meses;
            // Disclosed prototype rates are fixed regardless of optional server formatting.
            quote.tasaAnual = local.tasaAnual;
            return quote;
        }, callback, errorCallback);
    }

    public void loanRequests(RepoCallback<List<LoanRequest>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.loanRequests(), ApiMapper::loanRequests, callback, errorCallback);
    }

    public void createLoanRequest(String type, double amount, int months,
                                  RepoCallback<LoanRequest> callback, RepoErrorCallback errorCallback) {
        execute(api.createLoanRequest(new LoanRequestDto(type, amount, months)), body -> {
            LoanRequest request = ApiMapper.loanRequest(ApiMapper.findObject(body, "solicitud", "prestamo", "data"));
            request.tipo = type;
            request.monto = amount;
            request.meses = months;
            if (request.estado.isEmpty()) request.estado = "Pendiente";
            return request;
        }, callback, errorCallback);
    }

    public void decideLoan(String id, String decision, String comment,
                           RepoCallback<LoanRequest> callback, RepoErrorCallback errorCallback) {
        execute(api.decideLoan(id, new LoanDecisionRequest(decision, comment)), body -> {
            LoanRequest request = ApiMapper.loanRequest(ApiMapper.findObject(body, "solicitud", "prestamo", "data"));
            if ("Pendiente".equalsIgnoreCase(request.estado)) request.estado = decision;
            if (request.comentario.isEmpty()) request.comentario = comment;
            if (request.id.isEmpty()) request.id = id;
            return request;
        }, callback, errorCallback);
    }

    public void members(RepoCallback<List<Member>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.members(), ApiMapper::members, callback, errorCallback);
    }

    public void setBlocked(String id, boolean blocked, RepoCallback<Boolean> callback, RepoErrorCallback errorCallback) {
        execute(api.setBlocked(id, new BlockRequest(blocked)), body -> blocked, callback, errorCallback);
    }

    public void transactions(RepoCallback<List<Movement>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.transactions(), ApiMapper::movements, callback, errorCallback);
    }

    public void notifications(RepoCallback<List<NotificationItem>> callback, RepoErrorCallback errorCallback) {
        executeElement(api.notifications(), ApiMapper::notifications, callback, errorCallback);
    }

    private String emptyToNull(String value) { return value == null || value.trim().isEmpty() ? null : value; }
}
