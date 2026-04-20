# DreamHome Case Study - .NET 9 API using ADO.NET and Oracle

This project is a simple .NET 9 API based on the DreamHome case study. It demonstrates how to access an **Oracle** relational database using **ADO.NET**. The project includes examples of:

- the **connected layer** of ADO.NET using `OracleConnection`, `OracleCommand`, and `OracleDataReader`
- the **disconnected layer** of ADO.NET using `OracleDataAdapter` and `DataTable`
- the use of the micro-ORM **Dapper** to simplify data mapping
- calling Oracle **stored procedures**
- calling an Oracle **function**

The purpose of the project is to show modern programmatic SQL access from a .NET API without using Entity Framework Core.

## Project Structure

The main folders and classes are as follows:

### Controllers

#### `DreamHomeController`

This is the API controller class. It defines the six endpoints exposed by the application and delegates the database work to the Oracle service layer.

The controller provides the following endpoints:

1. **Get all branches** using the connected layer of ADO.NET
2. **Get all branches** using the disconnected layer of ADO.NET
3. **Get all branches** using Dapper
4. **Get all properties managed by a given `staffNo`** using a stored procedure that returns JSON
5. **Get all properties managed by a given `staffNo`** using a stored procedure that returns a `SYS_REFCURSOR`
6. **Get the count of properties managed by a given `staffNo`** using an Oracle function

### Services

#### `IOracleServices`

This interface defines the operations supported by the Oracle service layer. It separates the controller from the implementation and makes the design cleaner and easier to maintain.

#### `OracleServices`

This class contains the database access logic. It reads the Oracle connection string from configuration and makes the required calls to Oracle.

It demonstrates:

- **ADO.NET connected access**  
  using `OracleConnection`, `OracleCommand`, and `OracleDataReader`

- **ADO.NET disconnected access**  
  using `OracleDataAdapter` and `DataTable`

- **Dapper-based access**  
  using `QueryAsync<T>` to execute SQL and automatically map rows to objects

- **stored procedure calls**  
  including procedures that return JSON in a `CLOB` and procedures that return a `SYS_REFCURSOR`

- **function calls**  
  including handling Oracle numeric return values, which are commonly returned to .NET as `OracleDecimal`

### Models

The `Models` folder contains the application classes used to represent the returned data.

#### `Branch`

Represents a branch record with the properties:

- `BranchNo`
- `Street`
- `City`
- `Postcode`

#### `PropertyForRent`

Represents a property record returned from the stored procedure that retrieves properties for a given staff member.

## Endpoints

The API exposes the following endpoints.

### 1. Get all branches using ADO.NET (connected layer)

`GET /DreamHome/GetAllBranches`

This endpoint runs a normal SQL `SELECT` statement and reads the results one row at a time using `OracleDataReader`.

### 2. Get all branches using ADO.NET (disconnected layer)

`GET /DreamHome/GetAllBranchesDisconnected`

This endpoint runs the same SQL query but uses `OracleDataAdapter` to fill a `DataTable` in memory. The rows are then mapped to `Branch` objects.

### 3. Get all branches using Dapper

`GET /DreamHome/GetAllBranches-Dapper`

This endpoint runs the same SQL query using Dapper, which automatically maps the returned rows to a sequence of `Branch` objects.

### 4. Get all properties for a given staff member using a stored procedure that returns JSON

`GET /DreamHome/GetPropertiesByStaffNoJson?staffNo=SG37`

This endpoint calls an Oracle stored procedure that returns JSON in a `CLOB`. The CLOB is read in .NET and returned directly as JSON.

### 5. Get all properties for a given staff member using a stored procedure that returns a `SYS_REFCURSOR`

`GET /DreamHome/GetPropertiesByStaffNoRefCursor?staffNo=SG37`

This endpoint calls an Oracle stored procedure that returns a `SYS_REFCURSOR`. The cursor is read row by row and mapped to `PropertyForRent` objects.

### 6. Get the count of properties for a given staff member using an Oracle function

`GET /DreamHome/GetPropertyCountForStaff?staffNo=SG37`

This endpoint calls an Oracle function that returns an integer count. In .NET, the return value is handled as an `OracleDecimal` and converted to a C# integer.

