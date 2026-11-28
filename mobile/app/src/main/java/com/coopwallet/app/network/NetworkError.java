package com.coopwallet.app.network;

import com.coopwallet.app.data.ApiMapper;
import com.google.gson.JsonObject;

import java.io.IOException;
import java.net.SocketTimeoutException;
import java.net.UnknownHostException;

import retrofit2.HttpException;

public final class NetworkError {
    private NetworkError() { }

    public static String from(Throwable throwable) {
        if (throwable instanceof SocketTimeoutException) return "La solicitud tardó demasiado. Intenta nuevamente.";
        if (throwable instanceof UnknownHostException) return "No se pudo conectar. Revisa tu internet y la URL del servidor.";
        if (throwable instanceof IOException) return "Error de conexión. Revisa tu internet e inténtalo de nuevo.";
        if (throwable instanceof HttpException) {
            HttpException exception = (HttpException) throwable;
            try {
                if (exception.response() != null && exception.response().errorBody() != null) {
                    String json = exception.response().errorBody().string();
                    JsonObject body = ApiMapper.parseObject(json);
                    String message = ApiMapper.message(body);
                    if (!message.isEmpty()) return message;
                }
            } catch (Exception ignored) { }
            if (exception.code() == 401) return "Credenciales o sesión no válidas.";
            if (exception.code() == 403) return "No tienes permisos para realizar esta acción.";
            if (exception.code() == 409) return "La operación ya fue procesada o tiene un conflicto.";
            if (exception.code() >= 500) return "El servidor no está disponible. Intenta más tarde.";
            return "No se pudo completar la operación (" + exception.code() + ").";
        }
        return throwable.getMessage() == null || throwable.getMessage().trim().isEmpty()
                ? "Ocurrió un error inesperado." : throwable.getMessage();
    }
}
