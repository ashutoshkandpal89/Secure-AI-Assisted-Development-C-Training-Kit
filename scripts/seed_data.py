#!/usr/bin/env python3
"""
SecureNotes — Seed Data Script
================================
Populates Azure SQL with test notes for workshop use.
Uses azure-identity (Managed Identity / DefaultAzureCredential) — no hardcoded credentials.

Usage:
    pip install azure-identity pyodbc
    python scripts/seed_data.py --server <sql-server> --database SecureNotesDb

Session 5 context:
    This script has been written WITHOUT the dangerous anti-patterns.
    Compare it with the BAD examples below (commented out) to understand the risks.
"""

import argparse
import struct
import pyodbc
from azure.identity import DefaultAzureCredential

# ── Safe: use DefaultAzureCredential (Managed Identity in Azure, dev credentials locally)
def get_connection(server: str, database: str) -> pyodbc.Connection:
    credential   = DefaultAzureCredential()
    token_bytes  = credential.get_token("https://database.windows.net/.default").token.encode("utf-16-le")
    token_struct = struct.pack(f"<I{len(token_bytes)}s", len(token_bytes), token_bytes)

    conn_str = (
        f"Driver={{ODBC Driver 18 for SQL Server}};"
        f"Server={server};"
        f"Database={database};"
        f"Encrypt=yes;"
        f"TrustServerCertificate=no;"
    )
    return pyodbc.connect(conn_str, attrs_before={1256: token_struct})


def seed_notes(conn: pyodbc.Connection) -> None:
    sample_notes = [
        ("user-training-A", "Meeting Notes",      "Discussed Q4 roadmap and security improvements."),
        ("user-training-A", "Ideas",               "Consider adding rate limiting to the API endpoints."),
        ("user-training-B", "Personal Note",       "Remember to rotate the API keys next week."),
        ("user-training-B", "Workshop Reminder",   "Complete AZ-2007 study path by end of month."),
        ("user-training-C", "Security Checklist",  "Run Semgrep, check dependencies, review headers."),
    ]

    cursor = conn.cursor()

    # Safe: parameterised query — never string concatenation
    cursor.execute("""
        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Notes' AND xtype='U')
        CREATE TABLE Notes (
            Id        INT IDENTITY(1,1) PRIMARY KEY,
            Title     NVARCHAR(200)  NOT NULL,
            Body      NVARCHAR(4000) NOT NULL,
            UserId    NVARCHAR(100)  NOT NULL,
            CreatedAt DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
            UpdatedAt DATETIME2      NOT NULL DEFAULT GETUTCDATE()
        )
    """)

    for user_id, title, body in sample_notes:
        # Safe: parameterised INSERT — never f-string or concatenation
        cursor.execute(
            "INSERT INTO Notes (Title, Body, UserId, CreatedAt, UpdatedAt) VALUES (?, ?, ?, GETUTCDATE(), GETUTCDATE())",
            title, body, user_id
        )

    conn.commit()
    print(f"Seeded {len(sample_notes)} notes successfully.")


# ── Anti-pattern examples (DO NOT USE — here for training reference) ────────────
#
# BAD 1: Hardcoded credentials
# conn_str = "Server=prod-sql;Database=NotesDb;User=admin;Password=Sup3rSecret!"
#
# BAD 2: String concatenation in SQL
# cursor.execute(f"INSERT INTO Notes (Title) VALUES ('{title}')")  # SQL injection!
#
# BAD 3: Disabling TLS
# conn_str = "...;TrustServerCertificate=yes;Encrypt=no"  # MITM attack possible
#
# BAD 4: Pickle for data serialisation
# import pickle
# data = pickle.loads(user_supplied_bytes)  # arbitrary code execution!
# ────────────────────────────────────────────────────────────────────────────────


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description="Seed SecureNotes database")
    parser.add_argument("--server",   required=True, help="Azure SQL server name")
    parser.add_argument("--database", default="SecureNotesDb", help="Database name")
    args = parser.parse_args()

    print(f"Connecting to {args.server}/{args.database} via Managed Identity...")
    connection = get_connection(args.server, args.database)
    seed_notes(connection)
    connection.close()
