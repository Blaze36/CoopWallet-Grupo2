package com.coopwallet.app.ui.splash;

import android.content.Intent;
import android.os.Bundle;
import android.os.Handler;
import android.os.Looper;

import androidx.core.splashscreen.SplashScreen;

import com.coopwallet.app.R;
import com.coopwallet.app.databinding.ActivitySplashBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.auth.LoginActivity;
import com.coopwallet.app.ui.main.MainActivity;
import com.coopwallet.app.util.BiometricGate;

public class SplashActivity extends BaseActivity {
    @Override protected void onCreate(Bundle savedInstanceState) {
        SplashScreen splashScreen = SplashScreen.installSplashScreen(this);
        super.onCreate(savedInstanceState);
        setStatusBarIconsDark(false);
        getWindow().getDecorView().setBackgroundColor(getColor(R.color.brand_primary_dark));
        binding = ActivitySplashBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        splashScreen.setKeepOnScreenCondition(() -> true);
        new Handler(Looper.getMainLooper()).postDelayed(this::route, 650);
    }
    private ActivitySplashBinding binding;

    private void route() {
        if (!session.isLoggedIn()) {
            startActivity(new Intent(this, LoginActivity.class));
            finish();
        } else if (session.isBiometricEnabled()) {
            BiometricGate.authenticate(this, new BiometricGate.Result() {
                @Override public void success() { openHome(); }
                @Override public void failed(String message) { openLogin(message); }
                @Override public void unavailable() { openLogin("Configura tu biometría o inicia sesión con tu contraseña."); }
            });
        } else openHome();
    }
    private void openHome() { startActivity(new Intent(this, MainActivity.class)); finish(); }
    private void openLogin(String message) {
        startActivity(new Intent(this, LoginActivity.class).putExtra("message", message));
        finish();
    }
}
