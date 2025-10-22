-- Categories
CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    IsArchived BIT NOT NULL DEFAULT 0
);

-- Items
CREATE TABLE Items (
    ItemID INT PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    Quantity INT NOT NULL,
    ReorderLevel INT NOT NULL,
    IsArchived BIT NOT NULL DEFAULT 0,
    DateAdded DATETIME NOT NULL,
);

-- ItemBatches
CREATE TABLE ItemStockBatches (
    BatchID INT IDENTITY PRIMARY KEY,
    ItemID INT NOT NULL,
    Quantity INT NOT NULL,
    DateAdded DATETIME NOT NULL,
);

-- Roles
CREATE TABLE Roles (
    RoleID INT PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL
);

-- Users
CREATE TABLE [Users] (
    UserID INT PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(100) NOT NULL,
    RoleID INT NOT NULL,
    TwoFactorPassword NVARCHAR(50) NULL,
    RoleName NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
);

CREATE TABLE Archive (
    ArchiveID INT IDENTITY PRIMARY KEY,
    ItemID INT NOT NULL,
    ItemName NVARCHAR(100) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    ArchivedDate DATETIME NOT NULL
);

CREATE TABLE Report (
    LogID INT IDENTITY PRIMARY KEY,
    ItemID INT NOT NULL,
    BatchID INT NOT NULL,
    StockType NVARCHAR(10) NOT NULL, -- "Old" or "New"
    ItemName NVARCHAR(100) NOT NULL,
    OriginalQuantity INT NOT NULL,
    NewQuantity INT NOT NULL,
    ChangeDate DATETIME NOT NULL

);

CREATE TABLE OtpInfo (
    UserID INT PRIMARY KEY,
    Otp NVARCHAR(10) NOT NULL,
    ExpiresAt DATETIME NOT NULL,
    Attempts INT NOT NULL DEFAULT 0
);