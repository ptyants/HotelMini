-- =========================================================
-- HOTEL MINI DATABASE
-- FULL BACKEND SQL
-- FIX REVIEW TRIGGER VERSION
-- =========================================================

IF DB_ID('HotelMiniDB') IS NOT NULL
BEGIN
    ALTER DATABASE HotelMiniDB
    SET SINGLE_USER
    WITH ROLLBACK IMMEDIATE;

    DROP DATABASE HotelMiniDB;
END
GO

CREATE DATABASE HotelMiniDB;
GO

USE HotelMiniDB;
GO

-- =========================================================
-- USERS
-- =========================================================
CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,

    FullName NVARCHAR(100) NOT NULL,

    Email NVARCHAR(100) NOT NULL UNIQUE,

    Phone NVARCHAR(20) UNIQUE,

    PasswordHash NVARCHAR(255) NOT NULL,

    AvatarUrl NVARCHAR(1000),

    Role NVARCHAR(20) NOT NULL
    CHECK (
        Role IN (
            'Admin',
            'Staff',
            'Customer'
        )
    ),

    IsActive BIT DEFAULT 1,

    LastLoginAt DATETIME2 NULL,

    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

-- =========================================================
-- STAFF PROFILES
-- =========================================================
CREATE TABLE StaffProfiles
(
    StaffId INT PRIMARY KEY,

    Position NVARCHAR(50),

    Salary DECIMAL(18,2),

    HireDate DATE,

    FOREIGN KEY (StaffId)
    REFERENCES Users(UserId)
);
GO

-- =========================================================
-- ROOM TYPES
-- =========================================================
CREATE TABLE RoomTypes
(
    RoomTypeId INT IDENTITY(1,1) PRIMARY KEY,

    Name NVARCHAR(100) NOT NULL,

    Description NVARCHAR(1000),

    ThumbnailUrl NVARCHAR(1000),

    Amenities NVARCHAR(MAX),

    BasePrice DECIMAL(18,2) NOT NULL
    CHECK (BasePrice > 0),

    MaxAdults INT DEFAULT 2,

    MaxChildren INT DEFAULT 0,

    AreaSize FLOAT,

    BedType NVARCHAR(100),

    CreatedAt DATETIME2 DEFAULT GETDATE()
);
GO

-- =========================================================
-- ROOM TYPE IMAGES
-- =========================================================
CREATE TABLE RoomTypeImages
(
    ImageId INT IDENTITY(1,1) PRIMARY KEY,

    RoomTypeId INT NOT NULL,

    ImageUrl NVARCHAR(1000) NOT NULL,

    IsPrimary BIT DEFAULT 0,

    UploadedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (RoomTypeId)
    REFERENCES RoomTypes(RoomTypeId)
);
GO

-- =========================================================
-- ROOMS
-- =========================================================
CREATE TABLE Rooms
(
    RoomId INT IDENTITY(1,1) PRIMARY KEY,

    RoomCode NVARCHAR(20) UNIQUE NOT NULL,

    RoomTypeId INT NOT NULL,

    FloorNumber INT,

    ViewType NVARCHAR(100),

    Status NVARCHAR(30) NOT NULL
    CHECK (
        Status IN (
            'Available',
            'Occupied',
            'Reserved',
            'Maintenance',
            'Inactive'
        )
    ),

    IsDeleted BIT DEFAULT 0,

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (RoomTypeId)
    REFERENCES RoomTypes(RoomTypeId)
);
GO

-- =========================================================
-- BOOKINGS
-- =========================================================
CREATE TABLE Bookings
(
    BookingId INT IDENTITY(1,1) PRIMARY KEY,

    BookingCode NVARCHAR(30) UNIQUE NOT NULL,

    CustomerId INT NOT NULL,

    RoomId INT NOT NULL,

    CheckInDate DATETIME2 NOT NULL,

    CheckOutDate DATETIME2 NOT NULL,

    ActualCheckInAt DATETIME2 NULL,

    ActualCheckOutAt DATETIME2 NULL,

    BookingStatus NVARCHAR(30) NOT NULL
    CHECK (
        BookingStatus IN (
            'PendingPayment',
            'Confirmed',
            'CheckedIn',
            'CheckedOut',
            'Cancelled',
            'NoShow',
            'Refunded'
        )
    ),

    Adults INT DEFAULT 1,

    Children INT DEFAULT 0,

    GuestCount INT DEFAULT 1,

    PricePerNightSnapshot DECIMAL(18,2),

    TotalAmount DECIMAL(18,2),

    DepositAmount DECIMAL(18,2) DEFAULT 0,

    Note NVARCHAR(2000),

    CancelReason NVARCHAR(1000),

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    CHECK (CheckOutDate > CheckInDate),

    FOREIGN KEY (CustomerId)
    REFERENCES Users(UserId),

    FOREIGN KEY (RoomId)
    REFERENCES Rooms(RoomId)
);
GO

