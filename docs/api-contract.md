# ExpenseTracker API Contract

## 1. Overview

This document defines the shared REST API contract for the ExpenseTracker application.

The API contract is implemented independently in 4 backend technologies:

1. ASP.NET Core Web API Controllers
2. ASP.NET Core Minimal API
3. Django REST Framework
4. FastAPI

All implementations must follow the same:

- Endpoint definitions
- HTTP methods and status codes
- Request and response structures
- Validation rules
- Business rules
- Filtering, sorting, and pagination behavior
- Error response structure

The purpose is to compare backend frameworks while maintaining identical application behavior.

## 2. API Conventions

### Base URL

```text
/api/v1
```

### Content Type

```http
Content-Type: application/json
Accept: application/json
```

### Naming Conventions

- Endpoints use plural resource names.
- JSON properties use camelCase.
- URL paths use lowercase.
- Dates use ISO 8601 format (`YYYY-MM-DD`).
- Category types use `Income` or `Expense`.

### API Resources

| Resource | Description |
|---|---|
| Categories | Manage income and expense categories |
| Transactions | Manage financial transactions |
| Summary | Retrieve financial summary |

## 3. Categories API

### 3.1 Get All Categories

Retrieve all categories.

```http
GET /api/v1/categories
```

**Success Response — 200 OK**

```json
[
  {
    "id": 1,
    "name": "Salary",
    "type": "Income"
  },
  {
    "id": 2,
    "name": "Food",
    "type": "Expense"
  }
]
```

### 3.2 Get Category By ID

```http
GET /api/v1/categories/{id}
```

**Success Response — 200 OK**

```json
{
  "id": 1,
  "name": "Salary",
  "type": "Income"
}
```

**Possible Errors:**

- `404 Not Found`: Category does not exist.

### 3.3 Create Category

```http
POST /api/v1/categories
```

**Request Body**

```json
{
  "name": "Freelance",
  "type": "Income"
}
```

**Success Response — 201 Created**

```json
{
  "id": 3,
  "name": "Freelance",
  "type": "Income"
}
```

**Validation Rules:**

- Name is required.
- Name must not exceed 100 characters.
- Name cannot contain only whitespace.
- Leading and trailing whitespace must be trimmed.
- Type must be `Income` or `Expense`.
- The combination of name and type must be unique.

**Possible Errors:**

- `400 Bad Request`: Invalid input.
- `409 Conflict`: A category with the same name and type already exists.

### 3.4 Update Category

```http
PUT /api/v1/categories/{id}
```

**Request Body**

```json
{
  "name": "Freelance Work",
  "type": "Income"
}
```

**Success Response — 200 OK**

```json
{
  "id": 3,
  "name": "Freelance Work",
  "type": "Income"
}
```

**Request Rules:**
- name is required.
- type is required.
- Both properties must be provided in every PUT request.
- name must not exceed 100 characters.
- name cannot contain only whitespace.
- Leading and trailing whitespace must be trimmed.
- type must be either Income or Expense.
- The combination of name and type must be unique.
- Both name and type can be updated in the same request.
- Category type can only be changed if no transactions reference the category.

**Business Rules:**
- Category name can be changed.
- Category type can be changed only when no transactions reference the category.
- The new name and type combination must remain unique.
- Leading and trailing whitespace must be trimmed.

**Possible Errors:**
- `400 Bad Request`: Invalid input.
- `404 Not Found`: Category does not exist.
- `409 Conflict`: Duplicate category name and type.
- `409 Conflict`: Category type cannot be changed because transactions reference it.

### 3.5 Delete Category

```http
DELETE /api/v1/categories/{id}
```

**Success Response — 204 No Content**

**Business Rules:**

- A category can be deleted if no transactions reference it.
- A category cannot be deleted while transactions reference it.
- Predefined categories follow the same deletion rules as other categories.

**Possible Errors:**

- `404 Not Found`: Category does not exist.
- `409 Conflict`: Category is referenced by existing transactions.

## 4. Transactions API

### 4.1 Get All Transactions

```http
GET /api/v1/transactions
```

The endpoint supports filtering, searching, sorting, and pagination.

#### Query Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| categoryId | integer | No | Filter by category |
| startDate | date | No | Filter from date |
| endDate | date | No | Filter through date |
| search | string | No | Case-insensitive partial title search |
| sortBy | string | No | Sorting field |
| sortDirection | string | No | ASC or DESC |
| page | integer | No | Page number |
| pageSize | integer | No | Number of items per page |

#### Supported Sorting Fields

- `transactionDate`
- `amount`

`createdAt` is not supported in the MVP.

#### Default Values

| Parameter | Default |
|---|---|
| sortBy | transactionDate |
| sortDirection | DESC |
| page | 1 |
| pageSize | 10 |
| Maximum pageSize | 100 |

#### Example Request

```http
GET /api/v1/transactions?categoryId=2&startDate=2026-01-01&endDate=2026-01-31&search=food&sortBy=amount&sortDirection=DESC&page=1&pageSize=10
```

