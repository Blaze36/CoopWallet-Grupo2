package com.coopwallet.app.ui.transfer;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.RecipientStore;
import com.coopwallet.app.data.TransferDraftStore;
import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.data.model.OtpResult;
import com.coopwallet.app.data.model.TransferDraft;
import com.coopwallet.app.util.IdempotencyKeyFactory;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class TransferViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    private final TransferDraftStore drafts;
    private final RecipientStore recipients;
    public final MutableLiveData<UiState<List<Account>>> accounts = new MutableLiveData<>();
    public final MutableLiveData<UiState<OtpResult>> otpState = new MutableLiveData<>();
    public final MutableLiveData<UiState<Movement>> transferState = new MutableLiveData<>();
    private TransferDraft draft;

    public TransferViewModel(@NonNull Application application) {
        super(application);
        repository = new WalletRepository(application);
        drafts = new TransferDraftStore(application);
        recipients = new RecipientStore(application);
        draft = drafts.load();
    }
    public TransferDraft getDraft() { return draft; }
    public List<Member> getRecipients() { return recipients.all(); }
    public void loadAccounts() {
        accounts.setValue(UiState.loading());
        repository.accounts(result -> accounts.postValue(UiState.success(result)), (error, cause) -> accounts.postValue(UiState.error(error)));
    }
    public void requestOtp(String origin, String destination, double amount, String recipientName) {
        otpState.setValue(UiState.loading());
        TransferDraft next = new TransferDraft();
        next.originId = origin;
        next.destinationId = destination;
        next.amount = amount;
        next.recipientName = recipientName;
        next.idempotencyKey = IdempotencyKeyFactory.newKey();
        next.createdAt = System.currentTimeMillis();
        draft = next;
        drafts.save(next);
        repository.requestOtp(origin, destination, amount,
                value -> {
                    next.otpRequested = true;
                    next.transferId = value.transferId == null ? "" : value.transferId;
                    drafts.save(next);
                    otpState.postValue(UiState.success(value));
                },
                (error, cause) -> otpState.postValue(UiState.error(error)));
    }
    public void confirm(String otp) {
        if (draft == null || !draft.otpRequested) {
            transferState.postValue(UiState.error("Solicita un nuevo código OTP."));
            return;
        }
        transferState.setValue(UiState.loading());
        String key = draft.idempotencyKey;
        repository.transfer(draft.originId, draft.destinationId, draft.amount, otp, key, result -> {
            if ((result.id == null || result.id.isEmpty()) && draft.transferId != null && !draft.transferId.isEmpty()) {
                result.id = draft.transferId;
            }
            recipients.add(draft.destinationId, draft.recipientName);
            drafts.clear();
            draft = null;
            transferState.postValue(UiState.success(result));
        }, (error, cause) -> transferState.postValue(UiState.error(error)));
    }
    public void cancelDraft() { drafts.clear(); draft = null; otpState.setValue(null); transferState.setValue(null); }
    public LiveData<UiState<List<Account>>> getAccounts() { return accounts; }
}
