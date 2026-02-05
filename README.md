# Many-to-Many Relationship in ASP.NET Core (EF Core)

## What is a Many-to-Many relationship?

A **many-to-many** relationship means that each record in one table can be related to **multiple** records in another table, and vice versa.

## Real-world example

**Students ↔ Courses**

- A student can enroll in many courses.
- A course can have many students.

To implement this in a relational database, we typically use a **join table** (also called a linking/bridge table) that contains foreign keys for both sides (e.g., `StudentCourse`).

## Tech Stack

- ASP.NET Core WeAPI
- Entity Framework Core
- SQL Server (Local)

## How it works (tables)

- `Students`
- `Courses`
- `StudentCourses` (Join Table) with:
  - `StudentId` (FK -> Students)
  - `CourseId`  (FK -> Courses)
  - Composite Primary Key: (`StudentId`, `CourseId`)

## Run the project

1. Update the connection string in `appsettings.json`
2. Run migrations:
   - `Add-Migration Init`
   - `Update-Database`
3. Run the project.
