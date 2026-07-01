-- ============================================================
-- Hotel_DB.sql - KTTD Hotel Management System
-- Database: Hotel_DB (MySQL 8.0+)
-- ============================================================
-- Tai khoan mau:
--   Admin      : admin@hotel.com    / Admin123
--   Le tan     : letan@hotel.com    / Letan123
--   Khach hang : customer@hotel.com / Customer123
-- (PasswordHash = SHA-256 base64)
-- ============================================================

CREATE DATABASE IF NOT EXISTS Hotel_DB CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE Hotel_DB;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- -----------------------------------------------------------
-- Table: Employees
-- -----------------------------------------------------------
DROP TABLE IF EXISTS Employees;
CREATE TABLE Employees (
  Id           INT NOT NULL AUTO_INCREMENT,
  Name         LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Role         LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Email        LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PasswordHash LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO Employees (Id, Name, Role, Email, PasswordHash) VALUES
  (1, 'admin',  'Admin',        'admin@hotel.com',  'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk='),
  (2, 'le tan', 'Receptionist', 'letan@hotel.com',  'xZg2eFOcP0+ty9k/WVcHWPGGmKSAe3jtY3CPEvGZtGU=');

-- -----------------------------------------------------------
-- Table: Customers
-- -----------------------------------------------------------
DROP TABLE IF EXISTS Customers;
CREATE TABLE Customers (
  Id             INT NOT NULL AUTO_INCREMENT,
  Name           LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  IdentityNumber LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Phone          LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Email          LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PasswordHash   LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO Customers (Id, Name, IdentityNumber, Phone, Email, PasswordHash) VALUES
  (1, 'Nguyen Van An', '123456789', '0123456789', 'customer@hotel.com', 'sEHArrNbsPpKpmjKWpILWQGW/a+aAOuFLJt/TRI8xtY=');

-- -----------------------------------------------------------
-- Table: Rooms
-- -----------------------------------------------------------
DROP TABLE IF EXISTS Rooms;
CREATE TABLE Rooms (
  Id         INT NOT NULL AUTO_INCREMENT,
  RoomNumber VARCHAR(10) CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Type       LONGTEXT    CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Price      DECIMAL(65,30) NOT NULL,
  Status     LONGTEXT    CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO Rooms (Id, RoomNumber, Type, Price, Status) VALUES
  (1, '101', 'Standard',  500000.000000000000000000000000000000, 'Available'),
  (2, '102', 'Standard',  500000.000000000000000000000000000000, 'Available'),
  (3, '103', 'Standard',  500000.000000000000000000000000000000, 'Available'),
  (4, '201', 'Deluxe',    800000.000000000000000000000000000000, 'Available'),
  (5, '202', 'Deluxe',    800000.000000000000000000000000000000, 'Available'),
  (6, '301', 'VIP',      1000000.000000000000000000000000000000, 'Available'),
  (7, '302', 'VIP',      1000000.000000000000000000000000000000, 'Available');

-- -----------------------------------------------------------
-- Table: Services
-- -----------------------------------------------------------
DROP TABLE IF EXISTS Services;
CREATE TABLE Services (
  Id    INT NOT NULL AUTO_INCREMENT,
  Name  LONGTEXT    CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Price DECIMAL(65,30) NOT NULL,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO Services (Id, Name, Price) VALUES
  (1, 'Spa & Massage',         500000.000000000000000000000000000000),
  (2, 'Breakfast Buffet',      150000.000000000000000000000000000000),
  (3, 'Flower Decoration',     300000.000000000000000000000000000000),
  (4, 'Champagne',            2000000.000000000000000000000000000000),
  (5, 'Swimming Pool Access',  100000.000000000000000000000000000000),
  (6, 'Mini Cinema',           80000.000000000000000000000000000000),
  (7, 'Kids Club',             50000.000000000000000000000000000000),
  (8, 'Breakfast Buffet x2',  300000.000000000000000000000000000000);

-- -----------------------------------------------------------
-- Table: Receipts
-- -----------------------------------------------------------
DROP TABLE IF EXISTS Receipts;
CREATE TABLE Receipts (
  Id            INT NOT NULL AUTO_INCREMENT,
  TotalAmount   DECIMAL(65,30) NOT NULL,
  DepositAmount DECIMAL(65,30) NOT NULL DEFAULT 0,
  CreatedDate   DATETIME(6) NOT NULL,
  Status        LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  RoomId        INT DEFAULT NULL,
  RoomNumber    LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  CustomerName  LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  CustomerPhone LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  CheckInDate   DATETIME(6) DEFAULT NULL,
  CheckOutDate  DATETIME(6) DEFAULT NULL,
  PaymentNote   LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO Receipts (Id, TotalAmount, DepositAmount, CreatedDate, Status, RoomId, RoomNumber, CustomerName, CustomerPhone, CheckInDate, CheckOutDate, PaymentNote) VALUES
  (1, 1500000.000000000000000000000000000000, 0, '2026-06-23 08:14:33.827945', 'Paid', NULL, '201', 'Nguyen Van An',  '0123456789', NULL, NULL, ''),
  (2, 2500000.000000000000000000000000000000, 0, '2026-06-23 08:14:33.827959', 'Paid', NULL, '301', 'Tran Thi Binh', '0999999999', NULL, NULL, ''),
  (3,  500000.000000000000000000000000000000, 0, '2026-06-23 08:14:33.827959', 'Paid', NULL, '101', 'Le Van Cuong',  '0111111111', NULL, NULL, '');

-- -----------------------------------------------------------
-- Table: SystemSettings
-- -----------------------------------------------------------
DROP TABLE IF EXISTS SystemSettings;
CREATE TABLE SystemSettings (
  Id           INT NOT NULL AUTO_INCREMENT,
  HotelName    LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Currency     LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  CheckInTime  LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  CheckOutTime LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Address      LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Email        LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Phone        LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci NOT NULL,
  Facebook     LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  Instagram    LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  Website      LONGTEXT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci,
  PRIMARY KEY (Id)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

INSERT INTO SystemSettings (Id, HotelName, Currency, CheckInTime, CheckOutTime, Address, Email, Phone, Facebook, Instagram, Website) VALUES
  (1, 'KTTD Hotel', 'VND', '14:00', '12:00', 'Ho Chi Minh City, Vietnam', 'kttdhotel@gmail.com', '0901234567', '', '', '');

SET FOREIGN_KEY_CHECKS = 1;

-- Dump completed - KTTD Hotel Management System