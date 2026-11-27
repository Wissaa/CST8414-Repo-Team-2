package com.example.appliedreseachproject

import android.content.res.ColorStateList
import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.widget.EditText
import android.widget.ImageButton
import android.widget.LinearLayout
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat
import com.google.android.material.button.MaterialButton
import com.google.android.material.chip.Chip
import com.google.android.material.chip.ChipGroup

/**
 * Problems (findings) screen.
 *  - Opened with a suite id: every problem reported for that suite. The housekeeper
 *    can report a new one, the manager can mark one resolved.
 *  - Opened without a suite id (manager dashboard): all open problems and all
 *    supply requests across suites.
 */
class CasesActivity : AppCompatActivity() {

    companion object {
        const val EXTRA_SUITE_ID = "extra_suite_id"
    }

    private lateinit var containerCases: LinearLayout
    private lateinit var tvEmptyState: TextView
    private var suite: Suite? = null


    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_cases)


        val suiteId = intent.getStringExtra(EXTRA_SUITE_ID)
        suite = if (suiteId != null) SuiteRepository.getSuiteById(suiteId) else null

        containerCases = findViewById(R.id.containerCases)
        tvEmptyState = findViewById(R.id.tvEmptyState)
        val tvTitle = findViewById<TextView>(R.id.tvTitle)
        val btnReportProblem = findViewById<MaterialButton>(R.id.btnReportProblem)

        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        val currentSuite = suite
        if (currentSuite != null) {
            tvTitle.text = getString(R.string.title_problems_suite, currentSuite.name)
            tvEmptyState.text = getString(R.string.msg_no_problems)
            if (SessionManager.can(this, Permission.REPORT_PROBLEM) && !currentSuite.isCompleted) {
                btnReportProblem.visibility = View.VISIBLE
                btnReportProblem.setOnClickListener { showReportDialog(currentSuite) }
            }
        } else {
            tvTitle.text = getString(R.string.title_open_cases)
            tvEmptyState.text = getString(R.string.msg_no_open_cases)
        }
    }

    override fun onResume() {
        super.onResume()
        render()
    }

    private fun render() {
        containerCases.removeAllViews()

        val currentSuite = suite
        if (currentSuite != null) {
            for (issue in currentSuite.issues) {
                addIssueRow(currentSuite, issue)
            }
        } else {
            val allSuites = SuiteRepository.getAllSuites()
            for (s in allSuites) {
                for (issue in s.issues) {
                    if (!issue.isResolved) addIssueRow(s, issue)
                }
            }
            for (s in allSuites) {
                if (s.isApproved) continue
                for (item in s.inventory) {
                    if (item.counted < item.expected) addSupplyRow(s, item)
                }
            }
        }

        tvEmptyState.visibility = if (containerCases.childCount == 0) View.VISIBLE else View.GONE
    }

    private fun addIssueRow(owner: Suite, issue: Issue) {
        val row = LayoutInflater.from(this).inflate(R.layout.item_case_row, containerCases, false)
        row.findViewById<TextView>(R.id.tvCaseTitle).text =
            getString(R.string.case_title, issue.category, issue.severity)
        row.findViewById<TextView>(R.id.tvCaseSub).text =
            getString(R.string.case_sub, owner.name, issue.description)

        val chip = row.findViewById<TextView>(R.id.tvCaseChip)
        if (issue.isResolved) {
            styleChip(chip, R.string.status_resolved, R.color.success_soft, R.color.success_green)
        } else {
            styleChip(chip, R.string.status_open, R.color.warning_soft, R.color.warning_text)
        }

        val action = row.findViewById<TextView>(R.id.btnCaseAction)
        if (SessionManager.can(this, Permission.WORK_CASES) && !issue.isResolved) {
            action.text = getString(R.string.btn_mark_resolved)
            action.visibility = View.VISIBLE
            action.setOnClickListener {
                issue.isResolved = true
                SuiteRepository.save()
                render()
            }
        }

        containerCases.addView(row)
    }

    private fun addSupplyRow(owner: Suite, item: InventoryItem) {
        val row = LayoutInflater.from(this).inflate(R.layout.item_case_row, containerCases, false)
        row.findViewById<TextView>(R.id.tvCaseTitle).text =
            getString(R.string.supply_title, item.name)
        row.findViewById<TextView>(R.id.tvCaseSub).text =
            getString(R.string.supply_sub, owner.name, item.counted, item.expected)

        styleChip(
            row.findViewById(R.id.tvCaseChip),
            R.string.status_low,
            R.color.danger_soft,
            R.color.danger_red
        )

        val action = row.findViewById<TextView>(R.id.btnCaseAction)
        if (SessionManager.can(this, Permission.MANAGE_SUPPLIES)) {
            action.text = getString(R.string.btn_mark_restocked)
            action.visibility = View.VISIBLE
            action.setOnClickListener {
                item.counted = item.expected
                SuiteRepository.save()
                render()
            }
        }

        containerCases.addView(row)
    }

    private fun styleChip(chip: TextView, textRes: Int, bgRes: Int, textColorRes: Int) {
        chip.text = getString(textRes)
        chip.setTextColor(ContextCompat.getColor(this, textColorRes))
        chip.backgroundTintList = ColorStateList.valueOf(ContextCompat.getColor(this, bgRes))
    }

    private fun showReportDialog(currentSuite: Suite) {
        val view = LayoutInflater.from(this).inflate(R.layout.dialog_report_problem, null)
        val groupCategory = view.findViewById<ChipGroup>(R.id.chipGroupCategory)
        val groupSeverity = view.findViewById<ChipGroup>(R.id.chipGroupSeverity)
        val etDescription = view.findViewById<EditText>(R.id.etProblemDescription)

        AlertDialog.Builder(this)
            .setTitle(getString(R.string.btn_report_problem))
            .setView(view)
            .setPositiveButton(getString(R.string.btn_report)) { _, _ ->
                val description = etDescription.text.toString().trim()
                val categoryChip = view.findViewById<Chip>(groupCategory.checkedChipId)
                val severityChip = view.findViewById<Chip>(groupSeverity.checkedChipId)

                if (description.isEmpty() || categoryChip == null || severityChip == null) {
                    Toast.makeText(
                        this,
                        getString(R.string.error_description_required),
                        Toast.LENGTH_SHORT
                    ).show()
                } else {
                    currentSuite.issues.add(
                        Issue(
                            id = "issue_" + System.currentTimeMillis(),
                            category = categoryChip.text.toString(),
                            severity = severityChip.text.toString(),
                            description = description,
                            createdAt = System.currentTimeMillis()
                        )
                    )
                    SuiteRepository.save()
                    Toast.makeText(
                        this,
                        getString(R.string.msg_problem_reported),
                        Toast.LENGTH_SHORT
                    ).show()
                    render()
                }
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }
}
