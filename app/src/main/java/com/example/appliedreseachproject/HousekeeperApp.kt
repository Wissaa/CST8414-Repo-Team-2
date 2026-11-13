package com.example.appliedreseachproject

import android.app.Application

class HousekeeperApp : Application() {
    override fun onCreate() {
        super.onCreate()
        SuiteRepository.init(this)
    }
}
