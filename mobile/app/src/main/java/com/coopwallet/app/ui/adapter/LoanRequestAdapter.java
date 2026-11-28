package com.coopwallet.app.ui.adapter;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.databinding.ItemLoanRequestBinding;
import com.coopwallet.app.util.DateUtils;
import com.coopwallet.app.util.Money;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class LoanRequestAdapter extends RecyclerView.Adapter<LoanRequestAdapter.Holder> {
    public interface Decision { void selected(LoanRequest request); }
    private final List<LoanRequest> items = new ArrayList<>();
    private final boolean canReview;
    private final Decision decision;
    public LoanRequestAdapter(boolean canReview, Decision decision) { this.canReview = canReview; this.decision = decision; }
    public void setItems(List<LoanRequest> values) {
        items.clear(); if (values != null) items.addAll(values); notifyDataSetChanged();
    }
    @NonNull @Override public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        return new Holder(ItemLoanRequestBinding.inflate(LayoutInflater.from(parent.getContext()), parent, false));
    }
    @Override public void onBindViewHolder(@NonNull Holder holder, int position) {
        LoanRequest item = items.get(position);
        holder.binding.title.setText(item.getLoanLabel());
        holder.binding.date.setText(DateUtils.display(item.fechaSolicitud));
        holder.binding.amount.setText(Money.format(item.monto));
        holder.binding.term.setText(item.meses + " meses" + (item.socioNombre.isEmpty() ? "" : " · " + item.socioNombre));
        String state = item.estado.toLowerCase(Locale.ROOT);
        int background = R.drawable.chip_pending, color = R.color.warning;
        if (state.contains("aprob")) { background = R.drawable.chip_success; color = R.color.success; }
        else if (state.contains("rechaz")) { background = R.drawable.chip_danger; color = R.color.danger; }
        holder.binding.status.setText(item.estado);
        holder.binding.status.setBackgroundResource(background);
        holder.binding.status.setTextColor(holder.itemView.getContext().getColor(color));
        boolean pending = state.contains("pend") || state.isEmpty();
        holder.binding.comment.setVisibility(!item.comentario.isEmpty() ? View.VISIBLE : View.GONE);
        holder.binding.comment.setText(item.comentario);
        holder.binding.review.setVisibility(pending && canReview ? View.VISIBLE : View.GONE);
        holder.binding.review.setOnClickListener(view -> decision.selected(item));
    }
    @Override public int getItemCount() { return items.size(); }
    static class Holder extends RecyclerView.ViewHolder {
        final ItemLoanRequestBinding binding;
        Holder(ItemLoanRequestBinding binding) { super(binding.getRoot()); this.binding = binding; }
    }
}
