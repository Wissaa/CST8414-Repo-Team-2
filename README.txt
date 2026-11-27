CST8414-Repo-Team-2: Mobile Inspections App

An Android app that moves a hotel suite from guest departure to Ready for Arrival. Housekeepers clean and report, managers inspect and approve, and every role sees only the work it needs.

Status: demo build. Data is stored on the device, and login uses demo accounts. A backend (ASP.NET Core + SQL Server) and offline sync are planned. See Roadmap.

Features
Cleaning checklist with a photo for each task, plus saving progress
Inventory counts. Anything below the expected amount becomes a supply request.
Problem reports (damage, maintenance, missing item) with a category and severity
Inspection: submitted suites go to a review queue, where they are approved as Ready for Arrival or returned for correction with a note
Readiness rule: a suite can't be approved while a problem is still open
Six roles with permission checks on every screen
Admin tools: Templates, Accounts and Diagnostics (in progress)
Roles

Based on our Role and Scope Matrix.

Role	What they can do in the app
Housekeeper	See assigned suites, fill the checklist and inventory, take photos, report problems
Guest Service Manager	Review inspections, approve or return work, manage supplies, reopen ready suites
Guest Experience Manager	Resolve reported problems (cases)
Operations Manager	Add and assign suites, delete jobs, see open cases
Leadership	View suites and results, read-only
Administrator	Admin tools (templates, accounts, diagnostics). No guest or suite data.

Roles and permissions are defined in one place: Roles.kt. Screens never check a role name. They ask SessionManager.can(context, Permission.X).

Demo accounts

Use any password with 4 or more characters.

Email	Role
housekeeper@demo.com	Housekeeper
gsm@demo.com	Guest Service Manager
gem@demo.com	Guest Experience Manager
ops@demo.com	Operations Manager
leader@demo.com	Leadership
admin@demo.com	Administrator

Suggested demo flow:

housekeeper@: open a suite, tick the tasks, report a problem, then submit it for inspection
gsm@: open the review queue. Approval is blocked because a problem is open.
gem@: open cases and mark the problem resolved
gsm@: approve. The suite is now Ready for Arrival.
leader@: browse everything with no edit buttons
Getting started

Requirements

Android Studio (recent version, with Android Gradle Plugin 9.x support)
An emulator or phone running Android 7.0 (API 24) or newer

Run the app

Clone the repo:
bash
git clone https://github.com/Wissaa/CST8414-Repo-Team-2.git
Open the folder in Android Studio and wait for the Gradle sync to finish.
Pick a device and press Run ▶.
Tech stack
	
Language	Kotlin
UI	Android Views (XML layouts), Material Components
Storage (current)	SharedPreferences (JSON)
Storage (planned)	Room (SQLite) for offline drafts
Sync (planned)	WorkManager
Backend (planned)	ASP.NET Core API + SQL Server
Min / target SDK	24 / 37
Project structure
app/src/main/java/com/example/appliedreseachproject/
├── LoginActivity.kt           Login with demo accounts
├── MainActivity.kt            Home screen, cards depend on permissions
├── AssignedSuitesActivity.kt  Assigned / in-progress suites
├── CompletedSuitesActivity.kt Submitted, review queue and ready suites
├── SuiteTasksActivity.kt      Checklist, photos, approve / return
├── CasesActivity.kt           Problems and supply requests
├── InventoryActivity.kt       Inventory counts for a suite
├── AddSuiteActivity.kt        Create a suite and its tasks
├── AdminActivity.kt           Admin tools
├── Roles.kt                   Roles and permissions
├── DemoAccounts.kt            Demo email → role
├── SessionManager.kt          Logged-in user, role, last sync
├── SuiteRepository.kt         All suite data (load / save)
└── Suite.kt, HousekeepingTask.kt  Data model