-- =========================================================
-- BOOKING GUESTS
-- =========================================================
CREATE TABLE BookingGuests
(
    GuestId INT IDENTITY(1,1) PRIMARY KEY,

    BookingId INT NOT NULL,

    FullName NVARCHAR(100),

    IdentityNumber NVARCHAR(50),

    Phone NVARCHAR(20),

    FOREIGN KEY (BookingId)
    REFERENCES Bookings(BookingId)
);
GO

-- =========================================================
-- PAYMENTS
-- =========================================================
CREATE TABLE Payments
(
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,

    BookingId INT NOT NULL,

    Amount DECIMAL(18,2) NOT NULL,

    Provider NVARCHAR(50),

    PaymentMethod NVARCHAR(50),

    TransactionCode NVARCHAR(100),

    PaymentStatus NVARCHAR(30)
    CHECK (
        PaymentStatus IN (
            'Pending',
            'Paid',
            'Failed',
            'Refunded'
        )
    ),

    PaidAt DATETIME2 NULL,

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (BookingId)
    REFERENCES Bookings(BookingId)
);
GO

-- =========================================================
-- REVIEWS
-- =========================================================
CREATE TABLE Reviews
(
    ReviewId INT IDENTITY(1,1) PRIMARY KEY,

    BookingId INT NOT NULL,

    CustomerId INT NOT NULL,

    Rating INT NOT NULL
    CHECK (Rating BETWEEN 1 AND 5),

    Comment NVARCHAR(2000),

    StaffReply NVARCHAR(2000),

    IsAnonymous BIT DEFAULT 0,

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (BookingId)
    REFERENCES Bookings(BookingId),

    FOREIGN KEY (CustomerId)
    REFERENCES Users(UserId)
);
GO

-- =========================================================
-- REVIEW IMAGES
-- =========================================================
CREATE TABLE ReviewImages
(
    ImageId INT IDENTITY(1,1) PRIMARY KEY,

    ReviewId INT NOT NULL,

    ImageUrl NVARCHAR(1000) NOT NULL,

    UploadedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (ReviewId)
    REFERENCES Reviews(ReviewId)
);
GO

-- =========================================================
-- CHECKOUT REQUESTS
-- =========================================================
CREATE TABLE CheckoutRequests
(
    RequestId INT IDENTITY(1,1) PRIMARY KEY,

    BookingId INT NOT NULL,

    RequestedAt DATETIME2 DEFAULT GETDATE(),

    Status NVARCHAR(20)
    CHECK (
        Status IN (
            'Pending',
            'Approved',
            'Rejected'
        )
    ),

    ProcessedBy INT NULL,

    ProcessedAt DATETIME2 NULL,

    Note NVARCHAR(1000),

    FOREIGN KEY (BookingId)
    REFERENCES Bookings(BookingId),

    FOREIGN KEY (ProcessedBy)
    REFERENCES Users(UserId)
);
GO

-- =========================================================
-- NOTIFICATIONS
-- =========================================================
CREATE TABLE Notifications
(
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,

    UserId INT NOT NULL,

    Title NVARCHAR(255),

    Content NVARCHAR(MAX),

    IsRead BIT DEFAULT 0,

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    FOREIGN KEY (UserId)
    REFERENCES Users(UserId)
);
GO

-- =========================================================
-- REFRESH TOKENS
-- =========================================================
CREATE TABLE RefreshTokens
(
    RefreshTokenId INT IDENTITY(1,1) PRIMARY KEY,

    UserId INT NOT NULL,

    Token NVARCHAR(500) NOT NULL,

    ExpiredAt DATETIME2 NOT NULL,

    CreatedAt DATETIME2 DEFAULT GETDATE(),

    IsRevoked BIT DEFAULT 0,

    FOREIGN KEY (UserId)
    REFERENCES Users(UserId)
);
GO

-- =========================================================
-- INDEXES
-- =========================================================
CREATE INDEX IX_Bookings_RoomId
ON Bookings(RoomId);

CREATE INDEX IX_Bookings_CustomerId
ON Bookings(CustomerId);

CREATE INDEX IX_Bookings_CheckInDate
ON Bookings(CheckInDate);

CREATE INDEX IX_Bookings_CheckOutDate
ON Bookings(CheckOutDate);

CREATE INDEX IX_Bookings_Status
ON Bookings(BookingStatus);

CREATE INDEX IX_Rooms_Status
ON Rooms(Status);

CREATE INDEX IX_Rooms_RoomTypeId
ON Rooms(RoomTypeId);

