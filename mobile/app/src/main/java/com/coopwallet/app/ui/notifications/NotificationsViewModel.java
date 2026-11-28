package com.coopwallet.app.ui.notifications;

import android.app.Application;

import androidx.annotation.NonNull;
import androidx.lifecycle.AndroidViewModel;
import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;

import com.coopwallet.app.data.WalletRepository;
import com.coopwallet.app.data.model.NotificationItem;
import com.coopwallet.app.data.prefs.LocalNotificationStore;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class NotificationsViewModel extends AndroidViewModel {
    private final WalletRepository repository;
    public final MutableLiveData<UiState<List<NotificationItem>>> notifications = new MutableLiveData<>();
    public NotificationsViewModel(@NonNull Application application) { super(application); repository = new WalletRepository(application); }
    public void load() {
        notifications.setValue(UiState.loading());
        repository.notifications(remote -> {
            List<NotificationItem> merged = LocalNotificationStore.get(getApplication()).all();
            merged.addAll(remote);
            java.util.Collections.sort(merged, (left, right) -> Long.compare(right.timestamp, left.timestamp));
            notifications.postValue(UiState.success(merged));
        }, (error, cause) -> {
            List<NotificationItem> local = LocalNotificationStore.get(getApplication()).all();
            notifications.postValue(local.isEmpty() ? UiState.error(error) : UiState.success(local));
        });
    }
    public void markAllRead() { LocalNotificationStore.get(getApplication()).markAllRead(); }
    public LiveData<UiState<List<NotificationItem>>> getNotifications() { return notifications; }
}
