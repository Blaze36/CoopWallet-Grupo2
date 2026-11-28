package com.coopwallet.app.data;

import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.LoanQuote;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.Movement;
import com.coopwallet.app.data.model.NotificationItem;
import com.coopwallet.app.data.model.OtpResult;
import com.coopwallet.app.data.model.User;
import com.google.gson.Gson;
import com.google.gson.JsonArray;
import com.google.gson.JsonElement;
import com.google.gson.JsonObject;
import com.google.gson.JsonParser;
import com.google.gson.JsonPrimitive;

import java.math.BigDecimal;
import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

/** Accepts both direct DTOs and common { success, data } response envelopes. */
public final class ApiMapper {
    private static final Gson GSON = new Gson();
    private ApiMapper() { }

    public static JsonObject parseObject(String json) {
        if (json == null || json.trim().isEmpty()) return new JsonObject();
        try { return JsonParser.parseString(json).getAsJsonObject(); }
        catch (Exception e) { return new JsonObject(); }
    }

    private static JsonObject payload(JsonObject root) {
        if (root == null) return new JsonObject();
        JsonElement data = find(root, "data", "resultado", "result");
        return data != null && data.isJsonObject() ? data.getAsJsonObject() : root;
    }

    private static JsonElement find(JsonObject object, String... names) {
        if (object == null) return null;
        for (String name : names) {
            try {
                JsonElement direct = object.get(name);
                if (direct != null && !direct.isJsonNull()) return direct;
            } catch (UnsupportedOperationException ignored) { }
        }
        for (String name : names) {
            for (String key : object.keySet()) {
                if (key.equalsIgnoreCase(name)) {
                    JsonElement element = object.get(key);
                    if (!element.isJsonNull()) return element;
                }
            }
        }
        return null;
    }

    private static JsonElement findDeep(JsonObject object, String... names) {
        JsonElement found = find(object, names);
        if (found != null) return found;
        for (String key : object.keySet()) {
            JsonElement element = object.get(key);
            if (element.isJsonObject()) {
                found = findDeep(element.getAsJsonObject(), names);
                if (found != null) return found;
            }
        }
        return null;
    }

    public static JsonObject findObject(JsonObject root, String... names) {
        if (root == null) return new JsonObject();
        for (String name : names) {
            if ("data".equalsIgnoreCase(name) || "resultado".equalsIgnoreCase(name) || "result".equalsIgnoreCase(name)) continue;
            JsonElement named = findDeep(root, name);
            if (named != null && named.isJsonObject()) return named.getAsJsonObject();
        }
        return payload(root);
    }

    private static String str(JsonObject object, String... names) {
        JsonElement element = find(object, names);
        if (element == null || element.isJsonNull()) return "";
        if (element.isJsonPrimitive()) {
            JsonPrimitive primitive = element.getAsJsonPrimitive();
            return primitive.isString() ? primitive.getAsString() : primitive.toString();
        }
        return element.isJsonObject() ? str(element.getAsJsonObject(), "id", "nombre", "name", "value") : "";
    }

    private static BigDecimal decimal(JsonObject object, String... names) {
        JsonElement element = find(object, names);
        if (element == null || element.isJsonNull()) return null;
        try {
            String value;
            if (element.isJsonPrimitive()) value = element.getAsString();
            else value = element.getAsJsonObject().toString();
            value = value.replace("$", "").replace("L", "").replace("l", "").replace(" ", "").trim();
            if (value.contains(",") && value.contains(".")) value = value.replace(",", "");
            else if (value.contains(",")) value = value.replace(",", ".");
            return new BigDecimal(value);
        } catch (Exception e) { return null; }
    }

    private static double number(JsonObject object, String... names) {
        BigDecimal value = decimal(object, names);
        return value == null ? 0d : value.doubleValue();
    }

    private static int integer(JsonObject object, String... names) {
        BigDecimal value = decimal(object, names);
        return value == null ? 0 : value.intValue();
    }

    private static boolean bool(JsonObject object, String... names) {
        JsonElement element = find(object, names);
        if (element == null || element.isJsonNull()) return false;
        try { return element.getAsBoolean(); }
        catch (Exception e) { return "true".equalsIgnoreCase(str(object, names)); }
    }

    private static JsonArray array(JsonObject root, String... names) {
        JsonObject payload = payload(root);
        JsonElement element = find(payload, names);
        if (element == null && payload != root) element = find(root, names);
        if (element == null) element = find(root, "data", "resultado", "result");
        if (element != null && element.isJsonArray()) return element.getAsJsonArray();
        return new JsonArray();
    }

