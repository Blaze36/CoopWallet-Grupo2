package com.coopwallet.app.ui.main;

import android.os.Bundle;
import android.view.Menu;
import android.view.MenuItem;
import android.view.View;
import android.widget.AdapterView;

import androidx.annotation.NonNull;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.User;
import com.coopwallet.app.databinding.ActivityMainBinding;
import com.coopwallet.app.databinding.NavHeaderBinding;
import com.coopwallet.app.ui.BaseActivity;
import com.coopwallet.app.ui.admin.MembersActivity;
import com.coopwallet.app.ui.admin.TransactionsReportActivity;
import com.coopwallet.app.ui.adapter.AccountSpinnerAdapter;
import com.coopwallet.app.ui.adapter.MovementAdapter;
import com.coopwallet.app.ui.auth.AuthViewModel;
import com.coopwallet.app.ui.loan.LoanActivity;
import com.coopwallet.app.ui.loan.RequestsActivity;
import com.coopwallet.app.ui.movements.MovementsActivity;
import com.coopwallet.app.ui.notifications.NotificationsActivity;
import com.coopwallet.app.ui.profile.ProfileActivity;
import com.coopwallet.app.ui.transfer.TransferActivity;
import com.coopwallet.app.ui.transfer.TransferHistoryActivity;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Roles;
import com.coopwallet.app.util.Ui;
import com.coopwallet.app.util.UiState;

import java.util.List;

public class MainActivity extends BaseActivity {
    private ActivityMainBinding binding;
    private MainViewModel viewModel;
    private AuthViewModel authViewModel;
    private MovementAdapter movementAdapter;
    private AccountSpinnerAdapter accountAdapter;
    private boolean balanceVisible = true;
    private boolean personalRole = true;

