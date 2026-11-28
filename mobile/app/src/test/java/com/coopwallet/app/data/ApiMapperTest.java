package com.coopwallet.app.data;

import static org.junit.Assert.assertEquals;
import static org.junit.Assert.assertTrue;

import com.coopwallet.app.data.model.Account;
import com.coopwallet.app.data.model.LoanQuote;
import com.coopwallet.app.data.model.LoanRequest;
import com.coopwallet.app.data.model.Member;
import com.coopwallet.app.data.model.NotificationItem;
import com.coopwallet.app.data.model.OtpResult;
import com.coopwallet.app.data.model.User;
import com.google.gson.JsonObject;

import org.junit.Test;

import java.math.BigDecimal;
import java.util.List;

public class ApiMapperTest {
    @Test public void userRecognizesMemberWrapperAndFullName() {
        User user = ApiMapper.user(json("{\"data\":{\"member\":{\"id\":7,\"fullName\":\"Ana Pérez\",\"email\":\"ana@coopwallet.test\",\"role\":\"Socio\"}}}"));
        assertEquals("Ana Pérez", user.nombre);
        assertEquals("ana@coopwallet.test", user.email);
        assertEquals("7", user.id);
    }

    @Test public void memberRecognizesFullNameAndIsBlocked() {
        List<Member> members = ApiMapper.members(json("{\"socios\":[{\"id\":1,\"fullName\":\"Carlos López\",\"isBlocked\":true}]}"));
        assertEquals("Carlos López", members.get(0).nombre);
        assertTrue(members.get(0).bloqueado);
    }

    @Test public void notificationRecognizesBackendAliases() {
        List<NotificationItem> items = ApiMapper.notifications(json("{\"notifications\":[{\"id\":\"n1\",\"title\":\"Aviso\",\"body\":\"Detalle\",\"kind\":\"loan\",\"isRead\":true,\"createdAtUtc\":\"2026-11-28T10:00:00Z\"}]}"));
        assertEquals("loan", items.get(0).type);
        assertEquals("2026-11-28T10:00:00Z", items.get(0).date);
        assertTrue(items.get(0).read);
    }

    @Test public void loanMapperTranslatesEnglishStatusesAndTermAliases() {
        LoanRequest request = ApiMapper.loanRequest(json("{\"status\":\"Approved\",\"plazoMeses\":24,\"amount\":5000}"));
        assertEquals("Aprobada", request.estado);
        assertEquals(24, request.meses);
        assertEquals("Rechazada", ApiMapper.loanRequest(json("{\"status\":\"Rejected\"}")).estado);
        assertEquals("Pendiente", ApiMapper.loanRequest(json("{\"status\":\"Pending\"}")).estado);

        LoanQuote quote = ApiMapper.loanQuote(json("{\"monthlyPayment\":242.43,\"costoTotal\":5818.32,\"termMonths\":24}"));
        assertEquals(new BigDecimal("242.43"), quote.cuotaMensual);
        assertEquals(new BigDecimal("5818.32"), quote.totalPagar);
        assertEquals(24, quote.meses);
    }

    @Test public void accountDefaultsToHnl() {
        List<Account> accounts = ApiMapper.accounts(json("{\"cuentas\":[{\"id\":1,\"saldo\":100}]}"));
        assertEquals("HNL", accounts.get(0).moneda);
    }

    @Test public void accountsAcceptExactLiveRawArrayPayload() {
        com.google.gson.JsonElement raw = com.google.gson.JsonParser.parseString(
                "[{\"id\":\"001-000001\",\"numeroCuenta\":\"001-000001\",\"saldo\":4000.0,"
                        + "\"tipoCuenta\":\"Ahorros\",\"moneda\":\"HNL\","
                        + "\"accountId\":\"aaaaaaaa-1111-1111-1111-111111111111\"}]");
        List<Account> accounts = ApiMapper.accounts(raw);
        assertEquals(1, accounts.size());
        assertEquals("001-000001", accounts.get(0).id);
        assertEquals("001-000001", accounts.get(0).numeroCuenta);
        assertEquals("aaaaaaaa-1111-1111-1111-111111111111", accounts.get(0).accountId);
        assertEquals(4000.0, accounts.get(0).saldo, 0.001);
        assertEquals("HNL", accounts.get(0).moneda);
    }

    @Test public void accountsAcceptWrappedItemsPayload() {
        com.google.gson.JsonElement wrapped = com.google.gson.JsonParser.parseString(
                "{\"items\":[{\"id\":\"001-000001\",\"numeroCuenta\":\"001-000001\",\"saldo\":4000.0,"
                        + "\"tipoCuenta\":\"Ahorros\",\"moneda\":\"HNL\","
                        + "\"accountId\":\"aaaaaaaa-1111-1111-1111-111111111111\"}]}");
        List<Account> accounts = ApiMapper.accounts(wrapped);
        assertEquals(1, accounts.size());
        assertEquals("001-000001", accounts.get(0).id);
        assertEquals(4000.0, accounts.get(0).saldo, 0.001);
    }

    @Test public void movementListsAcceptRawArrays() {
        com.google.gson.JsonElement raw = com.google.gson.JsonParser.parseString(
                "[{\"id\":\"m1\",\"monto\":125.50,\"tipo\":\"Deposito\",\"estado\":\"Completada\"}]");
        assertEquals(1, ApiMapper.movements(raw).size());
        assertEquals("m1", ApiMapper.movements(raw).get(0).id);
    }

    @Test public void otpResultRetainsTransferIdAndDemoOtp() {
        OtpResult result = ApiMapper.otpResult(json("{\"data\":{\"message\":\"OTP enviado\",\"transferId\":\"tr-123\",\"demoOtp\":\"654321\"}}"));
        assertEquals("OTP enviado", result.message);
        assertEquals("tr-123", result.transferId);
        assertEquals("654321", result.demoOtp);
    }

    @Test public void otpResultLeavesDemoOtpEmptyForNormalResponses() {
        OtpResult result = ApiMapper.otpResult(json("{\"message\":\"OTP enviado\"}"));
        assertEquals("", result.demoOtp);
        assertEquals("OTP enviado", result.message);
    }

    private JsonObject json(String value) { return ApiMapper.parseObject(value); }
}
