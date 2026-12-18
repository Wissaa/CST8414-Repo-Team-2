package com.example.appliedreseachproject

import android.content.Context
import android.content.SharedPreferences
import org.json.JSONArray
import com.example.appliedreseachproject.data.AppDatabase
import com.example.appliedreseachproject.data.InventoryItemEntity
import com.example.appliedreseachproject.data.IssueEntity
import com.example.appliedreseachproject.data.SuiteDao
import com.example.appliedreseachproject.data.SuiteEntity
import com.example.appliedreseachproject.data.TaskEntity
import com.example.appliedreseachproject.data.toEntity
import com.example.appliedreseachproject.data.toInventoryEntities
import com.example.appliedreseachproject.data.toIssueEntities
import com.example.appliedreseachproject.data.toSuite
import com.example.appliedreseachproject.data.toTaskEntities
import java.text.SimpleDateFormat
import java.util.Calendar
import java.util.Locale
import java.util.concurrent.Callable
import java.util.concurrent.Executors

/**
 * The one place the app reads and changes suites.
 *
 * - Suites are kept in memory so the screens stay fast.
 * - Every change is saved to the Room database (housekeeper.db) in the background.
 * - On startup, suites are loaded from Room.
 * - Old JSON data from before Room is copied over once, then deleted.
 *
 * Screens never talk to Room directly, only to this class.
 */
object SuiteRepository {

    private const val PREFS_NAME = "housekeeper_data"
    private const val KEY_SUITES = "suites_json"          // old JSON storage (before Room)
    private const val KEY_MOVED_TO_ROOM = "moved_to_room"  // true once the JSON was copied to Room

    private var prefs: SharedPreferences? = null
    private val suites = mutableListOf<Suite>()  // all suites, in memory
    private var dao: SuiteDao? = null            // database access, set in init()

    // One background thread for all database work, so the screen never freezes
    // and saves happen in the right order.
    private val dbExecutor = Executors.newSingleThreadExecutor()

    // One suite turned into database rows, ready to save.
    private class SuiteRows(
        val suite: SuiteEntity,
        val tasks: List<TaskEntity>,
        val issues: List<IssueEntity>,
        val inventory: List<InventoryItemEntity>
    )

    // Demo suites, used only the very first time the app runs
    init {
        suites.addAll(seedSuites())
    }

    /** Called once from HousekeeperApp. Loads suites from Room. */
    fun init(context: Context) {
        if (prefs != null) return  // already started
        val p = context.applicationContext.getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE)
        prefs = p

        // Open the database
        val d = AppDatabase.get(context).suiteDao()
        dao = d

        if (p.getBoolean(KEY_MOVED_TO_ROOM, false)) {
            // Normal start: Room is the only source. Load it on the database thread and wait.
            val fromDb = dbExecutor.submit(Callable {
                d.getAllWithDetails().map { it.toSuite() }
            }).get()
            suites.clear()
            suites.addAll(fromDb)  // can be empty if every suite was deleted, that's fine
            return
        }

        // First start with Room: use the old JSON data if there is any, otherwise the demo suites
        val json = p.getString(KEY_SUITES, null)
        if (json != null) {
            try {
                val loaded = parseSuites(json)
                suites.clear()
                suites.addAll(loaded)
            } catch (e: Exception) {
                e.printStackTrace()  // broken JSON: keep the demo suites
            }
        }

        // Copy everything into Room
        save()

