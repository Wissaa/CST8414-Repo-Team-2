package com.example.appliedreseachproject.data

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
import androidx.room.Transaction

/** Every read and write for suites. Must be called off the main thread. */
@Dao
abstract class SuiteDao {

    // ---------- Reading ----------

    @Transaction
    @Query("SELECT * FROM suites")
    abstract fun getAllWithDetails(): List<SuiteWithDetails>

    @Query("SELECT COUNT(*) FROM suites")
    abstract fun count(): Int

    @Query("SELECT * FROM suites WHERE syncStatus != 'SYNCED'")
    abstract fun getUnsynced(): List<SuiteEntity>

    // ---------- Writing ----------

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    abstract fun insertSuite(suite: SuiteEntity)

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    abstract fun insertTasks(tasks: List<TaskEntity>)

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    abstract fun insertIssues(issues: List<IssueEntity>)

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    abstract fun insertInventory(items: List<InventoryItemEntity>)

    @Query("UPDATE suites SET syncStatus = :status WHERE id = :id")
    abstract fun setSyncStatus(id: String, status: String)

    // ---------- Deleting ----------

    @Query("DELETE FROM suites WHERE id = :id")
    abstract fun deleteSuite(id: String)

    @Query("DELETE FROM tasks WHERE suiteId = :suiteId")
    abstract fun deleteTasks(suiteId: String)

    @Query("DELETE FROM issues WHERE suiteId = :suiteId")
    abstract fun deleteIssues(suiteId: String)

    @Query("DELETE FROM inventory_items WHERE suiteId = :suiteId")
    abstract fun deleteInventory(suiteId: String)

    // ---------- Save a whole suite in one go ----------

    /** Saves the suite row and replaces its child rows. All or nothing. */
    @Transaction
    open fun saveSuite(
        suite: SuiteEntity,
        tasks: List<TaskEntity>,
        issues: List<IssueEntity>,
        inventory: List<InventoryItemEntity>
    ) {
        insertSuite(suite)
        deleteTasks(suite.id)
        deleteIssues(suite.id)
        deleteInventory(suite.id)
        insertTasks(tasks)
        insertIssues(issues)
        insertInventory(inventory)
    }
}