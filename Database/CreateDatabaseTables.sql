-- Order Processing System


CREATE DATABASE OrderProcessingDB;

USE OrderProcessingDB;
GO

-- 2. Create the item code sequence
CREATE SEQUENCE dbo.ItemCodeSequence
    AS INT
    START WITH 1
    INCREMENT BY 1;

-- 3. Create Users table
CREATE TABLE dbo.Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    EmailAddress NVARCHAR(100) NOT NULL UNIQUE
);

-- 4. Create Items table
CREATE TABLE dbo.Items
(
    ItemCode NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Items_ItemCode
        DEFAULT ('IT' + FORMAT(NEXT VALUE FOR dbo.ItemCodeSequence, '000')),
        ItemName NVARCHAR(100) NOT NULL,
        UnitPrice DECIMAL(10,2) NOT NULL,
        CONSTRAINT PK_Items
        PRIMARY KEY (ItemCode),
        CONSTRAINT CK_Items_UnitPrice
        CHECK (UnitPrice >= 0)
);

-- 5. Create Orders table
CREATE TABLE dbo.Orders
(
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CustomerName NVARCHAR(100) NOT NULL,
    TotalAmount DECIMAL(12,2) NOT NULL DEFAULT 0,
    CONSTRAINT CK_Orders_TotalAmount
    CHECK (TotalAmount >= 0)
);

-- 6. Create OrderDetails table
CREATE TABLE dbo.OrderDetails
(
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ItemCode NVARCHAR(20) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL,
    LineTotal AS (UnitPrice * Quantity) PERSISTED,
    CONSTRAINT FK_OrderDetails_Orders
    FOREIGN KEY (OrderId)
    REFERENCES dbo.Orders(OrderId),
    CONSTRAINT FK_OrderDetails_Items
    FOREIGN KEY (ItemCode)
    REFERENCES dbo.Items(ItemCode),
    CONSTRAINT CK_OrderDetails_Quantity
    CHECK (Quantity > 0),
    CONSTRAINT CK_OrderDetails_UnitPrice
    CHECK (UnitPrice >= 0),
    CONSTRAINT UQ_OrderDetails_Order_Item
    UNIQUE (OrderId, ItemCode)
);

-- 7. Verify database tables
SELECT
    TABLE_SCHEMA,
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- 8. Verify item code sequence
SELECT
    name AS SequenceName,
    start_value AS StartValue,
    increment AS IncrementValue
FROM sys.sequences
WHERE name = 'ItemCodeSequence';
GO
