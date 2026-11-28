package com.coopwallet.app.data;

@FunctionalInterface
public interface RepoErrorCallback {
    void onError(String message, Throwable cause);
}
