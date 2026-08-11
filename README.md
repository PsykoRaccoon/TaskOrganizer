# Task Organizer

A task manager built with ASP.NET Core Razor Pages, Entity Framework Core and SQL Server, where tasks re-sort themselves by urgency as their deadline gets closer. Each user signs in and only ever sees their own board.

**Live demo:** https://taskorganizer-victor.azurewebsites.net/

## Screenshot

![Task board](screenshots/Board.png)

## Tech stack
- C# / ASP.NET Core Razor Pages (.NET 10)
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Deployed on Azure App Service

## Features
- User accounts with registration and login, handled by ASP.NET Core Identity
- Per-user data isolation: every read *and* write is scoped to the signed-in user, so tasks can't be reached by guessing an id
- **Automatic urgency**: tasks are reclassified on every load based on how close their deadline is. The urgency you pick when creating a task acts as a floor — it can rise on its own, but never drops
- Board with three live columns (Super urgent, Urgent, Scheduled) plus separate Expired and Completed sections
- Optional metadata per task: quantity, who to report to, related emails and phone numbers
- Reschedule expired tasks in place, without recreating them
- Code-first database schema with EF Core migrations, applied automatically on startup outside Development

## How the urgency ranking works

Any task with a deadline gets ranked twice, and the higher rank wins:

| Time remaining | Rank from deadline |
|----------------|--------------------|
| 1 day or less  | Super urgent       |
| 3 days or less | Urgent             |
| More than 3 days | Scheduled        |

That rank is compared against the urgency chosen when the task was created, and the task lands in whichever column is more urgent. A task marked "Scheduled" for next Friday climbs into Urgent on its own three days out, and into Super urgent the day before — but a task you marked Super urgent stays Super urgent no matter how far away its deadline is.

Tasks past their deadline move to Expired, and completed ones collapse into their own section.

## Pages

| Route              | Description                                  |
|--------------------|----------------------------------------------|
| `/`                | Landing page                                 |
| `/Tasks`           | The board — create, complete, delete, reschedule |
| `/Tasks/Edit/{id}` | Edit a single task                           |
| `/Identity/Account/Register` | Create an account                  |
| `/Identity/Account/Login`    | Sign in                            |

## Running locally

1. Start SQL Server in Docker:

```
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourPassword123!" -p 1433:1433 --name sqlserver-taskorganizer -d mcr.microsoft.com/mssql/server:2022-latest
```

2. Set your connection string with User Secrets, so it never lands in the repo:

```
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=TaskOrganizerDb;User Id=sa;Password=YourPassword123!;TrustServerCertificate=True"
```

3. Apply the migrations:

```
dotnet ef database update
```

4. Run the app:

```
dotnet run
```

Then open the URL shown in the console and register an account to get your own board.

> Migrations run automatically on startup in non-Development environments, which is how the Azure deployment sets itself up. Locally you apply them yourself with step 3.
