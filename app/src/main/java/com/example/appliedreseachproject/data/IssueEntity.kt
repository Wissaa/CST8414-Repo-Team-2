package com.example.appliedreseachproject.data

import androidx.room.Entity
import androidx.room.ForeignKey
import androidx.room.Index

/** One reported problem (damage, maintenance, missing item). Belongs to one suite. */
@Entity(
    tableName = "issues",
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
data class IssueEntity(
    val suiteId: String,
    val id: String,
    val category: String,
    val severity: String,
    val description: String,
    val createdAt: Long,
    val isResolved: Boolean
)