## ADO.NET Approaches Illustrated

This project shows three important ways of accessing Oracle from .NET.

### Connected layer

The connected layer uses:

- `OracleConnection`
- `OracleCommand`
- `OracleDataReader`

The connection remains open while the rows are being read from the database.

### Disconnected layer

The disconnected layer uses:

- `OracleConnection`
- `OracleCommand`
- `OracleDataAdapter`
- `DataTable`

The query is executed by the adapter, the results are copied into memory, and the application then works with the in-memory table.

### Dapper

Dapper is a lightweight micro-ORM built on top of ADO.NET. It still uses an open database connection, but it simplifies object mapping by automatically converting returned rows into instances of the target class.

## Configuration

The Oracle connection string is read from configuration using the key:

`OracleDb`

A typical connection string in `appsettings.json` would look like this:

`"ConnectionStrings": { "OracleDb": "User Id=dreamhome;Password=<your_password>;Data Source=localhost:1521/FREEPDB1;" }`

## How to Run the Project

### Option 1: Use an existing Oracle instance

If you already have access to an Oracle database, configure the `OracleDb` connection string in `appsettings.json` so that it points to your Oracle user, password, host, port, and service name.

### Option 2: Use the free Oracle Docker image

If you do not have access to an Oracle instance, you can run Oracle locally using Docker.

#### Step 1: Download and run the Oracle Docker image

Run the following command:

`docker run -d --name oracle-free -p 1521:1521 -p 5500:5500 -e ORACLE_PWD=<your_password> container-registry.oracle.com/database/free:latest`

This starts an Oracle container locally and exposes:

- port `1521` for database connections
- port `5500` for the Oracle management interface

The `ORACLE_PWD` environment variable sets the password for the Oracle administrative accounts in the container.

#### Step 2: Open the Docker Desktop **Exec** tab and start SQL*Plus

In the **Exec** tab, run:

`sqlplus / as sysdba`

This opens SQL*Plus inside the container.

#### Step 3: Switch to the pluggable database and create the `dreamhome` user

Run the following SQL:

`ALTER SESSION SET CONTAINER = FREEPDB1;`

`CREATE USER dreamhome IDENTIFIED BY <your_password>;`

`GRANT CONNECT, RESOURCE TO dreamhome;`

`GRANT UNLIMITED TABLESPACE TO dreamhome;`

This creates the application user/schema that the API will use.

#### Step 4: Connect as the `dreamhome` user

Run:

`sqlplus dreamhome/<your_password>@FREEPDB1`

Replace the password if you used a different one when creating the `dreamhome` user.

#### Step 5: Create the DreamHome tables and data

Create and populate at least the following tables:

- `Branch`
- `PropertyForRent`

Then insert the required sample data.

#### Step 6: Create the PL/SQL stored procedures and function

Create the stored procedures and function described in Chapter 8 of the book in the section on **PL/SQL**.

These are required for the endpoints that demonstrate:

- returning JSON from a stored procedure
- returning a `SYS_REFCURSOR` from a stored procedure
- returning an integer value from a function

### Step 7: Configure the API connection string

In `appsettings.json`, set the Oracle connection string to point to the local Oracle container, for example:

`"ConnectionStrings": { "OracleDb": "User Id=dreamhome;Password=<your_password>;Data Source=localhost:1521/FREEPDB1;" }`

### Step 8: Run the API

Once Oracle is running and the schema objects have been created:

1. Open the project in Visual Studio
2. Restore the NuGet packages
3. Build the solution
4. Run the API
5. Use Swagger UI, Postman, or a browser to call the endpoints

## Notes

- In Oracle, `CREATE TABLE` and other DDL statements commit automatically, but `INSERT`, `UPDATE`, and `DELETE` statements require an explicit `COMMIT` if you want other sessions, such as the API, to see the changes.
- Oracle stored procedures that return JSON through a `CLOB` must be handled carefully in .NET because the output parameter is returned as an `OracleClob`.
- Oracle function return values are often returned to .NET as `OracleDecimal`, even when the PL/SQL function is declared to return `INTEGER`.
- This project intentionally uses ADO.NET rather than Entity Framework Core so that the SQL and PL/SQL interaction is explicit.