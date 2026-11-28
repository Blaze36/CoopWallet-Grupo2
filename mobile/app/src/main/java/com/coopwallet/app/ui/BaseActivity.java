package com.coopwallet.app.ui;

import android.Manifest;
import android.content.Intent;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Bundle;
import android.view.View;

import androidx.activity.EdgeToEdge;
import androidx.activity.result.ActivityResultLauncher;
import androidx.activity.result.contract.ActivityResultContracts;
import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.content.ContextCompat;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.lifecycle.Observer;

import com.coopwallet.app.data.SessionEvents;
import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.ui.auth.LoginActivity;
import com.coopwallet.app.util.Ui;

public class BaseActivity extends AppCompatActivity {
    protected SessionManager session;
    private ActivityResultLauncher<String> notificationPermission;

    @Override protected void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setStatusBarIconsDark(true);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(android.R.id.content), (view, windowInsets) -> {
            Insets insets = windowInsets.getInsets(WindowInsetsCompat.Type.systemBars()
                    | WindowInsetsCompat.Type.displayCutout() | WindowInsetsCompat.Type.ime());
            view.setPadding(insets.left, insets.top, insets.right, insets.bottom);
            return windowInsets;
        });
        session = SessionManager.get(this);
        notificationPermission = registerForActivityResult(new ActivityResultContracts.RequestPermission(), granted -> { });
        SessionEvents.expired().observe(this, expired -> {
            if (expired != null && expired) {
                SessionEvents.acknowledge();
                session.clearSession();
                Ui.toast(this, "Tu sesión venció. Inicia sesión nuevamente.");
                goToLogin();
            }
        });
    }

    @Override protected void onResume() {
        super.onResume();
        boolean authScreen = getClass().getName().startsWith("com.coopwallet.app.ui.auth.");
        if (!authScreen && !(this instanceof com.coopwallet.app.ui.splash.SplashActivity)
                && !session.isLoggedIn()) goToLogin();
    }

    protected void goToLogin() {
        Intent intent = new Intent(this, LoginActivity.class);
        intent.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TASK);
        startActivity(intent);
        finish();
    }

    protected void setStatusBarIconsDark(boolean dark) {
        WindowCompat.getInsetsController(getWindow(), getWindow().getDecorView())
                .setAppearanceLightStatusBars(dark);
    }

    protected void requestNotificationPermission() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU
                && ContextCompat.checkSelfPermission(this, Manifest.permission.POST_NOTIFICATIONS)
                != PackageManager.PERMISSION_GRANTED) {
            notificationPermission.launch(Manifest.permission.POST_NOTIFICATIONS);
        }
    }

    protected void launch(Class<?> target) { startActivity(new Intent(this, target)); }
}
