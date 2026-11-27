package com.example.appliedreseachproject.data

import androidx.room.Entity
import androidx.room.ForeignKey
import androidx.room.Index

/** One checklist task. Belongs to one suite through suiteId. */
@Entity(
    tableName = "tasks",
    primaryKeys = ["suiteId", "id"],
    foreignKeys = [
        ForeignKey(
            entity = SuiteEntity::class,
            parentColumns = ["id"],
            childColumns = ["suiteId"],
            onDelete = ForeignKey.CASCADE
        )
    ],
    indices = [Index("suiteId")]
)
data class TaskEntity(
    val suiteId: String,
    val id: String,
    val title: String,
    val isCompleted: Boolean,
    val photoUri: String?,
    val position: Int
)