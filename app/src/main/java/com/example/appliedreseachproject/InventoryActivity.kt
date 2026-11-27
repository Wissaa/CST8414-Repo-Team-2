package com.example.appliedreseachproject

import android.content.res.ColorStateList
import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.widget.ImageButton
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat

/**
 * Inventory count for one suite. The housekeeper adjusts the counts with - and +.
 * A count below the expected amount shows as "Low" and appears to the manager
 * as a supply request. Managers and completed suites see it read-only.
 */
class InventoryActivity : AppCompatActivity() {

    companion object {
        const val EXTRA_SUITE_ID = "extra_suite_id"
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_inventory)

        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        val suite = SuiteRepository.getSuiteById(intent.getStringExtra(EXTRA_SUITE_ID) ?: "")
        if (suite == null) {
            finish()
            return
        }

        findViewById<TextView>(R.id.tvTitle).text =
            getString(R.string.title_inventory_suite, suite.name)

        val canEdit = SessionManager.can(this, Permission.FILL_CHECKLIST) && !suite.isCompleted
        if (!canEdit) {
            findViewById<TextView>(R.id.tvInventoryHint).text =
                getString(R.string.hint_inventory_readonly)
        }

        val container = findViewById<LinearLayout>(R.id.containerInventory)
        for (item in suite.inventory) {
            val row = LayoutInflater.from(this)
                .inflate(R.layout.item_inventory_row, container, false)
            val tvCount = row.findViewById<TextView>(R.id.tvItemCount)
            val tvLow = row.findViewById<TextView>(R.id.tvItemLow)
            val btnMinus = row.findViewById<TextView>(R.id.btnMinus)
            val btnPlus = row.findViewById<TextView>(R.id.btnPlus)

            row.findViewById<TextView>(R.id.tvItemName).text = item.name
            row.findViewById<TextView>(R.id.tvItemExpected).text =
                getString(R.string.label_expected, item.expected)

            tvLow.text = getString(R.string.status_low)
            tvLow.setTextColor(ContextCompat.getColor(this, R.color.danger_red))
            tvLow.backgroundTintList =
                ColorStateList.valueOf(ContextCompat.getColor(this, R.color.danger_soft))

            showCount(item, tvCount, tvLow)

            if (canEdit) {
                btnMinus.setOnClickListener {
                    if (item.counted > 0) {
                        item.counted -= 1
                        showCount(item, tvCount, tvLow)
                    }
                }
                btnPlus.setOnClickListener {
                    item.counted += 1
                    showCount(item, tvCount, tvLow)
                }
            } else {
                btnMinus.visibility = View.GONE
                btnPlus.visibility = View.GONE
            }

            container.addView(row)
        }
    }

    private fun showCount(item: InventoryItem, tvCount: TextView, tvLow: TextView) {
        tvCount.text = item.counted.toString()
        tvLow.visibility = if (item.counted < item.expected) View.VISIBLE else View.GONE
    }

    override fun onPause() {
        super.onPause()
        SuiteRepository.save()
    }
}
