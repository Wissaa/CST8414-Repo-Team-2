package com.example.appliedreseachproject.data

import androidx.room.Embedded
import androidx.room.Relation

/** A suite loaded together with its tasks, issues and inventory. Not a table. */
data class SuiteWithDetails(
    @Embedded val suite: SuiteEntity,

    @Relation(parentColumn = "id", entityColumn = "suiteId")
    val tasks: List<TaskEntity>,

    @Relation(parentColumn = "id", entityColumn = "suiteId")
    val issues: List<IssueEntity>,

    @Relation(parentColumn = "id", entityColumn = "suiteId")
    val inventory: List<InventoryItemEntity>
)