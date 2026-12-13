-- ============================================================================
-- ResaleTrust Database Schema (TEAM2)
-- ============================================================================

-- 1. USER
CREATE DATABASE ResaleTrust;
GO
USE ResaleTrust;
GO
CREATE TABLE users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Role NVARCHAR(30) NOT NULL CHECK (Role IN ('Buyer', 'Organizer', 'VenueManager', 'Admin')),
    AccountStatus NVARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (AccountStatus IN ('Active', 'Suspended'))
);

-- 2. VENUE
CREATE TABLE venue (
    VenueID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    StreetAddress NVARCHAR(255) NOT NULL,
    MaxCapacity INT NOT NULL CHECK (MaxCapacity > 0),
    GateCount INT NOT NULL CHECK (GateCount > 0),
    ManagerID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION
);

-- 3. SEAT
CREATE TABLE seat (
    SeatID INT IDENTITY(1,1) PRIMARY KEY,
    VenueID INT NOT NULL REFERENCES venue(VenueID) ON DELETE CASCADE,
    SectionName NVARCHAR(50) NOT NULL,
    FloorLevel NVARCHAR(30) NULL,
    EntryGate NVARCHAR(30) NOT NULL,
    RowLabel NVARCHAR(20) NOT NULL,
    SeatNumber NVARCHAR(20) NOT NULL,
    IsOperational BIT NOT NULL DEFAULT 1,
    UNIQUE (VenueID, SectionName, RowLabel, SeatNumber)
);

-- 4. EVENT
CREATE TABLE event (
    EventID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    ArtistName NVARCHAR(150) NOT NULL,
    Genre NVARCHAR(80) NULL,
    StartTime DATETIMEOFFSET NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'Postponed', 'Cancelled', 'Completed')),
    VenueID INT NOT NULL REFERENCES venue(VenueID) ON DELETE NO ACTION,
    OrganizerID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION
);

-- 5. TICKET_TIER
CREATE TABLE ticket_tier (
    TierID INT IDENTITY(1,1) PRIMARY KEY,
    EventID INT NOT NULL REFERENCES event(EventID) ON DELETE CASCADE,
    TierName NVARCHAR(100) NOT NULL,
    FaceValue DECIMAL(10, 2) NOT NULL CHECK (FaceValue >= 0),
    QuantityQuota INT NOT NULL CHECK (QuantityQuota > 0),
    MaxMarkupPercent DECIMAL(5, 2) NOT NULL DEFAULT 0.00 CHECK (MaxMarkupPercent >= 0),
    IsSeated BIT NOT NULL DEFAULT 1
);

-- 6. TICKET
CREATE TABLE ticket (
    TicketID INT IDENTITY(1,1) PRIMARY KEY,
    TierID INT NOT NULL REFERENCES ticket_tier(TierID) ON DELETE NO ACTION,
    SeatID INT NULL REFERENCES seat(SeatID) ON DELETE NO ACTION,
    OwnerUserID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    BarcodeHash NVARCHAR(255) NOT NULL UNIQUE,
    BarcodeVersion INT NOT NULL DEFAULT 1 CHECK (BarcodeVersion >= 1)
);

-- 7. PROMO_CODE
CREATE TABLE promo_code (
    CodeID INT IDENTITY(1,1) PRIMARY KEY,
    EventID INT NOT NULL REFERENCES event(EventID) ON DELETE CASCADE,
    VoucherCode NVARCHAR(50) NOT NULL UNIQUE,
    DiscountPercent DECIMAL(5, 2) NOT NULL CHECK (DiscountPercent > 0 AND DiscountPercent <= 100),
    ExpiryDate DATETIMEOFFSET NOT NULL,
    UsageLimit INT NOT NULL CHECK (UsageLimit > 0),
    UsageCount INT NOT NULL DEFAULT 0 CHECK (UsageCount >= 0),
    CHECK (UsageCount <= UsageLimit)
);

-- 8. ORDERS
CREATE TABLE orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    BuyerUserID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    TotalAmount DECIMAL(10, 2) NOT NULL CHECK (TotalAmount >= 0),
    ServiceFee DECIMAL(10, 2) NOT NULL DEFAULT 0.00 CHECK (ServiceFee >= 0),
    Timestamp DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    PromoCodeID INT NULL REFERENCES promo_code(CodeID) ON DELETE SET NULL,
    GatewayRef NVARCHAR(150) NULL,
    PaymentStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending' CHECK (PaymentStatus IN ('Pending', 'Completed', 'Failed', 'Refunded')),
    EscrowStatus NVARCHAR(30) NOT NULL DEFAULT 'NotApplicable' CHECK (EscrowStatus IN ('NotApplicable', 'Held', 'Released', 'Refunded')),
    RefundAmount DECIMAL(10, 2) DEFAULT 0.00 CHECK (RefundAmount >= 0),
    RefundDate DATETIMEOFFSET NULL
);

-- Filtered Unique Index for GatewayRef (allows multiple NULLs in SQL Server)
CREATE UNIQUE INDEX idx_orders_gateway_ref ON orders (GatewayRef) WHERE GatewayRef IS NOT NULL;

-- 9. RESALE_LISTING
CREATE TABLE resale_listing (
    ListingID INT IDENTITY(1,1) PRIMARY KEY,
    TicketID INT NOT NULL REFERENCES ticket(TicketID) ON DELETE NO ACTION,
    SellerUserID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    BuyerUserID INT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    AskingPrice DECIMAL(10, 2) NOT NULL CHECK (AskingPrice >= 0),
    ListingStatus NVARCHAR(30) NOT NULL DEFAULT 'Active' CHECK (ListingStatus IN ('Active', 'Sold', 'Cancelled', 'Flagged')),
    ListedDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    SoldDate DATETIMEOFFSET NULL,
    CHECK (SellerUserID <> BuyerUserID)
);

