package com.coopwallet.app;

import android.app.Application;

import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.util.AppNotifications;

public class CoopWalletApplication extends Application {
    @Override public void onCreate() {
        super.onCreate();
        SessionManager.get(this);
        AppNotifications.initialize(this);
    }
}
