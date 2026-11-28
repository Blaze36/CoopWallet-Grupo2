package com.coopwallet.app.ui.adapter;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.NotificationItem;
import com.coopwallet.app.databinding.ItemNotificationBinding;
import com.coopwallet.app.util.DateUtils;

import java.util.ArrayList;
import java.util.List;

public class NotificationAdapter extends RecyclerView.Adapter<NotificationAdapter.Holder> {
    private final List<NotificationItem> items = new ArrayList<>();
    public void setItems(List<NotificationItem> values) {
        items.clear(); if (values != null) items.addAll(values); notifyDataSetChanged();
    }
    @NonNull @Override public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        return new Holder(ItemNotificationBinding.inflate(LayoutInflater.from(parent.getContext()), parent, false));
    }
    @Override public void onBindViewHolder(@NonNull Holder holder, int position) {
        NotificationItem item = items.get(position);
        holder.binding.title.setText(item.title);
        holder.binding.body.setText(item.body);
        holder.binding.date.setText(DateUtils.display(item.date));
        holder.binding.dot.setVisibility(item.read ? View.GONE : View.VISIBLE);
        holder.binding.card.setAlpha(item.read ? 0.82f : 1f);
        holder.binding.type.setText(item.type == null || item.type.isEmpty() ? "General" : item.type);
        holder.itemView.setContentDescription(item.title + ". " + item.body + (item.read ? "" : ". Sin leer"));
    }
    @Override public int getItemCount() { return items.size(); }
    static class Holder extends RecyclerView.ViewHolder {
        final ItemNotificationBinding binding;
        Holder(ItemNotificationBinding binding) { super(binding.getRoot()); this.binding = binding; }
    }
}
