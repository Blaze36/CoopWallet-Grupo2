package com.coopwallet.app.ui.profile;

import android.os.Bundle;
import android.widget.CompoundButton;

import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;

import com.coopwallet.app.BuildConfig;
import com.coopwallet.app.R;
import com.coopwallet.app.data.model.User;
import com.coopwallet.app.databinding.ActivityProfileBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.auth.AuthViewModel;
import com.coopwallet.app.util.AppNotifications;
import com.coopwallet.app.util.BiometricGate;
import com.coopwallet.app.util.Roles;
import com.coopwallet.app.util.Ui;

public class ProfileActivity extends BaseActivity {
    private ActivityProfileBinding binding;
    private AuthViewModel authViewModel;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityProfileBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.profile));
        authViewModel = new ViewModelProvider(this).get(AuthViewModel.class);
        User user = session.getUser();
        binding.initials.setText(user.getInitials());
        binding.name.setText(user.getDisplayName());
        binding.email.setText(user.email);
        binding.role.setText(Roles.label(user.rol));
        binding.memberNumber.setText(user.numeroSocio.isEmpty() ? "No registrado" : user.numeroSocio);
        binding.biometricSwitch.setChecked(session.isBiometricEnabled());
        binding.biometricSwitch.setOnCheckedChangeListener((button, checked) -> {
            if (checked) enableBiometric();
            else {
                session.setBiometricEnabled(false);
                Ui.toast(this, "Desbloqueo biométrico desactivado");
            }
        });
        binding.notificationButton.setOnClickListener(view -> requestNotificationPermission());
        binding.logoutButton.setOnClickListener(view -> new AlertDialog.Builder(this)
                .setTitle(R.string.logout).setMessage("¿Deseas cerrar tu sesión en este dispositivo?")
                .setNegativeButton(R.string.cancel, null)
                .setPositiveButton(R.string.logout, (dialog, which) -> authViewModel.logout()).show());
        binding.fcmStatus.setText(BuildConfig.FCM_ENABLED
                ? "Push habilitado en esta compilación. La app debe registrar el token FCM en un endpoint autenticado del backend."
                : "Push desactivado: falta google-services.json. Las notificaciones locales de operaciones siguen disponibles.");
        authViewModel.getLogoutState().observe(this, state -> {
            if (state == null) return;
            authViewModel.logoutState.setValue(null);
            goToLogin();
        });
    }

    private void enableBiometric() {
        BiometricGate.authenticate(this, new BiometricGate.Result() {
            @Override public void success() {
                session.setBiometricEnabled(true);
                AppNotifications.success(ProfileActivity.this, "Biometría activada",
                        "La próxima vez podrás desbloquear CoopWallet con tu huella o rostro.", "seguridad");
                Ui.toast(ProfileActivity.this, "Desbloqueo biométrico activado");
            }
            @Override public void failed(String message) { revert(message); }
            @Override public void unavailable() { revert("No se detectó biometría fuerte en este dispositivo."); }
        });
    }
    private void revert(String message) {
        binding.biometricSwitch.setOnCheckedChangeListener(null);
        binding.biometricSwitch.setChecked(false);
        session.setBiometricEnabled(false);
        binding.biometricSwitch.setOnCheckedChangeListener((button, checked) -> {
            if (checked) enableBiometric();
            else session.setBiometricEnabled(false);
        });
        Ui.toast(this, message);
    }
}
