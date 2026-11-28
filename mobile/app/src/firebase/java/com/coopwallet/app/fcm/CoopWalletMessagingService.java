package com.coopwallet.app.fcm;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.app.PendingIntent;
import android.content.Context;
import android.content.Intent;
import android.os.Build;
import android.provider.Settings;

import androidx.annotation.NonNull;
import androidx.core.app.NotificationCompat;

import com.coopwallet.app.R;
import com.coopwallet.app.data.prefs.LocalNotificationStore;
import com.coopwallet.app.ui.notifications.NotificationsActivity;
import com.google.firebase.messaging.FirebaseMessagingService;
import com.google.firebase.messaging.RemoteMessage;

import java.util.Map;

/** Only compiled and registered when google-services.json is present. No Google Services plugin is required. */
public class CoopWalletMessagingService extends FirebaseMessagingService {
    @Override
    public void onMessageReceived(@NonNull RemoteMessage remoteMessage) {
        Map<String, String> data = remoteMessage.getData();
        String title = remoteMessage.getNotification() != null
                ? remoteMessage.getNotification().getTitle() : data.get("title");
        String body = remoteMessage.getNotification() != null
                ? remoteMessage.getNotification().getBody() : data.get("body");
        if (title == null) title = getString(R.string.app_name);
        if (body == null) body = "Tienes una nueva notificación";
        showPush(title, body, data.get("type"));
    }

    @Override
    public void onNewToken(@NonNull String token) {
        // Upload this token to your API from an authenticated endpoint before expecting targeted push delivery.
    }

    private void showPush(String title, String body, String type) {
        String id = "push-" + System.currentTimeMillis();
        LocalNotificationStore.get(this).add(id, title, body, type, true);
        NotificationManager manager = (NotificationManager) getSystemService(Context.NOTIFICATION_SERVICE);
        String channelId = "coop_push";
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            NotificationChannel channel = new NotificationChannel(channelId, "Notificaciones push",
                    NotificationManager.IMPORTANCE_DEFAULT);
            channel.setDescription("Avisos enviados por la cooperativa");
            manager.createNotificationChannel(channel);
        }
        Intent intent = new Intent(this, NotificationsActivity.class);
        intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TOP);
        int flags = PendingIntent.FLAG_UPDATE_CURRENT;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) flags |= PendingIntent.FLAG_IMMUTABLE;
        PendingIntent pending = PendingIntent.getActivity(this, id.hashCode(), intent, flags);
        Notification notification = new NotificationCompat.Builder(this, channelId)
                .setSmallIcon(R.drawable.ic_notification)
                .setContentTitle(title)
                .setContentText(body)
                .setStyle(new NotificationCompat.BigTextStyle().bigText(body))
                .setAutoCancel(true)
                .setContentIntent(pending)
                .setCategory(NotificationCompat.CATEGORY_MESSAGE)
                .setVisibility(NotificationCompat.VISIBILITY_PRIVATE)
                .build();
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU
                && checkSelfPermission(android.Manifest.permission.POST_NOTIFICATIONS)
                != android.content.pm.PackageManager.PERMISSION_GRANTED) return;
        manager.notify(id.hashCode(), notification);
    }
}
