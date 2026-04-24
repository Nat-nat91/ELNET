@{
    ViewBag.Title = "Calendars";
    Layout = null;

    /* ── Helpers ── */
    var today = DateTime.Today;
    int currentMonth = (int?)ViewBag.Month ?? today.Month;
    int currentYear = (int?)ViewBag.Year ?? today.Year;

    var firstDay = new DateTime(currentYear, currentMonth, 1);
    int daysInMonth = DateTime.DaysInMonth(currentYear, currentMonth);
    int startDayOfWeek = (int)firstDay.DayOfWeek; // 0=Sun

    string[] monthNames = { "January","February","March","April","May","June",
                            "July","August","September","October","November","December" };
    string[] dayNames = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };

    /* Sample events — replace with ViewBag.Events / model binding */
    var events = new[]
    {
        new { Day = 18, Title = "Design Systems Summit 2026", Color = "#29B6F6" },
        new { Day = 19, Title = "Design Systems Summit 2026", Color = "#29B6F6" },
        new { Day = 20, Title = "Design Systems Summit 2026", Color = "#29B6F6" },
        new { Day = 18, Title = "Ai & Machine Learning Bootcamp", Color = "#F48FB1" },
        new { Day = 19, Title = "Ai & Machine Learning Bootcamp", Color = "#F48FB1" },
        new { Day = 20, Title = "Ai & Machine Learning Bootcamp", Color = "#F48FB1" },
        new { Day = 21, Title = "Ai & Machine Learning Bootcamp", Color = "#F48FB1" },
    };
}
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Evently – Calendar</title>

    <!-- Bootstrap 5 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Bootstrap Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.css" rel="stylesheet" />
    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Nunito:wght@400;600;700;800;900&display=swap" rel="stylesheet" />

    <style>
        :root {
            --sidebar-bg: #5B0DB8;
            --sidebar-w: 200px;
            --header-bg: #7B1FD4;
            --main-bg: #F4F0FB;
            --accent: #8B2FE8;
            --accent-light: #C084FC;
            --text-light: #EDE9FE;
            --text-muted: #C4B5FD;
            --active-bg: rgba(255,255,255,0.18);
            --card-bg: #ffffff;
            --border-color: #E9E3F8;
            --dot-blue: #29B6F6;
            --dot-pink: #F48FB1;
        }

        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        body {
            font-family: 'Nunito', sans-serif;
            background: var(--main-bg);
            display: flex;
            height: 100vh;
            overflow: hidden;
        }

        /* ════════════ SIDEBAR ════════════ */
        .sidebar {
            width: var(--sidebar-w);
            background: var(--sidebar-bg);
            display: flex;
            flex-direction: column;
            padding: 24px 14px 24px;
            gap: 6px;
            flex-shrink: 0;
        }

        .sidebar-logo {
            font-size: 1.3rem;
            font-weight: 900;
            color: #fff;
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 28px;
            padding-left: 4px;
        }

            .sidebar-logo span {
                font-size: 1.4rem;
            }

        .sidebar-section-label {
            font-size: 0.65rem;
            font-weight: 800;
            letter-spacing: 0.12em;
            color: var(--text-muted);
            text-transform: uppercase;
            padding: 12px 4px 4px;
        }

        .sidebar-link {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 10px 14px;
            border-radius: 12px;
            color: var(--text-light);
            font-weight: 700;
            font-size: 0.92rem;
            text-decoration: none;
            transition: background 0.2s;
        }

            .sidebar-link:hover {
                background: var(--active-bg);
                color: #fff;
            }

            .sidebar-link.active {
                background: rgba(255,255,255,0.22);
                color: #fff;
            }

            .sidebar-link i {
                font-size: 1.1rem;
            }

        .sidebar-spacer {
            flex: 1;
        }

        /* ════════════ MAIN AREA ════════════ */
        .main-wrap {
            flex: 1;
            display: flex;
            flex-direction: column;
            overflow: hidden;
        }

        /* ── Top Bar ── */
        .topbar {
            background: var(--header-bg);
            display: flex;
            align-items: center;
            padding: 16px 28px;
            gap: 16px;
        }

        .topbar-title {
            font-size: 1.8rem;
            font-weight: 900;
            color: #fff;
            letter-spacing: 0.04em;
            flex: 1;
        }

        /* Search trigger button */
        .topbar-search {
            background: rgba(255,255,255,0.15);
            border: 1.5px solid rgba(255,255,255,0.28);
            border-radius: 20px;
            display: flex;
            align-items: center;
            padding: 7px 16px;
            gap: 8px;
            min-width: 230px;
            cursor: pointer;
            transition: background 0.2s, border-color 0.2s;
        }

            .topbar-search:hover {
                background: rgba(255,255,255,0.22);
                border-color: rgba(255,255,255,0.5);
            }

            .topbar-search i {
                color: rgba(255,255,255,0.8);
            }

            .topbar-search span {
                font-size: 0.88rem;
                color: rgba(255,255,255,0.65);
                flex: 1;
            }

        .search-shortcut {
            font-size: 0.65rem;
            font-weight: 700;
            color: rgba(255,255,255,0.45);
            background: rgba(255,255,255,0.12);
            border-radius: 5px;
            padding: 2px 7px;
        }

        .topbar-icon {
            color: #fff;
            font-size: 1.4rem;
            cursor: pointer;
            padding: 4px 6px;
            border-radius: 8px;
            transition: background 0.2s;
        }

            .topbar-icon:hover {
                background: var(--active-bg);
            }

        /* ════════════ GLOBAL SEARCH OVERLAY ════════════ */
        .search-overlay {
            display: none;
            position: fixed;
            inset: 0;
            background: rgba(25, 8, 55, 0.6);
            z-index: 9998;
            align-items: flex-start;
            justify-content: center;
            padding-top: 72px;
        }

            .search-overlay.open {
                display: flex;
            }

        .search-modal {
            background: #fff;
            border-radius: 20px;
            width: 100%;
            max-width: 580px;
            box-shadow: 0 24px 64px rgba(91,13,184,0.25);
            overflow: hidden;
            animation: searchIn 0.18s ease;
        }

        @@keyframes searchIn {
            from {
                opacity: 0;
                transform: translateY(-14px) scale(0.98);
            }

            to {
                opacity: 1;
                transform: translateY(0) scale(1);
            }
        }

        .search-input-row {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 16px 20px;
            border-bottom: 1.5px solid var(--border-color);
        }

            .search-input-row > i {
                color: var(--accent);
                font-size: 1.25rem;
                flex-shrink: 0;
            }

            .search-input-row input {
                flex: 1;
                border: none;
                outline: none;
                font-family: 'Nunito', sans-serif;
                font-size: 1.05rem;
                font-weight: 600;
                color: #333;
                background: transparent;
            }

                .search-input-row input::placeholder {
                    color: #c0b8d4;
                    font-weight: 600;
                }

        .search-close-btn {
            background: #f3eefb;
            border: none;
            border-radius: 8px;
            padding: 4px 10px;
            font-family: 'Nunito', sans-serif;
            font-size: 0.72rem;
            font-weight: 800;
            color: #999;
            cursor: pointer;
            letter-spacing: 0.04em;
        }

            .search-close-btn:hover {
                background: #e9e0f8;
                color: #666;
            }

        .search-filters {
            display: flex;
            gap: 6px;
            padding: 10px 20px;
            border-bottom: 1px solid var(--border-color);
            overflow-x: auto;
            scrollbar-width: none;
        }

            .search-filters::-webkit-scrollbar {
                display: none;
            }

        .search-filter-btn {
            font-family: 'Nunito', sans-serif;
            font-size: 0.75rem;
            font-weight: 700;
            padding: 5px 14px;
            border-radius: 20px;
            border: 1.5px solid var(--border-color);
            background: #fff;
            color: #888;
            cursor: pointer;
            white-space: nowrap;
            transition: all 0.15s;
        }

            .search-filter-btn:hover {
                border-color: var(--accent);
                color: var(--accent);
            }

            .search-filter-btn.active {
                background: var(--accent);
                border-color: var(--accent);
                color: #fff;
            }

        .search-results {
            max-height: 360px;
            overflow-y: auto;
        }

        .search-section-label {
            font-size: 0.67rem;
            font-weight: 800;
            letter-spacing: 0.1em;
            text-transform: uppercase;
            color: #c0b8d4;
            padding: 12px 20px 5px;
        }

        .search-result-item {
            display: flex;
            align-items: center;
            gap: 14px;
            padding: 10px 20px;
            cursor: pointer;
            transition: background 0.13s;
        }

            .search-result-item:hover {
                background: #F4F0FB;
            }

                .search-result-item:hover .sri-arrow {
                    opacity: 1;
                }

        .sri-icon {
            width: 36px;
            height: 36px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 1rem;
            flex-shrink: 0;
        }

            .sri-icon.blue {
                background: #DBEAFE;
                color: #1565C0;
            }

            .sri-icon.pink {
                background: #FCE4EC;
                color: #880E4F;
            }

            .sri-icon.green {
                background: #DCFCE7;
                color: #166534;
            }

            .sri-icon.gray {
                background: #F3F4F6;
                color: #555;
            }

            .sri-icon.purple {
                background: #EDE9FE;
                color: var(--accent);
            }

        .sri-text {
            flex: 1;
            min-width: 0;
        }

        .sri-title {
            font-size: 0.85rem;
            font-weight: 700;
            color: #333;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
        }

            .sri-title mark {
                background: #EDE9FE;
                color: var(--accent);
                border-radius: 3px;
                padding: 0 2px;
            }

        .sri-meta {
            font-size: 0.7rem;
            color: #aaa;
            font-weight: 600;
            margin-top: 1px;
        }

        .sri-badge {
            font-size: 0.65rem;
            font-weight: 700;
            padding: 3px 9px;
            border-radius: 20px;
            flex-shrink: 0;
        }

            .sri-badge.upcoming {
                background: #DBEAFE;
                color: #1565C0;
            }

            .sri-badge.ongoing {
                background: #DCFCE7;
                color: #166534;
            }

            .sri-badge.completed {
                background: #F3F4F6;
                color: #666;
            }

        .sri-arrow {
            color: #ddd;
            font-size: 0.9rem;
            opacity: 0;
            transition: opacity 0.13s;
        }

        .search-empty {
            padding: 40px 20px;
            text-align: center;
            color: #ccc;
            font-size: 0.9rem;
            font-weight: 600;
        }

            .search-empty i {
                font-size: 2rem;
                display: block;
                margin-bottom: 8px;
                color: #ddd;
            }

        .search-footer {
            padding: 9px 20px;
            border-top: 1px solid var(--border-color);
            display: flex;
            gap: 16px;
        }

        .search-hint {
            font-size: 0.67rem;
            color: #ccc;
            font-weight: 600;
            display: flex;
            align-items: center;
            gap: 4px;
        }

            .search-hint kbd {
                background: #f5f5f5;
                border: 1px solid #ddd;
                border-radius: 4px;
                padding: 1px 5px;
                font-family: 'Nunito', sans-serif;
                font-size: 0.65rem;
                color: #888;
            }

        /* ════════════ NOTIFICATION BELL ════════════ */
        .notif-wrapper {
            position: relative;
        }

        .notif-trigger {
            position: relative;
            display: flex;
            align-items: center;
            cursor: pointer;
        }

        .notif-badge {
            position: absolute;
            top: -4px;
            right: -4px;
            background: #F48FB1;
            color: #fff;
            font-size: 0.6rem;
            font-weight: 800;
            width: 16px;
            height: 16px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            border: 2px solid var(--header-bg);
            pointer-events: none;
            font-family: 'Nunito', sans-serif;
        }

            .notif-badge.hidden {
                display: none;
            }

        .notif-dropdown {
            display: none;
            position: absolute;
            top: calc(100% + 14px);
            right: 0;
            width: 300px;
            background: #fff;
            border-radius: 16px;
            box-shadow: 0 8px 32px rgba(91,13,184,0.18);
            z-index: 9000;
            overflow: hidden;
            animation: notifIn 0.2s ease;
        }

            .notif-dropdown.open {
                display: block;
            }

        @@keyframes notifIn {
            from {
                opacity: 0;
                transform: translateY(8px);
            }

            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .notif-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            padding: 14px 16px 10px;
            font-weight: 800;
            font-size: 0.9rem;
            color: #333;
            border-bottom: 1px solid var(--border-color);
        }

        .notif-mark-all {
            font-family: 'Nunito', sans-serif;
            font-size: 0.72rem;
            font-weight: 700;
            color: var(--accent);
            background: none;
            border: none;
            cursor: pointer;
            padding: 0;
        }

            .notif-mark-all:hover {
                text-decoration: underline;
            }

        .notif-list {
            max-height: 320px;
            overflow-y: auto;
        }

        .notif-item {
            display: flex;
            align-items: flex-start;
            gap: 10px;
            padding: 12px 16px;
            cursor: pointer;
            transition: background 0.15s;
            border-bottom: 1px solid var(--border-color);
        }

            .notif-item:last-child {
                border-bottom: none;
            }

            .notif-item:hover {
                background: #F4F0FB;
            }

            .notif-item.unread {
                background: #FAF8FF;
            }

                .notif-item.unread:hover {
                    background: #EDE9FE;
                }

        .notif-dot {
            width: 8px;
            height: 8px;
            border-radius: 50%;
            background: var(--accent);
            flex-shrink: 0;
            margin-top: 5px;
        }

        .notif-content {
            flex: 1;
        }

        .notif-title {
            font-size: 0.8rem;
            font-weight: 700;
            color: #333;
            margin-bottom: 2px;
        }

        .notif-sub {
            font-size: 0.72rem;
            color: #777;
            line-height: 1.4;
            margin-bottom: 3px;
        }

        .notif-time {
            font-size: 0.65rem;
            color: #aaa;
            font-weight: 600;
        }

        /* ════════════ CONTENT BODY ════════════ */
        .content-body {
            flex: 1;
            display: flex;
            overflow: hidden;
            padding: 20px;
            gap: 16px;
        }

        .events-panel {
            width: 160px;
            flex-shrink: 0;
            display: flex;
            flex-direction: column;
            gap: 10px;
        }

        .events-panel-title {
            display: flex;
            align-items: center;
            gap: 8px;
            font-weight: 800;
            font-size: 0.95rem;
            color: #444;
            margin-bottom: 4px;
        }

            .events-panel-title i {
                color: var(--accent);
                font-size: 1.1rem;
            }

        .event-card {
            border-radius: 12px;
            padding: 10px 12px;
            font-size: 0.75rem;
            font-weight: 700;
            line-height: 1.35;
        }

            .event-card.blue-card {
                background: #DBEAFE;
                color: #1565C0;
                border-left: 3px solid #29B6F6;
            }

            .event-card.pink-card {
                background: #FCE4EC;
                color: #880E4F;
                border-left: 3px solid #F48FB1;
            }

            .event-card .edate {
                font-size: 0.68rem;
                font-weight: 600;
                opacity: 0.7;
                margin-bottom: 2px;
            }

        .calendar-panel {
            flex: 1;
            background: var(--card-bg);
            border-radius: 16px;
            display: flex;
            flex-direction: column;
            overflow: hidden;
            box-shadow: 0 2px 12px rgba(91,13,184,0.07);
        }

        .month-tabs {
            display: flex;
            border-bottom: 2px solid var(--border-color);
            overflow-x: auto;
            padding: 0 8px;
            scrollbar-width: none;
        }

            .month-tabs::-webkit-scrollbar {
                display: none;
            }

        .month-tab {
            padding: 10px 14px;
            font-size: 0.8rem;
            font-weight: 700;
            color: #888;
            cursor: pointer;
            border-bottom: 3px solid transparent;
            margin-bottom: -2px;
            white-space: nowrap;
            text-decoration: none;
            transition: color 0.2s;
        }

            .month-tab:hover {
                color: var(--accent);
            }

            .month-tab.active {
                color: #fff;
                background: var(--accent);
                border-radius: 20px;
                border-bottom: 3px solid transparent;
                padding: 6px 14px;
                margin: 6px 2px;
            }

        .cal-header {
            display: grid;
            grid-template-columns: repeat(7, 1fr);
            border-bottom: 1px solid var(--border-color);
        }

        .cal-header-cell {
            padding: 8px 4px;
            text-align: center;
            font-size: 0.78rem;
            font-weight: 800;
            color: #666;
            letter-spacing: 0.03em;
        }

        .cal-grid {
            flex: 1;
            display: grid;
            grid-template-columns: repeat(7, 1fr);
            grid-auto-rows: 1fr;
            overflow: hidden;
        }

        .cal-cell {
            border-right: 1px solid var(--border-color);
            border-bottom: 1px solid var(--border-color);
            padding: 6px 8px;
            min-height: 80px;
            font-size: 0.8rem;
            position: relative;
            vertical-align: top;
        }

            .cal-cell:nth-child(7n) {
                border-right: none;
            }

        .cal-day-num {
            font-weight: 700;
            color: #333;
            font-size: 0.85rem;
            margin-bottom: 4px;
        }

        .cal-cell.other-month .cal-day-num {
            color: #bbb;
        }

        .cal-cell.today .cal-day-num {
            background: var(--accent);
            color: #fff;
            width: 24px;
            height: 24px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 0.78rem;
        }

        .cal-event {
            display: flex;
            align-items: flex-start;
            gap: 4px;
            margin-bottom: 2px;
            font-size: 0.67rem;
            font-weight: 600;
            line-height: 1.3;
            color: #444;
            overflow: hidden;
        }

        .cal-event-dot {
            width: 7px;
            height: 7px;
            border-radius: 50%;
            flex-shrink: 0;
            margin-top: 2px;
        }

        .cal-event-text {
            overflow: hidden;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
        }
    </style>
