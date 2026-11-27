package com.example.appliedreseachproject

import android.content.Context
import android.content.SharedPreferences
import org.json.JSONArray
import org.json.JSONObject


/**
 * Single source of truth for suites. Data is kept in memory and mirrored to
 * SharedPreferences as JSON, so suites, task progress and photos survive an
 * app restart. When the backend is ready, this is the class to put Room and
 * Retrofit behind.
 */
object SuiteRepository {

    private const val PREFS_NAME = "housekeeper_data"
    private const val KEY_SUITES = "suites_json"

    private var prefs: SharedPreferences? = null
    private val suites = mutableListOf<Suite>()

    init {
        suites.addAll(seedSuites())
    }

    /** Called once from [HousekeeperApp]. Loads saved suites if there are any. */
    fun init(context: Context) {
        if (prefs != null) return
        val p = context.applicationContext.getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE)
        prefs = p
        val json = p.getString(KEY_SUITES, null) ?: return
        try {
            val loaded = parseSuites(json)
            suites.clear()
            suites.addAll(loaded)
        } catch (e: Exception) {
            e.printStackTrace()
        }
    }

    /** Writes the current state to disk. Call after changing a suite or task. */
    fun save() {
        val p = prefs ?: return
        val array = JSONArray()
        for (suite in suites) {
            val tasksArray = JSONArray()
            for (task in suite.tasks) {
                val t = JSONObject()
                t.put("id", task.id)
                t.put("title", task.title)
                t.put("done", task.isCompleted)
                if (task.photoUri != null) t.put("photo", task.photoUri)
                tasksArray.put(t)
            }
            val s = JSONObject()
            s.put("id", suite.id)
            s.put("name", suite.name)
            s.put("address", suite.address)
            s.put("completed", suite.isCompleted)
            s.put("priority", suite.priority.name)
            if (suite.completedAt != null) s.put("completedAt", suite.completedAt)
            s.put("approved", suite.isApproved)
            if (suite.returnNote != null) s.put("returnNote", suite.returnNote)
            s.put("assignedTo", suite.assignedTo)
            s.put("managerNote", suite.managerNote)
            s.put("housekeeperNote", suite.housekeeperNote)

            val issuesArray = JSONArray()
            for (issue in suite.issues) {
                val o = JSONObject()
                o.put("id", issue.id)
                o.put("category", issue.category)
                o.put("severity", issue.severity)
                o.put("description", issue.description)
                o.put("createdAt", issue.createdAt)
                o.put("resolved", issue.isResolved)
                issuesArray.put(o)
            }
            s.put("issues", issuesArray)

            val inventoryArray = JSONArray()
            for (item in suite.inventory) {
                val o = JSONObject()
                o.put("name", item.name)
                o.put("expected", item.expected)
                o.put("counted", item.counted)
                inventoryArray.put(o)
            }
            s.put("inventory", inventoryArray)
            s.put("tasks", tasksArray)
            array.put(s)
        }
        p.edit().putString(KEY_SUITES, array.toString()).apply()
    }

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
                    inventory = inventory
                )
            )
        }
        return result
    }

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

    private fun seedSuites(): List<Suite> = listOf(
        Suite(
            id = "suite_1",
            name = "Suite 1",
            address = "101 Ocean Drive, Suite 1",
            tasks = defaultTasks("1"),
            priority = Priority.URGENT,
            managerNote = "Guest arrives at 3 pm. Extra crib needed.",
            inventory = defaultInventory()
        ),
        Suite(
            id = "suite_2",
            name = "Suite 2",
            address = "204 Sunset Blvd, Suite 2",
            tasks = defaultTasks("2"),
            priority = Priority.NORMAL,
            inventory = defaultInventory()
        ),
        Suite(
            id = "suite_3",
            name = "Suite 3",
            address = "37 Harbour Street, Suite 3",
            tasks = defaultTasks("3"),
            priority = Priority.HIGH,
            inventory = defaultInventory()
        )
    )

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

    fun getAllSuites(): List<Suite> = suites.toList()

    fun getSuiteById(id: String): Suite? {
        return suites.find { it.id == id }
    }

    fun addSuite(suite: Suite) {
        suites.add(suite)
        save()
    }

    fun deleteSuite(id: String) {
        suites.removeAll { it.id == id }
        save()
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
