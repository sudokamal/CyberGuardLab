# 📝 Changelog

All notable changes to the **CyberGuardLab** project will be documented in this file.

---

## [1.1.0] - 2026-06-29

### Added
*   **Background Scan Scheduler:** Core worker executing recurring scans.
*   **Password Strength Analyzer:** Interactive front-end feedback and back-end entropy validator.
*   **Mock File Uploaders:** Built uploaders for Packet Capture (PCAP) and Malware detection checks.
*   **Animated SVG Gauge:** Real-time Overall Security Index meter gauge widget inside the dashboard view.

### Changed
*   **Dashboard Visual Refactor:** Premium dark slate cards, responsive grid transitions, and quick utilities shortcuts.
*   **EF Database Configuration:** Integrated ScanSchedules mapping schema into EF Core migrations.

---

## [1.0.0] - 2026-06-27

### Added
*   **User Authentication Module:** JWT auth support, Register/Login interface.
*   **Asset Management Inventory:** Asset registration, editing, and decommissioning view.
*   **TCP Port Scanner:** Safely queries open ports.
*   **Vulnerability Scanner:** Basic CVE audits against registered assets.
*   **Executive PDF Exporter:** Formats scan job summaries into downloadable reports.
