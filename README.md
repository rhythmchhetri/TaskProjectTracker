# Task & Project Tracker

A C# console app for managing tasks in a project. Built for CET2007 Systems Design and Development (Scenario 3).

## Features

- Add normal tasks, bugs and features, each with a unique ID
- Set a due date, priority and assignee
- Update status: To Do, In Progress, Done
- Search by ID, assignee or title word
- Sort by priority or due date (manual or built-in sort)
- Save tasks to a JSON file and load them on start
- Export overdue and upcoming (next 7 days) tasks to CSV
- Log task creation and status updates to a text file

## How to run

You need Visual Studio 2026 with .NET 10.

1. Clone this repository
2. Open `TaskTracker/TaskTracker.slnx`
3. Press **Ctrl+F5**
4. Type a menu number and press Enter. `0` exits

Dates are typed as `dd/MM/yyyy`.

The app creates a `Data` folder next to the program (`bin/Debug/net10.0/Data`):

- `tasks.json`: saved tasks
- `log.txt`: activity log
- `report.csv`: exported report

## Tests

In Visual Studio choose **Test > Run All Tests**. GitHub Actions also runs the tests on every push.

## Design choices

**Classes.** `BugTask` and `FeatureTask` inherit from `TaskItem`, so all tasks can be kept in one list. Each one shows its own extra details.

**Design patterns**

- **Singleton** (`Logger`): the whole app writes to one log through one object
- **Factory** (`TaskItemFactory`): one place decides which kind of task to create
- **Observer** (`StatusLogObserver`): `TaskManager` tells it when a status changes, so logging stays separate

**Interfaces.** `ILogger` and `IRepository<T>` are passed into the classes that need them. This makes testing easier.

**Search.** Assignee and title use linear search. ID uses binary search on a copy sorted by ID.

**Sorting.** Insertion sort is written by hand (O(n^2)) and can be compared with the built-in sort (O(n log n)).

**Errors.** A damaged data file does not crash the app. If the JSON cannot be read, a `.bad` copy is kept.

## Diagrams

### Class diagram

![Class diagram](docs/ClassDiagram.png)

### Sequence diagram: adding a task

![Sequence diagram](docs/SequenceDiagram.png)

## Folders

- `TaskTracker/TaskTracker`: the app (`Models`, `Services`, `Interfaces`)
- `TaskTracker/TaskTracker.Tests`: unit tests
- `docs`: diagrams
