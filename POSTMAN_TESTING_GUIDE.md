# Postman Testing Guide – Department Module

Base URL: `http://localhost:5186`  
(or `https://localhost:7010` if running the https profile)

---

## 1. POST /Department — Create a Department

**Purpose:** Add a new department to the database.

### Request

| Field  | Value                    |
|--------|--------------------------|
| Method | `POST`                   |
| URL    | `http://localhost:5186/Department` |
| Body   | raw → JSON               |

```json
{
  "name": "Computer Science",
  "location": "Building A",
  "phoneNumber": "01012345678",
  "manager": "Dr. Ahmed"
}
```

### Expected Response

**Status:** `201 Created`

```json
{
  "id": 1,
  "name": "Computer Science",
  "location": "Building A",
  "phoneNumber": "01012345678",
  "manager": "Dr. Ahmed",
  "students": []
}
```

---

## 2. POST /Department — Create a Second Department

Add another department so you can test GetAll with multiple records.

```json
{
  "name": "Mathematics",
  "location": "Building B",
  "phoneNumber": "01098765432",
  "manager": "Dr. Sara"
}
```

**Expected Response:** `201 Created` with `"id": 2`

---

## 3. POST /Department — Test Unique Name Constraint

Try to create a department with the same name as an existing one.

```json
{
  "name": "Computer Science",
  "location": "Building C",
  "phoneNumber": "01111111111",
  "manager": "Dr. Ali"
}
```

### Expected Response

**Status:** `500 Internal Server Error`

The database will throw a unique constraint violation because `Name` must be unique. The response body will contain an error message referencing a unique index violation.

> **What this proves:** The `HasIndex(d => d.Name).IsUnique()` Fluent API configuration is working correctly.

---

## 4. GET /Department/{id} — Get Department by ID

### Request

| Field  | Value                              |
|--------|------------------------------------|
| Method | `GET`                              |
| URL    | `http://localhost:5186/Department/1` |

### Expected Response

**Status:** `200 OK`

```json
{
  "id": 1,
  "name": "Computer Science",
  "location": "Building A",
  "phoneNumber": "01012345678",
  "manager": "Dr. Ahmed",
  "students": []
}
```

---

## 5. GET /Department/{id} — Not Found Case

### Request

URL: `http://localhost:5186/Department/999`

### Expected Response

**Status:** `404 Not Found`

```
Department with ID 999 not found.
```

---

## 6. GET /Department — Custom GetAll (DTO Response)

This is the key endpoint. It returns the DTO — not the raw model.

### Request

| Field  | Value                          |
|--------|--------------------------------|
| Method | `GET`                          |
| URL    | `http://localhost:5186/Department` |

### Expected Response (no students yet)

**Status:** `200 OK`

```json
[
  {
    "departmentName": "Computer Science",
    "employeeNames": ["Dr. Ahmed"],
    "studentsCount": 0,
    "msg": "Normal"
  },
  {
    "departmentName": "Mathematics",
    "employeeNames": ["Dr. Sara"],
    "studentsCount": 0,
    "msg": "Normal"
  }
]
```

> **What this proves:**
> - The response is a DTO, not the raw `Department` model (no `id`, no circular reference)
> - `employeeNames` is populated from the `Manager` field
> - `msg` is `"Normal"` when `studentsCount` is 0 or 1

---

## 7. PUT /Department/{id} — Update a Department

### Request

| Field  | Value                              |
|--------|------------------------------------|
| Method | `PUT`                              |
| URL    | `http://localhost:5186/Department/1` |
| Body   | raw → JSON                         |

```json
{
  "id": 1,
  "name": "Computer Science",
  "location": "Building A – Updated",
  "phoneNumber": "01099999999",
  "manager": "Dr. Ahmed"
}
```

### Expected Response

**Status:** `204 No Content`  
(Empty body — this is correct for a PUT)

Verify the update by calling `GET /Department/1` again — you should see the new location and phone number.

---

## 8. PUT /Department/{id} — ID Mismatch Case

Send a body where the `id` field doesn't match the URL.

URL: `http://localhost:5186/Department/1`

```json
{
  "id": 99,
  "name": "Computer Science",
  "location": "Building X",
  "phoneNumber": "000",
  "manager": "Nobody"
}
```

### Expected Response

**Status:** `400 Bad Request`

```
ID in URL does not match ID in body.
```

---

## 9. DELETE /Department/{id} — Delete a Department

### Request

| Field  | Value                              |
|--------|------------------------------------|
| Method | `DELETE`                           |
| URL    | `http://localhost:5186/Department/2` |

### Expected Response

**Status:** `204 No Content`

Verify by calling `GET /Department/2` — you should get `404 Not Found`.

---

## 10. GET /Department — Verify "Overloaded" Msg

To test the `"Overloaded"` case you need students linked to a department.  
Since there is no Student endpoint, insert students directly via SQL in SSMS or Azure Data Studio:

```sql
INSERT INTO Students (Name, Email, DepartmentId) VALUES ('Ali Hassan', 'ali@test.com', 1);
INSERT INTO Students (Name, Email, DepartmentId) VALUES ('Mona Khaled', 'mona@test.com', 1);
```

Then call `GET /Department` again.

### Expected Response

```json
[
  {
    "departmentName": "Computer Science",
    "employeeNames": ["Dr. Ahmed"],
    "studentsCount": 2,
    "msg": "Overloaded"
  }
]
```

> **What this proves:** `studentsCount > 1` triggers `"Overloaded"` correctly.

---

## Summary Table

| # | Method | URL | Expected Status | Key Thing Tested |
|---|--------|-----|-----------------|------------------|
| 1 | POST | `/Department` | 201 | Create department |
| 2 | POST | `/Department` | 201 | Create second department |
| 3 | POST | `/Department` (duplicate name) | 500 | Unique constraint on Name |
| 4 | GET | `/Department/1` | 200 | GetByID via repository |
| 5 | GET | `/Department/999` | 404 | Not found handling |
| 6 | GET | `/Department` | 200 | DTO response, Msg = "Normal" |
| 7 | PUT | `/Department/1` | 204 | Update department |
| 8 | PUT | `/Department/1` (id mismatch) | 400 | ID validation |
| 9 | DELETE | `/Department/2` | 204 | Delete department |
| 10 | GET | `/Department` (after adding students) | 200 | Msg = "Overloaded" |
