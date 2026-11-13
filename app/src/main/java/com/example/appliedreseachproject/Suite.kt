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
    val assignedTo: String = ""
) {
    val completedTaskCount: Int
        get() = tasks.count { it.isCompleted }

    val progressPercent: Int
        get() = if (tasks.isEmpty()) 0 else completedTaskCount * 100 / tasks.size

    val isAwaitingInspection: Boolean
        get() = isCompleted && !isApproved
}
