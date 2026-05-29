### Example CRM DB/API

This project was built with [.NET](https://dotnet.microsoft.com/en-us/), the .NET Entity Framework, C#, and [PostgreSQL](https://www.postgresql.org/).

Because I have a Mac, I have been running the PostgreSQL DB with Homebrew.
1. Start up PostgreSQL with:
```
brew services start postgresql
```
2. Create the DB with:
```
createdb crmdb
```
3. Run the following .NET commands in sequence to build the project, update the DB schemata, and start the API:
```
dotnet build
dotnet ef database update
dotnet run
```
