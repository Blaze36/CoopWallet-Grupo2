package com.coopwallet.app.ui.admin;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class AdminViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<List<Member>>> members = new MutableLiveData<>();
    public final MutableLiveData<UiState<Boolean>> blocking = new MutableLiveData<>();
    public final MutableLiveData<UiState<List<Movement>>> transactions = new MutableLiveData<>();
    public final MutableLiveData<String> changedMember = new MutableLiveData<>();
    public AdminViewModel(@NonNull Application application) { super(application); repository = new WalletRepository(application); }
    public void loadMembers() {
        members.setValue(UiState.loading());
        repository.members(result -> members.postValue(UiState.success(result)), (error, cause) -> members.postValue(UiState.error(error)));
    }
    public void setBlocked(String id, boolean blocked) {
        blocking.setValue(UiState.loading());
        repository.setBlocked(id, blocked, result -> {
            changedMember.postValue(id);
            blocking.postValue(UiState.success(result));
        }, (error, cause) -> blocking.postValue(UiState.error(error)));
    }
    public void loadTransactions() {
        transactions.setValue(UiState.loading());
        repository.transactions(result -> transactions.postValue(UiState.success(result)), (error, cause) -> transactions.postValue(UiState.error(error)));
    }
    public LiveData<UiState<List<Member>>> getMembers() { return members; }
}