CREATE INDEX IX_Payments_BookingId
ON Payments(BookingId);

CREATE INDEX IX_Reviews_CustomerId
ON Reviews(CustomerId);
GO

-- =========================================================
-- TRIGGER:
-- ONLY CHECKED OUT BOOKINGS CAN REVIEW
-- =========================================================
CREATE TRIGGER TR_ReviewValidation
ON Reviews
AFTER INSERT
AS
BEGIN

    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        INNER JOIN Bookings b
            ON i.BookingId = b.BookingId
        WHERE b.BookingStatus <> 'CheckedOut'
    )
    BEGIN

        RAISERROR(
            'Only checked out bookings can review',
            16,
            1
        );

        ROLLBACK TRANSACTION;

        RETURN;
    END

END;
GO

-- =========================================================
-- VIEW ROOM REVIEWS
-- =========================================================
CREATE VIEW View_RoomReviews
AS
SELECT
    rv.ReviewId,
    rv.Rating,
    rv.Comment,
    rv.StaffReply,
    rv.CreatedAt,

    u.FullName,
    u.AvatarUrl,

    r.RoomCode,

    rt.Name AS RoomTypeName,
    rt.ThumbnailUrl

FROM Reviews rv

INNER JOIN Users u
    ON rv.CustomerId = u.UserId

INNER JOIN Bookings b
    ON rv.BookingId = b.BookingId

INNER JOIN Rooms r
    ON b.RoomId = r.RoomId

INNER JOIN RoomTypes rt
    ON r.RoomTypeId = rt.RoomTypeId;
GO

-- =========================================================
-- VIEW BOOKING DETAILS
-- =========================================================
CREATE VIEW View_BookingDetails
AS
SELECT

    b.BookingId,
    b.BookingCode,

    u.FullName,
    u.Email,
    u.Phone,

    r.RoomCode,

    rt.Name AS RoomTypeName,

    b.CheckInDate,
    b.CheckOutDate,

    b.BookingStatus,

    b.TotalAmount,

    ISNULL(
        (
            SELECT SUM(p.Amount)
            FROM Payments p
            WHERE
                p.BookingId = b.BookingId
                AND p.PaymentStatus = 'Paid'
        ),
        0
    ) AS PaidAmount,

    b.TotalAmount -
    ISNULL(
        (
            SELECT SUM(p.Amount)
            FROM Payments p
            WHERE
                p.BookingId = b.BookingId
                AND p.PaymentStatus = 'Paid'
        ),
        0
    ) AS RemainingAmount

FROM Bookings b

INNER JOIN Users u
    ON b.CustomerId = u.UserId

INNER JOIN Rooms r
    ON b.RoomId = r.RoomId

INNER JOIN RoomTypes rt
    ON r.RoomTypeId = rt.RoomTypeId;
GO

-- =========================================================
-- USERS SEED pass: 123456
-- =========================================================
INSERT INTO Users
(
    FullName,
    Email,
    Phone,
    PasswordHash,
    AvatarUrl,
    Role
)
VALUES
(
    N'Admin Hotel',
    'admin@hotel.com',
    '0900000001',
    '$2a$11$4pbB1lu/ucXSflSWu576yuZSeel7jOSFucY7easX3HL3.87QNyj6m',
    'https://i.pravatar.cc/300?img=1',
    'Admin'
),
(
    N'Staff Reception',
    'staff@hotel.com',
    '0900000002',
    '$2a$11$4pbB1lu/ucXSflSWu576yuZSeel7jOSFucY7easX3HL3.87QNyj6m',
    'https://i.pravatar.cc/300?img=2',
    'Staff'
),
(
    N'Nguyễn Văn A',
    'customer1@gmail.com',
    '0900000003',
    '$2a$11$4pbB1lu/ucXSflSWu576yuZSeel7jOSFucY7easX3HL3.87QNyj6m',
    'https://i.pravatar.cc/300?img=3',
    'Customer'
),
(
    N'Trần Thị B',
    'customer2@gmail.com',
    '0900000004',
    '$2a$11$4pbB1lu/ucXSflSWu576yuZSeel7jOSFucY7easX3HL3.87QNyj6m',
    'https://i.pravatar.cc/300?img=4',
    'Customer'
);
GO

-- =========================================================
-- STAFF PROFILE SEED
-- =========================================================
INSERT INTO StaffProfiles
(
    StaffId,
    Position,
    Salary,
    HireDate
)
VALUES
(
    2,
    N'Lễ tân',
    12000000,
    '2025-01-01'
);
GO

