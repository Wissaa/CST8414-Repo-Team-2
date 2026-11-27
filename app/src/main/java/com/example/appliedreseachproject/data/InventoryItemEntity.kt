package com.example.appliedreseachproject.data

import androidx.room.Entity
import androidx.room.ForeignKey
import androidx.room.Index

/** One inventory line for a suite. A count below expected is a supply request. */
@Entity(
    tableName = "inventory_items",
    primaryKeys = ["suiteId", "name"],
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
data class InventoryItemEntity(
    val suiteId: String,
    val name: String,
    val expected: Int,
    val counted: Int,
    val position: Int
)