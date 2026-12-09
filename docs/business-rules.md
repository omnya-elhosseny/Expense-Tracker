# ExpenseTracker — Business Rules

## 1. Introduction

### 1.1 Purpose
This document defines the business rules and functional constraints of the ExpenseTracker application.
It serves as the shared reference for all 4 implementations:
1. ASP.NET Core Web API (Controllers)
2. ASP.NET Core Minimal API
3. Django REST Framework
4. FastAPI

All implementations must follow the same business rules and produce equivalent business behavior, regardless of their internal architecture or framework-specific implementation.

### 1.2 Application Scope
ExpenseTracker is a single-user personal finance tracking application.
The MVP supports:
- Category Management
- Transaction Management
- Transaction Filtering and Searching
- Sorting and Pagination
- Basic Financial Summary

### 1.3 General Constraints
- The application supports a single currency.
- The exact currency has not been specified yet.
- Multi-currency transactions and currency conversion are not supported.
- Authentication and authorization are outside the MVP scope.
- The application does not support multiple users.

---

## 2. Category Business Rules

Categories classify financial transactions into Income or Expense.
### 2.1 Category Rules

| ID | Rule |
|---|---|
| CAT-01 | Every category must have a name. |
| CAT-02 | Category name must not exceed 100 characters. |
| CAT-03 | Category type must be either `Income` or `Expense`. |
| CAT-04 | Category names must be unique within the same type. |
| CAT-05 | The same name may exist under different types. |
| CAT-06 | A category cannot be deleted while transactions are associated with it. |
| CAT-07 | A category's type cannot be changed while transactions are associated with it. |

### 2.2 Category Name Updates
- Category names can be updated even when transactions are associated with the category.
- The category type remains unchanged during a name update.
- A name update must preserve the uniqueness constraint.
- An update that creates a duplicate name within the same type must be rejected.

### 2.3 Category Deletion
- Categories can be deleted only when no transactions reference them.
- Attempting to delete a category with associated transactions must be rejected.
- This restriction applies to both predefined and user-created categories.

---

## 3. Transaction Business Rules
A transaction represents one financial operation classified as Income or Expense.

### 3.1 Transaction Fields

| Field | Requirement |
|---|---|
| Title | Required, maximum 150 characters. |
| Description | Optional, maximum 500 characters. |
| Amount | Required, greater than zero. |
| CategoryId | Required, must reference an existing category. |
| TransactionDate | Required, date of the financial operation. |
| CreatedAt | Generated automatically when the transaction is created. |

### 3.2 Transaction Rules

| ID | Rule |
|---|---|
| TRX-01 | Transaction title is required and cannot contain only whitespace. |
| TRX-02 | Transaction amount must be greater than zero. |
| TRX-03 | Monetary values must use decimal precision, not floating-point types. |
| TRX-04 | Every transaction must belong to exactly one category. |
| TRX-05 | Transaction type is derived from its associated category type. |
| TRX-06 | A transaction cannot reference a non-existing category. |
| TRX-07 | Transaction information can be updated, subject to the defined update restrictions. |
| TRX-08 | Transaction category cannot be changed after creation. |

### 3.3 Text Validation
- Leading and trailing whitespace must be trimmed from Title and Description.
- Title cannot be empty after trimming.
- Description may be omitted or empty.
- Maximum lengths are evaluated after trimming.

### 3.4 Amount Validation
- Amount must be greater than zero.
- Amount must be represented using decimal types.
- PostgreSQL must use `NUMERIC(18,2)` for transaction amounts.
- Negative and zero amounts are invalid.

### 3.5 Transaction Type
Transaction type is not stored independently in the Transactions table.
It is determined by the associated category:
- Category type `Income` means the transaction is Income.
- Category type `Expense` means the transaction is Expense.
This avoids inconsistent transaction and category types.

### 3.6 Transaction Date
- TransactionDate is required.
- Past, current, and future dates are allowed.
- No restriction is applied to future transaction dates.

### 3.7 Transaction Updates
The following fields can be updated:
- Title
- Description
- Amount
- TransactionDate

The following restriction applies:
- CategoryId cannot be changed after transaction creation.
Updating Amount or TransactionDate must be reflected in subsequent financial summaries and transaction queries.

---

## 4. Financial Summary Rules
The financial summary provides three basic financial values.
### 4.1 Summary Values
1. Total Income
2. Total Expenses
3. Balance
Advanced reports, including monthly summaries and category breakdowns, are outside the MVP scope.

### 4.2 Calculation Rules
**Total Income
The sum of amounts belonging to transactions associated with Income categories within the selected date range.

**Total Expenses
The sum of amounts belonging to transactions associated with Expense categories within the selected date range.

**Balance
`Balance = Total Income - Total Expenses`

