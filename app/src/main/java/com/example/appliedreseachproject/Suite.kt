package com.example.appliedreseachproject

enum class Priority {
    NORMAL, HIGH, URGENT
}

/**
 * Lifecycle of a suite:
 *  - assigned:  isCompleted = false (being cleaned by the housekeeper)
 *  - submitted: isCompleted = true, isApproved = false (waiting for a manager inspection)
 *  - ready:     isCompleted = true, isApproved = true (Ready for Arrival)
 * A manager can return submitted work, which makes it assigned again with a [returnNote].
 */
/** A problem the housekeeper found in a suite (damage, maintenance, missing item). */
data class Issue(
    val id: String,
    val category: String,
    val severity: String,
    val description: String,
    val createdAt: Long,
    var isResolved: Boolean = false
)

/** One line of the inventory count. A count below [expected] is a supply request. */
data class InventoryItem(
    val name: String,
    val expected: Int,
    var counted: Int
)

data class Suite(
    val id: String,
    val name: String,
    val address: String,
    var isCompleted: Boolean = false,
    val tasks: MutableList<HousekeepingTask> = mutableListOf(),
    val priority: Priority = Priority.NORMAL,
    var completedAt: Long? = null,
    var isApproved: Boolean = false,
    var returnNote: String? = null,
    val assignedTo: String = "",
    val managerNote: String = "",
    var housekeeperNote: String = "",
    val issues: MutableList<Issue> = mutableListOf(),
    val inventory: MutableList<InventoryItem> = mutableListOf(),
    var scheduledDate: String? = null
) {
    val openIssueCount: Int
        get() = issues.count { !it.isResolved }

    val lowItemCount: Int
        get() = inventory.count { it.counted < it.expected }

    val completedTaskCount: Int
        get() = tasks.count { it.isCompleted }

    val progressPercent: Int
        get() = if (tasks.isEmpty()) 0 else completedTaskCount * 100 / tasks.size

    val isAwaitingInspection: Boolean
        get() = isCompleted && !isApproved
}
