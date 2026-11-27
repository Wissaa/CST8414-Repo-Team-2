package com.example.appliedreseachproject

/** Everything a user can be allowed to do in the app. */
enum class Permission {
    // Housekeeper work
    VIEW_OWN_JOBS,
    FILL_CHECKLIST,
    REPORT_PROBLEM,

    // Guest Service Manager
    REVIEW_INSPECTIONS,
    MANAGE_SUPPLIES,
    SET_READY,

    // Guest Experience Manager
    WORK_CASES,

    // Operations Manager
    ASSIGN_JOBS,
    VIEW_EXCEPTIONS,
    APPROVE_OVERRIDES,

    // Leadership
    VIEW_DASHBOARD,

    // Administrator
    MANAGE_ACCOUNTS,
    MANAGE_TEMPLATES,
    VIEW_DIAGNOSTICS
}

/** The six roles from our Role and Scope Matrix, each with its permissions. */
enum class Role(val label: String, val permissions: Set<Permission>) {
    HOUSEKEEPER(
        "Housekeeper",
        setOf(Permission.VIEW_OWN_JOBS, Permission.FILL_CHECKLIST, Permission.REPORT_PROBLEM)
    ),
    GUEST_SERVICE_MANAGER(
        "Guest Service Manager",
        setOf(Permission.REVIEW_INSPECTIONS, Permission.MANAGE_SUPPLIES, Permission.SET_READY)
    ),
    GUEST_EXPERIENCE_MANAGER(
        "Guest Experience Manager",
        setOf(Permission.WORK_CASES)
    ),
    OPERATIONS_MANAGER(
        "Operations Manager",
        setOf(Permission.ASSIGN_JOBS, Permission.VIEW_EXCEPTIONS, Permission.APPROVE_OVERRIDES)
    ),
    LEADERSHIP(
        "Leadership",
        setOf(Permission.VIEW_DASHBOARD)
    ),
    ADMINISTRATOR(
        "Administrator",
        setOf(Permission.MANAGE_ACCOUNTS, Permission.MANAGE_TEMPLATES, Permission.VIEW_DIAGNOSTICS)
    );

    fun can(permission: Permission): Boolean = permission in permissions
}