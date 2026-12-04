# WebAPI - Assignment 1 and Task 02

HTTP web service to manage courses using ASP.NET Core Web API (Code First).

## Run

```
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
```

If you already created the first migration before Task 02, add a new one instead:

```
dotnet ef migrations add AddDepartments
dotnet ef database update
```

Then run:

```
dotnet run
```

Swagger is at `https://localhost:7100/swagger`.

> Change the connection string in `appsettings.json` if your SQL Server instance is different.

## Course table

| Column | Type | Nulls |
|---|---|---|
| ID | int | No |
| Crs_name | nvarchar(50) | Yes |
| crs_desc | nvarchar(150) | Yes |
| Duration | int | Yes |

## Endpoints

| Method | URL | Result |
|---|---|---|
| GET | /api/courses | 200 + list / 404 |
| GET | /api/courses/{id} | 200 + course / 404 |
| GET | /api/courses/name/{name} | 200 + course / 404 |
| POST | /api/courses | 201 / 400 |
| PUT | /api/courses/{id} | 204 / 400 / 404 |
| DELETE | /api/courses/{id} | 200 + list / 404 |

## Task 02

One department has many courses (`Course.DepartmentID` is the foreign key).

| Method | URL | Result |
|---|---|---|
| GET | /api/departments/serialization | Department name + no of courses (customized serialization) |
| GET | /api/departments/dto | Department name + no of courses (using DTO) |
| POST | /api/departments | 201 / 400 |

The data is seeded with `HasData` (3 departments and 5 courses).
`Courses` now work with the database (`AppDbContext`) instead of a static list, with the same status codes.
When adding a course with POST, don't send `id`, the database generates it.

### API documentation (Postman)

Import `Postman/CoursesApi.postman_collection.json` in Postman (Import > select the file).
Every request has a description and example responses. To publish the docs: open the collection, click the
`...` menu, then **View documentation** and **Publish**.

Theory answers are in [THEORY.md](THEORY.md).
