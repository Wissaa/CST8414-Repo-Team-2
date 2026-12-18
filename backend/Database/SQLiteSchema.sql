-- Schema for the Room-compatible backend. Do not use the old SQLite file.
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS suites (
    id              TEXT  NOT NULL,
    name            TEXT NOT NULL,
    address         TEXT NOT NULL,
    isCompleted     INTEGER      NOT NULL DEFAULT 0,
    priority        TEXT  NOT NULL,
    completedAt     INTEGER       NULL,      -- time in milliseconds
    isApproved      INTEGER      NOT NULL DEFAULT 0,
    returnNote      TEXT         NULL,
    assignedTo      TEXT NOT NULL,
    managerNote     TEXT         NOT NULL,
    housekeeperNote TEXT         NOT NULL,
    scheduledDate   TEXT         NULL,
    updatedAt       INTEGER       NOT NULL,  -- last change, used for sync
    PRIMARY KEY (id)
);

-- Checklist tasks, each one belongs to a suite
CREATE TABLE IF NOT EXISTS tasks (
    suiteId     TEXT  NOT NULL,
    id          TEXT  NOT NULL,
    title       TEXT NOT NULL,
    isCompleted INTEGER      NOT NULL DEFAULT 0,
    photoUri    TEXT         NULL,
    position    INTEGER          NOT NULL,
    PRIMARY KEY (suiteId, id),
    FOREIGN KEY (suiteId) REFERENCES suites(id) ON DELETE CASCADE
);

-- Reported problems (damage, maintenance, missing item)
CREATE TABLE IF NOT EXISTS issues (
    suiteId     TEXT  NOT NULL,
    id          TEXT  NOT NULL,
    category    TEXT  NOT NULL,
    severity    TEXT  NOT NULL,
    description TEXT         NOT NULL,
    createdAt   INTEGER       NOT NULL,      -- time in milliseconds
    isResolved  INTEGER      NOT NULL DEFAULT 0,
    PRIMARY KEY (suiteId, id),
    FOREIGN KEY (suiteId) REFERENCES suites(id) ON DELETE CASCADE
);

-- Inventory count for each suite
CREATE TABLE IF NOT EXISTS inventory_items (
    suiteId  TEXT  NOT NULL,
    name     TEXT NOT NULL,
    expected INTEGER          NOT NULL,
    counted  INTEGER          NOT NULL,
    position INTEGER          NOT NULL,
    PRIMARY KEY (suiteId, name),
    FOREIGN KEY (suiteId) REFERENCES suites(id) ON DELETE CASCADE
);

