package com.example.appliedreseachproject

import android.app.DatePickerDialog
import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.ImageButton
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import java.text.SimpleDateFormat
import java.util.Calendar
import java.util.Locale

/** Admin tools: suite dates, templates, accounts and diagnostics. */
class AdminActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_admin)

        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        val cardDates = findViewById<View>(R.id.cardDates)
        cardDates.setOnClickListener {
            showSuiteSelectionDialog()
        }

        setUpCard(R.id.cardTemplates, Permission.MANAGE_TEMPLATES)
        setUpCard(R.id.cardAccounts, Permission.MANAGE_ACCOUNTS)
        setUpCard(R.id.cardDiagnostics, Permission.VIEW_DIAGNOSTICS)

        // Diagnostics has its own screen now
        findViewById<View>(R.id.cardDiagnostics).setOnClickListener {
            startActivity(Intent(this, DiagnosticsActivity::class.java))
        }
    }

    private fun showSuiteSelectionDialog() {
        val suites = SuiteRepository.getAllSuites()
        if (suites.isEmpty()) {
            Toast.makeText(this, getString(R.string.msg_no_assigned_suites), Toast.LENGTH_SHORT).show()
            return
        }

        val items = suites.map { suite ->
            val dateLabel = if (!suite.scheduledDate.isNullOrBlank()) {
                suite.scheduledDate
            } else {
                getString(R.string.label_no_date_scheduled)
            }
            "${suite.name} (${suite.address}) — $dateLabel"
        }.toTypedArray()

        AlertDialog.Builder(this)
            .setTitle(getString(R.string.admin_dates_title))
            .setItems(items) { _, which ->
                val selectedSuite = suites[which]
                showDatePickerForSuite(selectedSuite)
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }

    private fun showDatePickerForSuite(suite: Suite) {
        val calendar = Calendar.getInstance()
        val sdf = SimpleDateFormat("yyyy-MM-dd", Locale.US)

        if (!suite.scheduledDate.isNullOrBlank()) {
            try {
                val parsed = sdf.parse(suite.scheduledDate!!)
                if (parsed != null) calendar.time = parsed
            } catch (e: Exception) {
                // Keep default calendar instance
            }
        }

        val datePickerListener = DatePickerDialog.OnDateSetListener { _, year, month, dayOfMonth ->
            val selectedCal = Calendar.getInstance()
            selectedCal.set(Calendar.YEAR, year)
            selectedCal.set(Calendar.MONTH, month)
            selectedCal.set(Calendar.DAY_OF_MONTH, dayOfMonth)

            val newDateStr = sdf.format(selectedCal.time)
            SuiteRepository.updateSuiteDate(suite.id, newDateStr)
            Toast.makeText(
                this,
                getString(R.string.msg_date_updated, suite.name),
                Toast.LENGTH_SHORT
            ).show()
        }

        DatePickerDialog(
            this,
            datePickerListener,
            calendar.get(Calendar.YEAR),
            calendar.get(Calendar.MONTH),
            calendar.get(Calendar.DAY_OF_MONTH)
        ).show()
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