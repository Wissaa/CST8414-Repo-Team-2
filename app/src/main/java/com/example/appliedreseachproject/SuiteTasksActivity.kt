package com.example.appliedreseachproject

import android.content.Intent
import android.content.res.ColorStateList
import android.graphics.Bitmap
import android.graphics.BitmapFactory
import android.net.Uri
import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.widget.EditText
import android.widget.ImageButton
import android.widget.ImageView
import android.widget.TextView
import android.widget.Toast
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AlertDialog
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.google.android.material.button.MaterialButton
import com.google.android.material.progressindicator.LinearProgressIndicator
import java.io.File
import java.io.FileOutputStream

class SuiteTasksActivity : AppCompatActivity() {

    companion object {
        const val EXTRA_SUITE_ID = "extra_suite_id"
    }

    private lateinit var tvProgress: TextView
    private lateinit var tvProgressPercent: TextView
    private lateinit var progressTasks: LinearProgressIndicator
    private lateinit var btnSaveProgress: MaterialButton
    private var reviewMode = false
    private lateinit var btnProblems: MaterialButton
    private lateinit var btnInventory: MaterialButton
    private var suite: Suite? = null
    private var activeTaskForPhoto: HousekeepingTask? = null
    private lateinit var adapter: TaskAdapter

    private val takePictureLauncher = registerForActivityResult(
        ActivityResultContracts.TakePicturePreview()
    ) { bitmap ->
        if (bitmap != null && activeTaskForPhoto != null) {
            val file = saveBitmapToFile(bitmap, activeTaskForPhoto!!.id)
            if (file != null) {
                activeTaskForPhoto!!.photoUri = file.absolutePath
                adapter.notifyDataSetChanged()
                Toast.makeText(this, getString(R.string.msg_photo_attached), Toast.LENGTH_SHORT).show()
            }
        }
    }

