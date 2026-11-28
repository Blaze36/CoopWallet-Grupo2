package com.coopwallet.app.data;

import android.content.Context;
import android.content.SharedPreferences;
import android.util.Log;

import androidx.security.crypto.EncryptedSharedPreferences;
import androidx.security.crypto.MasterKey;

import com.coopwallet.app.BuildConfig;
import com.coopwallet.app.data.model.User;
import com.google.gson.Gson;

import java.io.IOException;
import java.security.GeneralSecurityException;

/** Tokens and session settings never fall back to plaintext storage. */
public class SessionManager {
    private static final String FILE = "coopwallet_secure_session";
    private static final String ACCESS = "access_token";
    private static final String REFRESH = "refresh_token";
    private static final String USER = "user_json";
    private static final String BASE_URL = "base_url";
    private static final String BIOMETRIC = "biometric_enabled";
    private static volatile SessionManager instance;
    private final SharedPreferences preferences;
    private final Gson gson = new Gson();

    private SessionManager(Context context) {
        Context app = context.getApplicationContext();
        try {
            MasterKey key = new MasterKey.Builder(app)
                    .setKeyScheme(MasterKey.KeyScheme.AES256_GCM).build();
            preferences = EncryptedSharedPreferences.create(app, FILE, key,
                    EncryptedSharedPreferences.PrefKeyEncryptionScheme.AES256_SIV,
                    EncryptedSharedPreferences.PrefValueEncryptionScheme.AES256_GCM);
        } catch (GeneralSecurityException | IOException e) {
            // A non-encrypted fallback would expose financial credentials; fail closed instead.
            throw new IllegalStateException("No se pudo inicializar el almacenamiento seguro", e);
        }
    }

    public static SessionManager get(Context context) {
        if (instance == null) {
            synchronized (SessionManager.class) {
                if (instance == null) instance = new SessionManager(context);
            }
        }
        return instance;
    }

    public synchronized String getAccessToken() { return preferences.getString(ACCESS, ""); }
    public synchronized String getRefreshToken() { return preferences.getString(REFRESH, ""); }
    public synchronized boolean isLoggedIn() { return !getAccessToken().isEmpty() && !getRefreshToken().isEmpty(); }
    public synchronized User getUser() {
        try {
            String json = preferences.getString(USER, "");
            return json.isEmpty() ? new User() : gson.fromJson(json, User.class);
        } catch (Exception e) {
            Log.w("SessionManager", "Invalid stored user", e);
            return new User();
        }
    }
    public synchronized String getRole() { return getUser().rol; }
    public synchronized String getBaseUrl() {
        String value = preferences.getString(BASE_URL, BuildConfig.API_BASE_URL);
        try {
            return normalizeUrl(value);
        } catch (IllegalArgumentException oldInsecureOrMalformedValue) {
            String secureDefault = normalizeUrl(BuildConfig.API_BASE_URL);
            preferences.edit().putString(BASE_URL, secureDefault).apply();
            return secureDefault;
        }
    }
    public synchronized void setBaseUrl(String value) {
        preferences.edit().putString(BASE_URL, normalizeUrl(value)).apply();
    }
    public synchronized void saveSession(User user, String accessToken, String refreshToken, String baseUrl) {
        preferences.edit().putString(ACCESS, accessToken == null ? "" : accessToken)
                .putString(REFRESH, refreshToken == null ? "" : refreshToken)
                .putString(USER, gson.toJson(user))
                .putString(BASE_URL, normalizeUrl(baseUrl)).apply();
    }
    public synchronized void updateTokens(String accessToken, String refreshToken) {
        preferences.edit().putString(ACCESS, accessToken)
                .putString(REFRESH, refreshToken == null ? getRefreshToken() : refreshToken).apply();
    }
    public synchronized void updateUser(User user) {
        preferences.edit().putString(USER, gson.toJson(user)).apply();
    }
    public synchronized void setBiometricEnabled(boolean enabled) {
        preferences.edit().putBoolean(BIOMETRIC, enabled).apply();
    }
    public synchronized boolean isBiometricEnabled() { return preferences.getBoolean(BIOMETRIC, false); }
    public synchronized void clearSession() {
        preferences.edit().remove(ACCESS).remove(REFRESH).remove(USER).remove(BIOMETRIC).apply();
    }

    public static String normalizeUrl(String url) {
        String result = url == null || url.trim().isEmpty() ? BuildConfig.API_BASE_URL.trim() : url.trim();
        if (!result.matches("(?i)^https?://.*")) result = "https://" + result;
        if (!result.endsWith("/")) result += "/";
        try {
            java.net.URI uri = new java.net.URI(result);
            if (uri.getHost() == null || uri.getHost().isEmpty()) {
                throw new IllegalArgumentException("La URL del servidor no es válida");
            }
            if (!"https".equalsIgnoreCase(uri.getScheme())) {
                throw new IllegalArgumentException("CoopWallet exige una URL HTTPS");
            }
        } catch (java.net.URISyntaxException e) {
            throw new IllegalArgumentException("La URL del servidor no es válida", e);
        }
        return result;
    }
}