-- 10. ORDER_ITEM
CREATE TABLE order_item (
    OrderItemID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL REFERENCES orders(OrderID) ON DELETE CASCADE,
    TicketID INT NOT NULL REFERENCES ticket(TicketID) ON DELETE NO ACTION,
    ListingID INT NULL REFERENCES resale_listing(ListingID) ON DELETE NO ACTION,
    PurchasePrice DECIMAL(10, 2) NOT NULL CHECK (PurchasePrice >= 0),
    ItemType NVARCHAR(20) NOT NULL CHECK (ItemType IN ('Primary', 'Resale')),
    CHECK (
        (ItemType = 'Primary' AND ListingID IS NULL) OR
        (ItemType = 'Resale' AND ListingID IS NOT NULL)
    )
);

-- Filtered Unique Index for ListingID (allows multiple Primary NULLs in SQL Server)
CREATE UNIQUE INDEX idx_order_item_listing ON order_item (ListingID) WHERE ListingID IS NOT NULL;

-- 11. CHECK_IN
CREATE TABLE check_in (
    CheckInID INT IDENTITY(1,1) PRIMARY KEY,
    TicketID INT NOT NULL UNIQUE REFERENCES ticket(TicketID) ON DELETE NO ACTION,
    CheckInTime DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    GateNumber NVARCHAR(30) NOT NULL,
    ValidatedBy INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION
);

-- 12. REVIEW
CREATE TABLE review (
    ReviewID INT IDENTITY(1,1) PRIMARY KEY,
    EventID INT NOT NULL REFERENCES event(EventID) ON DELETE CASCADE,
    UserID INT NOT NULL REFERENCES users(UserID) ON DELETE CASCADE,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(MAX) NULL,
    ReviewDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    UNIQUE (EventID, UserID)
);

-- 13. NOTIFICATION
CREATE TABLE notification (
    NotificationID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES users(UserID) ON DELETE CASCADE,
    EventID INT NULL REFERENCES event(EventID) ON DELETE SET NULL,
    Message NVARCHAR(MAX) NOT NULL,
    SentTime DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    IsRead BIT NOT NULL DEFAULT 0
);

-- 14. DISPUTE
CREATE TABLE dispute (
    DisputeID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL REFERENCES orders(OrderID) ON DELETE NO ACTION,
    RaisedByUserID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    Reason NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Open' CHECK (Status IN ('Open', 'UnderReview', 'Resolved', 'Rejected')),
    ResolvedByAdminID INT NULL REFERENCES users(UserID) ON DELETE NO ACTION,
    Outcome NVARCHAR(MAX) NULL,
    ResolvedDate DATETIMEOFFSET NULL,
    CHECK (
        (Status IN ('Open', 'UnderReview') AND ResolvedByAdminID IS NULL AND ResolvedDate IS NULL) OR
        (Status IN ('Resolved', 'Rejected') AND ResolvedByAdminID IS NOT NULL AND ResolvedDate IS NOT NULL)
    )
);

-- 15. FEE_SETTING
CREATE TABLE fee_setting (
    FeeID INT IDENTITY(1,1) PRIMARY KEY,
    SaleType NVARCHAR(20) NOT NULL CHECK (SaleType IN ('Primary', 'Resale')),
    FeePercent DECIMAL(5, 2) NOT NULL CHECK (FeePercent >= 0 AND FeePercent <= 100),
    EffectiveDate DATETIMEOFFSET NOT NULL DEFAULT SYSDATETIMEOFFSET(),
    SetByAdminID INT NOT NULL REFERENCES users(UserID) ON DELETE NO ACTION
);
GO

-- ============================================================================
-- Trigger: Prevent Double-Booking & Non-Operational Seat Booking (T-SQL)
-- ============================================================================
CREATE TRIGGER trg_prevent_seat_double_booking
ON ticket
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Block booking non-operational seats
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN seat s ON i.SeatID = s.SeatID
        WHERE i.SeatID IS NOT NULL AND s.IsOperational = 0
    )
    BEGIN
        RAISERROR('Cannot book a seat marked as non-operational.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    -- 2. Block double-booking the same SeatID for the same EventID
    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN ticket_tier tt_new ON i.TierID = tt_new.TierID
        JOIN ticket t_existing ON t_existing.SeatID = i.SeatID AND t_existing.TicketID <> i.TicketID
        JOIN ticket_tier tt_existing ON t_existing.TierID = tt_existing.TierID
        WHERE i.SeatID IS NOT NULL
          AND tt_new.EventID = tt_existing.EventID
    )
    BEGIN
        RAISERROR('This seat is already booked for this event.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;
END;
GO

-- ============================================================================
-- Indexes (Including Filtered Unique Index for Active Resale Listings)
-- ============================================================================
CREATE UNIQUE INDEX idx_one_active_listing_per_ticket
    ON resale_listing (TicketID)
    WHERE ListingStatus = 'Active';

CREATE INDEX idx_event_search ON event (StartTime, Genre, ArtistName);
CREATE INDEX idx_ticket_owner ON ticket (OwnerUserID);
CREATE INDEX idx_resale_active ON resale_listing (ListingStatus, AskingPrice);
CREATE INDEX idx_notification_user ON notification (UserID, IsRead);
GO
