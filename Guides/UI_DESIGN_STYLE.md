# Fabian Rollins — Signature UI & Dashboard Design Specification ("Obsidian Pulse")

This guide defines the default visual language, color palette, typography, and layout architecture for all future **Windows Forms**, **MAUI / WPF**, and **Web Dashboards** built in `CCADProjects`.

---

## 1. Visual Identity & Color Palette (Obsidian Black + Electric Cyan/Teal)

Inspired by modern cyber/trading terminals with bold, expressive contrast:

| Role | Color Name | Hex / RGB | Usage |
| :--- | :--- | :--- | :--- |
| **Canvas Background** | Deep Obsidian | `#0B0F17` (`11, 15, 23`) | Main `Form.BackColor` / App background |
| **Card / Panel Surface** | Carbon Slate | `#131A26` (`19, 26, 38`) | `GroupBox`, KPI summary cards, input containers |
| **Elevated Surface / Input** | Charcoal Steel | `#1C2536` (`28, 37, 54`) | `TextBox`, `ComboBox`, alternating grid rows, status bar |
| **Border / Gridline** | Gunmetal Border | `#2A364B` (`42, 54, 75`) | Crisp 1px panel/grid dividers |
| **Primary Accent** | Electric Cyan | `#00E5FF` (`0, 229, 255`) | Primary action highlights, active borders, KPI figures, focus accents |
| **Secondary Accent** | Deep Teal | `#0D9488` (`13, 148, 136`) | Primary submit buttons (`+ Add`, `Search`, `Login`) |
| **Success State** | Neon Emerald | `#10B981` (`16, 185, 129`) | Confirmation indicators, positive metrics, passing status |
| **Warning / Highlight** | Amber Signal | `#F59E0B` (`245, 158, 11`) | Notices, caution metrics, secondary actions |
| **Danger / Delete** | Crimson Alert | `#EF4444` (`239, 68, 68`) | `Delete`, `Logout`, validation errors |
| **Primary Text** | Crisp Ice White | `#F1F5F9` (`241, 245, 249`) | Titles, grid cell text, input text |
| **Secondary / Muted Text** | Cool Slate | `#94A3B8` (`148, 163, 184`) | Field labels, subtitles, timestamps |

---

## 2. Layout Architecture (Bento KPI Header + Pro Split-Pane)

Every dashboard follows a structured 3-zone layout so data is scannable in under 2 seconds:

1. **Top Command Bar (`pnlHeader`):**
   * Bold app title on the left + module tag (`20483 // Assignment X.X`).
   * Subtle personal badge on the top-right (`FR // SUITE` or user session indicator + `Logout` when applicable).
2. **KPI / Summary Strip (Bento Metric Cards):**
   * Compact high-contrast stat tiles above the main table (e.g., **Total Records**, **Top Performer / Avg Metric**, **Active Filter Status**) with Electric Cyan numeric values.
3. **Pro Split-Pane Workspace:**
   * **Left Column (~32% width):** Dedicated Input & Action Card with bold action buttons, clear focus order, and instant validation feedback.
   * **Right Column (~68% width):** Live Search/Filter bar stacked cleanly over a full-height dark-themed `DataGridView` (`EnableHeadersVisualStyles = false`, Cyan-tinted selection highlight, zero row headers).
   * *(For multi-page apps: add a compact Left Navigation Rail alongside the Bento/Grid workspace.)*

---

## 3. Control Styling & Expressive Details

* **Buttons:** `FlatStyle = FlatStyle.Flat`, `FlatAppearance.BorderSize = 0` (or subtle 1px `#00E5FF` outline for secondary buttons), `Cursors.Hand`, generous height (`36px–40px`), strong semantic colors (Teal/Emerald for Create, Crimson for Delete, Dark Steel for Clear/Utility).
* **Typography Pairing:**
  * **Headers & UI Labels:** `Segoe UI` (Bold `15–16pt` titles, `9.5–10pt` section headers/labels).
  * **Numbers, IDs, Currency, Logs & GPAs:** `Consolas` / `Cascadia Mono` (tabular alignment so columns line up cleanly).
* **Power-User Ergonomics:**
  * `Enter` triggers primary submit/search (`AcceptButton` / `KeyDown`).
  * `Esc` clears inputs or resets search filter.
  * Bottom `StatusStrip` styled in Obsidian/Charcoal displays the last executed action cleanly.
* **Personal Signature Flair:**
  * Subtle branded status footer or window tag (e.g., `Fabian Rollins • CCAD Suite`).