    public static String message(JsonObject root) {
        if (root == null) return "";
        JsonElement message = find(root, "message", "mensaje", "detail", "error_description");
        if (message != null && message.isJsonPrimitive()) return message.getAsString();
        JsonElement error = find(root, "error");
        if (error != null) {
            if (error.isJsonPrimitive()) return error.getAsString();
            if (error.isJsonObject()) {
                String value = str(error.getAsJsonObject(), "message", "mensaje", "detail");
                if (!value.isEmpty()) return value;
            }
        }
        JsonElement errors = find(root, "errors");
        if (errors != null && errors.isJsonArray() && errors.getAsJsonArray().size() > 0) {
            JsonElement first = errors.getAsJsonArray().get(0);
            return first.isJsonPrimitive() ? first.getAsString()
                    : str(first.getAsJsonObject(), "message", "mensaje", "defaultMessage");
        }
        return "";
    }

    public static String accessToken(JsonObject root) {
        JsonElement element = findDeep(root, "accessToken", "access_token");
        if (element == null || !element.isJsonPrimitive()) element = findDeep(root, "token", "jwt");
        return element != null && element.isJsonPrimitive() ? element.getAsString() : "";
    }

    public static String refreshToken(JsonObject root) {
        JsonElement element = findDeep(root, "refreshToken", "refresh_token");
        return element != null && element.isJsonPrimitive() ? element.getAsString() : "";
    }

    public static User user(JsonObject root) {
        JsonObject object = findObject(root, "usuario", "user", "socio", "member", "miembro", "data");
        User user = new User();
        user.id = str(object, "id", "usuarioId", "socioId", "memberId", "uuid");
        user.nombre = str(object, "nombre", "nombreCompleto", "fullName", "name", "nombres");
        user.email = str(object, "email", "correo", "username");
        user.rol = str(object, "rol", "role", "tipoUsuario", "tipo");
        if (user.rol.isEmpty()) user.rol = "Socio";
        user.numeroSocio = str(object, "numeroSocio", "numero_socio", "memberNumber", "codigoSocio");
        return user;
    }

    public static List<Account> accounts(JsonElement element) {
        if (element == null || !(element.isJsonArray() || element.isJsonObject())) return new ArrayList<>();
        return element.isJsonArray() ? accounts(element.getAsJsonArray()) : accounts(element.getAsJsonObject());
    }

    public static List<Account> accounts(JsonArray values) {
        List<Account> result = new ArrayList<>();
        for (JsonElement element : values) {
            if (!element.isJsonObject()) continue;
            JsonObject object = element.getAsJsonObject();
            Account account = new Account();
            account.id = str(object, "id", "cuentaId", "accountId", "numeroCuenta");
            account.accountId = str(object, "accountId");
            account.numeroCuenta = str(object, "numeroCuenta", "numero_cuenta", "accountNumber", "numero");
            account.saldo = number(object, "saldo", "saldoDisponible", "balance");
            account.tipoCuenta = str(object, "tipoCuenta", "tipo", "accountType");
            account.moneda = str(object, "moneda", "currency");
            account.titular = str(object, "titular", "nombreTitular", "socioNombre");
            account.socioId = str(object, "socioId", "memberId");
            if (account.tipoCuenta.isEmpty()) account.tipoCuenta = "Ahorros";
            if (account.moneda.isEmpty()) account.moneda = "HNL";
            result.add(account);
        }
        return result;
    }

    public static List<Account> accounts(JsonObject root) {
        return accounts(array(root, "cuentas", "accounts", "items"));
    }

    public static List<Movement> movements(JsonElement element) {
        if (element == null || !(element.isJsonArray() || element.isJsonObject())) return new ArrayList<>();
        return element.isJsonArray() ? movements(element.getAsJsonArray()) : movements(element.getAsJsonObject());
    }

    public static List<Movement> movements(JsonArray values) {
        List<Movement> result = new ArrayList<>();
        for (JsonElement element : values) {
            if (element.isJsonObject()) result.add(movement(element.getAsJsonObject()));
        }
        return result;
    }

    public static List<Movement> movements(JsonObject root) {
        return movements(array(root, "movimientos", "transacciones", "transactions", "items", "content"));
    }

