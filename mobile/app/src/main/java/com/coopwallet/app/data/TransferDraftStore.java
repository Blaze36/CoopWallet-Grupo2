package com.coopwallet.app.data;

import android.content.Context;
import android.content.SharedPreferences;

import com.coopwallet.app.data.model.TransferDraft;
import com.google.gson.Gson;

/** Preserves the idempotency key across rotation/process death so retries cannot create duplicate transfers. */
public class TransferDraftStore {
    private final SharedPreferences preferences;
    private final Gson gson = new Gson();
    public TransferDraftStore(Context context) {
        preferences = context.getApplicationContext().getSharedPreferences("coopwallet_transfer_draft", Context.MODE_PRIVATE);
    }
    public TransferDraft load() {
        try {
            String json = preferences.getString("draft", "");
            return json.isEmpty() ? null : gson.fromJson(json, TransferDraft.class);
        } catch (Exception e) { return null; }
    }
    public void save(TransferDraft draft) { preferences.edit().putString("draft", gson.toJson(draft)).apply(); }
    public void clear() { preferences.edit().remove("draft").apply(); }
}