#### Filtering Rules

- All supplied filters are combined using AND.
- Category filtering matches the supplied category ID.
- Date filtering uses inclusive boundaries.
- Search performs case-insensitive partial matching against the transaction title.
- An empty search parameter is treated as no search filter.

#### Date Range Rules

| startDate | endDate | Behavior |
|---|---|---|
| Not provided | Not provided | All dates |
| Provided | Not provided | From startDate onward |
| Not provided | Provided | Through endDate |
| Provided | Provided | Inclusive date range |

If both dates are provided, `startDate` must not be later than `endDate`.

#### Pagination Rules

- Page must be greater than or equal to 1.
- Page size must be between 1 and 100.
- An out-of-range page returns an empty items array.
- Sorting is applied before pagination.

#### Success Response — 200 OK

```json
{
  "items": [
    {
      "id": 10,
      "categoryId": 2,
      "categoryName": "Food",
      "type": "Expense",
      "title": "Lunch",
      "description": "Lunch with colleagues",
      "amount": 150.00,
      "transactionDate": "2026-01-15"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3
}
```

The `type` property is derived from the associated category. It is not stored independently in the transactions table.

### 4.2 Get Transaction By ID

```http
GET /api/v1/transactions/{id}
```

**Success Response — 200 OK**

```json
{
  "id": 10,
  "categoryId": 2,
  "categoryName": "Food",
  "type": "Expense",
  "title": "Lunch",
  "description": "Lunch with colleagues",
  "amount": 150.00,
  "transactionDate": "2026-01-15"
}
```

**Possible Errors:**

- `404 Not Found`: Transaction does not exist.

### 4.3 Create Transaction

```http
POST /api/v1/transactions
```

**Request Body**

```json
{
  "categoryId": 2,
  "title": "Lunch",
  "description": "Lunch with colleagues",
  "amount": 150.00,
  "transactionDate": "2026-01-15"
}
```

**Success Response — 201 Created**

```json
{
  "id": 10,
  "categoryId": 2,
  "categoryName": "Food",
  "type": "Expense",
  "title": "Lunch",
  "description": "Lunch with colleagues",
  "amount": 150.00,
  "transactionDate": "2026-01-15"
}
```

**Validation Rules:**

- Category ID is required and must reference an existing category.
- Title is required.
- Title must not exceed 150 characters.
- Title cannot contain only whitespace.
- Leading and trailing whitespace in the title must be trimmed.
- Description is optional.
- Description must not exceed 500 characters.
- Description whitespace must be trimmed.
- Empty description is allowed.
- Amount must be greater than zero.
- Amount uses decimal precision.
- Transaction date is required.
- Past, current, and future dates are allowed.

**Business Rules:**

- Transaction type is derived from the associated category.
- Transaction type must not be provided in the creation request.
- Category ID is assigned during creation.

**Possible Errors:**

- `400 Bad Request`: Invalid input.
- `404 Not Found`: Category does not exist.

### 4.4 Update Transaction

```http
PUT /api/v1/transactions/{id}
```

**Request Body**

```json
{
  "title": "Updated Lunch",
  "description": "Lunch at a restaurant",
  "amount": 180.00,
  "transactionDate": "2026-01-16"
}
```

**Success Response — 200 OK**

```json
{
  "id": 10,
  "categoryId": 2,
  "categoryName": "Food",
  "type": "Expense",
  "title": "Updated Lunch",
  "description": "Lunch at a restaurant",
  "amount": 180.00,
  "transactionDate": "2026-01-16"
}
```

**Request Rules:**
- All editable properties must be present in every PUT request:

Property | Required | Null Allowed | Description |
|---|---|---|---|
| title | Yes | No | Transaction title |
| description | Yes | Yes | Optional description |
| amount | Yes | No | Positive transaction amount
| transactionDate       | Yes    | No   | Transaction date                           |

**Additional rules:**
- title must not exceed 150 characters.
- title cannot contain only whitespace.
- Leading and trailing whitespace in the title must be trimmed.
- description can be a string, null, or an empty string.
- Description whitespace must be trimmed.
- amount must be greater than zero.
- transactionDate is required.
- categoryId is not an editable property and must not be included in the update request.
- Transaction type continues to be derived from the associated category.
- categoryId must not be included in the request body.
- If categoryId is provided, return 400 Bad Request.
- This rule applies even if the provided value matches the transaction's current categoryId.

Description Behavior:
 Request Value | Expected Behavior |
|---|---|
| "description": "Lunch" | Save the supplied description |
| "description": null | Clear the existing description and store NULL |
| "description": "" | Clear the existing description and store an empty string |
| Property omitted | Return 400 Bad Request |
| 

**Business Rules:**
- Title can be updated.
- Description can be updated.
- Amount can be updated.
- Transaction date can be updated.
- Category ID cannot be changed.
- Transaction type remains derived from the associated category.

