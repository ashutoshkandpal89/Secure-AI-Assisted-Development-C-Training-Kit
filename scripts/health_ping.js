#!/usr/bin/env node
/**
 * SecureNotes — Health Ping Script
 * ==================================
 * Pings the /health endpoint and reports status.
 * Used in integration testing and post-deploy verification.
 *
 * Usage:
 *   npm install node-fetch
 *   node scripts/health_ping.js --url http://localhost:5000
 *   node scripts/health_ping.js --url https://securenotes-app.azurewebsites.net
 *
 * Session 5 context:
 *   This script demonstrates SAFE JavaScript patterns.
 *   Anti-pattern examples are commented below for reference.
 */

import { parseArgs } from "node:util";
import { setTimeout as sleep } from "node:timers/promises";

// ── Parse arguments safely ────────────────────────────────────
const { values } = parseArgs({
  options: {
    url:     { type: "string",  short: "u", default: "http://localhost:5000" },
    retries: { type: "string",  short: "r", default: "3" },
    delay:   { type: "string",  short: "d", default: "2000" },
    verbose: { type: "boolean", short: "v", default: false },
  },
});

const BASE_URL = values.url;
const RETRIES  = parseInt(values.retries, 10);
const DELAY_MS = parseInt(values.delay,   10);

// ── Health check function ─────────────────────────────────────
async function checkHealth(attempt) {
  const url = `${BASE_URL}/health`;

  if (values.verbose) {
    console.log(`[Attempt ${attempt}] GET ${url}`);
  }

  // Safe: using fetch with explicit timeout — no eval(), no innerHTML
  const controller = new AbortController();
  const timeout    = setTimeout(() => controller.abort(), 10_000);

  try {
    const response = await fetch(url, {
      method: "GET",
      signal: controller.signal,
      headers: { "Accept": "application/json" },
    });

    clearTimeout(timeout);

    if (!response.ok) {
      throw new Error(`HTTP ${response.status} ${response.statusText}`);
    }

    // Safe: parse JSON — never eval(responseText)
    const body = await response.json();
    return { success: true, status: response.status, body };

  } catch (err) {
    clearTimeout(timeout);
    return { success: false, error: err.message };
  }
}

// ── Main ──────────────────────────────────────────────────────
async function main() {
  console.log(`\nSecureNotes Health Ping`);
  console.log(`Target: ${BASE_URL}`);
  console.log(`─`.repeat(40));

  for (let attempt = 1; attempt <= RETRIES; attempt++) {
    const result = await checkHealth(attempt);

    if (result.success) {
      console.log(`✓ Healthy  [HTTP ${result.status}]  ${JSON.stringify(result.body)}`);
      process.exit(0);
    }

    console.log(`✗ Attempt ${attempt}/${RETRIES} failed: ${result.error}`);

    if (attempt < RETRIES) {
      console.log(`  Retrying in ${DELAY_MS}ms...`);
      await sleep(DELAY_MS);
    }
  }

  console.log(`\n✗ All ${RETRIES} attempts failed. App is not healthy.`);
  process.exit(1);
}

main().catch((err) => {
  // Safe: log error message, not full stack trace, to stdout
  console.error(`Fatal error: ${err.message}`);
  process.exit(1);
});


// ── Anti-pattern examples (DO NOT USE) ───────────────────────
//
// BAD 1: eval() on response data
// const data = eval(responseText);  // arbitrary code execution!
//
// BAD 2: innerHTML with external data
// document.getElementById('status').innerHTML = responseText;  // XSS!
//
// BAD 3: Storing JWT in localStorage
// localStorage.setItem('token', jwt);  // stolen by any XSS attack
//
// BAD 4: Disabling TLS verification (not possible in fetch, but in node:https)
// https.get(url, { rejectUnauthorized: false }, ...);  // MITM attack possible
// ─────────────────────────────────────────────────────────────
