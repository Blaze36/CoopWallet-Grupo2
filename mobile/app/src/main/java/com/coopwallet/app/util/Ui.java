package com.coopwallet.app.util;

import android.app.Activity;
import android.text.InputType;
import android.view.View;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.content.ContextCompat;

import com.google.android.material.textfield.TextInputLayout;

public final class Ui {
    private Ui() { }
    public static void visible(View view, boolean show) { view.setVisibility(show ? View.VISIBLE : View.GONE); }
    public static void toast(Activity activity, String message) {
        if (activity != null && !activity.isFinishing()) Toast.makeText(activity, message, Toast.LENGTH_LONG).show();
    }
    public static void toolbar(AppCompatActivity activity, androidx.appcompat.widget.Toolbar toolbar, String title) {
        activity.setSupportActionBar(toolbar);
        if (activity.getSupportActionBar() != null) {
            activity.getSupportActionBar().setDisplayHomeAsUpEnabled(true);
            activity.getSupportActionBar().setTitle(title);
        }
        toolbar.setNavigationContentDescription(com.coopwallet.app.R.string.back);
        toolbar.setNavigationOnClickListener(view -> activity.onBackPressed());
    }
    public static void togglePassword(EditText input, TextInputLayout layout) {
        int type = input.getInputType();
        boolean showing = (type & InputType.TYPE_TEXT_VARIATION_VISIBLE_PASSWORD) != 0;
        input.setInputType(InputType.TYPE_CLASS_TEXT | (showing ? InputType.TYPE_TEXT_VARIATION_PASSWORD
                : InputType.TYPE_TEXT_VARIATION_VISIBLE_PASSWORD));
        input.setSelection(input.getText() == null ? 0 : input.getText().length());
        if (layout != null) layout.setEndIconVisible(!showing);
    }
    public static void setText(TextView view, String value) { view.setText(value == null ? "" : value); }
    public static int color(Activity activity, int id) { return ContextCompat.getColor(activity, id); }
}
