package com.coopwallet.app.ui.adapter;

import android.view.LayoutInflater;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.databinding.ItemMovementBinding;
import com.coopwallet.app.util.DateUtils;
import com.coopwallet.app.util.Money;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class MovementAdapter extends RecyclerView.Adapter<MovementAdapter.Holder> {
    public interface Click { void clicked(Movement movement); }
    private final List<Movement> items = new ArrayList<>();
    private final Click click;

    public MovementAdapter(Click click) { this.click = click; }
    public void setItems(List<Movement> values) {
        items.clear();
        if (values != null) items.addAll(values);
        notifyDataSetChanged();
    }
    @NonNull @Override public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        return new Holder(ItemMovementBinding.inflate(LayoutInflater.from(parent.getContext()), parent, false));
    }
    @Override public void onBindViewHolder(@NonNull Holder holder, int position) {
        Movement item = items.get(position);
        holder.binding.title.setText(item.getTitle());
        holder.binding.date.setText(DateUtils.display(item.fecha));
        holder.binding.amount.setText(Money.format(Math.abs(item.monto)));
        String type = item.tipo.toLowerCase(Locale.ROOT);
        boolean credit = type.contains("credito") || type.contains("crédito") || type.contains("deposito")
                || type.contains("depósito") || type.contains("abono");
        holder.binding.amount.setTextColor(holder.itemView.getContext().getColor(credit ? R.color.success : R.color.brand_ink));
        holder.binding.amount.setText((credit ? "+ " : "− ") + Money.format(Math.abs(item.monto)));
        holder.binding.type.setText(item.tipo.isEmpty() ? item.estado : item.tipo);
        holder.binding.icon.setImageResource(item.isTransfer() ? R.drawable.ic_transfer : R.drawable.ic_movements);
        holder.itemView.setContentDescription(item.getTitle() + ", " + DateUtils.display(item.fecha) + ", "
                + Money.format(Math.abs(item.monto)) + ", " + item.estado);
        holder.itemView.setOnClickListener(view -> { if (click != null) click.clicked(item); });
    }
    @Override public int getItemCount() { return items.size(); }
    static class Holder extends RecyclerView.ViewHolder {
        final ItemMovementBinding binding;
        Holder(ItemMovementBinding binding) { super(binding.getRoot()); this.binding = binding; }
    }
}
