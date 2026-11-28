package com.coopwallet.app.network;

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
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;

import okhttp3.ResponseBody;
import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.Header;
import retrofit2.http.Headers;
import retrofit2.http.PATCH;
import retrofit2.http.POST;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface ApiService {
    @POST("api/auth/register") Call<JsonObject> register(@Body RegisterRequest body);
    @POST("api/auth/verify-email") Call<JsonObject> verifyEmail(@Body VerifyEmailRequest body);
    @POST("api/auth/login") Call<JsonObject> login(@Body LoginRequest body);
    @POST("api/auth/refresh") Call<JsonObject> refresh(@Body RefreshRequest body);
    @POST("api/auth/forgot-password") Call<JsonObject> forgotPassword(@Body ForgotPasswordRequest body);
    @POST("api/auth/reset-password") Call<JsonObject> resetPassword(@Body ResetPasswordRequest body);
    @POST("api/auth/logout") Call<JsonObject> logout(@Body RefreshRequest body);

    @GET("api/cuentas") Call<JsonElement> accounts();
    @GET("api/cuentas/{id}/movimientos") Call<JsonElement> movements(@Path("id") String accountId,
            @Query("desde") String desde, @Query("hasta") String hasta);

    @POST("api/transferencias/otp") Call<JsonObject> requestOtp(@Body OtpRequest body);
    @POST("api/transferencias") Call<JsonObject> transfer(@Body TransferRequest body,
            @Header("Idempotency-Key") String idempotencyKey);
    @Headers("Accept: application/pdf")
    @GET("api/transferencias/{id}/comprobante") Call<ResponseBody> receipt(@Path("id") String transferId);

    @POST("api/prestamos/simular") Call<JsonObject> simulateLoan(@Body SimulationRequest body);
    @GET("api/prestamos/solicitudes") Call<JsonElement> loanRequests();
    @POST("api/prestamos/solicitudes") Call<JsonObject> createLoanRequest(@Body LoanRequestDto body);
    @PATCH("api/prestamos/solicitudes/{id}") Call<JsonObject> decideLoan(@Path("id") String requestId,
            @Body LoanDecisionRequest body);

    @GET("api/admin/socios") Call<JsonElement> members();
    @PATCH("api/admin/socios/{id}/bloqueo") Call<JsonObject> setBlocked(@Path("id") String memberId,
            @Body BlockRequest body);
    @GET("api/admin/transacciones") Call<JsonElement> transactions();
    @GET("api/notificaciones") Call<JsonElement> notifications();

    interface RefreshService {
        @POST("api/auth/refresh") Call<JsonObject> refresh(@Body RefreshRequest body);
    }
}
