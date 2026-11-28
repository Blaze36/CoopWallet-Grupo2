package com.coopwallet.app.data.prefs;

import android.content.Context;
import android.content.SharedPreferences;

import com.coopwallet.app.data.model.NotificationItem;
import com.google.gson.Gson;
import com.google.gson.reflect.TypeToken;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class LocalNotificationStore {
    private static LocalNotificationStore instance;
    private final SharedPreferences preferences;
    private final Gson gson = new Gson();

    private LocalNotificationStore(Context context) {
        preferences = context.getApplicationContext().getSharedPreferences("coopwallet_notifications", Context.MODE_PRIVATE);
    }
    public static synchronized LocalNotificationStore get(Context context) {
        if (instance == null) instance = new LocalNotificationStore(context);
        return instance;
    }
    public synchronized List<NotificationItem> all() {
        List<NotificationItem> items = new ArrayList<>();
        try {
            String json = preferences.getString("items", "[]");
            items = gson.fromJson(json, new TypeToken<List<NotificationItem>>() { }.getType());
        } catch (Exception ignored) { }
        if (items == null) return new ArrayList<>();
        Collections.sort(items, (left, right) -> Long.compare(right.timestamp, left.timestamp));
        return items;
    }
    public synchronized void add(String id, String title, String body, String type, boolean read) {
        List<NotificationItem> items = all();
        NotificationItem item = new NotificationItem(id, title, body, type, System.currentTimeMillis(), false);
        item.date = String.valueOf(item.timestamp);
        item.read = read;
        items.add(0, item);
        while (items.size() > 50) items.remove(items.size() - 1);
        preferences.edit().putString("items", gson.toJson(items)).apply();
    }
    public synchronized void markAllRead() {
        List<NotificationItem> items = all();
        for (NotificationItem item : items) item.read = true;
        preferences.edit().putString("items", gson.toJson(items)).apply();
    }
}
