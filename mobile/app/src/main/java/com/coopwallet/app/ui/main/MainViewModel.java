package com.coopwallet.app.ui.main;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class MainViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<List<Account>>> accounts = new MutableLiveData<>();
    public final MutableLiveData<UiState<List<Movement>>> movements = new MutableLiveData<>();
    public final MutableLiveData<Account> selectedAccount = new MutableLiveData<>();

    public MainViewModel(@NonNull Application application) {
        super(application);
        repository = new WalletRepository(application);
    }
    public void load() {
        accounts.setValue(UiState.loading());
        repository.accounts(result -> {
            accounts.postValue(UiState.success(result));
            Account account = result.isEmpty() ? null : result.get(0);
            selectedAccount.postValue(account);
            if (account != null) loadMovements(account);
            else movements.postValue(UiState.success(new java.util.ArrayList<>()));
        }, (error, cause) -> accounts.postValue(UiState.error(error)));
    }
    public void select(Account account) {
        selectedAccount.setValue(account);
        if (account != null) loadMovements(account);
    }
    public void loadMovements(Account account) {
        movements.setValue(UiState.loading());
        repository.movements(account.id, null, null,
                result -> movements.postValue(UiState.success(result)),
                (error, cause) -> movements.postValue(UiState.error(error)));
    }
    public LiveData<UiState<List<Account>>> getAccounts() { return accounts; }
    public LiveData<UiState<List<Movement>>> getMovements() { return movements; }
}