    private val getContentLauncher = registerForActivityResult(
        ActivityResultContracts.GetContent()
    ) { uri ->
        if (uri != null && activeTaskForPhoto != null) {
            val file = saveUriToFile(uri, activeTaskForPhoto!!.id)
            if (file != null) {
                activeTaskForPhoto!!.photoUri = file.absolutePath
                adapter.notifyDataSetChanged()
                Toast.makeText(this, getString(R.string.msg_photo_attached), Toast.LENGTH_SHORT).show()
            }
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_suite_tasks)

        val suiteId = intent.getStringExtra(EXTRA_SUITE_ID) ?: ""
        suite = SuiteRepository.getSuiteById(suiteId)

        val btnBack = findViewById<ImageButton>(R.id.btnBack)
        val tvTitle = findViewById<TextView>(R.id.tvSuiteTitle)
        val tvAddress = findViewById<TextView>(R.id.tvSuiteAddress)
        tvProgress = findViewById(R.id.tvProgress)
        tvProgressPercent = findViewById(R.id.tvProgressPercent)
        progressTasks = findViewById(R.id.progressTasks)
        val rvTasks = findViewById<RecyclerView>(R.id.rvTasks)
        btnSaveProgress = findViewById(R.id.btnSaveProgress)
        btnProblems = findViewById(R.id.btnProblems)
        btnInventory = findViewById(R.id.btnInventory)

        val currentSuite = suite
        if (currentSuite == null) {
            Toast.makeText(this, getString(R.string.msg_suite_not_found), Toast.LENGTH_SHORT).show()
            finish()
            return
        }

        tvTitle.text = currentSuite.name
        tvAddress.text = currentSuite.address
        PriorityUi.bind(findViewById(R.id.tvPriority), currentSuite.priority)

        btnBack.setOnClickListener {
            finish()
        }

        // Managers never edit the checklist. They only inspect submitted work.
        val canFill = SessionManager.can(this, Permission.FILL_CHECKLIST)
        val isReadOnly = currentSuite.isCompleted || !canFill
        reviewMode = SessionManager.can(this, Permission.REVIEW_INSPECTIONS) &&
                currentSuite.isAwaitingInspection

        val btnReturn = findViewById<MaterialButton>(R.id.btnReturn)
        if (reviewMode) {
            btnSaveProgress.text = getString(R.string.btn_approve)
            btnSaveProgress.backgroundTintList =
                ColorStateList.valueOf(ContextCompat.getColor(this, R.color.success_green))
            btnReturn.visibility = View.VISIBLE
            btnReturn.setOnClickListener { showReturnDialog(currentSuite) }
        } else if (isReadOnly) {
            btnSaveProgress.visibility = View.GONE
        }

        btnProblems.setOnClickListener {
            val intent = Intent(this, CasesActivity::class.java)
            intent.putExtra(CasesActivity.EXTRA_SUITE_ID, currentSuite.id)
            startActivity(intent)
        }
        btnInventory.setOnClickListener {
            val intent = Intent(this, InventoryActivity::class.java)
            intent.putExtra(InventoryActivity.EXTRA_SUITE_ID, currentSuite.id)
            startActivity(intent)
        }

        if (currentSuite.managerNote.isNotBlank()) {
            val tvManagerNote = findViewById<TextView>(R.id.tvManagerNote)
            tvManagerNote.text = getString(R.string.label_manager_note, currentSuite.managerNote)
            tvManagerNote.visibility = View.VISIBLE
        }
        if (currentSuite.isCompleted && currentSuite.housekeeperNote.isNotBlank()) {
            val tvHousekeeperNote = findViewById<TextView>(R.id.tvHousekeeperNote)
            tvHousekeeperNote.text =
                getString(R.string.label_housekeeper_note, currentSuite.housekeeperNote)
            tvHousekeeperNote.visibility = View.VISIBLE
        }

        val returnNote = currentSuite.returnNote
        if (canFill && !currentSuite.isCompleted && returnNote != null) {
            val tvReturnNote = findViewById<TextView>(R.id.tvReturnNote)
            tvReturnNote.text = getString(R.string.label_return_note, returnNote)
            tvReturnNote.visibility = View.VISIBLE
        }

        adapter = TaskAdapter(
            tasks = currentSuite.tasks,
            isReadOnly = isReadOnly,
            onTaskChanged = { _ ->
                updateProgressText()
            },
            onAttachPhotoClick = { task ->
                activeTaskForPhoto = task
                showPhotoOptionsDialog(task)
            },
            onViewPhotoClick = { task ->
                showPhotoViewDialog(task)
            }
        )

        rvTasks.layoutManager = LinearLayoutManager(this)
        rvTasks.adapter = adapter

        updateProgressText()

        btnSaveProgress.setOnClickListener {
            val allCompleted = currentSuite.tasks.all { it.isCompleted }
            if (reviewMode && currentSuite.openIssueCount > 0) {
                // A suite cannot be Ready for Arrival while a problem is still open.
                Toast.makeText(
                    this,
                    getString(R.string.msg_close_cases_first),
                    Toast.LENGTH_LONG
                ).show()
            } else if (reviewMode) {
                SuiteRepository.approveSuite(currentSuite.id)
                Toast.makeText(
                    this,
                    getString(R.string.msg_suite_approved, currentSuite.name),
                    Toast.LENGTH_LONG
                ).show()
                finish()
            } else if (allCompleted) {
                confirmComplete(currentSuite)
            } else {
                SuiteRepository.save()
                Toast.makeText(
                    this,
                    getString(
                        R.string.msg_tasks_saved,
                        currentSuite.completedTaskCount,
                        currentSuite.tasks.size
                    ),
                    Toast.LENGTH_SHORT
                ).show()
                finish()
            }
        }
    }

    override fun onResume() {
        super.onResume()
        // Counts can change while the Problems or Inventory screen was open.
        val currentSuite = suite ?: return
        btnProblems.text = getString(R.string.btn_problems, currentSuite.issues.size)
        val low = currentSuite.lowItemCount
        btnInventory.text = if (low > 0) {
            getString(R.string.btn_inventory_low, low)
        } else {
            getString(R.string.btn_inventory)
        }
    }

    override fun onPause() {
        super.onPause()
        // Ticks and photos are kept even if the user leaves without pressing save.
        SuiteRepository.save()
    }

