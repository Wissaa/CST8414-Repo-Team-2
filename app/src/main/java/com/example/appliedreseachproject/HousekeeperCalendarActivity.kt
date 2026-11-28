package com.example.appliedreseachproject

import android.content.Intent
import android.graphics.Typeface
import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.FrameLayout
import android.widget.ImageButton
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.GridLayoutManager
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.google.android.material.button.MaterialButton
import java.text.SimpleDateFormat
import java.util.Calendar
import java.util.Locale

class HousekeeperCalendarActivity : AppCompatActivity() {

    private lateinit var tvMonthTitle: TextView
    private lateinit var rvCalendarGrid: RecyclerView
    private lateinit var tvSelectedDateTitle: TextView
    private lateinit var tvSelectedDateCount: TextView
    private lateinit var tvDayEmptyState: TextView
    private lateinit var rvDaySuites: RecyclerView

    private val calendar: Calendar = Calendar.getInstance()
    private val sdfMonth = SimpleDateFormat("MMMM yyyy", Locale.US)
    private val sdfDateKey = SimpleDateFormat("yyyy-MM-dd", Locale.US)
    private val sdfDisplayDate = SimpleDateFormat("EEEE, MMMM d, yyyy", Locale.US)

    private var selectedDateStr: String = sdfDateKey.format(Calendar.getInstance().time)

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_housekeeper_calendar)

        findViewById<ImageButton>(R.id.btnBack).setOnClickListener { finish() }

        tvMonthTitle = findViewById(R.id.tvMonthTitle)
        rvCalendarGrid = findViewById(R.id.rvCalendarGrid)
        tvSelectedDateTitle = findViewById(R.id.tvSelectedDateTitle)
        tvSelectedDateCount = findViewById(R.id.tvSelectedDateCount)
        tvDayEmptyState = findViewById(R.id.tvDayEmptyState)
        rvDaySuites = findViewById(R.id.rvDaySuites)

        val btnPrevMonth = findViewById<ImageButton>(R.id.btnPrevMonth)
        val btnNextMonth = findViewById<ImageButton>(R.id.btnNextMonth)
        val btnToday = findViewById<MaterialButton>(R.id.btnToday)

        rvCalendarGrid.layoutManager = GridLayoutManager(this, 7)
        rvDaySuites.layoutManager = LinearLayoutManager(this)

        btnPrevMonth.setOnClickListener {
            calendar.add(Calendar.MONTH, -1)
            renderCalendar()
        }

        btnNextMonth.setOnClickListener {
            calendar.add(Calendar.MONTH, 1)
            renderCalendar()
        }

        btnToday.setOnClickListener {
            calendar.time = Calendar.getInstance().time
            selectedDateStr = sdfDateKey.format(calendar.time)
            renderCalendar()
            renderDaySuites()
        }
    }

    override fun onResume() {
        super.onResume()
        renderCalendar()
        renderDaySuites()
    }

    private fun renderCalendar() {
        tvMonthTitle.text = sdfMonth.format(calendar.time)

        val datesWithSuites = SuiteRepository.getDatesWithSuites()

        val monthCal = calendar.clone() as Calendar
        monthCal.set(Calendar.DAY_OF_MONTH, 1)

        val firstDayOfWeek = monthCal.get(Calendar.DAY_OF_WEEK) - 1 // 0-based offset (Sun=0)
        val daysInMonth = monthCal.getActualMaximum(Calendar.DAY_OF_MONTH)

        val cells = mutableListOf<CalendarDayCell>()

        // Empty cells before start of month
        for (i in 0 until firstDayOfWeek) {
            cells.add(CalendarDayCell(dayNumber = null, dateStr = null, isCurrentMonth = false))
        }

        // Days of the month
        val tempCal = monthCal.clone() as Calendar
        for (day in 1..daysInMonth) {
            tempCal.set(Calendar.DAY_OF_MONTH, day)
            val dateStr = sdfDateKey.format(tempCal.time)
            val suiteCount = datesWithSuites[dateStr] ?: 0
            val isSelected = (dateStr == selectedDateStr)

            cells.add(
                CalendarDayCell(
                    dayNumber = day,
                    dateStr = dateStr,
                    isCurrentMonth = true,
                    hasSuites = suiteCount > 0,
                    suiteCount = suiteCount,
                    isSelected = isSelected
                )
            )
        }

        rvCalendarGrid.adapter = CalendarGridAdapter(cells) { dateStr ->
            selectedDateStr = dateStr
            renderCalendar()
            renderDaySuites()
        }
    }

    private fun renderDaySuites() {
        val suitesForDate = SuiteRepository.getSuitesByDate(selectedDateStr)

        // Format selected date for display title
        val dateTitle = try {
            val parsedDate = sdfDateKey.parse(selectedDateStr)
            val todayStr = sdfDateKey.format(Calendar.getInstance().time)
            if (selectedDateStr == todayStr) {
                getString(R.string.title_suites_today)
            } else if (parsedDate != null) {
                sdfDisplayDate.format(parsedDate)
            } else {
                selectedDateStr
            }
        } catch (e: Exception) {
            selectedDateStr
        }

        tvSelectedDateTitle.text = dateTitle
        tvSelectedDateCount.text = getString(R.string.label_results_count, suitesForDate.size)

        if (suitesForDate.isEmpty()) {
            tvDayEmptyState.visibility = View.VISIBLE
            rvDaySuites.visibility = View.GONE
        } else {
            tvDayEmptyState.visibility = View.GONE
            rvDaySuites.visibility = View.VISIBLE

            rvDaySuites.adapter = SuiteAdapter(
                suites = suitesForDate,
                isCompletedView = false
            ) { suite ->
                val intent = Intent(this, SuiteTasksActivity::class.java).apply {
                    putExtra(SuiteTasksActivity.EXTRA_SUITE_ID, suite.id)
                }
                startActivity(intent)
            }
        }
    }

    data class CalendarDayCell(
        val dayNumber: Int?,
        val dateStr: String?,
        val isCurrentMonth: Boolean,
        val hasSuites: Boolean = false,
        val suiteCount: Int = 0,
        val isSelected: Boolean = false
    )

    private class CalendarGridAdapter(
        private val cells: List<CalendarDayCell>,
        private val onDateClick: (String) -> Unit
    ) : RecyclerView.Adapter<CalendarGridAdapter.ViewHolder>() {

        class ViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
            val cellContainer: FrameLayout = itemView.findViewById(R.id.cellContainer)
            val vDayBackground: View = itemView.findViewById(R.id.vDayBackground)
            val tvDayNumber: TextView = itemView.findViewById(R.id.tvDayNumber)
            val tvSuiteBadge: TextView = itemView.findViewById(R.id.tvSuiteBadge)
        }

        override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): ViewHolder {
            val view = LayoutInflater.from(parent.context)
                .inflate(R.layout.item_calendar_day, parent, false)
            return ViewHolder(view)
        }

        override fun onBindViewHolder(holder: ViewHolder, position: Int) {
            val cell = cells[position]
            val context = holder.itemView.context

            if (cell.dayNumber == null || !cell.isCurrentMonth) {
                holder.tvDayNumber.text = ""
                holder.tvSuiteBadge.visibility = View.GONE
                holder.vDayBackground.background = null
                holder.cellContainer.isClickable = false
                holder.cellContainer.setOnClickListener(null)
                return
            }

            holder.tvDayNumber.text = cell.dayNumber.toString()

            // Highlight days with scheduled suites
            if (cell.hasSuites) {
                holder.vDayBackground.background = ContextCompat.getDrawable(context, R.drawable.bg_calendar_day_highlight)
                holder.tvDayNumber.setTextColor(ContextCompat.getColor(context, R.color.brand_primary_dark))
                holder.tvDayNumber.setTypeface(null, Typeface.BOLD)
                holder.tvSuiteBadge.visibility = View.VISIBLE
                holder.tvSuiteBadge.text = cell.suiteCount.toString()
            } else {
                holder.vDayBackground.background = null
                holder.tvDayNumber.setTextColor(ContextCompat.getColor(context, R.color.text_header))
                holder.tvDayNumber.setTypeface(null, Typeface.NORMAL)
                holder.tvSuiteBadge.visibility = View.GONE
            }

            // Selection outline
            if (cell.isSelected) {
                if (!cell.hasSuites) {
                    holder.vDayBackground.background = ContextCompat.getDrawable(context, R.drawable.bg_calendar_day_selected)
                } else {
                    // Combine selection with highlight by using selected border
                    holder.vDayBackground.background = ContextCompat.getDrawable(context, R.drawable.bg_calendar_day_selected)
                }
            }

            holder.cellContainer.isClickable = true
            holder.cellContainer.setOnClickListener {
                cell.dateStr?.let { dateStr -> onDateClick(dateStr) }
            }
        }

        override fun getItemCount(): Int = cells.size
    }
}