-- =========================================================
-- ROOM TYPES SEED
-- =========================================================
INSERT INTO RoomTypes
(
    Name,
    Description,
    ThumbnailUrl,
    Amenities,
    BasePrice,
    MaxAdults,
    MaxChildren,
    AreaSize,
    BedType
)
VALUES
(
    'Standard',
    N'Phòng tiêu chuẩn',
    'https://images.unsplash.com/photo-1566073771259-6a8506099945',
    N'Wifi, TV, Máy lạnh',
    500000,
    2,
    1,
    25,
    N'1 Queen Bed'
),
(
    'Deluxe',
    N'Phòng deluxe',
    'https://images.unsplash.com/photo-1631049307264-da0ec9d70304',
    N'Wifi, TV, Ban công',
    900000,
    3,
    2,
    35,
    N'2 Queen Beds'
),
(
    'VIP Suite',
    N'Phòng VIP',
    'https://images.unsplash.com/photo-1582719478250-c89cae4dc85b',
    N'Jacuzzi, Sofa, Mini Bar',
    1800000,
    4,
    2,
    60,
    N'King Bed'
);
GO

-- =========================================================
-- ROOMS SEED
-- =========================================================
INSERT INTO Rooms
(
    RoomCode,
    RoomTypeId,
    FloorNumber,
    ViewType,
    Status
)
VALUES
('A101',1,1,'City','Available'),
('A102',1,1,'Garden','Available'),
('B201',2,2,'Pool','Available'),
('B202',2,2,'City','Occupied'),
('VIP01',3,5,'Sea','Available');
GO

-- =========================================================
-- BOOKINGS SEED
-- =========================================================
INSERT INTO Bookings
(
    BookingCode,
    CustomerId,
    RoomId,
    CheckInDate,
    CheckOutDate,
    BookingStatus,
    Adults,
    Children,
    GuestCount,
    PricePerNightSnapshot,
    TotalAmount,
    DepositAmount,
    Note
)
VALUES
(
    'BK20260513001',
    3,
    1,
    '2026-05-15',
    '2026-05-18',
    'Confirmed',
    2,
    0,
    2,
    500000,
    1500000,
    500000,
    N'Near elevator'
),
(
    'BK20260513002',
    4,
    4,
    '2026-05-10',
    '2026-05-14',
    'CheckedOut',
    2,
    1,
    3,
    900000,
    3600000,
    1000000,
    N'Family trip'
);
GO

-- =========================================================
-- PAYMENTS SEED
-- =========================================================
INSERT INTO Payments
(
    BookingId,
    Amount,
    Provider,
    PaymentMethod,
    TransactionCode,
    PaymentStatus,
    PaidAt
)
VALUES
(
    1,
    1500000,
    'VNPay',
    'QR Banking',
    'VNP123456',
    'Paid',
    GETDATE()
),
(
    2,
    3600000,
    'Momo',
    'EWallet',
    'MOMO888',
    'Paid',
    GETDATE()
);
GO

-- =========================================================
-- REVIEWS SEED
-- =========================================================
INSERT INTO Reviews
(
    BookingId,
    CustomerId,
    Rating,
    Comment,
    StaffReply,
    IsAnonymous
)
VALUES
(
    2,
    4,
    5,
    N'Dịch vụ rất tốt',
    N'Cảm ơn quý khách',
    0
);
GO

-- =========================================================
-- REVIEW IMAGES SEED
-- =========================================================
INSERT INTO ReviewImages
(
    ReviewId,
    ImageUrl
)
VALUES
(
    1,
    'https://images.unsplash.com/photo-1522708323590-d24dbb6b0267'
);
GO

-- =========================================================
-- CHECKOUT REQUESTS SEED
-- =========================================================
INSERT INTO CheckoutRequests
(
    BookingId,
    Status,
    ProcessedBy,
    ProcessedAt,
    Note
)
VALUES
(
    2,
    'Approved',
    2,
    GETDATE(),
    N'Approved successfully'
);
GO

-- =========================================================
-- NOTIFICATIONS SEED
-- =========================================================
INSERT INTO Notifications
(
    UserId,
    Title,
    Content
)
VALUES
(
    3,
    N'Booking Confirmed',
    N'Your booking has been confirmed'
),
(
    4,
    N'Payment Success',
    N'Your payment was successful'
);
GO

-- =========================================================
-- TEST
-- =========================================================
SELECT * FROM Users;
SELECT * FROM StaffProfiles;
SELECT * FROM RoomTypes;
SELECT * FROM Rooms;
SELECT * FROM Bookings;
SELECT * FROM Payments;
SELECT * FROM Reviews;
SELECT * FROM ReviewImages;
SELECT * FROM CheckoutRequests;
SELECT * FROM Notifications;
SELECT * FROM View_RoomReviews;
SELECT * FROM View_BookingDetails;
GO