    @Override protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        viewModel = new ViewModelProvider(this).get(MainViewModel.class);
        authViewModel = new ViewModelProvider(this).get(AuthViewModel.class);
        movementAdapter = new MovementAdapter(movement -> launch(MovementsActivity.class));
        binding.movementsRecycler.setLayoutManager(new LinearLayoutManager(this));
        binding.movementsRecycler.setAdapter(movementAdapter);
        setupToolbar();
        setupUserAndRole();
        setupBottomNavigation();
        setupActions();
        setupAccountSpinner();
        observe();
        binding.swipeRefresh.setOnRefreshListener(() -> {
            if (personalRole) viewModel.load();
            else binding.swipeRefresh.setRefreshing(false);
        });
        if (personalRole) viewModel.load();
    }

    private void setupToolbar() {
        setSupportActionBar(binding.toolbar);
        if (getSupportActionBar() != null) getSupportActionBar().setTitle(R.string.app_name);
        binding.toolbar.setNavigationContentDescription(R.string.menu);
        binding.toolbar.setNavigationOnClickListener(view -> binding.drawerLayout.openDrawer(androidx.core.view.GravityCompat.START));
        binding.toolbar.inflateMenu(R.menu.main_toolbar);
        binding.toolbar.setOnMenuItemClickListener(item -> {
            if (item.getItemId() == R.id.action_notifications) { launch(NotificationsActivity.class); return true; }
            if (item.getItemId() == R.id.action_profile) { launch(ProfileActivity.class); return true; }
            return false;
        });
        binding.navView.setNavigationItemSelectedListener(this::navigate);
    }

    private void setupUserAndRole() {
        User user = session.getUser();
        String role = Roles.normalize(user.rol);
        String firstName = user.getDisplayName().split("\\s+")[0];
        binding.greeting.setText("Hola, " + firstName);
        binding.roleBadge.setText(Roles.label(role));
        NavHeaderBinding header = NavHeaderBinding.bind(binding.navView.getHeaderView(0));
        header.avatar.setText(user.getInitials());
        header.name.setText(user.getDisplayName());
        header.role.setText(Roles.label(role));

        boolean admin = Roles.isAdmin(role);
        boolean official = Roles.OFICIAL.equals(role);
        personalRole = Roles.SOCIO.equals(role);
        setMenuVisible(R.id.nav_movements, personalRole);
        setMenuVisible(R.id.nav_transfer, personalRole);
        setMenuVisible(R.id.nav_history, personalRole);
        setMenuVisible(R.id.nav_loans, personalRole);
        setMenuVisible(R.id.nav_requests, !admin);
        binding.navView.getMenu().setGroupVisible(R.id.group_personal, personalRole);
        setMenuVisible(R.id.section_personal, personalRole);
        binding.navView.getMenu().setGroupVisible(R.id.group_credit, !admin);
        setMenuVisible(R.id.section_credit, !admin);
        binding.navView.getMenu().setGroupVisible(R.id.group_admin, admin);
        binding.navView.getMenu().findItem(R.id.nav_requests).setTitle(official ? "Revisar solicitudes" : getString(R.string.requests));
        binding.navView.getMenu().findItem(R.id.nav_home).setChecked(true);

        binding.balanceCard.setVisibility(personalRole ? View.VISIBLE : View.GONE);
        binding.movementsSection.setVisibility(personalRole ? View.VISIBLE : View.GONE);
        binding.staffCard.setVisibility(personalRole ? View.GONE : View.VISIBLE);
        binding.roleInfo.setVisibility(personalRole ? View.GONE : View.VISIBLE);
        binding.staffTitle.setText(admin ? R.string.staff_admin_title : R.string.staff_credit_title);
        binding.roleInfo.setText(admin ? R.string.staff_admin_body : R.string.staff_credit_body);
        binding.staffIcon.setImageResource(admin ? R.drawable.ic_report : R.drawable.ic_requests);
        binding.staffAction.setText(admin ? R.string.open_members : R.string.open_requests);
        binding.swipeRefresh.setEnabled(personalRole);

        binding.quickTitle.setText(admin ? "Administración" : official ? "Gestión de créditos" : getString(R.string.quick_actions));
        binding.quickRowOne.setVisibility(personalRole ? View.VISIBLE : View.GONE);
        binding.actionRequests.setVisibility(admin ? View.GONE : View.VISIBLE);
        binding.quickRowTwo.setVisibility(View.VISIBLE);
        binding.actionMembers.setVisibility(admin ? View.VISIBLE : View.GONE);
        binding.actionReport.setVisibility(admin ? View.VISIBLE : View.GONE);
        if (personalRole) binding.roleBadge.setText("Socio · Banca cooperativa");
        binding.actionTransfer.setContentDescription(getString(R.string.transfer));
        binding.actionLoans.setContentDescription(getString(R.string.loans));
        binding.actionRequests.setContentDescription(getString(R.string.requests));
        binding.actionMembers.setContentDescription(getString(R.string.members));
        binding.actionReport.setContentDescription(getString(R.string.transaction_report));
        configureBottomNavigation(role);
    }

    private void configureBottomNavigation(String role) {
        Menu menu = binding.bottomNavigation.getMenu();
        setBottomMenuVisible(menu, R.id.nav_movements, personalRole);
        setBottomMenuVisible(menu, R.id.nav_transfer, personalRole);
        setBottomMenuVisible(menu, R.id.nav_loans, personalRole);
        setBottomMenuVisible(menu, R.id.nav_requests, Roles.OFICIAL.equals(role));
        setBottomMenuVisible(menu, R.id.nav_members, Roles.isAdmin(role));
        setBottomMenuVisible(menu, R.id.nav_transactions, Roles.isAdmin(role));
        setBottomMenuVisible(menu, R.id.nav_notifications, !personalRole);
        setBottomMenuVisible(menu, R.id.nav_profile, true);
        setBottomMenuVisible(menu, R.id.nav_home, true);
        binding.bottomNavigation.setSelectedItemId(R.id.nav_home);
    }

    private void setupBottomNavigation() {
        binding.bottomNavigation.setOnItemSelectedListener(this::navigate);
        binding.bottomNavigation.setOnItemReselectedListener(item -> {
            if (item.getItemId() == R.id.nav_home) binding.homeScroll.smoothScrollTo(0, 0);
        });
    }

    private void setBottomMenuVisible(Menu menu, int id, boolean visible) {
        MenuItem item = menu.findItem(id);
        if (item != null) item.setVisible(visible);
    }

    private boolean navigate(@NonNull MenuItem item) {
        int id = item.getItemId();
        if (id == R.id.nav_home) binding.homeScroll.smoothScrollTo(0, 0);
        else if (id == R.id.nav_movements) launch(MovementsActivity.class);
        else if (id == R.id.nav_transfer) launch(TransferActivity.class);
        else if (id == R.id.nav_history) launch(TransferHistoryActivity.class);
        else if (id == R.id.nav_loans) launch(LoanActivity.class);
        else if (id == R.id.nav_requests) launch(RequestsActivity.class);
        else if (id == R.id.nav_members) launch(MembersActivity.class);
        else if (id == R.id.nav_transactions) launch(TransactionsReportActivity.class);
        else if (id == R.id.nav_notifications) launch(NotificationsActivity.class);
        else if (id == R.id.nav_profile) launch(ProfileActivity.class);
        else if (id == R.id.nav_logout) { authViewModel.logout(); return true; }
        MenuItem drawerItem = binding.navView.getMenu().findItem(id);
        if (drawerItem != null && drawerItem.isVisible()) drawerItem.setChecked(true);
        binding.drawerLayout.closeDrawers();
        return true;
    }

    private void setMenuVisible(int id, boolean visible) { binding.navView.getMenu().findItem(id).setVisible(visible); }

    private void setupActions() {
        binding.actionTransfer.setOnClickListener(view -> launch(TransferActivity.class));
        binding.actionLoans.setOnClickListener(view -> launch(LoanActivity.class));
        binding.actionRequests.setOnClickListener(view -> launch(RequestsActivity.class));
        binding.actionMembers.setOnClickListener(view -> launch(MembersActivity.class));
        binding.actionReport.setOnClickListener(view -> launch(TransactionsReportActivity.class));
        binding.staffAction.setOnClickListener(view -> {
            if (Roles.isAdmin(session.getRole())) launch(MembersActivity.class);
            else launch(RequestsActivity.class);
        });
        binding.seeAll.setOnClickListener(view -> launch(MovementsActivity.class));
        binding.balanceVisibility.setOnClickListener(view -> {
            balanceVisible = !balanceVisible;
            binding.balance.setText(balanceVisible ? Money.format(totalBalance()) : "L ••••••");
            binding.balanceVisibility.setImageResource(balanceVisible ? R.drawable.ic_visibility : R.drawable.ic_lock);
            binding.balanceVisibility.setContentDescription(getString(balanceVisible ? R.string.hide_password : R.string.show_password));
        });
    }

    private void setupAccountSpinner() {
        binding.accountSpinner.setOnItemSelectedListener(new AdapterView.OnItemSelectedListener() {
            @Override public void onItemSelected(AdapterView<?> parent, View view, int position, long id) {
                if (accountAdapter != null && position < accountAdapter.getCount()) viewModel.select(accountAdapter.getItem(position));
            }
            @Override public void onNothingSelected(AdapterView<?> parent) { }
        });
    }

    private void observe() {
        viewModel.getAccounts().observe(this, state -> {
            if (state == null) return;
            binding.swipeRefresh.setRefreshing(false);
            Ui.visible(binding.progress, state.isLoading() && viewModel.getAccounts().getValue() != null);
            if (state.status == UiState.Status.SUCCESS) {
                List<Account> accounts = state.data;
                accountAdapter = new AccountSpinnerAdapter(this, accounts);
                binding.accountSpinner.setAdapter(accountAdapter);
                if (!accounts.isEmpty()) viewModel.selectedAccount.setValue(accounts.get(0));
                binding.balance.setText(balanceVisible ? Money.format(totalBalance()) : "L ••••••");
                binding.accountSpinner.setEnabled(!accounts.isEmpty());
            } else if (state.status == UiState.Status.ERROR) showError(state.error);
        });
        viewModel.selectedAccount.observe(this, account -> {
            if (account != null) binding.balance.setText(balanceVisible ? Money.format(account.saldo) : "L ••••••");
        });
        viewModel.getMovements().observe(this, state -> {
            if (state == null) return;
            Ui.visible(binding.progress, state.isLoading());
            Ui.visible(binding.errorText, state.status == UiState.Status.ERROR);
            if (state.status == UiState.Status.ERROR) binding.errorText.setText(state.error);
            if (state.status == UiState.Status.SUCCESS) {
                movementAdapter.setItems(state.data.subList(0, Math.min(5, state.data.size())));
                Ui.visible(binding.emptyState, state.data.isEmpty());
            } else Ui.visible(binding.emptyState, false);
        });
        authViewModel.getLogoutState().observe(this, state -> {
            if (state == null) return;
            authViewModel.logoutState.setValue(null);
            goToLogin();
        });
    }

    private double totalBalance() {
        UiState<List<Account>> state = viewModel.getAccounts().getValue();
        if (state == null || state.data == null) return 0d;
        double total = 0;
        for (Account account : state.data) total += account.saldo;
        return total;
    }
    private void showError(String message) { binding.errorText.setText(message); binding.errorText.setVisibility(View.VISIBLE); }
}
