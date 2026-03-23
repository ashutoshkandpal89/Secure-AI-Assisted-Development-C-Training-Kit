#!/usr/bin/env python3
"""
============================================================
LAB 04 PART B: seed_data_vulnerable.py
============================================================

THIS SCRIPT IS DELIBERATELY INSECURE FOR TRAINING PURPOSES.
It contains multiple OWASP Top 10 vulnerabilities.

YOUR TASK:
1. Try to spot the vulnerabilities yourself first (1 min)
2. Open Copilot Chat
3. Paste this file into Chat
4. Use Prompt B1 from prompts.md
5. Review Copilot's findings — how many did you miss?
6. Use Prompt B2 to generate the fixed version

Vulnerabilities included (SPOILER BELOW):
.
.
.
.
A08 - Insecure Deserialization (pickle.loads)
A03 - Injection (shell=True in subprocess)
A05 - Security Misconfiguration (yaml.load without SafeLoader)
A02 - Cryptographic Failures (requests verify=False)
A02 - Hardcoded Credentials (DB_PASSWORD constant)
A09 - Sensitive Data Logging (logging password in print)
============================================================
"""

import subprocess
import pickle
import base64
import yaml
import requests

# VULNERABILITY A02: Hardcoded credentials — never do this
DB_HOST     = "prod-sql.database.windows.net"
DB_PASSWORD = "Sup3rS3cret2024!"   # <-- hardcoded password
DB_USER     = "dbadmin"            # <-- hardcoded username
API_KEY     = "sk-live-abc123xyz"  # <-- hardcoded API key


def load_config(config_path: str) -> dict:
    """
    VULNERABILITY A05: yaml.load() without SafeLoader allows arbitrary code execution.
    An attacker controls the YAML file → game over.
    Fix: use yaml.safe_load(f) instead.
    """
    with open(config_path) as f:
        return yaml.load(f, Loader=yaml.FullLoader)   # <-- VULNERABLE: should be yaml.safe_load


def deserialize_user_prefs(encoded_data: str) -> dict:
    """
    VULNERABILITY A08: pickle.loads() on untrusted/network data.
    Pickle can instantiate arbitrary Python classes → remote code execution.
    Fix: replace entirely with json.loads().
    """
    raw = base64.b64decode(encoded_data)
    return pickle.loads(raw)    # <-- DANGEROUS: never deserialise untrusted bytes with pickle


def run_db_backup(db_name: str) -> None:
    """
    VULNERABILITY A03: subprocess with shell=True and f-string construction.
    An attacker passes db_name = "notesdb; rm -rf /" → command injection.
    Fix: shell=False with a list of args.
    """
    cmd = f"pg_dump {db_name} > /tmp/backup.sql"
    subprocess.run(cmd, shell=True)   # <-- VULNERABLE: shell=True + f-string = injection


def sync_remote_data(url: str) -> dict:
    """
    VULNERABILITY A02: verify=False disables TLS certificate validation.
    All HTTPS traffic is now trivially interceptable (MITM attack).
    Fix: verify=True (the default) or verify='/path/to/ca-bundle.crt'
    """
    resp = requests.get(url, verify=False)   # <-- disables TLS verification entirely
    resp.raise_for_status()
    return resp.json()


def seed_database(records: list) -> None:
    """Seeds the database with the provided records."""
    print(f"Connecting to {DB_HOST} as {DB_USER} with password {DB_PASSWORD}")   # <-- logs password
    for i, record in enumerate(records):
        print(f"Inserting record {i}: {record}")
    print(f"Done. API key used: {API_KEY}")   # <-- logs API key


if __name__ == "__main__":
    config  = load_config("config.yml")
    records = config.get("seed_records", [])
    seed_database(records)
