/* ResaleTrust - Team 2 | Demo data for local development
   Run after SQLQuery1.sql in the ResaleTrust database.
   No existing rows are deleted. Demo passwords are placeholders, not login credentials.
   Run the entire script in one SSMS query window. */
USE ResaleTrust;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Protect against inserting the same demo dataset twice.
    IF EXISTS (SELECT 1 FROM dbo.promo_code WHERE VoucherCode = N'RTDEMO01')
        THROW 50001, 'Demo data already exists. Do not run the seed again.', 1;

    DECLARE @Now DATETIMEOFFSET = SYSDATETIMEOFFSET();
    DECLARE @OrganizerID INT, @ManagerID INT, @AdminID INT;

    -- Reuse the two accounts already added in the previous step.
    SELECT @OrganizerID = UserID FROM dbo.users
    WHERE Email = N'organizer@example.com' AND Role = N'Organizer';
    IF @OrganizerID IS NULL
    BEGIN
        INSERT dbo.users (Email, PasswordHash, FullName, Role)
        VALUES (N'organizer@example.com', N'DEMO_LOGIN_DISABLED', N'Ahmed Ali', N'Organizer');
        SET @OrganizerID = CONVERT(INT, SCOPE_IDENTITY());
    END;

    SELECT @ManagerID = UserID FROM dbo.users
    WHERE Email = N'manager@example.com' AND Role = N'VenueManager';
    IF @ManagerID IS NULL
    BEGIN
        INSERT dbo.users (Email, PasswordHash, FullName, Role)
        VALUES (N'manager@example.com', N'DEMO_LOGIN_DISABLED', N'Omar Hassan', N'VenueManager');
        SET @ManagerID = CONVERT(INT, SCOPE_IDENTITY());
    END;

    -- Only bootstrap an administrator if no administrator exists.
    SELECT TOP (1) @AdminID = UserID FROM dbo.users WHERE Role = N'Admin' ORDER BY UserID;
    IF @AdminID IS NULL
    BEGIN
        INSERT dbo.users (Email, PasswordHash, FullName, Role)
        VALUES (N'rt.demo.admin@example.com', N'DEMO_LOGIN_DISABLED', N'Demo Administrator', N'Admin');
        SET @AdminID = CONVERT(INT, SCOPE_IDENTITY());
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.fee_setting WHERE SaleType = N'Primary')
        INSERT dbo.fee_setting (SaleType, FeePercent, SetByAdminID)
        VALUES (N'Primary', 5.00, @AdminID);
    IF NOT EXISTS (SELECT 1 FROM dbo.fee_setting WHERE SaleType = N'Resale')
        INSERT dbo.fee_setting (SaleType, FeePercent, SetByAdminID)
        VALUES (N'Resale', 8.00, @AdminID);

    -- 20 buyer accounts with unique emails.
    DECLARE @Buyers TABLE (N INT PRIMARY KEY, UserID INT NOT NULL);
    DECLARE @i INT = 1, @Suffix NVARCHAR(2), @Email NVARCHAR(255), @BuyerID INT;
    WHILE @i <= 20
    BEGIN
        SET @Suffix = RIGHT(N'0' + CONVERT(NVARCHAR(2), @i), 2);
        SET @Email = N'rt.demo.buyer' + @Suffix + N'@example.com';
        SET @BuyerID = NULL;
        SELECT @BuyerID = UserID FROM dbo.users WHERE Email = @Email AND Role = N'Buyer';
        IF @BuyerID IS NULL
        BEGIN
            INSERT dbo.users (Email, PasswordHash, FullName, Role)
            VALUES (@Email, N'DEMO_LOGIN_DISABLED', N'Demo Buyer ' + @Suffix, N'Buyer');
            SET @BuyerID = CONVERT(INT, SCOPE_IDENTITY());
        END;
        INSERT @Buyers (N, UserID) VALUES (@i, @BuyerID);
        SET @i += 1;
    END;

    DECLARE @VenueID INT, @SeatID INT, @j INT,
            @FutureEventID INT, @PastEventID INT, @FutureTierID INT, @PastTierID INT,
            @CodeID INT, @TicketID INT, @PastTicketID INT, @OrderID INT,
            @ListingID INT, @OtherBuyerID INT, @ResaleOrderID INT,
            @PastTime DATETIMEOFFSET, @FutureTime DATETIMEOFFSET,
            @Price DECIMAL(10,2), @PurchasePrice DECIMAL(10,2),
            @Fee DECIMAL(10,2), @AskingPrice DECIMAL(10,2), @PromoUsed INT;

    SET @i = 1;
    WHILE @i <= 20
    BEGIN
        SET @Suffix = RIGHT(N'0' + CONVERT(NVARCHAR(2), @i), 2);
        SELECT @BuyerID = UserID FROM @Buyers WHERE N = @i;
        SELECT @OtherBuyerID = UserID FROM @Buyers WHERE N = (@i % 20) + 1;
        SET @FutureTime = DATEADD(DAY, 14 + @i, @Now);
        SET @PastTime = DATEADD(DAY, -21 - @i, @Now);
        SET @Price = 300 + 25 * @i;

        -- Venue and six operational seats, plus one damaged seat for testing.
        INSERT dbo.venue (Name, StreetAddress, MaxCapacity, GateCount, ManagerID)
        VALUES (N'RT Demo Venue ' + @Suffix, N'Cairo, Egypt', 500, 2, @ManagerID);
        SET @VenueID = CONVERT(INT, SCOPE_IDENTITY());

        SET @j = 1;
        WHILE @j <= 7
        BEGIN
            INSERT dbo.seat (VenueID, SectionName, FloorLevel, EntryGate, RowLabel, SeatNumber, IsOperational)
            VALUES (@VenueID, N'Main', N'Ground', N'1', N'A', CONVERT(NVARCHAR(20), @j),
                    CASE WHEN @j = 7 THEN 0 ELSE 1 END);
            IF @j = 1 SET @SeatID = CONVERT(INT, SCOPE_IDENTITY());
            SET @j += 1;
        END;

        -- One upcoming concert and one completed concert at the same venue.
        INSERT dbo.event (Title, ArtistName, Genre, StartTime, Status, VenueID, OrganizerID)
        VALUES (N'RT Demo Upcoming Concert ' + @Suffix, N'Demo Artist ' + @Suffix,
                CASE WHEN @i % 2 = 0 THEN N'Pop' ELSE N'Rock' END,
                @FutureTime, N'Scheduled', @VenueID, @OrganizerID);
        SET @FutureEventID = CONVERT(INT, SCOPE_IDENTITY());

        INSERT dbo.event (Title, ArtistName, Genre, StartTime, Status, VenueID, OrganizerID)
        VALUES (N'RT Demo Past Concert ' + @Suffix, N'Demo Artist ' + @Suffix,
                N'Acoustic', @PastTime, N'Completed', @VenueID, @OrganizerID);
        SET @PastEventID = CONVERT(INT, SCOPE_IDENTITY());

        -- Seated and general admission tiers for upcoming events.
        INSERT dbo.ticket_tier (EventID, TierName, FaceValue, QuantityQuota, MaxMarkupPercent, IsSeated)
        VALUES (@FutureEventID, N'Standard Seated', @Price, 6, 20, 1);
        SET @FutureTierID = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.ticket_tier (EventID, TierName, FaceValue, QuantityQuota, MaxMarkupPercent, IsSeated)
        VALUES (@FutureEventID, N'General Admission', @Price - 100, 100, 15, 0);
        INSERT dbo.ticket_tier (EventID, TierName, FaceValue, QuantityQuota, MaxMarkupPercent, IsSeated)
        VALUES (@PastEventID, N'Standard Seated', @Price, 6, 20, 1);
        SET @PastTierID = CONVERT(INT, SCOPE_IDENTITY());

        -- One valid voucher per upcoming event. Every fourth voucher has one recorded use.
        SET @PromoUsed = CASE WHEN @i % 4 = 0 THEN 1 ELSE 0 END;
        INSERT dbo.promo_code (EventID, VoucherCode, DiscountPercent, ExpiryDate, UsageLimit, UsageCount)
        VALUES (@FutureEventID, N'RTDEMO' + @Suffix, 10, DATEADD(DAY, -1, @FutureTime), 50, @PromoUsed);
        SET @CodeID = CONVERT(INT, SCOPE_IDENTITY());

        -- A completed primary purchase for one upcoming seat.
        INSERT dbo.ticket (TierID, SeatID, OwnerUserID, BarcodeHash)
        VALUES (@FutureTierID, @SeatID, @BuyerID, CONVERT(NVARCHAR(255), NEWID()));
        SET @TicketID = CONVERT(INT, SCOPE_IDENTITY());
        SET @PurchasePrice = CASE WHEN @PromoUsed = 1 THEN ROUND(@Price * 0.90, 2) ELSE @Price END;
        SET @Fee = ROUND(@PurchasePrice * 0.05, 2);
        INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, PromoCodeID, PaymentStatus)
        VALUES (@BuyerID, @PurchasePrice + @Fee, @Fee,
                CASE WHEN @PromoUsed = 1 THEN @CodeID ELSE NULL END, N'Completed');
        SET @OrderID = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.order_item (OrderID, TicketID, PurchasePrice, ItemType)
        VALUES (@OrderID, @TicketID, @PurchasePrice, N'Primary');

        -- Active resale listings for odd events; sold listings for even events.
        SET @AskingPrice = ROUND(@Price * 1.10, 2);
        INSERT dbo.resale_listing (TicketID, SellerUserID, AskingPrice)
        VALUES (@TicketID, @BuyerID, @AskingPrice);
        SET @ListingID = CONVERT(INT, SCOPE_IDENTITY());
        IF @i % 2 = 0
        BEGIN
            UPDATE dbo.resale_listing
            SET BuyerUserID = @OtherBuyerID, ListingStatus = N'Sold', SoldDate = @Now
            WHERE ListingID = @ListingID;
            UPDATE dbo.ticket
            SET OwnerUserID = @OtherBuyerID, BarcodeHash = CONVERT(NVARCHAR(255), NEWID()),
                BarcodeVersion = BarcodeVersion + 1
            WHERE TicketID = @TicketID;
            SET @Fee = ROUND(@AskingPrice * 0.08, 2);
            INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, PaymentStatus, EscrowStatus)
            VALUES (@OtherBuyerID, @AskingPrice + @Fee, @Fee, N'Completed', N'Held');
            SET @ResaleOrderID = CONVERT(INT, SCOPE_IDENTITY());
            INSERT dbo.order_item (OrderID, TicketID, ListingID, PurchasePrice, ItemType)
            VALUES (@ResaleOrderID, @TicketID, @ListingID, @AskingPrice, N'Resale');
            INSERT dbo.notification (UserID, EventID, Message)
            VALUES (@OtherBuyerID, @FutureEventID, N'Your resale ticket purchase is complete.');
        END;

        -- A valid past ticket, historical purchase, attendance, and review.
        -- Using the same physical seat at a different event is permitted.
        INSERT dbo.ticket (TierID, SeatID, OwnerUserID, BarcodeHash)
        VALUES (@PastTierID, @SeatID, @BuyerID, CONVERT(NVARCHAR(255), NEWID()));
        SET @PastTicketID = CONVERT(INT, SCOPE_IDENTITY());
        SET @Fee = ROUND(@Price * 0.05, 2);
        INSERT dbo.orders (BuyerUserID, TotalAmount, ServiceFee, [Timestamp], PaymentStatus)
        VALUES (@BuyerID, @Price + @Fee, @Fee, DATEADD(DAY, -7, @PastTime), N'Completed');
        SET @OrderID = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.order_item (OrderID, TicketID, PurchasePrice, ItemType)
        VALUES (@OrderID, @PastTicketID, @Price, N'Primary');
        INSERT dbo.check_in (TicketID, CheckInTime, GateNumber, ValidatedBy)
        VALUES (@PastTicketID, DATEADD(MINUTE, -30, @PastTime), N'1', @ManagerID);
        INSERT dbo.review (EventID, UserID, Rating, Comment, ReviewDate)
        VALUES (@PastEventID, @BuyerID, 3 + (@i % 3), N'Demo review of the attended concert.', DATEADD(DAY, 1, @PastTime));
        INSERT dbo.notification (UserID, EventID, Message)
        VALUES (@BuyerID, @FutureEventID, N'Check the latest event and ticket updates.');

        -- Five sample disputes on historical orders, for administrator testing.
        IF @i % 4 = 0
            INSERT dbo.dispute (OrderID, RaisedByUserID, Reason)
            VALUES (@OrderID, @BuyerID, N'Demo support request about an order.');

        SET @i += 1;
    END;

    COMMIT TRANSACTION;
    PRINT 'ResaleTrust demo data inserted successfully.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Verify row counts in all 15 tables (including any earlier rows).
