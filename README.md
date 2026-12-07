# StudentRecordWebApp

An ASP.NET Core MVC web application for managing student marks, with a role-based login for invigilators and students, backed by SQL Server through ADO.NET.

## Features

- **Login** with username and password, checked against a `Users` table. The user's role (`Invigilator` or `Student`) decides where they are sent after signing in. Session state (30-minute idle timeout) holds the signed-in user.
- **Invigilator view**
  - List all students with roll number, name, marks, an active/inactive status and a show/hide toggle for each student's stored password.
  - Add a student (name and five subject marks).
  - Edit a student's marks.
  - Delete a student (with a confirmation page).
  - View a student's details.
  - Toggle a student between Active and Inactive.
- **Student view** - a student signs in and sees only their own record (marks, total and grade).
- **Validation** - server-side data annotations: name is required (max 30 characters) and each subject mark must be between 1 and 100. Client-side validation uses jQuery Validation.
- **Computed results** - total marks and a grade (A+, A, B+, B or Failed) are calculated from the five subject marks in the `Student` model.
- **Logout** that clears the session.

## Tech stack

- .NET 8 / ASP.NET Core MVC (C#)
- Razor views with Bootstrap and jQuery (bundled in `wwwroot/lib`)
- SQL Server, accessed with `Microsoft.Data.SqlClient` (ADO.NET, no ORM)
- Layered structure: Controllers, Services, Repositories

## Project structure

```
StudentRecordWebApp-Solution.sln
StudentRecordWebApp/
  Controllers/    Account (login/logout), Invigilator (CRUD), Student, Home
  Models/         Student, User, LoginViewModel, ErrorViewModel
  Services/       IStudentService, StudentService
  Repositories/   IStudentRepository, StudentRepository (SqlConnection / stored procedures)
  Views/          Razor views for Account, Invigilator, Student, Home, Shared
  wwwroot/        Static files and client libraries
  Program.cs      Service registration, session setup and routing
  appsettings.json
```

The default route is `Account/Login`.

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (any edition, including LocalDB or Express)

### Setup

1. Clone the repository:

   ```
   git clone https://github.com/vineesha-dev0912/StudentRecordWebApp-Solution.git
   cd StudentRecordWebApp-Solution/StudentRecordWebApp
   ```

2. Create a database and set the connection string `ConnStrMVC` in `appsettings.json`. The default is:

   ```json
   "ConnectionStrings": {
     "ConnStrMVC": "Server=.;Database=StudentDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

3. Create the database objects the code expects (see below).

4. Run the app:

   ```
   dotnet run
   ```

### Database objects the code expects

**This repository does not include a SQL schema script.** You need to create the following yourself. The names below are taken from the C# code; column types are not defined in the repository, so choose suitable ones.

Tables:

- `Users` - `Id`, `Username`, `Password`, `Role` (`Invigilator` or `Student`)
- `Students` - `Id`, `RollNumber`, `Name`, `Password`, `Maths`, `Physics`, `Chemistry`, `English`, `Programming`, `IsActive`

Stored procedures:

- `AddStudent` (`@Name`, `@Maths`, `@Physics`, `@Chemistry`, `@English`, `@Programming`)
- `UpdateStudentMarks` (`@RollNumber`, `@Maths`, `@Physics`, `@Chemistry`, `@English`, `@Programming`)
- `DeleteStudent` (`@RollNumber`)
- `GetAllStudents` - returns `RollNumber`, `Name`, `Password`, the five marks and `IsActive`
- `GetStudentByRollNumber` (`@RollNumber`) - returns `Id`, `RollNumber`, `Name`, the five marks and `IsActive`

Login queries `Users` directly, and the active/inactive toggle updates `Students.IsActive` with an inline `UPDATE`. A student who signs in is matched to their record by comparing the login username to `Students.Name` (active students only), so a student's `Users.Username` must equal their `Students.Name`.

## Screenshots

_Screenshots coming soon._

## Known limitations

- Passwords are stored and compared as plain text in the `Users` table; there is no hashing. The `Students` table also holds a password, and the invigilator list can reveal it.
- There is no authorization check on the controllers. The Invigilator and Student pages rely on the session set at login but do not verify it, so the Invigilator URLs can be opened without signing in.
- The login query uses parameters (no SQL injection), but the app has no account lockout, registration or password-reset flow.
- Students are linked to their login by name, not by an ID.
- No database schema or seed script is included, and there are no automated tests.
- No search, filtering or pagination on the student list.

## License

Released under the [MIT License](LICENSE).

## Author

Vineesha Albert A

- GitHub: https://github.com/vineesha-dev0912
- LinkedIn: https://www.linkedin.com/in/vineeshaalbert/
