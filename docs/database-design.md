# Database Design

## 1. Overview

ExpenseTracker uses a relational database to manage income and expense categories and their associated financial transactions.

The database design consists of two main entities:

- `Categories`
- `Transactions`

The design is shared across all 4 implementations:

1. ASP.NET Core Web API
2. ASP.NET Core Minimal API
3. Django REST Framework
4. FastAPI

All implementations use PostgreSQL and follow the same database schema and business rules.

## 2. Database Technology

| Component | Technology |
|---|---|
| Database | PostgreSQL |
| Primary Key | INT |
| Financial Amount | NUMERIC(18,2) |
| Category Type | PostgreSQL ENUM |
| Relationships | Foreign Keys |

Each implementation uses an independent database:

- `expense_aspnet_db`
- `expense_minimal_db`
- `expense_drf_db`
- `expense_fastapi_db`

## 3. Database Entities

### 3.1 Categories

The `categories` table stores the categories used to classify financial transactions.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| id | INT | PRIMARY KEY, NOT NULL | Unique category identifier |
| name | VARCHAR(100) | NOT NULL | Category name |
| type | category_type | NOT NULL | Income or Expense |

**Business Rules:**

- Category name is required.
- Category name must not exceed 100 characters.
- Whitespace-only names are not allowed.
- Category type must be either `Income` or `Expense`.
- The combination of `name` and `type` must be unique.
- The same name can exist for different category types.
- A category cannot be deleted while transactions reference it.
- A category type cannot be changed while transactions reference it.
- A category can be renamed if the new name does not violate the uniqueness constraint.

### 3.2 Transactions

The `transactions` table stores income and expense records.

| Column | Data Type | Constraints | Description |
|---|---|---|---|
| id | INT | PRIMARY KEY, NOT NULL | Unique transaction identifier |
| category_id | INT | NOT NULL, FOREIGN KEY | Associated category |
| title | VARCHAR(150) | NOT NULL | Transaction title |
| description | VARCHAR(500) | NULL | Optional transaction description |
| amount | NUMERIC(18,2) | NOT NULL | Transaction amount |
| transaction_date | DATE | NOT NULL | Date the transaction occurred |

**Business Rules:**

- Transaction title is required.
- Title must not exceed 150 characters.
- Whitespace-only titles are not allowed.
- Leading and trailing whitespace should be trimmed.
- Description is optional and must not exceed 500 characters.
- Amount must be greater than zero.
- Category ID must reference an existing category.
- Transaction date is required.
- Past, current, and future transaction dates are allowed.
- Category ID cannot be changed after transaction creation.
- Title, description, amount, and transaction date can be updated.

### Transaction Type

The transaction type is not stored in the `transactions` table.

Instead, it is derived from the associated category:

`transactions.category_id → categories.id → categories.type`

This avoids storing duplicated information and prevents inconsistencies between transaction type and category type.

## 4. Relationships

### Category and Transaction

Relationship: **One-to-Many**

- One category can have multiple transactions.
- Each transaction belongs to exactly one category.

The foreign key is stored in the `transactions` table.

```text
categories
----------
id (PK)
name
type

       1
       |
       |
       *
transactions
------------
id (PK)
category_id (FK)
title
description
amount
transaction_date
```

## 5. Database Constraints

### 5.1 Primary Keys

- `categories.id` is the primary key of the categories table.
- `transactions.id` is the primary key of the transactions table.

Both use PostgreSQL `INT`.

### 5.2 Unique Constraint

Category names must be unique within the same category type.

```sql
UNIQUE (name, type)
```

Examples:

| Name | Type | Allowed |
|---|---|---|
| Other | Income | Yes |
| Other | Expense | Yes |
| Salary | Income | Yes |
| Salary | Income | No — duplicate |

### 5.3 Check Constraints

Category names cannot be empty or whitespace-only:

```sql
CHECK (length(trim(name)) > 0)
```

Transaction titles cannot be empty or whitespace-only:

```sql
CHECK (length(trim(title)) > 0)
```

Transaction amounts must be positive:

```sql
CHECK (amount > 0)
```

### 5.4 Foreign Key Constraint

```sql
FOREIGN KEY (category_id)
REFERENCES categories(id)
ON DELETE RESTRICT
ON UPDATE RESTRICT
```

This ensures:

- A transaction cannot reference a non-existent category.
- A category cannot be deleted while referenced by transactions.
- A category ID cannot be updated while referenced by transactions.

## 6. PostgreSQL ENUM

Category type uses a PostgreSQL ENUM because the allowed values are limited to two predefined options.

```sql
CREATE TYPE category_type AS ENUM (
    'Income',
    'Expense'
);
```

This prevents invalid category types from being stored.

