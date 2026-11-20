package com.example.appliedreseachproject

import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.TextView
import androidx.core.content.ContextCompat
import androidx.recyclerview.widget.RecyclerView
import com.google.android.material.progressindicator.LinearProgressIndicator
import java.text.DateFormat
import java.util.Date

class SuiteAdapter(
    private val suites: List<Suite>,
    private val isCompletedView: Boolean = false,
    private val onReopenClick: ((Suite) -> Unit)? = null,
    private val onSuiteLongClick: ((Suite) -> Unit)? = null,
    private val onSuiteClick: (Suite) -> Unit
) : RecyclerView.Adapter<SuiteAdapter.SuiteViewHolder>() {

    class SuiteViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
        val tvSuiteName: TextView = itemView.findViewById(R.id.tvSuiteName)
        val tvSuiteAddress: TextView = itemView.findViewById(R.id.tvSuiteAddress)
        val tvPriority: TextView = itemView.findViewById(R.id.tvPriority)
        val tvSuiteProgress: TextView = itemView.findViewById(R.id.tvSuiteProgress)
        val progressSuite: LinearProgressIndicator = itemView.findViewById(R.id.progressSuite)
        val btnReopen: TextView = itemView.findViewById(R.id.btnReopen)
        val tvSuiteNote: TextView = itemView.findViewById(R.id.tvSuiteNote)
    }

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): SuiteViewHolder {
        val view = LayoutInflater.from(parent.context)
            .inflate(R.layout.item_suite_card, parent, false)
        return SuiteViewHolder(view)
    }

    override fun onBindViewHolder(holder: SuiteViewHolder, position: Int) {
        val suite = suites[position]
        val context = holder.itemView.context
        val completed = isCompletedView || suite.isCompleted

        holder.tvSuiteName.text = suite.name
        holder.tvSuiteAddress.text = if (suite.assignedTo.isBlank()) {
            suite.address
        } else {
            suite.address + " · " + context.getString(R.string.label_assigned_to, suite.assignedTo)
        }
        holder.tvSuiteNote.visibility =
            if (!completed && suite.returnNote != null) View.VISIBLE else View.GONE
        PriorityUi.bind(holder.tvPriority, suite.priority)

        holder.progressSuite.progress = if (completed) 100 else suite.progressPercent
        holder.progressSuite.setIndicatorColor(
            ContextCompat.getColor(
                context,
                when {
                    completed && suite.isApproved -> R.color.success_green
                    completed -> R.color.warning_amber
                    else -> R.color.brand_primary
                }
            )
        )

        val completedAt = suite.completedAt
        holder.tvSuiteProgress.text = if (completed && completedAt != null) {
            val formatted = DateFormat.getDateTimeInstance(DateFormat.MEDIUM, DateFormat.SHORT)
                .format(Date(completedAt))
            context.getString(
                if (suite.isApproved) R.string.status_ready_at else R.string.status_submitted_at,
                formatted
            )
        } else if (completed) {
            context.getString(R.string.status_awaiting_inspection)
        } else {
            context.getString(
                R.string.label_tasks_fraction,
                suite.completedTaskCount,
                suite.tasks.size
            )
        }

        if (completed && onReopenClick != null) {
            holder.btnReopen.visibility = View.VISIBLE
            holder.btnReopen.setOnClickListener { onReopenClick.invoke(suite) }
        } else {
            holder.btnReopen.visibility = View.GONE
            holder.btnReopen.setOnClickListener(null)
        }

        holder.itemView.setOnClickListener { onSuiteClick(suite) }

        if (onSuiteLongClick != null) {
            holder.itemView.setOnLongClickListener {
                onSuiteLongClick.invoke(suite)
                true
            }
        } else {
            holder.itemView.setOnLongClickListener(null)
        }
    }

    override fun getItemCount(): Int = suites.size
}
