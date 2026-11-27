package com.example.appliedreseachproject

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.ImageButton
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView

/**
 * Lists finished suites. The mode decides which ones:
 *  - MODE_ALL:    everything the housekeeper submitted (awaiting inspection or ready)
 *  - MODE_REVIEW: manager review queue (submitted, not yet approved)
 *  - MODE_READY:  approved suites, which a manager can reopen
 */
class CompletedSuitesActivity : AppCompatActivity() {

    companion object {
        const val EXTRA_MODE = "extra_mode"
        const val MODE_ALL = "all"
        const val MODE_REVIEW = "review"
        const val MODE_READY = "ready"
    }

    private lateinit var rvCompletedSuites: RecyclerView
    private lateinit var tvEmptyState: TextView
    private var mode = MODE_ALL

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_completed_suites)

        mode = intent.getStringExtra(EXTRA_MODE) ?: MODE_ALL

        val btnBack = findViewById<ImageButton>(R.id.btnBack)
        val tvTitle = findViewById<TextView>(R.id.tvTitle)
        rvCompletedSuites = findViewById(R.id.rvCompletedSuites)
        tvEmptyState = findViewById(R.id.tvEmptyState)

        when (mode) {
            MODE_REVIEW -> {
                tvTitle.text = getString(R.string.title_review_queue)
                tvEmptyState.text = getString(R.string.msg_no_review_suites)
            }
            MODE_READY -> {
                tvTitle.text = getString(R.string.title_ready_suites)
                tvEmptyState.text = getString(R.string.msg_no_ready_suites)
            }
        }

        btnBack.setOnClickListener {
            finish()
        }

        rvCompletedSuites.layoutManager = LinearLayoutManager(this)
    }

    override fun onResume() {
        super.onResume()
        loadSuites()
    }

    private fun loadSuites() {
        val suites = when (mode) {
            MODE_REVIEW -> SuiteRepository.getSubmittedSuites()
            MODE_READY -> SuiteRepository.getReadySuites()
            else -> SuiteRepository.getCompletedSuites()
        }

        if (suites.isEmpty()) {
            tvEmptyState.visibility = View.VISIBLE
            rvCompletedSuites.visibility = View.GONE
        } else {
            tvEmptyState.visibility = View.GONE
            rvCompletedSuites.visibility = View.VISIBLE

            rvCompletedSuites.adapter = SuiteAdapter(
                suites = suites,
                isCompletedView = true,
                onReopenClick = if (mode == MODE_READY && SessionManager.can(this, Permission.SET_READY))
                    ({ suite: Suite -> confirmReopen(suite) }) else null
            ) { suite ->
                val intent = Intent(this, SuiteTasksActivity::class.java).apply {
                    putExtra(SuiteTasksActivity.EXTRA_SUITE_ID, suite.id)
                }
                startActivity(intent)
            }
        }
    }

    private fun confirmReopen(suite: Suite) {
        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_reopen_title, suite.name))
            .setMessage(getString(R.string.dialog_reopen_message))
            .setPositiveButton(getString(R.string.btn_reopen)) { _, _ ->
                SuiteRepository.reopenSuite(suite.id)
                Toast.makeText(
                    this,
                    getString(R.string.msg_suite_reopened, suite.name),
                    Toast.LENGTH_SHORT
                ).show()
                loadSuites()
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }
}