</head>
<body>

    <!-- ══════════ SIDEBAR ══════════ -->
    <aside class="sidebar">
        <div class="sidebar-logo">Evently <span>🎉</span></div>
        <div class="sidebar-section-label">Overview</div>
        <a href="#" class="sidebar-link"><i class="bi bi-house-door-fill"></i> Dashboard</a>
        <a href="#" class="sidebar-link"><i class="bi bi-check2-square"></i> Events</a>
        <a href="#" class="sidebar-link active"><i class="bi bi-calendar3"></i> Calendar</a>
        <div class="sidebar-spacer"></div>
        <div class="sidebar-section-label">System</div>
        <a href="#" class="sidebar-link"><i class="bi bi-person-fill"></i> Accounts</a>
        <a href="#" class="sidebar-link"><i class="bi bi-gear-fill"></i> Settings</a>
    </aside>

    <!-- ══════════ MAIN ══════════ -->
    <div class="main-wrap">

        <!-- Top Bar -->
        <div class="topbar">
            <div class="topbar-title">CALENDAR</div>

            <!-- Global Search Trigger -->
            <div class="topbar-search" onclick="openSearch()" title="Global Search (Ctrl+K)">
                <i class="bi bi-search"></i>
                <span>Search anything...</span>
                <span class="search-shortcut">Ctrl K</span>
            </div>

            <!-- Notification Bell -->
            <div class="notif-wrapper" id="notifWrapper">
                <div class="notif-trigger" onclick="toggleNotif()">
                    <i class="bi bi-bell topbar-icon"></i>
                    <span class="notif-badge" id="notifBadge">3</span>
                </div>
                <div class="notif-dropdown" id="notifDropdown">
                    <div class="notif-header">
                        <span>Notifications</span>
                        <button class="notif-mark-all" onclick="markAllRead()">Mark all read</button>
                    </div>
                    <div class="notif-list">
                        <div class="notif-item unread" onclick="markOneRead(this)">
                            <div class="notif-dot"></div>
                            <div class="notif-content">
                                <div class="notif-title">New event registered</div>
                                <div class="notif-sub">Design Systems Summit 2026 – 5 new attendees</div>
                                <div class="notif-time">2 minutes ago</div>
                            </div>
                        </div>
                        <div class="notif-item unread" onclick="markOneRead(this)">
                            <div class="notif-dot"></div>
                            <div class="notif-content">
                                <div class="notif-title">Event reminder</div>
                                <div class="notif-sub">AI & Machine Learning Bootcamp starts in 3 days</div>
                                <div class="notif-time">1 hour ago</div>
                            </div>
                        </div>
                        <div class="notif-item unread" onclick="markOneRead(this)">
                            <div class="notif-dot"></div>
                            <div class="notif-content">
                                <div class="notif-title">Payment received</div>
                                <div class="notif-sub">₱2,500 collected for Bootcamp registration</div>
                                <div class="notif-time">3 hours ago</div>
                            </div>
                        </div>
                        <div class="notif-item" onclick="markOneRead(this)">
                            <div class="notif-dot" style="opacity:0"></div>
                            <div class="notif-content">
                                <div class="notif-title">Event updated</div>
                                <div class="notif-sub">Design Systems Summit venue changed</div>
                                <div class="notif-time">Yesterday</div>
                            </div>
                        </div>
                        <div class="notif-item" onclick="markOneRead(this)">
                            <div class="notif-dot" style="opacity:0"></div>
                            <div class="notif-content">
                                <div class="notif-title">New message</div>
                                <div class="notif-sub">You have a question about the Summit schedule</div>
                                <div class="notif-time">2 days ago</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <i class="bi bi-box-arrow-right topbar-icon"
               onclick="document.getElementById('logoutModal').classList.add('active')"
               title="Logout"></i>
        </div>

        <!-- Content -->
        <div class="content-body">

            <!-- Events Sidebar -->
            <div class="events-panel">
                <div class="events-panel-title">
                    <i class="bi bi-calendar3"></i> Events
                </div>
                <div class="event-card blue-card">
                    <div class="edate">Mar 18-20, 2026</div>
                    Design Systems Summit 2026
                </div>
                <div class="event-card pink-card">
                    <div class="edate">Mar 18-21, 2026</div>
                    Ai & Machine Learning Bootcamp
                </div>
            </div>

            <!-- Calendar -->
            <div class="calendar-panel">
                <div class="month-tabs">
                    @for (int m = 1; m <= 12; m++)
                    {
                        string tabClass = (m == currentMonth) ? "month-tab active" : "month-tab";
                        <a href="@Url.Action("Calendar", new { month = m, year = currentYear })"
                           class="@tabClass">@monthNames[m - 1]</a>
                    }
                </div>

                <div class="cal-header">
                    @foreach (var d in dayNames)
                    {
                        <div class="cal-header-cell">@d</div>
                    }
                </div>

                <div class="cal-grid">
                    @{
                        var prevMonth = firstDay.AddMonths(-1);
                        int prevDaysTotal = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);

                        for (int i = 0; i < startDayOfWeek; i++)
                        {
                            int prevDay = prevDaysTotal - startDayOfWeek + 1 + i;
                            <div class="cal-cell other-month">
                                <div class="cal-day-num">@prevDay</div>
                            </div>
                        }

                        for (int day = 1; day <= daysInMonth; day++)
                        {
                            bool isToday = (day == today.Day && currentMonth == today.Month && currentYear == today.Year);
                            string cellClass = isToday ? "cal-cell today" : "cal-cell";
                            <div class="@cellClass">
                                <div class="cal-day-num">@day</div>
                                @foreach (var ev in events.Where(e => e.Day == day))
                                {
                                    <div class="cal-event">
                                        <div class="cal-event-dot" style="background:@ev.Color"></div>
                                        <div class="cal-event-text">@ev.Title</div>
                                    </div>
                                }
                            </div>
                        }

                        int totalCells = startDayOfWeek + daysInMonth;
                        int remainingCells = (totalCells % 7 == 0) ? 0 : 7 - (totalCells % 7);
                        for (int i = 1; i <= remainingCells; i++)
                        {
                            <div class="cal-cell other-month">
                                <div class="cal-day-num">@i</div>
                            </div>
                        }
                    }
                </div>
            </div>
        </div>
    </div>

    <!-- ══════════ GLOBAL SEARCH OVERLAY ══════════ -->
    <div class="search-overlay" id="searchOverlay" onclick="handleOverlayClick(event)">
        <div class="search-modal" id="searchModal">

            <div class="search-input-row">
                <i class="bi bi-search"></i>
                <input type="text" id="searchInput"
                       placeholder="Search events, dates, attendees..."
                       oninput="runSearch(this.value)" />
                <button class="search-close-btn" onclick="closeSearch()">ESC</button>
            </div>

            <div class="search-filters">
                <button class="search-filter-btn active" onclick="setFilter('all', this)">All</button>
                <button class="search-filter-btn" onclick="setFilter('events', this)">Events</button>
                <button class="search-filter-btn" onclick="setFilter('calendar', this)">Calendar</button>
                <button class="search-filter-btn" onclick="setFilter('accounts', this)">Accounts</button>
                <button class="search-filter-btn" onclick="setFilter('settings', this)">Settings</button>
            </div>

            <div class="search-results" id="searchResults">
                <div id="defaultResults">
                    <div class="search-section-label">Quick Access</div>
                    <div class="search-result-item" onclick="navigate('#')">
                        <div class="sri-icon gray"><i class="bi bi-house-door-fill"></i></div>
                        <div class="sri-text">
                            <div class="sri-title">Dashboard</div>
                            <div class="sri-meta">Overview · Analytics</div>
                        </div>
                        <i class="bi bi-arrow-right sri-arrow"></i>
                    </div>
                    <div class="search-result-item" onclick="navigate('#')">
                        <div class="sri-icon purple"><i class="bi bi-check2-square"></i></div>
                        <div class="sri-text">
                            <div class="sri-title">Events</div>
                            <div class="sri-meta">Manage all events</div>
                        </div>
                        <i class="bi bi-arrow-right sri-arrow"></i>
                    </div>
                    <div class="search-result-item" onclick="navigate('#')">
                        <div class="sri-icon purple"><i class="bi bi-calendar3"></i></div>
                        <div class="sri-text">
                            <div class="sri-title">Calendar</div>
                            <div class="sri-meta">Current page</div>
                        </div>
                        <i class="bi bi-arrow-right sri-arrow"></i>
                    </div>
                    <div class="search-result-item" onclick="navigate('#')">
                        <div class="sri-icon gray"><i class="bi bi-person-fill"></i></div>
                        <div class="sri-text">
                            <div class="sri-title">Accounts</div>
                            <div class="sri-meta">Manage user accounts</div>
                        </div>
                        <i class="bi bi-arrow-right sri-arrow"></i>
                    </div>
                    <div class="search-result-item" onclick="navigate('#')">
                        <div class="sri-icon gray"><i class="bi bi-gear-fill"></i></div>
                        <div class="sri-text">
                            <div class="sri-title">Settings</div>
                            <div class="sri-meta">App preferences</div>
                        </div>
                        <i class="bi bi-arrow-right sri-arrow"></i>
                    </div>
                </div>
                <div id="queryResults" style="display:none;"></div>
            </div>

            <div class="search-footer">
                <span class="search-hint"><kbd>↑</kbd><kbd>↓</kbd> Navigate</span>
                <span class="search-hint"><kbd>Enter</kbd> Open</span>
                <span class="search-hint"><kbd>Esc</kbd> Close</span>
            </div>
        </div>
    </div>

    <!-- ══════════ LOGOUT MODAL ══════════ -->
    <div id="logoutModal" style="
        display:none;
        position:fixed;
        inset:0;
        background:rgba(0,0,0,0.55);
        z-index:9999;
        align-items:center;
        justify-content:center;">
        <div style="
            background:#fff;
            border-radius:20px;
            width:100%;
            max-width:380px;
            overflow:hidden;
            box-shadow:0 40px 80px rgba(0,0,0,0.4);
            animation:modalIn 0.25s ease;">
            <div style="
                background:linear-gradient(90deg,#4b0082,#8a2be2);
                padding:20px 28px;
                color:#fff;
                font-weight:800;
                font-size:1.1rem;
                letter-spacing:0.05em;
                display:flex;
                align-items:center;
                gap:10px;">
                <i class="bi bi-box-arrow-right"></i> Confirm Logout
            </div>
            <div style="padding:28px;color:#555;font-size:0.95rem;line-height:1.6;">
                Are you sure you want to log out of <strong>Evently</strong>?
            </div>
            <div style="
                padding:16px 28px;
                border-top:1px solid #eee;
                display:flex;
                justify-content:flex-end;
                gap:10px;">
                <a asp-controller="Account" asp-action="Index"
                   style="
                    background:linear-gradient(90deg,#4b0082,#8a2be2);
                    border:none;
                    border-radius:10px;
                    padding:10px 24px;
                    font-weight:700;
                    cursor:pointer;
                    font-family:'Nunito',sans-serif;
                    font-size:0.9rem;
                    color:#fff;
                    text-decoration:none;
                    display:inline-flex;
                    align-items:center;
                    gap:6px;">
                    <i class="bi bi-box-arrow-right"></i> Yes, Logout
                </a>
                <button onclick="document.getElementById('logoutModal').classList.remove('active')"
                        style="
                    background:#f0f0f0;
                    border:none;
                    border-radius:10px;
                    padding:10px 24px;
                    font-weight:700;
                    cursor:pointer;
                    font-family:'Nunito',sans-serif;
                    font-size:0.9rem;
                    color:#555;">
                    Cancel
                </button>
            </div>
        </div>
    </div>

    <style>
        #logoutModal.active {
            display: flex !important;
        }

        @@keyframes modalIn {
            from {
                transform: translateY(30px);
                opacity: 0;
            }

            to {
                transform: translateY(0);
                opacity: 1;
            }
        }
    </style>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

    <script>
        /* ══════════════════════════════════════════
           GLOBAL SEARCH DATA
           Replace / extend this array with real server-side data.
           Each record: { type, icon, iconClass, title, meta, badge, badgeClass, url }
        ══════════════════════════════════════════ */
        var searchData = [
            { type: 'events',   icon: 'bi-calendar-event', iconClass: 'blue',   title: 'Design Systems Summit 2026',    meta: 'Mar 18-20, 2026 · 5 attendees',   badge: 'Upcoming',  badgeClass: 'upcoming',  url: '#' },
            { type: 'events',   icon: 'bi-calendar-event', iconClass: 'pink',   title: 'AI & Machine Learning Bootcamp', meta: 'Mar 18-21, 2026 · 12 attendees',  badge: 'Upcoming',  badgeClass: 'upcoming',  url: '#' },
            { type: 'events',   icon: 'bi-calendar-event', iconClass: 'green',  title: 'UX Research Workshop',           meta: 'Feb 10, 2026 · 8 attendees',      badge: 'Completed', badgeClass: 'completed', url: '#' },
            { type: 'events',   icon: 'bi-calendar-event', iconClass: 'purple', title: 'Product Strategy Retreat',       meta: 'Apr 5-6, 2026 · 20 attendees',    badge: 'Upcoming',  badgeClass: 'upcoming',  url: '#' },
            { type: 'calendar', icon: 'bi-calendar3',      iconClass: 'purple', title: 'January 2026',                  meta: 'Calendar · Month view',           badge: '',          badgeClass: '',          url: '#' },
            { type: 'calendar', icon: 'bi-calendar3',      iconClass: 'purple', title: 'April 2026',                    meta: 'Calendar · Month view',           badge: '',          badgeClass: '',          url: '#' },
            { type: 'accounts', icon: 'bi-person-fill',    iconClass: 'gray',   title: 'Maria Santos',                  meta: 'Organizer · maria@evently.com',   badge: '',          badgeClass: '',          url: '#' },
            { type: 'accounts', icon: 'bi-person-fill',    iconClass: 'gray',   title: 'Juan dela Cruz',                meta: 'Attendee · juan@evently.com',     badge: '',          badgeClass: '',          url: '#' },
            { type: 'settings', icon: 'bi-gear-fill',      iconClass: 'gray',   title: 'Notification Settings',         meta: 'Settings · Alerts & preferences', badge: '',          badgeClass: '',          url: '#' },
            { type: 'settings', icon: 'bi-gear-fill',      iconClass: 'gray',   title: 'Account Settings',              meta: 'Settings · Profile & security',   badge: '',          badgeClass: '',          url: '#' },
        ];

        var currentFilter = 'all';

        function openSearch() {
            document.getElementById('searchOverlay').classList.add('open');
            setTimeout(function () { document.getElementById('searchInput').focus(); }, 80);
        }

        function closeSearch() {
            document.getElementById('searchOverlay').classList.remove('open');
            document.getElementById('searchInput').value = '';
            showDefaultResults();
            currentFilter = 'all';
            document.querySelectorAll('.search-filter-btn').forEach(function (b) { b.classList.remove('active'); });
            document.querySelector('.search-filter-btn').classList.add('active');
        }

        function handleOverlayClick(e) {
            if (e.target === document.getElementById('searchOverlay')) closeSearch();
        }

        function setFilter(filter, btn) {
            currentFilter = filter;
            document.querySelectorAll('.search-filter-btn').forEach(function (b) { b.classList.remove('active'); });
            btn.classList.add('active');
            var q = document.getElementById('searchInput').value;
            if (q.trim()) { runSearch(q); } else { showDefaultResults(); }
        }

        function showDefaultResults() {
            document.getElementById('defaultResults').style.display = 'block';
            document.getElementById('queryResults').style.display  = 'none';
        }

        function runSearch(q) {
            q = q.trim().toLowerCase();
            if (!q) { showDefaultResults(); return; }

            document.getElementById('defaultResults').style.display = 'none';
            document.getElementById('queryResults').style.display  = 'block';

            var filtered = searchData.filter(function (item) {
                var matchFilter = currentFilter === 'all' || item.type === currentFilter;
                var matchQuery  = item.title.toLowerCase().includes(q) || item.meta.toLowerCase().includes(q);
                return matchFilter && matchQuery;
            });

            var container = document.getElementById('queryResults');

            if (filtered.length === 0) {
                container.innerHTML = '<div class="search-empty"><i class="bi bi-search"></i>No results for "' + escHtml(q) + '"</div>';
                return;
            }

            /* Group by type */
            var groups  = {};
            var labels  = { events: 'Events', calendar: 'Calendar', accounts: 'Accounts', settings: 'Settings' };
            filtered.forEach(function (item) {
                if (!groups[item.type]) groups[item.type] = [];
                groups[item.type].push(item);
            });

            var html = '';
            Object.keys(groups).forEach(function (type) {
                html += '<div class="search-section-label">' + (labels[type] || type) + '</div>';
                groups[type].forEach(function (item) {
                    var highlighted = item.title.replace(new RegExp('(' + escRegex(q) + ')', 'gi'), '<mark>$1</mark>');
                    html += '<div class="search-result-item" onclick="navigate(\'' + item.url + '\')">'
                          + '<div class="sri-icon ' + item.iconClass + '"><i class="bi ' + item.icon + '"></i></div>'
                          + '<div class="sri-text">'
                          +   '<div class="sri-title">' + highlighted + '</div>'
                          +   '<div class="sri-meta">'  + escHtml(item.meta) + '</div>'
                          + '</div>'
                          + (item.badge ? '<span class="sri-badge ' + item.badgeClass + '">' + item.badge + '</span>' : '')
                          + '<i class="bi bi-arrow-right sri-arrow"></i>'
                          + '</div>';
                });
            });

            container.innerHTML = html;
        }

        function navigate(url) {
            closeSearch();
            if (url && url !== '#') window.location.href = url;
        }

        function escHtml(s) {
            return s.replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
        }
        function escRegex(s) {
            return s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
        }

        /* Ctrl+K / Escape keyboard shortcuts */
        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
                e.preventDefault();
                document.getElementById('searchOverlay').classList.contains('open') ? closeSearch() : openSearch();
            }
            if (e.key === 'Escape') closeSearch();
        });

        /* ══════════ NOTIFICATION LOGIC ══════════ */
        function toggleNotif() {
            document.getElementById('notifDropdown').classList.toggle('open');
        }

        function markAllRead() {
            document.querySelectorAll('.notif-item.unread').forEach(function (el) {
                el.classList.remove('unread');
                var dot = el.querySelector('.notif-dot');
                if (dot) dot.style.opacity = '0';
            });
            document.getElementById('notifBadge').classList.add('hidden');
        }

        function markOneRead(item) {
            if (item.classList.contains('unread')) {
                item.classList.remove('unread');
                var dot = item.querySelector('.notif-dot');
                if (dot) dot.style.opacity = '0';
                var remaining = document.querySelectorAll('.notif-item.unread').length;
                var badge = document.getElementById('notifBadge');
                if (remaining === 0) { badge.classList.add('hidden'); }
                else { badge.textContent = remaining; }
            }
        }

        /* Close notification dropdown when clicking outside */
        document.addEventListener('click', function (e) {
            var wrapper = document.getElementById('notifWrapper');
            if (wrapper && !wrapper.contains(e.target)) {
                document.getElementById('notifDropdown').classList.remove('open');
            }
        });
    </script>
</body>
</html>
