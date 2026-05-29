-- =============================================
-- Database creation script for Tableware Sales System
-- =============================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TablewareSalesDB')
BEGIN
    ALTER DATABASE TablewareSalesDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TablewareSalesDB;
END
GO

CREATE DATABASE TablewareSalesDB;
GO

USE TablewareSalesDB;
GO

-- =============================================
-- Table: Users
-- Stores user authentication and role information
-- =============================================
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Login NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    MiddleName NVARCHAR(50),
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Guest', 'Client', 'Manager', 'Admin')),
    CONSTRAINT CHK_Login_Length CHECK (LEN(Login) >= 3)
);
GO

-- =============================================
-- Table: Categories
-- Stores product categories
-- =============================================
CREATE TABLE Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(500)
);
GO

-- =============================================
-- Table: Manufacturers
-- Stores manufacturer information
-- =============================================
CREATE TABLE Manufacturers (
    ManufacturerId INT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerName NVARCHAR(100) NOT NULL UNIQUE,
    Country NVARCHAR(50),
    ContactInfo NVARCHAR(200)
);
GO

-- =============================================
-- Table: Products
-- Stores product information with image path
-- =============================================
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    CategoryId INT NOT NULL,
    ManufacturerId INT NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price >= 0),
    Unit NVARCHAR(20) NOT NULL DEFAULT 'шт',
    StockQuantity INT NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    Discount DECIMAL(5,2) NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 100),
    ImagePath NVARCHAR(500),
    CreatedDate DATETIME DEFAULT GETDATE(),
    UpdatedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId) ON DELETE NO ACTION,
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES Manufacturers(ManufacturerId) ON DELETE NO ACTION,
    CONSTRAINT CHK_Price_NonNegative CHECK (Price >= 0)
);
GO

-- =============================================
-- Table: Orders
-- Stores order information
-- =============================================
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    Article NVARCHAR(50) NOT NULL UNIQUE,
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
    DeliveryDate DATETIME,
    Status NVARCHAR(50) NOT NULL CHECK (Status IN ('New', 'Processing', 'Shipped', 'Delivered', 'Cancelled')),
    DeliveryPoint NVARCHAR(200),
    UserId INT,
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE SET NULL
);
GO

-- =============================================
-- Table: OrderItems
-- Stores items in each order
-- =============================================
CREATE TABLE OrderItems (
    OrderItemId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PriceAtOrder DECIMAL(10,2) NOT NULL CHECK (PriceAtOrder >= 0),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE NO ACTION
);
GO

-- =============================================
-- Indexes for performance optimization
-- =============================================
CREATE INDEX IX_Products_CategoryId ON Products(CategoryId);
CREATE INDEX IX_Products_ManufacturerId ON Products(ManufacturerId);
CREATE INDEX IX_Products_StockQuantity ON Products(StockQuantity);
CREATE INDEX IX_Orders_UserId ON Orders(UserId);
CREATE INDEX IX_Orders_Status ON Orders(Status);
CREATE INDEX IX_Orders_OrderDate ON Orders(OrderDate);
CREATE INDEX IX_OrderItems_OrderId ON OrderItems(OrderId);
CREATE INDEX IX_OrderItems_ProductId ON OrderItems(ProductId);
GO

-- =============================================
-- Insert sample data
-- =============================================

-- Insert Categories
INSERT INTO Categories (CategoryName, Description) VALUES
('Ложки', 'Столовые и чайные ложки'),
('Вилки', 'Столовые и десертные вилки'),
('Ножи', 'Столовые и ножи для масла'),
('Наборы', 'Наборы столовых приборов'),
('Чайные ложки', 'Ложки для размешивания чая'),
('Десертные приборы', 'Вилки и ложки для десертов');
GO

-- Insert Manufacturers
INSERT INTO Manufacturers (ManufacturerName, Country, ContactInfo) VALUES
('Alessi', 'Италия', 'info@alessi.com'),
('WMF', 'Германия', 'info@wmf.com'),
('Zwilling', 'Германия', 'info@zwilling.com'),
('Bugatti', 'Италия', 'info@bugatti.com'),
('Gint', 'Россия', 'info@gint.ru'),
('Amefa', 'Нидерланды', 'info@amefa.com');
GO

-- Insert Users
INSERT INTO Users (Login, Password, FirstName, LastName, MiddleName, Role) VALUES
('admin', 'admin123', 'Иван', 'Иванов', 'Иванович', 'Admin'),
('manager', 'manager123', 'Петр', 'Петров', 'Петрович', 'Manager'),
('client', 'client123', 'Сергей', 'Сидоров', 'Сергеевич', 'Client');
GO

-- Insert Products
INSERT INTO Products (ProductName, Description, CategoryId, ManufacturerId, Price, Unit, StockQuantity, Discount, ImagePath) VALUES
('Ложка столовая Alessi', 'Столовая ложка из нержавеющей стали, классический дизайн', 1, 1, 450.00, 'шт', 50, 0, NULL),
('Вилка столовая WMF', 'Столовая вилка из высококачественной стали', 2, 2, 380.00, 'шт', 35, 10, NULL),
('Нож столовый Zwilling', 'Столовый нож с лезвием из специальной стали', 3, 3, 520.00, 'шт', 25, 0, NULL),
('Набор приборов Bugatti', 'Набор из 24 предметов на 6 персон', 4, 4, 3500.00, 'набор', 15, 20, NULL),
('Ложка чайная Gint', 'Чайная ложка с позолотой', 5, 5, 280.00, 'шт', 100, 5, NULL),
('Вилка десертная Amefa', 'Десертная вилка с декоративным рисунком', 6, 6, 320.00, 'шт', 0, 0, NULL),
('Нож для масла Alessi', 'Специальный нож для масла', 3, 1, 290.00, 'шт', 40, 0, NULL),
('Набор чайных ложек WMF', 'Набор из 6 чайных ложек', 5, 2, 1200.00, 'набор', 20, 15, NULL),
('Ложка суповая Zwilling', 'Большая суповая ложка', 1, 3, 410.00, 'шт', 30, 0, NULL),
('Вилка для рыбы Bugatti', 'Специальная вилка для рыбы', 2, 4, 390.00, 'шт', 18, 0, NULL);
GO

-- Insert Orders
INSERT INTO Orders (Article, OrderDate, DeliveryDate, Status, DeliveryPoint, UserId) VALUES
('ORD-001', '2024-01-15', '2024-01-20', 'Delivered', 'г. Москва, ул. Ленина, д. 10', 3),
('ORD-002', '2024-01-18', '2024-01-25', 'Processing', 'г. Санкт-Петербург, пр. Невский, д. 25', 3),
('ORD-003', '2024-01-20', NULL, 'New', 'г. Казань, ул. Баумана, д. 15', NULL);
GO

-- Insert OrderItems
INSERT INTO OrderItems (OrderId, ProductId, Quantity, PriceAtOrder) VALUES
(1, 1, 2, 450.00),
(1, 2, 2, 380.00),
(2, 4, 1, 3500.00),
(2, 5, 4, 280.00),
(3, 3, 3, 520.00);
GO

PRINT 'Database TablewareSalesDB created successfully with sample data.';
GO
