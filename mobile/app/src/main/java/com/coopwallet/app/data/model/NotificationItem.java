package com.coopwallet.app.data.model;

public class NotificationItem {
    public String id = "";
    public String title = "";
    public String body = "";
    public String type = "general";
    public String date = "";
    public long timestamp;
    public boolean remote;
    public boolean read;

    public NotificationItem() { }

    public NotificationItem(String id, String title, String body, String type, long timestamp, boolean remote) {
        this.id = id;
        this.title = title;
        this.body = body;
        this.type = type;
        this.timestamp = timestamp;
        this.remote = remote;
    }
}