**Possible Errors:**
- `400 Bad Request`: Invalid input.
- `404 Not Found`: Transaction does not exist.

### 4.5 Delete Transaction

```http
DELETE /api/v1/transactions/{id}
```

**Success Response — 204 No Content**

**Possible Errors:**

- `404 Not Found`: Transaction does not exist.

## 5. Financial Summary API

### 5.1 Get Financial Summary

Retrieve total income, total expenses, and balance.

```http
GET /api/v1/summary
```

#### Query Parameters

| Parameter | Type | Required | Description |
|---|---|---|---|
| startDate | date | No | Summary start date |
| endDate | date | No | Summary end date |

The date range rules are identical to transaction date filtering.

#### Success Response — 200 OK

```json
{
  "totalIncome": 15000.00,
  "totalExpenses": 3500.00,
  "balance": 11500.00
}
```

#### Calculation Rules

```text
Total Income = Sum of Income transactions

Total Expenses = Sum of Expense transactions

Balance = Total Income - Total Expenses
```

- Transaction type is determined through the associated category.
- Start and end dates are inclusive.
- If neither date is provided, all transactions are included.
- If no transactions match the selected date range, all values return zero.
- Summary calculations are independent of transaction list filters, search, sorting, and pagination.

**Possible Errors:**

- `400 Bad Request`: Invalid date range.

## 6. Error Handling

All implementations must return a consistent error response structure.

### Error Response Format

```json
{
  "status": 400,
  "code": "VALIDATION_ERROR",
  "message": "One or more validation errors occurred.",
  "errors": {
    "title": [
      "Title is required."
    ],
    "amount": [
      "Amount must be greater than zero."
    ]
  }
}
```

### Standard Error Codes

| HTTP Status | Error Code | Description |
|---|---|---|
| 400 | VALIDATION_ERROR | Invalid request data or query parameters |
| 404 | RESOURCE_NOT_FOUND | Requested resource does not exist |
| 409 | RESOURCE_CONFLICT | Business rule or uniqueness conflict |
| 500 | INTERNAL_SERVER_ERROR | Unexpected server error |

### Error Handling Rules

- Validation errors must identify the invalid fields when applicable.
- Business rule violations must return meaningful messages.
- Database implementation details must not be exposed.
- Unexpected errors must return a generic internal server error response.

## 7. HTTP Status Codes

| Operation | Success Status |
|---|---|
| GET collection | 200 OK |
| GET resource | 200 OK |
| POST resource | 201 Created |
| PUT resource | 200 OK |
| DELETE resource | 204 No Content |

## 8. API Business Rules Summary

### Categories

- Unique combination of name and type.
- Category type must be Income or Expense.
- Categories with associated transactions cannot be deleted.
- Category type cannot be changed while transactions exist.
- Category renaming is allowed if uniqueness is preserved.

### Transactions

- Amount must be greater than zero.
- Every transaction must reference an existing category.
- Category cannot be changed after transaction creation.
- Transaction type is derived from Category.Type.
- Transaction date may be in the past, present, or future.

### Filtering and Pagination

- Multiple filters are combined using AND.
- Date range boundaries are inclusive.
- Title search is case-insensitive and supports partial matching.
- Default sorting is transactionDate DESC.
- Page defaults to 1.
- Page size defaults to 10 and cannot exceed 100.
- Out-of-range pages return empty items with pagination metadata.

### Financial Summary

- Income and expenses are calculated from transaction records.
- Balance equals income minus expenses.
- Summary date filters are independent of transaction list filters.

### PUT Request Semantics

All PUT endpoints in the MVP follow full-update semantics.
This means:
- Every editable property must be included in the request body.
- Omitted editable properties are considered invalid.
- Optional business values may accept null when explicitly allowed.
- null is different from an omitted property.
- Immutable properties must not be modified through PUT.
- Partial updates are not supported by these endpoints.
 
These rules must be implemented consistently across all four backend implementations.

## 9. Out of Scope

The following API capabilities are excluded from the MVP:

- Authentication and authorization.
- Multi-user support.
- Multi-currency operations.
- Currency conversion.
- Recurring transactions.
- Budget management.
- Notifications.
- Bank integrations.
- Frontend-specific endpoints.

## 10. Cross-Implementation Requirements

All four implementations must:

1. Expose the same endpoints.
2. Accept equivalent request payloads.
3. Return equivalent response structures.
4. Apply identical validation rules.
5. Enforce identical business rules.
6. Return consistent HTTP status codes.
7. Support identical filtering, sorting, and pagination behavior.
8. Calculate financial summaries using identical rules.

Differences in framework conventions must not change externally observable API behavior.

## 11. Document Status

**Status:** Proposed MVP API Contract

**Applies to:**
- ASP.NET Core Web API
- ASP.NET Core Minimal API
- Django REST Framework
- FastAPI

**Related Documents:**
- `business-rules.md`
- `database-design.md`
- `README.md`
