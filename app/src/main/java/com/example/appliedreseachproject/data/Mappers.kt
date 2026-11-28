package com.example.appliedreseachproject.data

import com.example.appliedreseachproject.HousekeepingTask
import com.example.appliedreseachproject.InventoryItem
import com.example.appliedreseachproject.Issue
import com.example.appliedreseachproject.Priority
import com.example.appliedreseachproject.Suite

// Converts between Suite objects (used by screens) and database rows (used by Room).

// ---------- Suite -> rows (saving) ----------

// Suite -> one row in the suites table
fun Suite.toEntity(syncStatus: String = "PENDING") = SuiteEntity(
    id = id,
    name = name,
    address = address,
    isCompleted = isCompleted,
    priority = priority.name, // save enum as text
    completedAt = completedAt,
    isApproved = isApproved,
    returnNote = returnNote,
    assignedTo = assignedTo,
    managerNote = managerNote,
    housekeeperNote = housekeeperNote,
    scheduledDate = scheduledDate,
    syncStatus = syncStatus, // PENDING until sent to the server
    updatedAt = System.currentTimeMillis() // last time it changed
)

// Tasks -> rows in the tasks table
fun Suite.toTaskEntities() = tasks.mapIndexed { index, task ->
    TaskEntity(
        suiteId = id, // which suite it belongs to
        id = task.id,
        title = task.title,
        isCompleted = task.isCompleted,
        photoUri = task.photoUri,
        position = index // keeps the order
    )
}

// Problems -> rows in the issues table
fun Suite.toIssueEntities() = issues.map { issue ->
    IssueEntity(
        suiteId = id, // which suite it belongs to
        id = issue.id,
        category = issue.category,
        severity = issue.severity,
        description = issue.description,
        createdAt = issue.createdAt,
        isResolved = issue.isResolved
    )
}

// Inventory -> rows in the inventory_items table
fun Suite.toInventoryEntities() = inventory.mapIndexed { index, item ->
    InventoryItemEntity(
        suiteId = id, // which suite it belongs to
        name = item.name,
        expected = item.expected,
        counted = item.counted,
        position = index // keeps the order
    )
}

// ---------- rows -> Suite (loading) ----------

// Rows from the database -> one Suite object
fun SuiteWithDetails.toSuite(): Suite {
    // Text back to enum, NORMAL if something is wrong
    val priority = try {
        Priority.valueOf(suite.priority)
    } catch (e: IllegalArgumentException) {
        Priority.NORMAL
    }

    return Suite(
        id = suite.id,
        name = suite.name,
        address = suite.address,
        isCompleted = suite.isCompleted,
        // Put tasks back in order
        tasks = tasks.sortedBy { it.position }
            .map { HousekeepingTask(it.id, it.title, it.isCompleted, it.photoUri) }
            .toMutableList(),
        priority = priority,
        completedAt = suite.completedAt,
        isApproved = suite.isApproved,
        returnNote = suite.returnNote,
        assignedTo = suite.assignedTo,
        managerNote = suite.managerNote,
        housekeeperNote = suite.housekeeperNote,
        // Oldest problem first
        issues = issues.sortedBy { it.createdAt }
            .map { Issue(it.id, it.category, it.severity, it.description, it.createdAt, it.isResolved) }
            .toMutableList(),
        // Put inventory back in order
        inventory = inventory.sortedBy { it.position }
            .map { InventoryItem(it.name, it.expected, it.counted) }
            .toMutableList(),
        scheduledDate = suite.scheduledDate
    )
}