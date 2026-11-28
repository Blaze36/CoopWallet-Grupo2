package com.coopwallet.app.ui.loan;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.LoanQuote;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.util.LoanCalculator;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class LoansViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<LoanQuote>> simulation = new MutableLiveData<>();
    public final MutableLiveData<UiState<LoanRequest>> created = new MutableLiveData<>();
    public final MutableLiveData<UiState<List<LoanRequest>>> requests = new MutableLiveData<>();
    public final MutableLiveData<UiState<LoanRequest>> decision = new MutableLiveData<>();
    public final MutableLiveData<String> info = new MutableLiveData<>();

    public LoansViewModel(@NonNull Application application) { super(application); repository = new WalletRepository(application); }
    public void simulate(String type, double amount, int months) {
        simulation.setValue(UiState.loading());
        try { LoanCalculator.calculate(type, amount, months); }
        catch (IllegalArgumentException e) { simulation.setValue(UiState.error(e.getMessage())); return; }
        repository.simulateLoan(type, amount, months, result -> simulation.postValue(UiState.success(result)),
                (error, cause) -> {
                    try {
                        simulation.postValue(UiState.success(LoanCalculator.calculate(type, amount, months)));
                        info.postValue("Simulación local de prototipo; no es una oferta de crédito. " + error);
                    } catch (IllegalArgumentException e) { simulation.postValue(UiState.error(e.getMessage())); }
                });
    }
    public void request(String type, double amount, int months) {
        created.setValue(UiState.loading());
        try { LoanCalculator.calculate(type, amount, months); }
        catch (IllegalArgumentException e) { created.setValue(UiState.error(e.getMessage())); return; }
        repository.createLoanRequest(type, amount, months,
                value -> created.postValue(UiState.success(value)), (error, cause) -> created.postValue(UiState.error(error)));
    }
    public void loadRequests() {
        requests.setValue(UiState.loading());
        repository.loanRequests(result -> requests.postValue(UiState.success(result)), (error, cause) -> requests.postValue(UiState.error(error)));
    }
    public void decide(String id, String decision, String comment) {
        this.decision.setValue(UiState.loading());
        repository.decideLoan(id, decision, comment,
                value -> this.decision.postValue(UiState.success(value)), (error, cause) -> this.decision.postValue(UiState.error(error)));
    }
    public LiveData<UiState<LoanQuote>> getSimulation() { return simulation; }
    public LiveData<UiState<List<LoanRequest>>> getRequests() { return requests; }
}
