package com.mynoti.lib;

import android.app.Notification;
import android.app.NotificationChannel;
import android.app.NotificationManager;
import android.content.Context;
import android.graphics.Bitmap;
import android.graphics.BitmapFactory;
import android.os.Build;
import android.util.Log;

public class NotificationHelper {
    private static final String TAG = "MynotiLib";
    private static final String CHANNEL_ID = "mynoti_channel";

    public static void init(Context context) {
        Log.d(TAG, "Initializing NotificationHelper");
        createNotificationChannel(context);
    }

    private static void createNotificationChannel(Context context) {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            CharSequence name = "Mynoti Channel";
            String description = "Channel for mynoti-lib notifications";
            int importance = NotificationManager.IMPORTANCE_DEFAULT;
            NotificationChannel channel = new NotificationChannel(CHANNEL_ID, name, importance);
            channel.setDescription(description);
            NotificationManager notificationManager = context.getSystemService(NotificationManager.class);
            if (notificationManager != null) {
                notificationManager.createNotificationChannel(channel);
            }
        }
    }

    private static int getResourceId(Context context, String name, String type) {
        if (name == null || name.isEmpty()) return 0;
        return context.getResources().getIdentifier(name, type, context.getPackageName());
    }

    public static void showNotification(Context context, String title, String message, String smallIconName, byte[] largeIconBytes) {
        Log.d(TAG, "Showing notification: " + title);

        int smallIconResId = getResourceId(context, smallIconName, "drawable");
        if (smallIconResId == 0) {
            smallIconResId = getResourceId(context, "app_icon", "mipmap"); // Fallback
            if (smallIconResId == 0) {
                smallIconResId = android.R.drawable.ic_dialog_info; // Last fallback
            }
        }

        Notification.Builder builder;
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            builder = new Notification.Builder(context, CHANNEL_ID);
        } else {
            builder = new Notification.Builder(context);
        }

        builder.setSmallIcon(smallIconResId)
                .setContentTitle(title)
                .setContentText(message)
                .setAutoCancel(true);

        if (largeIconBytes != null && largeIconBytes.length > 0) {
            Bitmap largeIcon = BitmapFactory.decodeByteArray(largeIconBytes, 0, largeIconBytes.length);
            if (largeIcon != null) {
                builder.setLargeIcon(largeIcon);
                // Use BigPictureStyle if image is provided
                builder.setStyle(new Notification.BigPictureStyle().bigPicture(largeIcon).bigLargeIcon((Bitmap) null));
            }
        }

        NotificationManager notificationManager = (NotificationManager) context.getSystemService(Context.NOTIFICATION_SERVICE);
        if (notificationManager != null) {
            notificationManager.notify((int) System.currentTimeMillis(), builder.build());
        }
    }
}
