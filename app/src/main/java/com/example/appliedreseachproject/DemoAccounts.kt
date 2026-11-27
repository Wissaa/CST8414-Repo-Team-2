package com.example.appliedreseachproject

/**
 * Fake accounts for the demo build, until the server handles real login.
 * The email decides the role, so users can't pick their own role.
 */
object DemoAccounts {

    private val accounts = mapOf(
        "housekeeper@demo.com" to Role.HOUSEKEEPER,
        "gsm@demo.com" to Role.GUEST_SERVICE_MANAGER,
        "gem@demo.com" to Role.GUEST_EXPERIENCE_MANAGER,
        "ops@demo.com" to Role.OPERATIONS_MANAGER,
        "leader@demo.com" to Role.LEADERSHIP,
        "admin@demo.com" to Role.ADMINISTRATOR
    )

    /** Returns the role for this email, or null if the account doesn't exist. */
    fun roleFor(email: String): Role? = accounts[email.trim().lowercase()]
}