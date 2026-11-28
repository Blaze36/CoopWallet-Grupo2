package com.coopwallet.app.ui.auth;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.AuthResult;
import com.coopwallet.app.data.model.User;
import com.coopwallet.app.network.ApiClient;
import com.coopwallet.app.util.UiState;

public class AuthViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    private final SessionManager session;
    public final MutableLiveData<UiState<User>> loginState = new MutableLiveData<>();
    public final MutableLiveData<UiState<String>> registerState = new MutableLiveData<>();
    public final MutableLiveData<UiState<String>> verifyState = new MutableLiveData<>();
    public final MutableLiveData<UiState<String>> forgotState = new MutableLiveData<>();
    public final MutableLiveData<UiState<String>> resetState = new MutableLiveData<>();
    public final MutableLiveData<UiState<String>> logoutState = new MutableLiveData<>();

    public AuthViewModel(@NonNull Application application) {
        super(application);
        session = SessionManager.get(application);
        repository = new WalletRepository(application);
    }

    public void login(String email, String password, String baseUrl) {
        loginState.setValue(UiState.loading());
        session.setBaseUrl(baseUrl);
        new WalletRepository(getApplication()).login(email.trim(), password, result -> {
            if (result.accessToken.isEmpty() || result.refreshToken.isEmpty()) {
                loginState.postValue(UiState.error("La respuesta del servidor no incluyó los tokens de sesión."));
                return;
            }
            session.saveSession(result.user, result.accessToken, result.refreshToken, baseUrl);
            loginState.postValue(UiState.success(result.user));
        }, (error, cause) -> loginState.postValue(UiState.error(error)));
    }

    public void register(String name, String email, String password, String memberNumber) {
        registerState.setValue(UiState.loading());
        repository.register(name.trim(), email.trim(), password, memberNumber.trim(),
                value -> registerState.postValue(UiState.success(value)),
                (error, cause) -> registerState.postValue(UiState.error(error)));
    }

    public void verifyEmail(String email, String code) {
        verifyState.setValue(UiState.loading());
        repository.verifyEmail(email.trim(), code.trim(),
                value -> verifyState.postValue(UiState.success(value)),
                (error, cause) -> verifyState.postValue(UiState.error(error)));
    }

    public void forgotPassword(String email) {
        forgotState.setValue(UiState.loading());
        repository.forgotPassword(email.trim(),
                value -> forgotState.postValue(UiState.success(value)),
                (error, cause) -> forgotState.postValue(UiState.error(error)));
    }

    public void resetPassword(String email, String code, String password) {
        resetState.setValue(UiState.loading());
        repository.resetPassword(email.trim(), code.trim(), password,
                value -> resetState.postValue(UiState.success(value)),
                (error, cause) -> resetState.postValue(UiState.error(error)));
    }

    public void logout() {
        logoutState.setValue(UiState.loading());
        repository.logout(value -> {
            session.clearSession();
            ApiClient.reset();
            logoutState.postValue(UiState.success(value));
        }, (error, cause) -> {
            session.clearSession();
            ApiClient.reset();
            logoutState.postValue(UiState.error(error));
        });
    }

    public LiveData<UiState<String>> getLogoutState() { return logoutState; }
}
