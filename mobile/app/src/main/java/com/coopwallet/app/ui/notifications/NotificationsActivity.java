package com.coopwallet.app.ui.notifications;

import android.os.Bundle;
import android.view.View;

import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.databinding.ActivityNotificationsBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.NotificationAdapter;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class NotificationsActivity extends BaseActivity {
    private ActivityNotificationsBinding binding;
    private NotificationsViewModel viewModel;
    private NotificationAdapter adapter;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityNotificationsBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.notifications));
        viewModel = new ViewModelProvider(this).get(NotificationsViewModel.class);
        adapter = new NotificationAdapter();
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        binding.markAllButton.setOnClickListener(view -> {
            viewModel.markAllRead();
            Ui.toast(this, "Notificaciones locales marcadas como leídas");
            viewModel.load();
        });
        requestNotificationPermission();
        observe();
        viewModel.load();
    }
    private void observe() {
        viewModel.getNotifications().observe(this, state -> {
            if (state == null) return;
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                adapter.setItems(state.data);
                boolean empty = state.data.isEmpty();
                Ui.visible(binding.emptyState, empty);
                Ui.visible(binding.recycler, !empty);
            } else {
                Ui.visible(binding.emptyState, false);
                Ui.visible(binding.recycler, true);
            }
        });
    }
}
