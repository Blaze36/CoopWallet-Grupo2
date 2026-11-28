package com.coopwallet.app.util;

import static org.junit.Assert.assertFalse;
import static org.junit.Assert.assertTrue;

import org.junit.Test;

public class RolesTest {
    @Test public void onlyOfficialCreditRoleCanReviewLoans() {
        assertTrue(Roles.canReviewLoans("OficialCreditos"));
        assertTrue(Roles.canReviewLoans("OFICIAL_DE_CREDITOS"));
        assertFalse(Roles.canReviewLoans("Administrador"));
        assertFalse(Roles.canReviewLoans("Socio"));
    }
}
