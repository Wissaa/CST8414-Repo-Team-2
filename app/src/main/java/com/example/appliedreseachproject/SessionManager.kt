package com.example.appliedreseachproject

import android.content.Context
import android.content.SharedPreferences

/** Keeps the mock login session and the last sync time. */
object SessionManager {

    private const val PREFS_NAME = "housekeeper_session"
    private const val KEY_LOGGED_IN = "is_logged_in"
    private const val KEY_USER = "user_email"
    private const val KEY_REMEMBER = "remember_me"
    private const val KEY_LAST_SYNC = "last_sync"
    private const val KEY_ROLE = "role"

    const val ROLE_HOUSEKEEPER = "housekeeper"
    const val ROLE_MANAGER = "manager"

    private fun prefs(context: Context): SharedPreferences =
        context.getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE)

    fun login(context: Context, user: String, remember: Boolean, role: String) {
        prefs(context).edit()
            .putBoolean(KEY_LOGGED_IN, true)
            .putString(KEY_USER, user)
            .putString(KEY_ROLE, role)
            .putBoolean(KEY_REMEMBER, remember)
            .apply()
    }

    fun logout(context: Context) {
        prefs(context).edit().putBoolean(KEY_LOGGED_IN, false).apply()
    }

    fun isManager(context: Context): Boolean =
        prefs(context).getString(KEY_ROLE, ROLE_HOUSEKEEPER) == ROLE_MANAGER

    /** True only when the user chose to stay signed in. */
    fun shouldSkipLogin(context: Context): Boolean {
        val p = prefs(context)
        return p.getBoolean(KEY_LOGGED_IN, false) && p.getBoolean(KEY_REMEMBER, false)
    }

    /** "maria.lopez@hotel.com" becomes "Maria". */
    fun displayName(context: Context): String {
        val raw = prefs(context).getString(KEY_USER, "") ?: ""
        val first = raw.substringBefore("@").split(".", "_", "-", " ").firstOrNull { it.isNotBlank() }
            ?: return "there"
        return first.replaceFirstChar { it.uppercase() }
    }

    fun lastSync(context: Context): Long = prefs(context).getLong(KEY_LAST_SYNC, 0L)

    fun setLastSync(context: Context, time: Long) {
        prefs(context).edit().putLong(KEY_LAST_SYNC, time).apply()
    }
}
