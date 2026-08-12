USE OnlineBusTicketDB;
GO

-- 1. Disable constraints
EXEC sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';
GO

-- 2. Delete all data
EXEC sp_MSForEachTable 'DELETE FROM ?';
GO

-- 3. Reseed identity columns
EXEC sp_MSForEachTable 'IF OBJECTPROPERTY(OBJECT_ID(''?''), ''TableHasIdentity'') = 1 DBCC CHECKIDENT(''?'', RESEED, 0)';
GO

-- 4. Re-enable constraints
EXEC sp_MSForEachTable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';
GO

-- 5. Insert 3 Companies
INSERT INTO TblCompany (CompanyName, ContactPhone, CreatedBy, CreatedDate, IsActive) VALUES 
('JJ Express', '0912345678', 1, GETDATE(), 1),
('Elite Express', '0987654321', 1, GETDATE(), 1),
('Mandalar Min', '0955555555', 1, GETDATE(), 1);
GO

-- 6. Insert 3 Buses for each Company (Total 9 buses)
INSERT INTO TblBus (OperatorID, BusName, BusType, PlateNumber, TotalSeats, CreatedBy, CreatedDate, IsActive, IsDeleted) VALUES 
(1, 'JJ VIP 1', 'VIP', 'YGN-1111', 45, 1, GETDATE(), 1, 0),
(1, 'JJ VIP 2', 'VIP', 'YGN-1112', 45, 1, GETDATE(), 1, 0),
(1, 'JJ 2+1', '2+1', 'YGN-1113', 30, 1, GETDATE(), 1, 0),

(2, 'Elite VIP 1', 'VIP', 'MDY-2221', 45, 1, GETDATE(), 1, 0),
(2, 'Elite VIP 2', 'VIP', 'MDY-2222', 45, 1, GETDATE(), 1, 0),
(2, 'Elite 2+1', '2+1', 'MDY-2223', 30, 1, GETDATE(), 1, 0),

(3, 'MM VIP 1', 'VIP', 'NPT-3331', 45, 1, GETDATE(), 1, 0),
(3, 'MM VIP 2', 'VIP', 'NPT-3332', 45, 1, GETDATE(), 1, 0),
(3, 'MM 2+1', '2+1', 'NPT-3333', 30, 1, GETDATE(), 1, 0);
GO

-- 7. Insert 5 Stations
INSERT INTO TblBusStation (CityName, TerminalName, CreatedBy, CreatedDate, IsActive) VALUES 
('Yangon', 'Aungmingalar', 1, GETDATE(), 1),
('Mandalay', 'Kwe Se Kan', 1, GETDATE(), 1),
('Naypyidaw', 'Bawga Thiri', 1, GETDATE(), 1),
('Bagan', 'Nyaung U', 1, GETDATE(), 1),
('Taunggyi', 'Aye Thar Yar', 1, GETDATE(), 1);
GO

-- 8. Insert Routes based on these 5 stations
-- We will create a few sensible routes
-- 1->2 (Yangon -> Mandalay)
-- 2->1 (Mandalay -> Yangon)
-- 1->3 (Yangon -> Naypyidaw)
-- 3->1 (Naypyidaw -> Yangon)
-- 1->4 (Yangon -> Bagan)
-- 1->5 (Yangon -> Taunggyi)
INSERT INTO TblRoute (DepartureLocationID, ArrivalLocationID, DistanceKm, CreatedBy, CreatedDate, IsActive) VALUES 
(1, 2, 600, 1, GETDATE(), 1),
(2, 1, 600, 1, GETDATE(), 1),
(1, 3, 350, 1, GETDATE(), 1),
(3, 1, 350, 1, GETDATE(), 1),
(1, 4, 620, 1, GETDATE(), 1),
(1, 5, 700, 1, GETDATE(), 1);
GO

-- 9. Insert Schedules for the new routes and buses
-- Let's assign buses to these routes
INSERT INTO TblSchedule (RouteID, BusID, DepartureDateTime, ArrivalDateTime, TicketPrice, Status, CreatedBy, CreatedDate, IsActive) VALUES 
-- Route 1 (YGN -> MDY)
(1, 1, DATEADD(day, 1, GETDATE()), DATEADD(hour, 8, DATEADD(day, 1, GETDATE())), 25000, 'Active', 1, GETDATE(), 1),
(1, 4, DATEADD(day, 1, GETDATE()), DATEADD(hour, 8, DATEADD(day, 1, GETDATE())), 24000, 'Active', 1, GETDATE(), 1),

-- Route 2 (MDY -> YGN)
(2, 2, DATEADD(day, 1, GETDATE()), DATEADD(hour, 8, DATEADD(day, 1, GETDATE())), 25000, 'Active', 1, GETDATE(), 1),
(2, 5, DATEADD(day, 1, GETDATE()), DATEADD(hour, 8, DATEADD(day, 1, GETDATE())), 24000, 'Active', 1, GETDATE(), 1),

-- Route 3 (YGN -> NPT)
(3, 3, DATEADD(day, 1, GETDATE()), DATEADD(hour, 5, DATEADD(day, 1, GETDATE())), 15000, 'Active', 1, GETDATE(), 1),
(3, 7, DATEADD(day, 1, GETDATE()), DATEADD(hour, 5, DATEADD(day, 1, GETDATE())), 16000, 'Active', 1, GETDATE(), 1),

-- Route 4 (NPT -> YGN)
(4, 8, DATEADD(day, 2, GETDATE()), DATEADD(hour, 5, DATEADD(day, 2, GETDATE())), 16000, 'Active', 1, GETDATE(), 1),

-- Route 5 (YGN -> Bagan)
(5, 6, DATEADD(day, 2, GETDATE()), DATEADD(hour, 9, DATEADD(day, 2, GETDATE())), 30000, 'Active', 1, GETDATE(), 1),

-- Route 6 (YGN -> Taunggyi)
(6, 9, DATEADD(day, 2, GETDATE()), DATEADD(hour, 12, DATEADD(day, 2, GETDATE())), 35000, 'Active', 1, GETDATE(), 1);
GO
