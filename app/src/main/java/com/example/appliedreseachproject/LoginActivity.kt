package com.example.appliedreseachproject

import android.content.Intent
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.view.View
import android.view.inputmethod.EditorInfo
import android.widget.CheckBox
import android.widget.ProgressBar
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import com.google.android.material.button.MaterialButton
import com.google.android.material.button.MaterialButtonToggleGroup
import com.google.android.material.textfield.TextInputEditText
import com.google.android.material.textfield.TextInputLayout

/**
 * Mock login. There is no backend yet, so any email or username with a
 * password of 4+ characters is accepted. Replace the delayed block in
 * [attemptLogin] with the real auth call when the API exists.
 */
class LoginActivity : AppCompatActivity() {

    private lateinit var tilEmail: TextInputLayout
    private lateinit var tilPassword: TextInputLayout
    private lateinit var etEmail: TextInputEditText
    private lateinit var etPassword: TextInputEditText
    private lateinit var cbRememberMe: CheckBox
    private lateinit var btnLogin: MaterialButton
    private lateinit var progressLogin: ProgressBar
    private lateinit var toggleRole: MaterialButtonToggleGroup

    private val handler = Handler(Looper.getMainLooper())

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        if (SessionManager.shouldSkipLogin(this)) {
            goToMain()
            return
        }

        setContentView(R.layout.activity_login)

        tilEmail = findViewById(R.id.tilEmail)
        tilPassword = findViewById(R.id.tilPassword)
        etEmail = findViewById(R.id.etEmail)
        etPassword = findViewById(R.id.etPassword)
        cbRememberMe = findViewById(R.id.cbRememberMe)
        btnLogin = findViewById(R.id.btnLogin)
        progressLogin = findViewById(R.id.progressLogin)
        toggleRole = findViewById(R.id.toggleRole)

        btnLogin.setOnClickListener { attemptLogin() }

        etPassword.setOnEditorActionListener { _, actionId, _ ->
            if (actionId == EditorInfo.IME_ACTION_DONE) {
                attemptLogin()
                true
            } else {
                false
            }
        }

        findViewById<TextView>(R.id.tvForgotPassword).setOnClickListener {
            Toast.makeText(this, getString(R.string.msg_forgot_password), Toast.LENGTH_SHORT).show()
        }
    }

    private fun attemptLogin() {
        val email = etEmail.text?.toString()?.trim().orEmpty()
        val password = etPassword.text?.toString().orEmpty()

        tilEmail.error = if (email.isEmpty()) getString(R.string.error_email_required) else null
        tilPassword.error = when {
            password.isEmpty() -> getString(R.string.error_password_required)
            password.length < 4 -> getString(R.string.error_password_short)
            else -> null
        }
        if (tilEmail.error != null || tilPassword.error != null) return

        setLoading(true)

        // Simulated network round trip.
        handler.postDelayed({
            val role = if (toggleRole.checkedButtonId == R.id.btnRoleManager) {
                SessionManager.ROLE_MANAGER
            } else {
                SessionManager.ROLE_HOUSEKEEPER
            }
            SessionManager.login(this, email, cbRememberMe.isChecked, role)
            Toast.makeText(
                this,
                getString(R.string.msg_login_success, SessionManager.displayName(this)),
                Toast.LENGTH_SHORT
            ).show()
            goToMain()
        }, 700)
    }

    private fun setLoading(isLoading: Boolean) {
        btnLogin.isEnabled = !isLoading
        btnLogin.text = getString(if (isLoading) R.string.btn_logging_in else R.string.btn_login)
        progressLogin.visibility = if (isLoading) View.VISIBLE else View.GONE
    }

    private fun goToMain() {
        startActivity(Intent(this, MainActivity::class.java))
        finish()
    }

    override fun onDestroy() {
        super.onDestroy()
        handler.removeCallbacksAndMessages(null)
    }
}
