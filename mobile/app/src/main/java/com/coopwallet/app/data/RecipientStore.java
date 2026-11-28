package com.coopwallet.app.data;

import android.content.Context;
import android.content.SharedPreferences;

import com.coopwallet.app.data.model.Member;
import com.google.gson.Gson;
import com.google.gson.reflect.TypeToken;

import java.util.ArrayList;
import java.util.List;

/** Small local cache for recipient selection; authoritative balances and ownership remain server-side. */
public class RecipientStore {
    private static final Gson GSON = new Gson();
    private final SharedPreferences preferences;

    public RecipientStore(Context context) {
        preferences = context.getApplicationContext().getSharedPreferences("coopwallet_recipients", Context.MODE_PRIVATE);
    }

    public List<Member> all() {
        String json = preferences.getString("members", "[]");
        try { return GSON.fromJson(json, new TypeToken<List<Member>>() { }.getType()); }
        catch (Exception e) { return new ArrayList<>(); }
    }

    public void add(String accountId, String name) {
        if (accountId == null || accountId.trim().isEmpty()) return;
        List<Member> members = all();
        Member member = null;
        for (Member current : members) if (accountId.equals(current.cuentaId)) member = current;
        if (member != null) members.remove(member);
        member = new Member();
        member.cuentaId = accountId;
        member.nombre = name == null ? "Socio " + accountId : name;
        members.add(0, member);
        while (members.size() > 8) members.remove(members.size() - 1);
        preferences.edit().putString("members", GSON.toJson(members)).apply();
    }
}
