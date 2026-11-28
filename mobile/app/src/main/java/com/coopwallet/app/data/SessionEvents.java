package com.coopwallet.app.data;

import androidx.lifecycle.MutableLiveData;

public final class SessionEvents {
    private static final MutableLiveData<Boolean> EXPIRED = new MutableLiveData<>(false);
    private SessionEvents() { }
    public static MutableLiveData<Boolean> expired() { return EXPIRED; }
    public static void reportExpired() { EXPIRED.postValue(true); }
    public static void acknowledge() { EXPIRED.postValue(false); }
}