### 4.3 Summary Date Range
- The summary supports a user-specified date range.
- StartDate is optional.
- EndDate is optional.
- If both are provided, transactions within the inclusive date range are included.
- If only StartDate is provided, transactions from that date onward are included.
- If only EndDate is provided, transactions up to that date are included.
- If neither is provided, all transactions are included.
- StartDate must not be later than EndDate when both are provided.

### 4.4 Summary Filter Independence
- Financial summary calculations are independent of transaction list filters.
- Category filters, title search, sorting, and pagination applied to the transaction list must not affect summary calculations.
- The summary date range applies independently to the summary calculation.

### 4.5 Empty Database Behavior
When no matching transactions exist:
- Total Income = 0
- Total Expenses = 0
- Balance = 0

---

## 5. Transaction Filtering, Sorting, and Pagination
The transaction list supports filtering, searching, sorting, and pagination.

### 5.1 Filtering Rules

| ID | Rule |
|---|---|
| FLT-01 | Transactions can be filtered by CategoryId. |
| FLT-02 | Transactions can be filtered by StartDate and EndDate. |
| FLT-03 | Transactions can be searched by Title. |
| FLT-04 | Multiple filters can be combined in one request using AND logic. |

### 5.2 Date Filtering
- StartDate is optional.
- EndDate is optional.
- Both dates are inclusive.
- StartDate must not be later than EndDate when both are provided.
- Supplying only one date applies the corresponding open-ended date range.

### 5.3 Title Search
- Search is performed against the transaction Title.
- Search is case-insensitive.
- Partial title matching is supported.
- For example, searching for `salary` must also match `Salary`.

### 5.4 Sorting Rules
Supported sorting fields:
- `transactionDate`
- `amount`
- `createdAt`

Supported directions:
- `asc`
- `desc`

Default sorting:
`transactionDate desc`

Transactions with the latest transaction date appear first.

### 5.5 Pagination Rules

| Setting | Value |
|---|---|
| Default Page | 1 |
| Default Page Size | 10 |
| Maximum Page Size | 100 |

Additional rules:
- Page must be greater than or equal to 1.
- PageSize must be between 1 and 100.
- Sorting must be applied before pagination.
- If the requested page is outside the available result range, an empty items list is returned.
- Out-of-range page requests do not produce a validation error.

The pagination response should provide enough information to describe the requested page and the overall result set, including:

- Items
- Page
- PageSize
- TotalCount
- TotalPages

---

## 6. Initial Categories and Database Seeding

### 6.1 Predefined Categories
The database must be initialized with the following predefined categories.
**Income Categories**

| Name | Type |
|---|---|
| Salary | Income |
| Freelance | Income |
| Investment | Income |
| Other Income | Income |

**Expense Categories**

| Name | Type |
|---|---|
| Food | Expense |
| Transportation | Expense |
| Bills | Expense |
| Shopping | Expense |
| Healthcare | Expense |
| Entertainment | Expense |
| Other Expense | Expense |

Total predefined categories: 11.

### 6.2 Predefined Category Management
- Predefined categories can be renamed.
- Predefined categories can be deleted when no transactions reference them.
- Predefined category types cannot be changed while transactions reference them.
- The same category uniqueness and deletion rules apply to predefined and user-created categories.

### 6.3 Idempotent Seeding
Database seeding must be idempotent.
The seeding process must:
- Create predefined categories during initial database setup.
- Avoid creating duplicate categories when the application restarts.
- Avoid recreating predefined categories intentionally deleted by the user.
- Preserve user modifications to existing predefined categories.

The implementation must track whether initial seeding has already been completed, rather than relying only on checking whether individual category names currently exist.

Each framework may use its own appropriate mechanism to track seed completion, provided the resulting behavior is equivalent.

---

## 7. Currency Rules
- The application supports one currency only.
- The exact currency has not yet been selected.
- All transaction amounts use the same currency.
- Currency conversion is not supported.
- Individual transactions do not have a separate currency field in the MVP.
- Financial summaries must not combine different currencies.

---

## 8. Business Rule Consistency Across Implementations
All 4 implementations must comply with this document.

Framework-specific differences in implementation are acceptable, but business behavior must remain equivalent.
The following must be consistent:
- Validation behavior
- Category management restrictions
- Transaction creation and update rules
- Financial calculations
- Date range behavior
- Search and filtering behavior
- Sorting and pagination behavior
- Initial category seeding

Business rules must be covered by tests in each implementation.

---

## 9. Future Considerations
The following decisions are intentionally deferred or excluded from the MVP:
- Exact application currency.
- Authentication and authorization.
- Multi-user support.
- Multi-currency support.
- Monthly financial reports.
- Category-based financial breakdowns.
- Budget management.
- Recurring transactions.

These features may be considered in future iterations without changing the agreed MVP scope.