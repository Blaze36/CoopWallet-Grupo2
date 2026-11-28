package com.coopwallet.app.util;

import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.os.Build;

import androidx.core.app.NotificationCompat;
import androidx.core.app.NotificationManagerCompat;

import com.coopwallet.app.R;
import com.coopwallet.app.data.prefs.LocalNotificationStore;
import com.coopwallet.app.ui.notifications.NotificationsActivity;

public final class AppNotifications {
    private static final String OPERATIONS_CHANNEL = "coop_operations";
    private AppNotifications() { }

    public static void initialize(Context context) {
        if (Build.VERSION.SDK_INT < Build.VERSION_CODES.O) return;
        NotificationManager manager = context.getSystemService(NotificationManager.class);
        NotificationChannel channel = new NotificationChannel(OPERATIONS_CHANNEL, "Operaciones de CoopWallet",
                NotificationManager.IMPORTANCE_DEFAULT);
        channel.setDescription("Confirmaciones de transferencias, préstamos y administración");
        channel.enableVibration(true);
        manager.createNotificationChannel(channel);
    }

    public static void success(Context context, String title, String body, String type) {
        String id = "local-" + System.currentTimeMillis() + "-" + Long.toHexString(Thread.currentThread().getId());
        LocalNotificationStore.get(context).add(id, title, body, type, true);
        Intent intent = new Intent(context, NotificationsActivity.class);
        intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TOP);
        int flags = PendingIntent.FLAG_UPDATE_CURRENT;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) flags |= PendingIntent.FLAG_IMMUTABLE;
        PendingIntent pendingIntent = PendingIntent.getActivity(context, id.hashCode(), intent, flags);
        androidx.core.app.NotificationCompat.Builder builder = new NotificationCompat.Builder(context, OPERATIONS_CHANNEL)
                .setSmallIcon(R.drawable.ic_notification)
                .setContentTitle(title)
                .setContentText(body)
                .setStyle(new NotificationCompat.BigTextStyle().bigText(body))
                .setAutoCancel(true)
                .setContentIntent(pendingIntent)
                .setCategory(NotificationCompat.CATEGORY_EVENT)
                .setVisibility(NotificationCompat.VISIBILITY_PRIVATE)
                .setPriority(NotificationCompat.PRIORITY_DEFAULT);
        try { NotificationManagerCompat.from(context).notify(id.hashCode(), builder.build()); }
        catch (SecurityException ignored) { /* In-app notification remains available if permission is denied. */ }
    }
}
