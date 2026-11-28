package com.example.appliedreseachproject

import android.content.Intent
import android.os.Bundle
import android.text.Editable
import android.text.TextWatcher
import android.view.View
import android.widget.EditText
import android.widget.ImageButton
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView

class AssignedSuitesActivity : AppCompatActivity() {

    private lateinit var rvAssignedSuites: RecyclerView
    private lateinit var tvEmptyState: TextView
    private lateinit var tvResultsCount: TextView
    private lateinit var etSearch: EditText
    private var isHousekeeper = true
    private var canDelete = false

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_assigned_suites)

        val btnBack = findViewById<ImageButton>(R.id.btnBack)
        val btnOpenCalendar = findViewById<ImageButton>(R.id.btnOpenCalendar)
        rvAssignedSuites = findViewById(R.id.rvAssignedSuites)
        tvEmptyState = findViewById(R.id.tvEmptyState)
        tvResultsCount = findViewById(R.id.tvResultsCount)
        etSearch = findViewById(R.id.etSearch)

        btnBack.setOnClickListener {
            finish()
        }

        btnOpenCalendar.setOnClickListener {
            startActivity(Intent(this, HousekeeperCalendarActivity::class.java))
        }

        // Non-housekeepers see this list as "In progress". Only Operations can delete a job.
        isHousekeeper = SessionManager.can(this, Permission.VIEW_OWN_JOBS)
        canDelete = SessionManager.can(this, Permission.ASSIGN_JOBS)
        if (!isHousekeeper) {
            findViewById<TextView>(R.id.tvTitle).text = getString(R.string.title_in_progress)
        }

        rvAssignedSuites.layoutManager = LinearLayoutManager(this)

        etSearch.addTextChangedListener(object : TextWatcher {
            override fun beforeTextChanged(s: CharSequence?, start: Int, count: Int, after: Int) {}
            override fun onTextChanged(s: CharSequence?, start: Int, before: Int, count: Int) {}
            override fun afterTextChanged(s: Editable?) {
                loadAssignedSuites()
            }
        })
    }

    override fun onResume() {
        super.onResume()
        loadAssignedSuites()
    }

    private fun loadAssignedSuites() {
        val allAssigned = SuiteRepository.getAssignedSuites()
        val query = etSearch.text.toString().trim()
        val shown = if (query.isEmpty()) {
            allAssigned
        } else {
            allAssigned.filter {
                it.name.contains(query, ignoreCase = true) ||
                    it.address.contains(query, ignoreCase = true)
            }
        }

        // Hide the search box when there is nothing to search.
        etSearch.visibility = if (allAssigned.isEmpty()) View.GONE else View.VISIBLE

        if (shown.isEmpty()) {
            tvEmptyState.text = getString(
                when {
                    allAssigned.isNotEmpty() -> R.string.msg_no_search_results
                    !isHousekeeper -> R.string.msg_no_in_progress_suites
                    else -> R.string.msg_no_assigned_suites
                }
            )
            tvEmptyState.visibility = View.VISIBLE
            tvResultsCount.visibility = View.GONE
            rvAssignedSuites.visibility = View.GONE
        } else {
            tvEmptyState.visibility = View.GONE
            tvResultsCount.visibility = View.VISIBLE
            val countText = getString(R.string.label_results_count, shown.size)
            tvResultsCount.text = if (canDelete) {
                countText + " · " + getString(R.string.hint_long_press_delete)
            } else {
                countText
            }
            rvAssignedSuites.visibility = View.VISIBLE

            rvAssignedSuites.adapter = SuiteAdapter(
                suites = shown,
                isCompletedView = false,
                onSuiteLongClick = if (canDelete) ({ suite: Suite -> confirmDelete(suite) }) else null
            ) { suite ->
                val intent = Intent(this, SuiteTasksActivity::class.java).apply {
                    putExtra(SuiteTasksActivity.EXTRA_SUITE_ID, suite.id)
                }
                startActivity(intent)
            }
        }
    }

    private fun confirmDelete(suite: Suite) {
        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_delete_title, suite.name))
            .setMessage(getString(R.string.dialog_delete_message))
            .setPositiveButton(getString(R.string.btn_delete)) { _, _ ->
                SuiteRepository.deleteSuite(suite.id)
                Toast.makeText(
                    this,
                    getString(R.string.msg_suite_deleted, suite.name),
                    Toast.LENGTH_SHORT
                ).show()
                loadAssignedSuites()
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }
}
