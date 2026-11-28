package com.coopwallet.app.util;

import android.content.Context;
import androidx.annotation.NonNull;
import androidx.biometric.BiometricManager;
import androidx.biometric.BiometricPrompt;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.FragmentActivity;

import com.coopwallet.app.R;

import java.util.concurrent.Executor;

public final class BiometricGate {
    public interface Result { void success(); void failed(String message); void unavailable(); }
    private BiometricGate() { }

    public static boolean available(Context context) {
        BiometricManager manager = BiometricManager.from(context);
        int result = manager.canAuthenticate(BiometricManager.Authenticators.BIOMETRIC_STRONG);
        return result == BiometricManager.BIOMETRIC_SUCCESS;
    }

    public static void authenticate(FragmentActivity activity, Result result) {
        if (!available(activity)) {
            result.unavailable();
            return;
        }
        Executor executor = ContextCompat.getMainExecutor(activity);
        BiometricPrompt prompt = new BiometricPrompt(activity, executor, new BiometricPrompt.AuthenticationCallback() {
            @Override public void onAuthenticationSucceeded(@NonNull BiometricPrompt.AuthenticationResult authenticationResult) {
                super.onAuthenticationSucceeded(authenticationResult);
                result.success();
            }
            @Override public void onAuthenticationError(int errorCode, @NonNull CharSequence errorString) {
                super.onAuthenticationError(errorCode, errorString);
                result.failed(errorString.toString());
            }
            @Override public void onAuthenticationFailed() {
                super.onAuthenticationFailed();
                result.failed("La huella o el rostro no coincidió. Intenta nuevamente.");
            }
        });
        BiometricPrompt.PromptInfo info = new BiometricPrompt.PromptInfo.Builder()
                .setTitle(activity.getString(R.string.biometric_unlock))
                .setSubtitle(activity.getString(R.string.biometric_prompt))
                .setNegativeButtonText(activity.getString(R.string.cancel))
                .setConfirmationRequired(false)
                .build();
        prompt.authenticate(info);
    }
}
