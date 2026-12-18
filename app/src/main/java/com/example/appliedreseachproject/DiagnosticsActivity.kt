package com.example.appliedreseachproject

import android.os.Bundle
import android.text.format.DateUtils
import android.view.View
import android.widget.ImageButton
import android.widget.TextView
import androidx.annotation.ColorRes
import androidx.annotation.StringRes
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat
import com.example.appliedreseachproject.data.AppDatabase
import com.google.android.material.card.MaterialCardView

/** Admin tools > Diagnostics: app health, read-only. No guest data. */
class DiagnosticsActivity : AppCompatActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // Only roles with VIEW_DIAGNOSTICS can open this screen
        if (!SessionManager.can(this, Permission.VIEW_DIAGNOSTICS)) {
            finish()
            return
        }
        setContentView(R.layout.activity_diagnostics)
        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        showSync()
        showData()
        showStorage()
        showApp()
        loadFromDatabase()
    }

    private fun showSync() {
        val last = SessionManager.lastSync(this)
        val lastText = if (last == 0L) {
            getString(R.string.label_never_synced)
        } else {
            DateUtils.getRelativeTimeSpanString(last).toString()   // like "5 minutes ago"
        }
        setRow(R.id.rowLastSynced, R.string.diag_last_synced, lastText)
        setRow(R.id.rowPending, R.string.diag_waiting_to_sync, "…")   // filled by loadFromDatabase()
    }

    /** Counts from the suites already loaded in memory */
    private fun showData() {
        val suites = SuiteRepository.getAllSuites()
        setTile(R.id.tileSuites, suites.size, R.string.diag_tile_suites,
            R.color.background_page, R.color.text_header)
        setTile(R.id.tileTasks, suites.sumOf { it.tasks.size }, R.string.diag_tile_tasks,
            R.color.background_page, R.color.text_header)
        setTile(R.id.tileInventory, suites.sumOf { it.inventory.size }, R.string.diag_tile_inventory,
            R.color.background_page, R.color.text_header)
        setTile(R.id.tileOpenIssues, suites.sumOf { it.openIssueCount }, R.string.diag_tile_open_issues,
            R.color.danger_soft, R.color.priority_urgent_text)
        setTile(R.id.tileWaiting, suites.count { it.isAwaitingInspection }, R.string.diag_tile_waiting,
            R.color.brand_primary_soft, R.color.brand_primary_dark)
        setTile(R.id.tileReady, suites.count { it.isCompleted && it.isApproved }, R.string.diag_tile_ready,
            R.color.success_soft, R.color.btn_assigned_suites_text)
    }

    private fun showStorage() {
        setRow(R.id.rowDbFile, R.string.diag_db_file, "housekeeper.db")
        setRow(R.id.rowRoomVersion, R.string.diag_room_version, "…")
        setRow(R.id.rowDbSize, R.string.diag_db_size, "…")
        val moved = if (SuiteRepository.isMovedToRoom()) R.string.diag_yes else R.string.diag_no
        setRow(R.id.rowMovedFromJson, R.string.diag_moved_from_json, getString(moved))
    }

    private fun showApp() {
        val version = packageManager.getPackageInfo(packageName, 0).versionName ?: "?"
        setRow(R.id.rowAppVersion, R.string.diag_version, version)
        setRow(R.id.rowSignedIn, R.string.diag_signed_in, SessionManager.user(this))
        setRow(R.id.rowRole, R.string.diag_role, SessionManager.role(this).label)
    }

    /** Room can't be read on the main thread, so this runs in the background */
    private fun loadFromDatabase() {
        Thread {
            val db = AppDatabase.get(this)
            val pending = db.suiteDao().getUnsynced().size
            val version = db.openHelper.readableDatabase.version
            val sizeKb = (getDatabasePath("housekeeper.db").length() +
                    getDatabasePath("housekeeper.db-wal").length()) / 1024

            // Back on the main thread to change the screen
            runOnUiThread {
                setRow(R.id.rowPending, R.string.diag_waiting_to_sync,
                    resources.getQuantityString(R.plurals.diag_suites, pending, pending))
                setRow(R.id.rowRoomVersion, R.string.diag_room_version, version.toString())
                setRow(R.id.rowDbSize, R.string.diag_db_size, getString(R.string.diag_size_kb, sizeKb))
            }
        }.start()
    }

    /** Fills one "label ..... value" line */
    private fun setRow(rowId: Int, @StringRes label: Int, value: String) {
        val row = findViewById<View>(rowId)
        row.findViewById<TextView>(R.id.tvLabel).setText(label)
        row.findViewById<TextView>(R.id.tvValue).text = value
    }

    /** Fills one number tile and its colours */
    private fun setTile(
        tileId: Int, number: Int, @StringRes name: Int,
        @ColorRes background: Int, @ColorRes textColor: Int
    ) {
        val tile = findViewById<MaterialCardView>(tileId)
        val color = ContextCompat.getColor(this, textColor)
        tile.setCardBackgroundColor(ContextCompat.getColor(this, background))
        tile.findViewById<TextView>(R.id.tvNumber).apply {
            text = number.toString()
            setTextColor(color)
        }
        tile.findViewById<TextView>(R.id.tvName).apply {
            setText(name)
            setTextColor(color)
        }
    }
}