        // After the copy is done, delete the old JSON and remember we moved to Room.
        // Same database thread, so this runs only after save() has finished writing.
        dbExecutor.execute {
            p.edit()
                .remove(KEY_SUITES)
                .putBoolean(KEY_MOVED_TO_ROOM, true)
                .apply()
        }
    }

    /** Saves all suites to Room in the background. Call after changing a suite. */
    fun save() {
        val d = dao ?: return

        // Turn suites into rows now, so they can't change while saving
        val rows = suites.map { s ->
            SuiteRows(s.toEntity(), s.toTaskEntities(), s.toIssueEntities(), s.toInventoryEntities())
        }

        // Write them on the database thread
        dbExecutor.execute {
            for (r in rows) {
                d.saveSuite(r.suite, r.tasks, r.issues, r.inventory)
            }
        }
    }

    /** Reads the old JSON format. Only used once, to move data into Room. */
    private fun parseSuites(json: String): List<Suite> {
        val result = mutableListOf<Suite>()
        val array = JSONArray(json)
        for (i in 0 until array.length()) {
            val s = array.getJSONObject(i)
            val tasksArray = s.getJSONArray("tasks")
            val tasks = mutableListOf<HousekeepingTask>()
            for (j in 0 until tasksArray.length()) {
                val t = tasksArray.getJSONObject(j)
                tasks.add(
                    HousekeepingTask(
                        id = t.getString("id"),
                        title = t.getString("title"),
                        isCompleted = t.optBoolean("done", false),
                        photoUri = if (t.has("photo")) t.getString("photo") else null
                    )
                )
            }
            val issues = mutableListOf<Issue>()
            val issuesArray = s.optJSONArray("issues")
            if (issuesArray != null) {
                for (j in 0 until issuesArray.length()) {
                    val o = issuesArray.getJSONObject(j)
                    issues.add(
                        Issue(
                            id = o.getString("id"),
                            category = o.getString("category"),
                            severity = o.getString("severity"),
                            description = o.getString("description"),
                            createdAt = o.optLong("createdAt", 0L),
                            isResolved = o.optBoolean("resolved", false)
                        )
                    )
                }
            }

            // Suites saved before inventory existed get the default list.
            val inventory = mutableListOf<InventoryItem>()
            val inventoryArray = s.optJSONArray("inventory")
            if (inventoryArray != null) {
                for (j in 0 until inventoryArray.length()) {
                    val o = inventoryArray.getJSONObject(j)
                    inventory.add(
                        InventoryItem(
                            name = o.getString("name"),
                            expected = o.getInt("expected"),
                            counted = o.getInt("counted")
                        )
                    )
                }
            } else {
                inventory.addAll(defaultInventory())
            }

            val priority = try {
                Priority.valueOf(s.optString("priority", Priority.NORMAL.name))
            } catch (e: IllegalArgumentException) {
                Priority.NORMAL
            }
            result.add(
                Suite(
                    id = s.getString("id"),
                    name = s.getString("name"),
                    address = s.getString("address"),
                    isCompleted = s.optBoolean("completed", false),
                    tasks = tasks,
                    priority = priority,
                    completedAt = if (s.has("completedAt")) s.getLong("completedAt") else null,
                    isApproved = s.optBoolean("approved", false),
                    returnNote = if (s.has("returnNote")) s.getString("returnNote") else null,
                    assignedTo = s.optString("assignedTo", ""),
                    managerNote = s.optString("managerNote", ""),
                    housekeeperNote = s.optString("housekeeperNote", ""),
                    issues = issues,
                    inventory = inventory,
                    scheduledDate = if (s.has("scheduledDate")) s.getString("scheduledDate") else null
                )
            )
        }
        return result
    }

    /** Standard cleaning checklist for the demo suites. */
    private fun defaultTasks(prefix: String): MutableList<HousekeepingTask> = mutableListOf(
        HousekeepingTask("${prefix}_1", "Strip bed linens and remake with fresh sheets"),
        HousekeepingTask("${prefix}_2", "Disinfect and scrub bathroom & mirrors"),
        HousekeepingTask("${prefix}_3", "Replace used bath towels and washcloths"),
        HousekeepingTask("${prefix}_4", "Vacuum carpets and mop hard surface floors"),
        HousekeepingTask("${prefix}_5", "Dust furniture, TV, and window sills"),
        HousekeepingTask("${prefix}_6", "Empty trash cans and replace liners"),
        HousekeepingTask("${prefix}_7", "Restock toiletries and complimentary items")
    )

    /** Standard supplies every suite should have. Counts start at the expected amount. */
    fun defaultInventory(): MutableList<InventoryItem> = mutableListOf(
        InventoryItem("Bath towels", 4, 4),
        InventoryItem("Hand towels", 2, 2),
        InventoryItem("Bed sheet sets", 2, 2),
        InventoryItem("Toilet paper rolls", 4, 4),
        InventoryItem("Soap bars", 2, 2),
        InventoryItem("Shampoo bottles", 2, 2)
    )

    fun formatDate(calendar: Calendar): String {
        val sdf = SimpleDateFormat("yyyy-MM-dd", Locale.US)
        return sdf.format(calendar.time)
    }

    /** The 3 demo suites shown on the very first run, with 3 different dates. */
    private fun seedSuites(): List<Suite> {
        val today = Calendar.getInstance()
        val tomorrow = Calendar.getInstance().apply { add(Calendar.DAY_OF_MONTH, 1) }
        val dayAfter = Calendar.getInstance().apply { add(Calendar.DAY_OF_MONTH, 2) }

        return listOf(
            Suite(
                id = "suite_1",
                name = "Suite 1",
                address = "101 Ocean Drive, Suite 1",
                tasks = defaultTasks("1"),
                priority = Priority.URGENT,
                managerNote = "Guest arrives at 3 pm. Extra crib needed.",
                inventory = defaultInventory(),
                scheduledDate = formatDate(today)
            ),
            Suite(
                id = "suite_2",
                name = "Suite 2",
                address = "204 Sunset Blvd, Suite 2",
                tasks = defaultTasks("2"),
                priority = Priority.NORMAL,
                inventory = defaultInventory(),
                scheduledDate = formatDate(tomorrow)
            ),
            Suite(
                id = "suite_3",
                name = "Suite 3",
                address = "37 Harbour Street, Suite 3",
                tasks = defaultTasks("3"),
                priority = Priority.HIGH,
                inventory = defaultInventory(),
                scheduledDate = formatDate(dayAfter)
            )
        )
    }

    /** Updates the scheduled date for a suite and saves it. */
    fun updateSuiteDate(id: String, date: String?) {
        val suite = getSuiteById(id)
        suite?.let {
            it.scheduledDate = date
        }
        save()
    }

    /** Gets all suites scheduled on a specific date (yyyy-MM-dd). */
    fun getSuitesByDate(date: String): List<Suite> {
        return suites.filter { it.scheduledDate == date }
    }

    /** Returns a map of date strings (yyyy-MM-dd) to number of suites scheduled on that date. */
    fun getDatesWithSuites(): Map<String, Int> {
        val map = mutableMapOf<String, Int>()
        for (s in suites) {
            val d = s.scheduledDate
            if (!d.isNullOrBlank()) {
                map[d] = (map[d] ?: 0) + 1
            }
        }
        return map
    }

    /** Assigned suites, most urgent first. */
    fun getAssignedSuites(): List<Suite> {
        return suites.filter { !it.isCompleted }.sortedByDescending { it.priority.ordinal }
    }

    /** Submitted and ready suites, most recent first. */
    fun getCompletedSuites(): List<Suite> {
        return suites.filter { it.isCompleted }.sortedByDescending { it.completedAt ?: 0L }
    }

    /** Submitted by the housekeeper, waiting for a manager inspection. Most urgent first. */
    fun getSubmittedSuites(): List<Suite> {
        return suites.filter { it.isAwaitingInspection }.sortedByDescending { it.priority.ordinal }
    }

    /** Approved by a manager: Ready for Arrival. */
    fun getReadySuites(): List<Suite> {
        return suites.filter { it.isCompleted && it.isApproved }
            .sortedByDescending { it.completedAt ?: 0L }
    }

    /** Every suite, in no particular order. */
    fun getAllSuites(): List<Suite> = suites.toList()

    /** True once the old JSON data was copied into Room */
    fun isMovedToRoom(): Boolean = prefs?.getBoolean(KEY_MOVED_TO_ROOM, false) ?: false

    /** One suite by its id, or null if it doesn't exist. */
    fun getSuiteById(id: String): Suite? {
        return suites.find { it.id == id }
    }

    /** Adds a new suite and saves it. */
    fun addSuite(suite: Suite) {
        suites.add(suite)
        save()
    }

    /** Deletes a suite from memory and from Room. */
    fun deleteSuite(id: String) {
        suites.removeAll { it.id == id }
        val d = dao ?: return
        // Its tasks, issues and inventory are deleted too (CASCADE)
        dbExecutor.execute { d.deleteSuite(id) }
    }

    /** Housekeeper submits the finished checklist for inspection. */
    fun markSuiteCompleted(id: String) {
        val suite = getSuiteById(id)
        suite?.let {
            it.isCompleted = true
            it.isApproved = false
            it.returnNote = null
            it.completedAt = System.currentTimeMillis()
            it.tasks.forEach { task -> task.isCompleted = true }
        }
        save()
    }

    /** Manager approves the inspection: the suite becomes Ready for Arrival. */
    fun approveSuite(id: String) {
        val suite = getSuiteById(id)
        suite?.let {
            it.isCompleted = true
            it.isApproved = true
            it.returnNote = null
            it.completedAt = System.currentTimeMillis()
        }
        save()
    }

    /** Manager sends submitted work back to the housekeeper with a reason. */
    fun returnSuite(id: String, note: String) {
        val suite = getSuiteById(id)
        suite?.let {
            it.isCompleted = false
            it.isApproved = false
            it.returnNote = note
            it.completedAt = null
        }
        save()
    }

    /** Manager cancels readiness: the suite goes back to the assigned list. Task ticks are kept. */
    fun reopenSuite(id: String) {
        val suite = getSuiteById(id)
        suite?.let {
            it.isCompleted = false
            it.isApproved = false
            it.completedAt = null
        }
        save()
    }
}
