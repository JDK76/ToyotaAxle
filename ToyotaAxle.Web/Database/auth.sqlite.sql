-- Add application accounts without changing migrated axle/reference records.
-- Negative IDs are reserved for these accounts so they cannot be confused with legacy audit IDs.
CREATE TABLE IF NOT EXISTS app_users (
	user_id INTEGER PRIMARY KEY CHECK (user_id < 0),
	user_name TEXT NOT NULL COLLATE NOCASE UNIQUE,
	password_hash TEXT NOT NULL,
	failed_login_count INTEGER NOT NULL DEFAULT 0,
	lockout_until_utc TEXT NULL
);
