#!/usr/bin/env node
/**
 * ============================================================
 * LAB 04 PART B: health_ping_vulnerable.js
 * ============================================================
 *
 * THIS SCRIPT IS DELIBERATELY INSECURE FOR TRAINING PURPOSES.
 * It contains multiple OWASP Top 10 vulnerabilities.
 *
 * YOUR TASK:
 * 1. Try to spot the vulnerabilities yourself first (1 min)
 * 2. Open Copilot Chat
 * 3. Paste this file into Chat
 * 4. Use Prompt B3 from prompts.md
 * 5. Review Copilot's findings — how many did you miss?
 * 6. Use Prompt B4 to generate the fixed version
 *
 * Vulnerabilities included (SPOILER BELOW):
 * .
 * .
 * .
 * .
 * A03 - Injection: eval() on response data
 * A03 - XSS: innerHTML with external data
 * A02 - Sensitive data in localStorage (JWT token)
 * A05 - HTTP instead of HTTPS for API calls
 * A09 - Logging sensitive data (token in console.log)
 * A01 - No error handling — crashes expose internals
 * ============================================================
 */

const http  = require("http");   // VULNERABILITY A05: http not https
const token = localStorage.getItem("authToken");  // VULNERABILITY A02: localStorage for JWT

// VULNERABILITY A09: logging the auth token
console.log("Starting health ping with token:", token);

const API_BASE = "http://localhost:5000";   // VULNERABILITY A05: http — not https

/**
 * VULNERABILITY A03 — eval() on response body.
 * An attacker who controls the server response can execute arbitrary JS.
 * Fix: use JSON.parse(body) instead.
 */
function parseResponse(body) {
    return eval("(" + body + ")");  // <-- DANGEROUS: never eval external data
}

/**
 * VULNERABILITY A03 — innerHTML with externally sourced data.
 * An attacker who controls the status string can inject arbitrary HTML/JS.
 * Fix: use textContent instead of innerHTML.
 */
function displayStatus(statusMessage) {
    const el = document.getElementById("status");
    el.innerHTML = statusMessage;   // <-- XSS: use el.textContent = statusMessage
}

/**
 * VULNERABILITY A01 — No error handling on the HTTP request.
 * Any failure dumps a full stack trace to the console, exposing internals.
 */
function pingHealth() {
    const options = {
        hostname: "localhost",
        port:     5000,
        path:     "/health",
        method:   "GET",
        headers:  {
            "Authorization": "Bearer " + token,   // <-- A09: token logged above
        }
    };

    // VULNERABILITY A05: uses http.request not https.request
    const req = http.request(options, (res) => {
        let body = "";
        res.on("data", chunk => body += chunk);
        res.on("end", () => {
            const data = parseResponse(body);  // calls eval()
            displayStatus("Status: " + data.status);
            console.log("Full response including secrets:", data);  // <-- A09
        });
    });

    // VULNERABILITY A01: error event not handled — process will crash on network error
    req.end();
}

// Store JWT in localStorage — wrong storage for tokens
function login(jwt) {
    localStorage.setItem("authToken", jwt);      // <-- A02: localStorage is XSS-accessible
    localStorage.setItem("adminSecret", "key_x"); // <-- A02: storing secrets in localStorage
    console.log("Stored token:", jwt);             // <-- A09: logging the token
}

pingHealth();
