# Assignment – Department Module Tasks

## Task 1 – Install Required NuGet Packages
- [x] Install `Microsoft.EntityFrameworkCore`
- [x] Install `Microsoft.EntityFrameworkCore.SqlServer`
- [x] Install `Microsoft.EntityFrameworkCore.Tools`

---

## Task 2 – Create the Student Model
- [x] Create `Models/Student.cs` with basic properties (Id, Name, etc.)
- [x] Add a foreign key `DepartmentId` to link Student to Department

---

## Task 3 – Create the Department Model
- [x] Create `Models/Department.cs` with the following properties:
  - `Id`
  - `Name` (must be unique — enforced via Fluent API or Data Annotations)
  - `Location`
  - `PhoneNumber`
  - `Manager`
  - `Students` → `Collection<Student>` (navigation property)

---

## Task 4 – Create the AppDbContext
- [x] Create `Data/AppDbContext.cs` extending `DbContext`
- [x] Add `DbSet<Department>` and `DbSet<Student>`
- [x] Configure unique constraint on `Department.Name` using Fluent API in `OnModelCreating`

---

## Task 5 – Register DbContext in Program.cs
- [x] Add the connection string to `appsettings.json`
- [x] Register `AppDbContext` with `AddDbContext<AppDbContext>` in `Program.cs`

---

## Task 6 – Create the Generic Repository Interface
- [ ] Create `Repositories/IGenericRepository.cs`
- [ ] Define the following methods:
  - `IEnumerable<T> GetAll()`
  - `T GetByID(int id)`
  - `void Add(T entity)`
  - `void Edit(T entity)`
  - `void Update(T entity)`
  - `void Remove(T entity)`

---

## Task 7 – Implement the Generic Repository
- [ ] Create `Repositories/GenericRepository.cs` implementing `IGenericRepository<T>`
- [ ] Inject `AppDbContext` via constructor
- [ ] Implement all methods using `DbContext` (no direct DbContext calls outside this class)

---

## Task 8 – Register the Generic Repository in Program.cs
- [ ] Register `IGenericRepository<T>` → `GenericRepository<T>` using `AddScoped` with the open generic syntax

---

## Task 9 – Create the Department DTO
- [ ] Create `DTOs/DepartmentDTO.cs` with:
  - `DepartmentName`
  - `List<string> EmployeeNames` (the manager name, or expand as needed)
  - `int StudentsCount`
  - `string Msg` → `"Overloaded"` if `StudentsCount > 1`, otherwise `"Normal"`

---

## Task 10 – Create the DepartmentController
- [ ] Create `Controllers/DepartmentController.cs`
- [ ] Inject `IGenericRepository<Department>` via constructor
- [ ] Implement the following endpoints:
  - `GET /Department` → returns all departments as `DepartmentDTO` (custom GetAll)
  - `GET /Department/{id}` → returns a single department by ID
  - `POST /Department` → adds a new department
  - `PUT /Department/{id}` → updates an existing department
  - `DELETE /Department/{id}` → removes a department

---

## Task 11 – Implement the Custom GetAll Endpoint
- [ ] Map each `Department` to `DepartmentDTO`
- [ ] Populate `EmployeeNames` (e.g., Manager name)
- [ ] Calculate `StudentsCount` from the `Students` navigation property
- [ ] Set `Msg` based on `StudentsCount > 1` → `"Overloaded"` else `"Normal"`

---

## Task 12 – Configure CORS in Program.cs
- [ ] Add a CORS policy using `builder.Services.AddCors(...)`
- [ ] Apply the policy with `app.UseCors(...)` in the middleware pipeline

---

## Task 13 – Add and Apply EF Core Migration
- [ ] Run `Add-Migration InitialCreate` in Package Manager Console
- [ ] Run `Update-Database` to apply the migration

---

## Task 14 – Test All Endpoints
- [ ] Test `GET /Department` returns DTO with correct `Msg` values
- [ ] Test `POST /Department` creates a new department
- [ ] Test `GET /Department/{id}` returns correct department
- [ ] Test `PUT /Department/{id}` updates correctly
- [ ] Test `DELETE /Department/{id}` removes correctly
- [ ] Verify unique constraint on `Name` throws proper error on duplicate