    public static Movement movement(JsonObject object) {
        Movement movement = new Movement();
        movement.id = str(object, "id", "movimientoId", "transferenciaId", "transferId", "transaccionId");
        movement.monto = number(object, "monto", "amount", "valor");
        movement.fecha = str(object, "fecha", "fechaMovimiento", "fechaTransaccion", "createdAt", "date");
        movement.tipo = str(object, "tipo", "tipoMovimiento", "tipoTransaccion", "type");
        movement.descripcion = str(object, "descripcion", "detalle", "concepto", "description", "mensaje");
        movement.estado = str(object, "estado", "status");
        movement.cuentaOrigenId = str(object, "cuentaOrigenId", "origenId", "sourceAccountId");
        movement.cuentaDestinoId = str(object, "cuentaDestinoId", "destinoId", "destinationAccountId");
        movement.referencia = str(object, "referencia", "reference", "codigo");
        movement.socioNombre = str(object, "socioNombre", "nombreSocio", "miembro");
        if (movement.estado.isEmpty()) movement.estado = "Completada";
        if (movement.fecha.isEmpty()) {
            long millis = findDeep(object, "timestamp") != null
                    ? (long) number(object, "timestamp", "fechaTimestamp") : 0;
            if (millis > 0) movement.fecha = String.valueOf(millis);
        }
        return movement;
    }

    public static List<Member> members(JsonElement element) {
        if (element == null || !(element.isJsonArray() || element.isJsonObject())) return new ArrayList<>();
        return element.isJsonArray() ? members(element.getAsJsonArray()) : members(element.getAsJsonObject());
    }

    public static List<Member> members(JsonArray values) {
        List<Member> result = new ArrayList<>();
        for (JsonElement element : values) {
            if (!element.isJsonObject()) continue;
            JsonObject object = element.getAsJsonObject();
            Member member = new Member();
            member.id = str(object, "id", "socioId", "usuarioId", "memberId");
            member.numeroSocio = str(object, "numeroSocio", "numero_socio", "memberNumber", "codigoSocio");
            member.nombre = str(object, "nombre", "nombreCompleto", "fullName", "name");
            member.email = str(object, "email", "correo");
            member.cuentaId = str(object, "cuentaId", "accountId");
            member.rol = str(object, "rol", "role");
            member.saldo = number(object, "saldo", "balance");
            member.bloqueado = bool(object, "bloqueado", "blocked");
            if (!member.bloqueado) member.bloqueado = bool(object, "isBlocked");
            String state = str(object, "estado", "status");
            if (!member.bloqueado) member.bloqueado = state.toLowerCase(Locale.ROOT).contains("bloq")
                    || "inactivo".equalsIgnoreCase(state);
            JsonElement account = find(object, "cuenta", "account");
            if (member.cuentaId.isEmpty() && account != null && account.isJsonObject()) {
                JsonObject accountObject = account.getAsJsonObject();
                member.cuentaId = str(accountObject, "id", "cuentaId");
                member.saldo = number(accountObject, "saldo", "balance");
            }
            result.add(member);
        }
        return result;
    }

    public static List<Member> members(JsonObject root) {
        return members(array(root, "socios", "members", "usuarios", "items", "content"));
    }

    public static List<LoanRequest> loanRequests(JsonElement element) {
        if (element == null || !(element.isJsonArray() || element.isJsonObject())) return new ArrayList<>();
        return element.isJsonArray() ? loanRequests(element.getAsJsonArray()) : loanRequests(element.getAsJsonObject());
    }

    public static List<LoanRequest> loanRequests(JsonArray values) {
        List<LoanRequest> result = new ArrayList<>();
        for (JsonElement element : values) {
            if (element.isJsonObject()) result.add(loanRequest(element.getAsJsonObject()));
        }
        return result;
    }

    public static List<LoanRequest> loanRequests(JsonObject root) {
        return loanRequests(array(root, "solicitudes", "prestamos", "loans", "items", "content"));
    }

    private static String loanStatus(String value) {
        if (value == null || value.trim().isEmpty()) return "Pendiente";
        String normalized = value.trim().toLowerCase(Locale.ROOT);
        if ("pending".equals(normalized)) return "Pendiente";
        if ("approved".equals(normalized)) return "Aprobada";
        if ("rejected".equals(normalized)) return "Rechazada";
        return value.trim();
    }

