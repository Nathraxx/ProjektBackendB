To rebuild the database and run AppRazor or AppMvc

1. Create the database. With Terminal in folder _scripts 
   E.g. database name: sql-friends, database type: sqlserver, server: docker, default user: dbo, application: ../AppRazor

   macOs
   ./database-rebuild-all.sh sql-friends sqlserver docker dbo ../AppRazor
   ./database-rebuild-all.sh sql-friends mysql docker dbo ../AppRazor
   ./database-rebuild-all.sh sql-friends postgresql docker dbo ../AppRazor
   
   Windows
   ./database-rebuild-all.ps1 sql-friends sqlserver docker dbo ../AppRazor
   ./database-rebuild-all.ps1 sql-friends mysql docker dbo ../AppRazor
   ./database-rebuild-all.ps1 sql-friends postgresql docker dbo ../AppRazor

   Ensure no errors from build, migration or database update

2. With SQL Server (mssql) extension you can now connect to the database
   Use connection string from user secrets:
   connection string corresponding to Tag
   "sql-friends.<db_type>.docker.root"

3. Use SQL Server (mssql) extension to execute SQL script DbContext/SqlScripts/<db_type>/initDatabase.sql

4. Run either web application

   AppRazor:
   Open a Terminal in folder AppRazor and run:
   dotnet run --launch-profile http
   Open http://localhost:5183

   AppMvc:
   Open a Terminal in folder AppMvc and run:
   dotnet run --launch-profile http
   Open http://localhost:5204

5. Use the Seed page in the application to seed the database.
   AppRazor Seed page: http://localhost:5183/Members/Seed
   AppMvc Seed page: http://localhost:5204/Seed/Seed
   Verify the seed on the Overview page.
