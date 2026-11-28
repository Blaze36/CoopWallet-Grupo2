package com.coopwallet.app.ui.admin;

import android.os.Bundle;
import android.text.Editable;
import android.text.TextWatcher;
import android.view.View;

import androidx.appcompat.app.AlertDialog;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.databinding.ActivityMembersBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.adapter.MemberAdapter;
import com.coopwallet.app.util.AppNotifications;
import com.coopwallet.app.util.Roles;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

public class MembersActivity extends BaseActivity {
    private ActivityMembersBinding binding;
    private AdminViewModel viewModel;
    private MemberAdapter adapter;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (!Roles.isAdmin(session.getRole())) {
            Ui.toast(this, "Esta sección es exclusiva para administradores.");
            finish();
            return;
        }
        binding = ActivityMembersBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        Ui.toolbar(this, binding.toolbarInclude.getRoot(), getString(R.string.members));
        viewModel = new ViewModelProvider(this).get(AdminViewModel.class);
        adapter = new MemberAdapter(this::confirmBlock);
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
        binding.search.addTextChangedListener(new TextWatcher() {
            @Override public void beforeTextChanged(CharSequence s, int start, int count, int after) { }
            @Override public void onTextChanged(CharSequence s, int start, int before, int count) { adapter.filter(s.toString()); }
            @Override public void afterTextChanged(Editable s) { }
        });
        observe();
        viewModel.loadMembers();
    }

    private void confirmBlock(Member member) {
        String action = member.bloqueado ? "desbloquear" : "bloquear";
        new AlertDialog.Builder(this).setTitle("¿" + action + " a " + member.getDisplayName() + "?")
                .setMessage(member.bloqueado ? "El socio podrá volver a acceder a sus funciones."
                        : "El socio no podrá realizar operaciones hasta que sea desbloqueado.")
                .setNegativeButton(R.string.cancel, null)
                .setPositiveButton(member.bloqueado ? R.string.unblock : R.string.block,
                        (dialog, which) -> viewModel.setBlocked(member.id, !member.bloqueado)).show();
    }

    private void observe() {
        viewModel.getMembers().observe(this, state -> {
            if (state == null) return;
            binding.progress.setVisibility(state.isLoading() ? View.VISIBLE : View.GONE);
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                adapter.setItems(state.data);
                binding.countText.setText(state.data.size() + " socios registrados");
                boolean empty = state.data.isEmpty();
                Ui.visible(binding.emptyState, empty);
                Ui.visible(binding.recycler, !empty);
            } else {
                Ui.visible(binding.emptyState, false);
                Ui.visible(binding.recycler, true);
            }
        });
        viewModel.blocking.observe(this, state -> {
            if (state == null) return;
            if (state.status == UiState.Status.ERROR) Ui.toast(this, state.error);
            if (state.status == UiState.Status.SUCCESS) {
                AppNotifications.success(this, "Estado de socio actualizado",
                        "La operación de bloqueo/desbloqueo se completó correctamente.", "administracion");
                Ui.toast(this, "Estado actualizado");
                viewModel.loadMembers();
            }
        });
    }
}