SELECT N'users' AS TableName, COUNT(*) AS TotalRows FROM dbo.users
UNION ALL SELECT N'venue', COUNT(*) FROM dbo.venue
UNION ALL SELECT N'seat', COUNT(*) FROM dbo.seat
UNION ALL SELECT N'event', COUNT(*) FROM dbo.event
UNION ALL SELECT N'ticket_tier', COUNT(*) FROM dbo.ticket_tier
UNION ALL SELECT N'ticket', COUNT(*) FROM dbo.ticket
UNION ALL SELECT N'promo_code', COUNT(*) FROM dbo.promo_code
UNION ALL SELECT N'orders', COUNT(*) FROM dbo.orders
UNION ALL SELECT N'resale_listing', COUNT(*) FROM dbo.resale_listing
UNION ALL SELECT N'order_item', COUNT(*) FROM dbo.order_item
UNION ALL SELECT N'check_in', COUNT(*) FROM dbo.check_in
UNION ALL SELECT N'review', COUNT(*) FROM dbo.review
UNION ALL SELECT N'notification', COUNT(*) FROM dbo.notification
UNION ALL SELECT N'dispute', COUNT(*) FROM dbo.dispute
UNION ALL SELECT N'fee_setting', COUNT(*) FROM dbo.fee_setting;
GO