    private fun showReturnDialog(currentSuite: Suite) {
        val input = EditText(this)
        input.hint = getString(R.string.hint_return_note)
        val padding = (20 * resources.displayMetrics.density).toInt()
        val container = android.widget.FrameLayout(this)
        container.setPadding(padding, padding / 2, padding, 0)
        container.addView(input)

        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_return_title, currentSuite.name))
            .setView(container)
            .setPositiveButton(getString(R.string.btn_return)) { _, _ ->
                val note = input.text.toString().trim()
                if (note.isEmpty()) {
                    Toast.makeText(
                        this,
                        getString(R.string.error_note_required),
                        Toast.LENGTH_SHORT
                    ).show()
                } else {
                    SuiteRepository.returnSuite(currentSuite.id, note)
                    Toast.makeText(
                        this,
                        getString(R.string.msg_suite_returned, currentSuite.name),
                        Toast.LENGTH_LONG
                    ).show()
                    finish()
                }
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }

    private fun confirmComplete(currentSuite: Suite) {
        val noteInput = EditText(this)
        noteInput.hint = getString(R.string.hint_housekeeper_note)
        val padding = (20 * resources.displayMetrics.density).toInt()
        val container = android.widget.FrameLayout(this)
        container.setPadding(padding, 0, padding, 0)
        container.addView(noteInput)

        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_complete_title, currentSuite.name))
            .setMessage(getString(R.string.dialog_complete_message))
            .setView(container)
            .setPositiveButton(getString(R.string.btn_confirm)) { _, _ ->
                currentSuite.housekeeperNote = noteInput.text.toString().trim()
                SuiteRepository.markSuiteCompleted(currentSuite.id)
                Toast.makeText(
                    this,
                    getString(R.string.msg_suite_completed_moved, currentSuite.name),
                    Toast.LENGTH_LONG
                ).show()

                // Return directly to the dashboard
                val intent = Intent(this, MainActivity::class.java).apply {
                    flags = Intent.FLAG_ACTIVITY_CLEAR_TOP or Intent.FLAG_ACTIVITY_SINGLE_TOP
                }
                startActivity(intent)
                finish()
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }

    private fun updateProgressText() {
        val currentSuite = suite ?: return
        val completed = currentSuite.tasks.count { it.isCompleted }
        val total = currentSuite.tasks.size
        val percent = currentSuite.progressPercent
        tvProgress.text = getString(R.string.progress_tasks, completed, total)
        tvProgressPercent.text = getString(R.string.label_percent, percent)
        progressTasks.setProgressCompat(percent, true)

        val allDone = total > 0 && completed == total
        if (!reviewMode) {
            btnSaveProgress.text = getString(
                if (allDone) R.string.btn_complete_suite else R.string.btn_save_only
            )
        }
        val color = ContextCompat.getColor(
            this,
            if (allDone) R.color.success_green else R.color.brand_primary
        )
        progressTasks.setIndicatorColor(color)
        tvProgressPercent.setTextColor(color)
        btnSaveProgress.backgroundTintList = ColorStateList.valueOf(color)
    }

    private fun showPhotoOptionsDialog(task: HousekeepingTask) {
        val options = arrayOf(
            getString(R.string.option_take_photo),
            getString(R.string.option_choose_from_files)
        )
        AlertDialog.Builder(this)
            .setTitle(getString(R.string.dialog_attach_photo_title, task.title))
            .setItems(options) { _, which ->
                when (which) {
                    0 -> takePictureLauncher.launch(null)
                    1 -> getContentLauncher.launch("image/*")
                }
            }
            .setNegativeButton(getString(R.string.btn_cancel), null)
            .show()
    }

    private fun showPhotoViewDialog(task: HousekeepingTask) {
        val photoUriStr = task.photoUri ?: return
        val file = File(photoUriStr)
        if (!file.exists()) {
            Toast.makeText(this, getString(R.string.msg_photo_not_found), Toast.LENGTH_SHORT).show()
            return
        }

        val bitmap = BitmapFactory.decodeFile(file.absolutePath)
        val dialogView = LayoutInflater.from(this).inflate(R.layout.dialog_photo_view, null)
        val ivPhoto = dialogView.findViewById<ImageView>(R.id.ivFullPhoto)
        val tvTitle = dialogView.findViewById<TextView>(R.id.tvPhotoDialogTitle)

        tvTitle.text = task.title
        ivPhoto.setImageBitmap(bitmap)

        AlertDialog.Builder(this)
            .setView(dialogView)
            .setPositiveButton(getString(R.string.btn_close), null)
            .show()
    }

    private fun saveBitmapToFile(bitmap: Bitmap, taskId: String): File? {
        return try {
            val photosDir = File(filesDir, "task_photos").apply { if (!exists()) mkdirs() }
            val photoFile = File(photosDir, "photo_${suite?.id}_${taskId}_${System.currentTimeMillis()}.jpg")
            FileOutputStream(photoFile).use { out ->
                bitmap.compress(Bitmap.CompressFormat.JPEG, 90, out)
            }
            photoFile
        } catch (e: Exception) {
            e.printStackTrace()
            null
        }
    }

    private fun saveUriToFile(uri: Uri, taskId: String): File? {
        return try {
            val photosDir = File(filesDir, "task_photos").apply { if (!exists()) mkdirs() }
            val photoFile = File(photosDir, "photo_${suite?.id}_${taskId}_${System.currentTimeMillis()}.jpg")
            contentResolver.openInputStream(uri)?.use { input ->
                FileOutputStream(photoFile).use { output ->
                    input.copyTo(output)
                }
            }
            photoFile
        } catch (e: Exception) {
            e.printStackTrace()
            null
        }
    }
}