    public static LoanRequest loanRequest(JsonObject object) {
        LoanRequest request = new LoanRequest();
        request.id = str(object, "id", "solicitudId", "prestamoId");
        request.tipo = str(object, "tipo", "tipoPrestamo", "loanType");
        request.monto = number(object, "monto", "amount");
        request.meses = integer(object, "meses", "plazo", "plazoMeses", "term", "termMonths");
        request.estado = loanStatus(str(object, "estado", "status", "decision"));
        request.fechaSolicitud = str(object, "fechaSolicitud", "fecha", "createdAt", "solicitadoEl");
        request.comentario = str(object, "comentario", "comentarioDecision", "decisionComentario");
        request.socioNombre = str(object, "socioNombre", "nombreSocio", "solicitante", "nombre");
        if (request.estado.isEmpty()) request.estado = "Pendiente";
        if (request.tipo.isEmpty()) request.tipo = "PERSONAL";
        return request;
    }

    public static LoanQuote loanQuote(JsonObject root) {
        JsonObject object = findObject(root, "simulacion", "simulación", "data", "cotizacion");
        LoanQuote quote = new LoanQuote();
        BigDecimal monthly = decimal(object, "cuotaMensual", "cuota", "montoCuota", "monthlyPayment");
        BigDecimal total = decimal(object, "totalPagar", "costoTotal", "total", "montoTotal");
        BigDecimal interest = decimal(object, "intereses", "interes", "totalIntereses");
        quote.tipo = str(object, "tipo", "tipoPrestamo");
        quote.meses = integer(object, "meses", "plazo", "plazoMeses", "term", "termMonths");
        BigDecimal rate = decimal(object, "tasaAnual", "tasa", "annualRate");
        if (quote.cuotaMensual == null || monthly == null) monthly = BigDecimal.ZERO;
        quote.cuotaMensual = monthly;
        quote.totalPagar = total == null ? BigDecimal.ZERO : total;
        quote.intereses = interest == null ? BigDecimal.ZERO : interest;
        quote.tasaAnual = rate == null ? new BigDecimal("0.18") : rate;
        if (quote.tipo.isEmpty()) quote.tipo = "PERSONAL";
        return quote;
    }

    public static List<NotificationItem> notifications(JsonElement element) {
        if (element == null || !(element.isJsonArray() || element.isJsonObject())) return new ArrayList<>();
        return element.isJsonArray() ? notifications(element.getAsJsonArray()) : notifications(element.getAsJsonObject());
    }

    public static List<NotificationItem> notifications(JsonArray values) {
        List<NotificationItem> result = new ArrayList<>();
        for (JsonElement element : values) {
            if (!element.isJsonObject()) continue;
            JsonObject object = element.getAsJsonObject();
            NotificationItem item = new NotificationItem();
            item.id = str(object, "id", "notificacionId");
            item.title = str(object, "titulo", "title", "asunto");
            item.body = str(object, "mensaje", "body", "message", "descripcion", "texto");
            item.type = str(object, "tipo", "type", "kind", "categoria");
            item.date = str(object, "fecha", "createdAtUtc", "occurredAtUtc", "createdAt", "date", "enviadaEl");
            item.read = bool(object, "leida", "leído", "read", "vista");
            if (!item.read) item.read = bool(object, "isRead");
            item.remote = true;
            if (item.title.isEmpty()) item.title = "CoopWallet";
            result.add(item);
        }
        return result;
    }

    public static List<NotificationItem> notifications(JsonObject root) {
        return notifications(array(root, "notificaciones", "notifications", "items", "content"));
    }

    public static String otpMessage(JsonObject root) {
        String value = message(root);
        if (value.isEmpty()) value = message(payload(root));
        return value.isEmpty() ? "Código OTP solicitado. Revisa tu canal de verificación." : value;
    }

    public static OtpResult otpResult(JsonObject root) {
        JsonElement transferId = findDeep(root, "transferId", "transferenciaId");
        JsonElement demoOtp = findDeep(root, "demoOtp");
        String id = transferId != null && transferId.isJsonPrimitive() ? transferId.getAsString() : "";
        String demonstrationCode = demoOtp != null && demoOtp.isJsonPrimitive() ? demoOtp.getAsString() : "";
        return new OtpResult(otpMessage(root), id, demonstrationCode);
    }

    public static Movement transfer(JsonObject root) {
        JsonObject object = findObject(root, "transferencia", "movimiento", "data");
        Movement result = movement(object);
        if (result.id.isEmpty()) result.id = str(root, "id", "transferenciaId", "transferId");
        String message = message(root);
        if (result.descripcion.isEmpty()) result.descripcion = message.isEmpty() ? "Transferencia completada" : message;
        return result;
    }

    public static <T> T from(JsonObject object, Class<T> type) { return GSON.fromJson(object, type); }
}
