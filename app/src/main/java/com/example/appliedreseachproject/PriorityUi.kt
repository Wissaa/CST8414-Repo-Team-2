package com.example.appliedreseachproject

import android.content.res.ColorStateList
import android.widget.TextView
import androidx.core.content.ContextCompat

/** Styles a TextView as a priority chip (label + colours). */
object PriorityUi {

    fun bind(chip: TextView, priority: Priority) {
        val context = chip.context
        val labelRes: Int
        val bgRes: Int
        val textRes: Int
        when (priority) {
            Priority.URGENT -> {
                labelRes = R.string.priority_urgent
                bgRes = R.color.priority_urgent_bg
                textRes = R.color.priority_urgent_text
            }
            Priority.HIGH -> {
                labelRes = R.string.priority_high
                bgRes = R.color.priority_high_bg
                textRes = R.color.priority_high_text
            }
            Priority.NORMAL -> {
                labelRes = R.string.priority_normal
                bgRes = R.color.priority_normal_bg
                textRes = R.color.priority_normal_text
            }
        }
        chip.text = context.getString(labelRes)
        chip.setTextColor(ContextCompat.getColor(context, textRes))
        chip.backgroundTintList = ColorStateList.valueOf(ContextCompat.getColor(context, bgRes))
    }
}
