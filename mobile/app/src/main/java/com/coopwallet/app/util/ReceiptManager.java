package com.coopwallet.app.util;

import android.content.Context;
import android.content.Intent;
import android.graphics.Canvas;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.pdf.PdfDocument;
import android.os.Handler;
import android.os.Looper;

import androidx.core.content.FileProvider;

import com.coopwallet.app.data.SessionManager;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.network.ApiClient;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.charset.StandardCharsets;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

public final class ReceiptManager {
    public interface Callback { void complete(File file, boolean generatedLocally); void error(String message); }
    private final Context context;
    private final ExecutorService executor = Executors.newSingleThreadExecutor();
    private final Handler main = new Handler(Looper.getMainLooper());
    private final SessionManager session;

    public ReceiptManager(Context context) {
        this.context = context.getApplicationContext();
        this.session = SessionManager.get(context);
    }

    public void download(Movement movement, Callback callback) {
        executor.execute(() -> {
            File file = new File(new File(context.getCacheDir(), "receipts"), safeName(movement.id) + ".pdf");
            File parent = file.getParentFile();
            if (!parent.exists() && !parent.mkdirs()) {
                main.post(() -> callback.error("No se pudo crear la carpeta de comprobantes."));
                return;
            }
            try {
                retrofit2.Response<okhttp3.ResponseBody> response = ApiClient.get(session).service()
                        .receipt(movement.id).execute();
                boolean validServerPdf = response.isSuccessful() && response.body() != null
                        && copy(response.body().byteStream(), file) && isPdf(file);
                if (validServerPdf) {
                    main.post(() -> callback.complete(file, false));
                    return;
                }
                if (file.exists()) file.delete();
                generateWithPdfDocument(movement, file);
                main.post(() -> callback.complete(file, true));
            } catch (Exception e) {
                try {
                    if (file.exists()) file.delete();
                    generateWithPdfDocument(movement, file);
                    main.post(() -> callback.complete(file, true));
                } catch (Exception fallbackError) {
                    main.post(() -> callback.error("No se pudo obtener ni generar el comprobante."));
                }
            }
        });
    }

    private boolean copy(InputStream input, File output) throws IOException {
        try (InputStream in = input; OutputStream out = new FileOutputStream(output)) {
            byte[] buffer = new byte[8192];
            int read;
            while ((read = in.read(buffer)) != -1) out.write(buffer, 0, read);
            out.flush();
            return true;
        }
    }

    private boolean isPdf(File file) throws IOException {
        try (InputStream input = new java.io.FileInputStream(file)) {
            byte[] header = new byte[5];
            return input.read(header) == 5 && "%PDF-".equals(new String(header, StandardCharsets.US_ASCII));
        }
    }

    private String safeName(String id) {
        String value = id == null || id.trim().isEmpty() ? String.valueOf(System.currentTimeMillis()) : id;
        return value.replaceAll("[^a-zA-Z0-9._-]", "_");
    }

    /** Official server PDF is preferred; PdfDocument supplies a branded offline fallback. */
    private void generateWithPdfDocument(Movement movement, File file) throws IOException {
        PdfDocument document = new PdfDocument();
        PdfDocument.PageInfo info = new PdfDocument.PageInfo.Builder(595, 842, 1).create();
        PdfDocument.Page page = document.startPage(info);
        Canvas canvas = page.getCanvas();
        Paint paint = new Paint(Paint.ANTI_ALIAS_FLAG);
        paint.setColor(Color.rgb(244, 247, 247));
        canvas.drawRect(0, 0, 595, 842, paint);

        paint.setColor(Color.rgb(11, 93, 98));
        canvas.drawRect(0, 0, 595, 142, paint);
        paint.setColor(Color.WHITE);
        paint.setTextSize(28);
        paint.setFakeBoldText(true);
        canvas.drawText("CoopWallet", 42, 65, paint);
        paint.setTextSize(15);
        canvas.drawText("Comprobante de transferencia", 42, 100, paint);

        paint.setColor(Color.rgb(21, 53, 59));
        paint.setTextSize(13);
        int y = 202;
        y = row(canvas, paint, y, "Referencia", value(movement.referencia, movement.id));
        y = row(canvas, paint, y, "Fecha", DateUtils.display(movement.fecha));
        y = row(canvas, paint, y, "Cuenta origen", value(movement.cuentaOrigenId, "—"));
        y = row(canvas, paint, y, "Cuenta destino", value(movement.cuentaDestinoId, "—"));
        y = row(canvas, paint, y, "Concepto", value(movement.descripcion, "Transferencia"));
        y = row(canvas, paint, y, "Estado", value(movement.estado, "Completada"));

        paint.setColor(Color.rgb(11, 93, 98));
        paint.setTextSize(16);
        paint.setFakeBoldText(true);
        canvas.drawText("MONTO", 42, y + 38, paint);
        paint.setTextSize(30);
        canvas.drawText(Money.format(movement.monto), 42, y + 76, paint);

        paint.setColor(Color.rgb(99, 119, 123));
        paint.setTextSize(10);
        paint.setFakeBoldText(false);
        canvas.drawText("Documento generado localmente. Conserve esta referencia para cualquier consulta.", 42, 752, paint);
        canvas.drawText("CoopWallet · Tu cooperativa, siempre contigo", 42, 774, paint);
        document.finishPage(page);
        try (FileOutputStream output = new FileOutputStream(file)) { document.writeTo(output); }
        document.close();
    }

    private int row(Canvas canvas, Paint paint, int y, String label, String value) {
        paint.setColor(Color.rgb(99, 119, 123));
        paint.setTextSize(11);
        canvas.drawText(label.toUpperCase(), 42, y, paint);
        paint.setColor(Color.rgb(21, 53, 59));
        paint.setTextSize(14);
        canvas.drawText(value, 205, y, paint);
        paint.setColor(Color.rgb(216, 227, 227));
        paint.setStrokeWidth(1);
        canvas.drawLine(42, y + 16, 553, y + 16, paint);
        return y + 48;
    }

    private String value(String value, String fallback) {
        return value == null || value.trim().isEmpty() ? fallback : value;
    }

    public void share(File file) {
        if (file == null || !file.exists()) return;
        android.net.Uri uri = FileProvider.getUriForFile(context, context.getPackageName() + ".fileprovider", file);
        Intent intent = new Intent(Intent.ACTION_SEND);
        intent.setType("application/pdf");
        intent.putExtra(Intent.EXTRA_STREAM, uri);
        intent.putExtra(Intent.EXTRA_SUBJECT, "Comprobante CoopWallet");
        intent.addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION);
        Intent chooser = Intent.createChooser(intent, "Compartir comprobante");
        chooser.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK);
        context.startActivity(chooser);
    }
}