## 7. Proposed SQL Schema

```sql
CREATE TYPE category_type AS ENUM (
    'Income',
    'Expense'
);

CREATE TABLE categories (
    id INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    type category_type NOT NULL,

    CONSTRAINT uq_categories_name_type
        UNIQUE (name, type),

    CONSTRAINT ck_categories_name_not_blank
        CHECK (length(trim(name)) > 0)
);

CREATE TABLE transactions (
    id INT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
    category_id INT NOT NULL,
    title VARCHAR(150) NOT NULL,
    description VARCHAR(500),
    amount NUMERIC(18,2) NOT NULL,
    transaction_date DATE NOT NULL,

    CONSTRAINT fk_transactions_category
        FOREIGN KEY (category_id)
        REFERENCES categories(id)
        ON DELETE RESTRICT
        ON UPDATE RESTRICT,

    CONSTRAINT ck_transactions_title_not_blank
        CHECK (length(trim(title)) > 0),

    CONSTRAINT ck_transactions_amount_positive
        CHECK (amount > 0)
);
```

**Note:** Application-level validation should trim category names and transaction titles before storing them. The database checks prevent blank values but do not automatically normalize stored values.

## 8. Data Types Decisions

| Attribute | Selected Type | Reason |
|---|---|---|
| IDs | INT | Sufficient for the expected MVP scale |
| Category Name | VARCHAR(100) | Matches business requirements |
| Category Type | ENUM | Limited allowed values |
| Transaction Title | VARCHAR(150) | Matches business requirements |
| Description | VARCHAR(500) | Optional contextual information |
| Amount | NUMERIC(18,2) | Exact decimal representation for financial values |
| Transaction Date | DATE | Only the transaction calendar date is required |

Floating-point types must not be used for financial amounts.

## 9. Timestamps

The MVP does not include:

- `CreatedAt`
- `UpdatedAt`

The current product requirements do not need these timestamps.

Consequently, `createdAt` is not a supported transaction sorting option in the MVP.

## 10. Indexing Strategy

Indexes are intentionally deferred until after the MVP.

Potential indexing candidates:

| Column | Query Pattern |
|---|---|
| `category_id` | Filter transactions by category |
| `transaction_date` | Date range filtering and sorting |
| `title` | Case-insensitive partial search |

After the MVP, query performance should be evaluated using PostgreSQL `EXPLAIN ANALYZE` and representative data.

For partial title searches such as `ILIKE '%keyword%'`, PostgreSQL trigram indexing (`pg_trgm`) may be evaluated.

Indexes should be introduced based on measured performance rather than assumptions.

## 11. Financial Summary

Financial summary values are calculated from transactions and their associated categories.

- Total Income: Sum of transactions belonging to Income categories.
- Total Expenses: Sum of transactions belonging to Expense categories.
- Balance: Total Income minus Total Expenses.

The category type is obtained through a join with the categories table.

```sql
SELECT
    c.type,
    COALESCE(SUM(t.amount), 0) AS total
FROM transactions t
JOIN categories c ON c.id = t.category_id
GROUP BY c.type;
```

Financial summary calculations support optional date filtering.

The database does not store separate balance, income, or expense totals.

## 12. Initial Categories

The application starts with the following predefined categories.

**Income:**
- Salary
- Freelance
- Investment
- Other Income

**Expense:**
- Food
- Transportation
- Bills
- Shopping
- Healthcare
- Entertainment
- Other Expense

Seeding requirements:

- Initial categories are created during the first setup.
- Seeding must be idempotent.
- Restarting the application must not duplicate categories.
- User-deleted categories must not be recreated automatically.
- User modifications must be preserved.

## 13. Design Decisions Summary

| Decision | Selected Approach |
|---|---|
| Database | PostgreSQL |
| Main Entities | Categories, Transactions |
| Primary Keys | INT |
| Category Type | PostgreSQL ENUM |
| Amount | NUMERIC(18,2) |
| Category–Transaction Relationship | One-to-Many |
| Foreign Key Delete Behavior | RESTRICT |
| Foreign Key Update Behavior | RESTRICT |
| Category Uniqueness | UNIQUE(name, type) |
| Transaction Type | Derived from Category |
| Timestamps | Excluded from MVP |
| Indexes | Deferred until after MVP |
| Transaction CreatedAt Sorting | Excluded from MVP |

## 14. Out of Scope

The following are excluded from the current database design:

- User and identity tables
- Authentication and authorization
- Multi-user relationships
- Multi-currency support
- Recurring transactions
- Budget management
- Audit history
- Bank integration

---

**Document Status:** Proposed MVP Database Design

**Scope:** Shared database design for all four ExpenseTracker implementations.
