CREATE DATABASE OrderProcessingDB;
GO

USE OrderProcessingDB;

CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    EmailAddress NVARCHAR(100) NOT NULL UNIQUE
);


CREATE TABLE Items
(
    ItemCode NVARCHAR(20) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,

    CONSTRAINT CK_Items_UnitPrice
        CHECK (UnitPrice >= 0)
);


CREATE TABLE Orders
(
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CustomerName NVARCHAR(100) NOT NULL,
    TotalAmount DECIMAL(12,2) NOT NULL DEFAULT 0,

    CONSTRAINT CK_Orders_TotalAmount
        CHECK (TotalAmount >= 0)
);


CREATE TABLE OrderDetails
(
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ItemCode NVARCHAR(20) NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Quantity INT NOT NULL,

    LineTotal AS (UnitPrice * Quantity) PERSISTED,

    CONSTRAINT FK_OrderDetails_Orders
        FOREIGN KEY (OrderId)
        REFERENCES Orders(OrderId),

    CONSTRAINT FK_OrderDetails_Items
        FOREIGN KEY (ItemCode)
        REFERENCES Items(ItemCode),

    CONSTRAINT CK_OrderDetails_Quantity
        CHECK (Quantity > 0),

    CONSTRAINT CK_OrderDetails_UnitPrice
        CHECK (UnitPrice >= 0),

    CONSTRAINT UQ_OrderDetails_Order_Item
        UNIQUE (OrderId, ItemCode)
);


SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';