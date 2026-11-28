package com.example.appliedreseachproject.data

import androidx.room.Entity
import androidx.room.PrimaryKey

/** One row in the "suites" table. Lists (tasks, issues, inventory) get their own tables. */
@Entity(tableName = "suites")
data class SuiteEntity(
    @PrimaryKey val id: String,
    val name: String,
    val address: String,
    val isCompleted: Boolean,
    val priority: String,
    val completedAt: Long?,
    val isApproved: Boolean,
    val returnNote: String?,
    val assignedTo: String,
    val managerNote: String,
    val housekeeperNote: String,
    val scheduledDate: String? = null,
    val syncStatus: String = "PENDING",
    val updatedAt: Long = System.currentTimeMillis()
)