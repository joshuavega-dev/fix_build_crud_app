# Student Records App (Week3_Prototype)

A Windows Forms app that adds, views, updates and deletes students
in a SQL Server LocalDB database. All data is fictional.

## What you need
- Windows, Visual Studio with the .NET desktop workload
- SQL Server LocalDB (comes with Visual Studio)

## How to set up
1. Open SQL Server Object Explorer and create a database named `Week4Db`.
2. Run `setup.sql` once on that database.
3. Open `Week3_Prototype.slnx` and restore NuGet packages.
4. Press F5.

## Project files
- `Form1.cs` - the window and button handlers
- `StudentRepository.cs` - Student, StudentValidator, StudentRepository
- `setup.sql` - makes the Students table with sample data
