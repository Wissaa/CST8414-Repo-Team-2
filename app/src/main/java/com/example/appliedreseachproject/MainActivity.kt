package com.example.appliedreseachproject

import android.content.Intent
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.view.View
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import java.text.DateFormat
import java.util.Date

/**
 * Dashboard. What it shows depends on the signed-in role:
 *  - Housekeeper: assigned suites, completed suites, sync.
 *  - Manager: review queue, suites in progress, ready suites, add a suite, sync.
 */
class MainActivity : AppCompatActivity() {

    private lateinit var tvReviewTitle: TextView
    private lateinit var tvCasesTitle: TextView
    private lateinit var tvAssignedTitle: TextView
    private lateinit var tvAssignedSub: TextView
    private lateinit var tvCompletedTitle: TextView
    private lateinit var tvCompletedSub: TextView
    private lateinit var tvLastSynced: TextView

    private val handler = Handler(Looper.getMainLooper())
    private var isSyncing = false
    private var isHousekeeper = false

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)

        isHousekeeper = SessionManager.can(this, Permission.VIEW_OWN_JOBS)

        tvReviewTitle = findViewById(R.id.tvReviewTitle)
        tvCasesTitle = findViewById(R.id.tvCasesTitle)
        tvAssignedTitle = findViewById(R.id.tvAssignedTitle)
        tvAssignedSub = findViewById(R.id.tvAssignedSub)
        tvCompletedTitle = findViewById(R.id.tvCompletedTitle)
        tvCompletedSub = findViewById(R.id.tvCompletedSub)
        tvLastSynced = findViewById(R.id.tvLastSynced)

        val name = SessionManager.displayName(this)
        findViewById<TextView>(R.id.tvTitle).text = getString(R.string.greeting_user, name)
        findViewById<TextView>(R.id.tvAvatar).text = name.take(1).uppercase()
        findViewById<TextView>(R.id.tvSubtitle).text = SessionManager.role(this).label

        val btnReview = findViewById<View>(R.id.btnReview)
        val btnCases = findViewById<View>(R.id.btnCases)
        val btnAddSuite = findViewById<View>(R.id.btnAddSuite)
        val btnAssigned = findViewById<View>(R.id.btnAssignedSuites)
        val btnCalendar = findViewById<View>(R.id.btnCalendar)
        val btnCompleted = findViewById<View>(R.id.btnCompletedSuites)
        val btnAdmin = findViewById<View>(R.id.btnAdmin) // admin

        // Each card shows only for roles with the matching permission (see Roles.kt).
        btnReview.showIf(can(Permission.REVIEW_INSPECTIONS))
        btnCases.showIf(
            can(Permission.WORK_CASES) || can(Permission.MANAGE_SUPPLIES) || can(Permission.VIEW_EXCEPTIONS)
        )
        btnAddSuite.showIf(can(Permission.ASSIGN_JOBS))
        btnAssigned.showIf(
            isHousekeeper || can(Permission.ASSIGN_JOBS) || can(Permission.VIEW_DASHBOARD)
        )
        btnCompleted.showIf(
            isHousekeeper || can(Permission.SET_READY) || can(Permission.ASSIGN_JOBS) || can(Permission.VIEW_DASHBOARD)
        )
        btnAdmin.showIf(                                           // new  show it only to the admin
            can(Permission.MANAGE_ACCOUNTS) ||
                    can(Permission.MANAGE_TEMPLATES) ||
                    can(Permission.VIEW_DIAGNOSTICS)
        )

        btnCases.setOnClickListener {
            startActivity(Intent(this, CasesActivity::class.java))
        }

        if (!isHousekeeper) {
            tvAssignedSub.text = getString(R.string.action_in_progress_sub)
            tvCompletedSub.text = getString(R.string.action_ready_sub)
        }

        btnReview.setOnClickListener {
            openCompleted(CompletedSuitesActivity.MODE_REVIEW)
        }

        btnAddSuite.setOnClickListener {
            startActivity(Intent(this, AddSuiteActivity::class.java))
        }
        btnAdmin.setOnClickListener {                                   // NEW
            startActivity(Intent(this, AdminActivity::class.java))      // NEW
        }

        btnAssigned.setOnClickListener {
            startActivity(Intent(this, AssignedSuitesActivity::class.java))
        }

        btnCalendar.showIf(
            isHousekeeper || can(Permission.ASSIGN_JOBS) || can(Permission.VIEW_DASHBOARD)
        )
        btnCalendar.setOnClickListener {
            startActivity(Intent(this, HousekeeperCalendarActivity::class.java))
        }

        btnCompleted.setOnClickListener  {
            openCompleted(
                if (!isHousekeeper) CompletedSuitesActivity.MODE_READY
                else CompletedSuitesActivity.MODE_ALL
            )
        }

        findViewById<View>(R.id.btnSyncServer).setOnClickListener { syncWithServer() }

        findViewById<View>(R.id.btnLogout).setOnClickListener { confirmLogout() }
    }

    private fun openCompleted(mode: String) {
        val intent = Intent(this, CompletedSuitesActivity::class.java)
        intent.putExtra(CompletedSuitesActivity.EXTRA_MODE, mode)
        startActivity(intent)
    }

    override fun onResume() {
        super.onResume()
        updateCounts()
        if (!isSyncing) showLastSynced()
    }

    private fun updateCounts() {
        val assignedCount = SuiteRepository.getAssignedSuites().size

        if (!isHousekeeper) {
            tvReviewTitle.text = getString(
                R.string.action_review_title,
                SuiteRepository.getSubmittedSuites().size
            )
            var openCases = 0
            for (suite in SuiteRepository.getAllSuites()) {
                openCases += suite.openIssueCount
                if (!suite.isApproved) openCases += suite.lowItemCount
            }
            tvCasesTitle.text = getString(R.string.action_cases_title, openCases)
            tvAssignedTitle.text = getString(R.string.action_in_progress_title, assignedCount)
            tvCompletedTitle.text = getString(
                R.string.action_ready_title,
                SuiteRepository.getReadySuites().size
            )
        } else {
            tvAssignedTitle.text = getString(R.string.btn_assigned_suites_count, assignedCount)
            tvCompletedTitle.text = getString(
                R.string.btn_completed_suites_count,
                SuiteRepository.getCompletedSuites().size
            )
        }
    }

    /** Mock sync: saves local data and records the time. The real API call goes here later. */
    private fun syncWithServer() {
        if (isSyncing) return
        isSyncing = true
        tvLastSynced.text = getString(R.string.msg_syncing)

        handler.postDelayed({
            SuiteRepository.save()
            SessionManager.setLastSync(this, System.currentTimeMillis())
            isSyncing = false
            showLastSynced()
            Toast.makeText(this, getString(R.string.msg_sync_done), Toast.LENGTH_SHORT).show()
        }, 1200)
    }

    private fun showLastSynced() {
        val lastSync = SessionManager.lastSync(this)
        tvLastSynced.text = if (lastSync == 0L) {
            getString(R.string.label_never_synced)
        } else {
            val formatted = DateFormat.getDateTimeInstance(DateFormat.MEDIUM, DateFormat.SHORT)
                .format(Date(lastSync))
            getString(R.string.label_last_synced, formatted)
        }
    }

    private fun confirmLogout() {
        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_logout_title))
            .setMessage(getString(R.string.dialog_logout_message))
            .setPositiveButton(getString(R.string.btn_logout)) { _, _ ->
                SessionManager.logout(this)
                val intent = Intent(this, LoginActivity::class.java)
                intent.flags = Intent.FLAG_ACTIVITY_NEW_TASK or Intent.FLAG_ACTIVITY_CLEAR_TASK
                startActivity(intent)
                finish()
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }

    override fun onDestroy() {
        super.onDestroy()
        handler.removeCallbacksAndMessages(null)
    }
    /** Shortcut: can the logged-in user do this? */
    private fun can(permission: Permission): Boolean = SessionManager.can(this, permission)

    /** Shows the view if true, hides it (and removes its space) if false. */
    private fun View.showIf(visible: Boolean) {
        visibility = if (visible) View.VISIBLE else View.GONE
    }
}
