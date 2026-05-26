# To Do List

A Windows desktop app that stays on screen until every task for today is **Done** or **Skipped**.

## Clone & build

```powershell
git clone https://github.com/YOUR_USERNAME/ToDoList.git
cd ToDoList
.\install.ps1
```

Replace `YOUR_USERNAME` with your GitHub username after you publish the repo.

## Features

- **Daily tasks** — define recurring tasks; they appear automatically each day
- **Extra tasks** — add one-off tasks for today
- **Statuses** — Pending, Done, Skipped (switch anytime)
- **Cannot close** while any task is still Pending
- **Retract to dot** — small floating dot; click to expand the full list
- **Task history** — view past days and each task’s Done / Skipped / Pending status
- **Start with Windows** — optional checkbox in the app

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — only needed once to **install** or update; not needed for daily use after install

## Install on your PC (recommended)

Do this **once**. After that, the app runs from its own folder and can start automatically when you log in.

1. Open **PowerShell** in this project folder (`To fo list`).
2. Run:

```powershell
.\install.ps1
```

This will:

- Build a standalone copy to `%LocalAppData%\Programs\ToDoList`
- Add **Start with Windows** (runs when you log in)
- Create a **Desktop shortcut** named “To Do List”

You do **not** need to run `build.ps1` or `dotnet run` every day. Just log in to Windows and the app appears (or double-click the desktop shortcut).

To **update** after changing the project, run `.\install.ps1` again.

To **remove** the installed app (keeps your task data):

```powershell
.\uninstall.ps1
```

### Installed locations

| What | Path |
|------|------|
| App | `%LocalAppData%\Programs\ToDoList\ToDoList.exe` |
| Tasks & settings | `%LocalAppData%\ToDoList\` |
| Startup entry | Windows Registry → Run → `ToDoList` |

Inside the app you can also toggle **Start with Windows**; install script enables it by default.

Install without auto-start: `.\install.ps1 -NoStartup`

## Build and run (developers only)

```powershell
cd "c:\Users\rohit\Desktop\To fo list"
dotnet restore ToDoList.sln
dotnet build ToDoList.sln -c Release
dotnet run --project ToDoList\ToDoList.csproj
```

Release executable:

```
ToDoList\bin\Release\net8.0-windows\ToDoList.exe
```

## First-time setup

1. Run the app
2. Click **Manage daily tasks** and add your recurring items (e.g. "Exercise", "Read")
3. Use **View history** to see completed work day by day
4. If you used `install.ps1`, startup is already enabled; otherwise check **Start with Windows**
5. Use **−** (top right) to retract to the dot; click the dot to open the list again

## Data location

- Database: `%LocalAppData%\ToDoList\tasks.db`
- Settings: `%LocalAppData%\ToDoList\settings.json`

## Notes

- Closing is blocked only through the app window (no pending tasks). The process can still be ended from Task Manager.
- Daily tasks are copied into today's list once per day; deleting today's copy does not remove the daily template.
