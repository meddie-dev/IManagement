INSERT INTO Categories (CategoryID, CategoryName, IsArchived)
VALUES
(1, 'Accessories', 0),
(2, 'Consumable', 0),
(3, 'Electrics Part', 0),
(4, 'Engine Parts', 0);


-- 50 items distributed roughly evenly among 4 categories
INSERT INTO Items (ItemID, ItemName, CategoryID, Quantity, ReorderLevel, IsArchived, DateAdded)
VALUES
(1, 'Air Filter', 2, 50, 10, 0, '2025-09-01'),
(2, 'Oil Filter', 2, 40, 10, 0, '2025-09-05'),
(3, 'Brake Pad', 2, 60, 15, 0, '2025-09-10'),
(4, 'Brake Disc', 2, 30, 10, 0, '2025-09-12'),
(5, 'Spark Plug', 3, 100, 15, 0, '2025-09-15'),
(6, 'Starter Motor', 3, 20, 5, 0, '2025-09-20'),
(7, 'Battery', 3, 25, 8, 0, '2025-09-22'),
(8, 'Headlight Bulb', 3, 50, 10, 0, '2025-09-25'),
(9, 'Seat Cover', 1, 60, 10, 0, '2025-09-28'),
(10, 'Floor Mat', 1, 40, 8, 0, '2025-09-30'),
(11, 'Mirror', 1, 20, 5, 0, '2025-10-01'),
(12, 'Phone Holder', 1, 30, 5, 0, '2025-10-02'),
(13, 'Timing Belt', 4, 15, 5, 0, '2025-09-18'),
(14, 'Piston', 4, 25, 5, 0, '2025-09-20'),
(15, 'Cylinder Head', 4, 10, 2, 0, '2025-09-21'),
(16, 'Camshaft', 4, 15, 3, 0, '2025-09-22'),
(17, 'Crankshaft', 4, 12, 2, 0, '2025-09-23'),
(18, 'Valve', 4, 20, 4, 0, '2025-09-24'),
(19, 'Fuel Injector', 4, 30, 8, 0, '2025-09-25'),
(20, 'Air Cleaner', 2, 25, 5, 0, '2025-09-26'),
(21, 'Alloy Wheel', 1, 15, 3, 0, '2025-09-27'),
(22, 'Steel Rim', 1, 20, 5, 0, '2025-09-28'),
(23, 'Wheel Bearing', 1, 35, 6, 0, '2025-09-29'),
(24, 'Brake Line', 2, 40, 5, 0, '2025-09-30'),
(25, 'Brake Fluid', 2, 50, 15, 0, '2025-10-01'),
(26, 'Coil Spring', 1, 40, 8, 0, '2025-10-02'),
(27, 'Shock Absorber', 1, 50, 10, 0, '2025-10-03'),
(28, 'Ball Joint', 1, 20, 5, 0, '2025-10-04'),
(29, 'Stabilizer Bar', 1, 20, 3, 0, '2025-10-05'),
(30, 'Bushing', 1, 10, 2, 0, '2025-10-06'),
(31, 'Link Rod', 1, 15, 3, 0, '2025-10-07'),
(32, 'Upper Mount', 1, 18, 4, 0, '2025-10-08'),
(33, 'Lower Arm', 1, 22, 5, 0, '2025-10-09'),
(34, 'LED Strip Light', 1, 45, 9, 0, '2025-10-10'),
(35, 'Car Perfume', 1, 100, 20, 0, '2025-10-11'),
(36, 'Keychain', 1, 80, 15, 0, '2025-10-12'),
(37, 'Mirror Charm', 1, 30, 5, 0, '2025-10-13'),
(38, 'Dashboard Ornament', 1, 25, 5, 0, '2025-10-14'),
(39, 'All-Season Tire', 2, 50, 10, 0, '2025-10-05'),
(40, 'Sport Tire', 2, 40, 8, 0, '2025-09-05'),
(41, 'Off-Road Tire', 2, 30, 5, 0, '2025-09-25'),
(42, 'Winter Tire', 2, 25, 5, 0, '2025-08-26'),
(43, 'Tubeless Tire', 2, 35, 7, 0, '2025-09-28'),
(44, 'Performance Tire', 2, 15, 3, 0, '2025-09-15'),
(45, 'Racing Tire', 2, 20, 2, 0, '2025-10-03'),
(46, 'Heavy-Duty Tire', 2, 12, 3, 0, '2025-10-09'),
(47, 'Fuse', 3, 100, 20, 0, '2025-10-08'),
(48, 'Relay', 3, 40, 10, 0, '2025-10-05'),
(49, 'Switch', 3, 60, 12, 0, '2025-10-09'),
(50, 'Ignition Coil', 3, 18, 4, 0, '2025-09-25');

INSERT INTO ItemStockBatches (ItemID, Quantity, DateAdded)
SELECT ItemID, Quantity, DATEADD(MONTH, -2, GETDATE())
FROM Items
WHERE ItemID BETWEEN 1 AND 50;

INSERT INTO Roles (RoleID, RoleName)
VALUES
(1, 'Admin'),
(2, 'Staff');

INSERT INTO [Users	] (UserID, Username, Password, RoleID, TwoFactorPassword, RoleName, Email)
VALUES
(1, 'admin', 'admin123', 1, NULL, 'Admin', 'admin@example.com'),
(2, 'staff1', 'staff123', 2, NULL, 'Staff', 'staff1@example.com'),
(3, 'staff2', 'staff123', 2, NULL, 'Staff', 'staff2@example.com');
