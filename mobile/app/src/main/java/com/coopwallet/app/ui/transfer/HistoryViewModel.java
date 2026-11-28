package com.coopwallet.app.ui.transfer;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.util.UiState;

import java.util.ArrayList;
import java.util.List;

public class HistoryViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<List<Account>>> accounts = new MutableLiveData<>();
    public final MutableLiveData<UiState<List<Movement>>> transfers = new MutableLiveData<>();
    public HistoryViewModel(@NonNull Application application) { super(application); repository = new WalletRepository(application); }
    public void load(String accountId) {
        transfers.setValue(UiState.loading());
        repository.movements(accountId, null, null, result -> {
            List<Movement> filtered = new ArrayList<>();
            for (Movement movement : result) if (movement.isTransfer()) filtered.add(movement);
            transfers.postValue(UiState.success(filtered));
        }, (error, cause) -> transfers.postValue(UiState.error(error)));
    }
    public void loadAccounts() {
        accounts.setValue(UiState.loading());
        repository.accounts(result -> accounts.postValue(UiState.success(result)), (error, cause) -> accounts.postValue(UiState.error(error)));
    }
    public LiveData<UiState<List<Account>>> getAccounts() { return accounts; }
    public LiveData<UiState<List<Movement>>> getTransfers() { return transfers; }
}
