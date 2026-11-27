package com.example.appliedreseachproject

import android.os.Bundle
import android.view.View
import android.widget.ImageButton
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity

/** Admin tools: templates, accounts and diagnostics. Admins never see guest or suite data here. */
class AdminActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_admin)

        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        setUpCard(R.id.cardTemplates, Permission.MANAGE_TEMPLATES)
        setUpCard(R.id.cardAccounts, Permission.MANAGE_ACCOUNTS)
        setUpCard(R.id.cardDiagnostics, Permission.VIEW_DIAGNOSTICS)
    }

    /** Shows the card only if the user has the permission. Each opens its own screen later. */
    private fun setUpCard(cardId: Int, permission: Permission) {
        val card = findViewById<View>(cardId)
        card.visibility = if (SessionManager.can(this, permission)) View.VISIBLE else View.GONE
        card.setOnClickListener {
            Toast.makeText(this, getString(R.string.msg_coming_soon), Toast.LENGTH_SHORT).show()
        }
    }
}