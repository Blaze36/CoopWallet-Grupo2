package com.coopwallet.app.util;

public final class UiState<T> {
    public enum Status { LOADING, SUCCESS, ERROR }
    public final Status status;
    public final T data;
    public final String error;

    private UiState(Status status, T data, String error) {
        this.status = status;
        this.data = data;
        this.error = error;
    }
    public static <T> UiState<T> loading() { return new UiState<>(Status.LOADING, null, null); }
    public static <T> UiState<T> success(T data) { return new UiState<>(Status.SUCCESS, data, null); }
    public static <T> UiState<T> error(String error) { return new UiState<>(Status.ERROR, null, error); }
    public boolean isLoading() { return status == Status.LOADING; }
}
