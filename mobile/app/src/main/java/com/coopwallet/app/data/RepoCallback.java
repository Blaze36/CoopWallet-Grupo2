package com.coopwallet.app.data;

@FunctionalInterface
public interface RepoCallback<T> {
    void onSuccess(T value);
}
