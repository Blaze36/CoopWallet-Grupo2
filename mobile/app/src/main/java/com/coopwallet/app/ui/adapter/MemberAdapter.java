package com.coopwallet.app.ui.adapter;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.coopwallet.app.R;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.databinding.ItemMemberBinding;
import com.coopwallet.app.util.Money;
import com.coopwallet.app.util.Roles;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class MemberAdapter extends RecyclerView.Adapter<MemberAdapter.Holder> {
    public interface Block { void selected(Member member); }
    private final List<Member> all = new ArrayList<>();
    private final List<Member> visible = new ArrayList<>();
    private final Block block;
    private String query = "";
    public MemberAdapter(Block block) { this.block = block; }
    public void setItems(List<Member> values) {
        all.clear(); if (values != null) all.addAll(values); filter(query);
    }
    public void filter(String query) {
        this.query = query == null ? "" : query.trim().toLowerCase(Locale.ROOT);
        visible.clear();
        for (Member member : all) {
            String haystack = (member.nombre + " " + member.email + " " + member.numeroSocio).toLowerCase(Locale.ROOT);
            if (haystack.contains(this.query)) visible.add(member);
        }
        notifyDataSetChanged();
    }
    @NonNull @Override public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        return new Holder(ItemMemberBinding.inflate(LayoutInflater.from(parent.getContext()), parent, false));
    }
    @Override public void onBindViewHolder(@NonNull Holder holder, int position) {
        Member item = visible.get(position);
        holder.binding.name.setText(item.getDisplayName());
        holder.binding.email.setText(item.email + (item.numeroSocio.isEmpty() ? "" : " · Socio " + item.numeroSocio));
        holder.binding.initials.setText(item.getInitials());
        holder.binding.role.setText(Roles.label(item.rol));
        holder.binding.balance.setText(Money.format(item.saldo));
        holder.binding.status.setText(item.bloqueado ? "Bloqueado" : "Activo");
        holder.binding.status.setBackgroundResource(item.bloqueado ? R.drawable.chip_danger : R.drawable.chip_success);
        holder.binding.status.setTextColor(holder.itemView.getContext().getColor(item.bloqueado ? R.color.danger : R.color.success));
        holder.binding.action.setText(item.bloqueado ? "Desbloquear" : "Bloquear");
        holder.binding.action.setOnClickListener(view -> block.selected(item));
        holder.itemView.setContentDescription(item.getDisplayName() + ", " + (item.bloqueado ? "bloqueado" : "activo")
                + ", saldo " + Money.format(item.saldo));
    }
    @Override public int getItemCount() { return visible.size(); }
    static class Holder extends RecyclerView.ViewHolder {
        final ItemMemberBinding binding;
        Holder(ItemMemberBinding binding) { super(binding.getRoot()); this.binding = binding; }
    }
}
