package com.example.appliedreseachproject.data

import android.content.Context
import androidx.room.Database
import androidx.room.Room
import androidx.room.RoomDatabase

/** The database file on the phone: housekeeper.db */
@Database(
    entities = [
        SuiteEntity::class,
        TaskEntity::class,
        IssueEntity::class,
        InventoryItemEntity::class
    ],
    version = 2,
    exportSchema = false
)
abstract class AppDatabase : RoomDatabase() {

    abstract fun suiteDao(): SuiteDao

    companion object {
        @Volatile
        private var instance: AppDatabase? = null

        /** Returns the one shared database, creating it the first time. */
        fun get(context: Context): AppDatabase =
            instance ?: synchronized(this) {
                instance ?: Room.databaseBuilder(
                    context.applicationContext,
                    AppDatabase::class.java,
                    "housekeeper.db"
                ).fallbackToDestructiveMigration().build().also { instance = it }
            }
    }
}