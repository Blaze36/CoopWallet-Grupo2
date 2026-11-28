package com.coopwallet.app.ui.adapter;

import android.content.res.ColorStateList;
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

    public static boolean isCredit(Movement item) {
        String type = item.tipo == null ? "" : item.tipo.toLowerCase(Locale.ROOT);
        return type.contains("credito") || type.contains("crédito") || type.contains("deposito")
                || type.contains("depósito") || type.contains("abono") || type.contains("ingreso");
    }

    @NonNull @Override public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        return new Holder(ItemMovementBinding.inflate(LayoutInflater.from(parent.getContext()), parent, false));
    }

    @Override public void onBindViewHolder(@NonNull Holder holder, int position) {
        Movement item = items.get(position);
        boolean credit = isCredit(item);
        boolean transfer = item.isTransfer();
        int icon = transfer ? R.drawable.ic_transfer : R.drawable.ic_movements;
        int iconBackground = transfer ? R.drawable.bg_circle_teal : credit ? R.drawable.bg_circle_emerald : R.drawable.bg_circle_navy;
        int iconColor = transfer ? R.color.teal : credit ? R.color.success : R.color.navy;
        holder.binding.icon.setImageResource(icon);
        holder.binding.icon.setBackgroundResource(iconBackground);
        holder.binding.icon.setImageTintList(ColorStateList.valueOf(holder.itemView.getContext().getColor(iconColor)));
        holder.binding.title.setText(item.getTitle());
        holder.binding.date.setText(accountSubtitle(item) + " · " + DateUtils.display(item.fecha));
        holder.binding.amount.setText((credit ? "+ " : "− ") + Money.format(Math.abs(item.monto)));
        holder.binding.amount.setTextColor(holder.itemView.getContext().getColor(credit ? R.color.success : R.color.navy));
        holder.binding.type.setText(item.tipo.isEmpty() ? item.estado : item.tipo);
        holder.binding.status.setText(item.estado);
        String state = item.estado.toLowerCase(Locale.ROOT);
        int chip = R.drawable.chip_success, chipColor = R.color.success;
        if (state.contains("pend") || state.contains("proceso")) { chip = R.drawable.chip_pending; chipColor = R.color.warning; }
        else if (state.contains("rechaz") || state.contains("fall") || state.contains("anul")) { chip = R.drawable.chip_danger; chipColor = R.color.danger; }
        holder.binding.status.setBackgroundResource(chip);
        holder.binding.status.setTextColor(holder.itemView.getContext().getColor(chipColor));
        holder.itemView.setContentDescription(item.getTitle() + ", " + DateUtils.display(item.fecha) + ", "
                + Money.format(Math.abs(item.monto)) + ", " + item.estado);
        holder.itemView.setOnClickListener(view -> { if (click != null) click.clicked(item); });
    }

    private String accountSubtitle(Movement item) {
        if (item.isTransfer() && item.cuentaDestinoId != null && !item.cuentaDestinoId.isEmpty()) return "Para " + item.cuentaDestinoId;
        if (item.cuentaOrigenId != null && !item.cuentaOrigenId.isEmpty()) return "Cuenta " + item.cuentaOrigenId;
        if (item.cuentaDestinoId != null && !item.cuentaDestinoId.isEmpty()) return "Cuenta " + item.cuentaDestinoId;
        return item.referencia == null || item.referencia.isEmpty() ? "Movimiento" : "Ref. " + item.referencia;
    }

    @Override public int getItemCount() { return items.size(); }
    static class Holder extends RecyclerView.ViewHolder {
        final ItemMovementBinding binding;
        Holder(ItemMovementBinding binding) { super(binding.getRoot()); this.binding = binding; }
    }
}
