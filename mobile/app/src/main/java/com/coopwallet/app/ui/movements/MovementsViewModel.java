package com.coopwallet.app.ui.movements;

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

public class MovementsViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<List<Account>>> accounts = new MutableLiveData<>();
    public final MutableLiveData<UiState<List<Movement>>> movements = new MutableLiveData<>();
    public MovementsViewModel(@NonNull Application application) { super(application); repository = new WalletRepository(application); }
    public void loadAccounts() {
        accounts.setValue(UiState.loading());
        repository.accounts(result -> accounts.postValue(UiState.success(result)), (error, cause) -> accounts.postValue(UiState.error(error)));
    }
    public void load(String accountId, String desde, String hasta) {
        movements.setValue(UiState.loading());
        repository.movements(accountId, desde, hasta,
                result -> movements.postValue(UiState.success(result)), (error, cause) -> movements.postValue(UiState.error(error)));
    }
    public LiveData<UiState<List<Account>>> getAccounts() { return accounts; }
    public LiveData<UiState<List<Movement>>> getMovements() { return movements; }
}
