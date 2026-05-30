USE [Cinema]
GO
/****** Object:  UserDefinedFunction [dbo].[CalculateRefund]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[CalculateRefund] (@BookingID bigint , @FullRefund bit = 0 , @GetPrevRefund bit = 1)
RETURNS float
AS
BEGIN



	if((SElECT Status From MovieBookings Where Id = @BookingID )not in (1,5,4)) return null
	 DECLARE @Refund float;
	if(@FullRefund = 1) 
	BEGIN
		(Select Top 1 @Refund = Amount - case 
			when RefundAmount is not null then RefundAmount else 0
		END
		From Payments where BookingID = @BookingID and Status in (1,2));
	END;
	ELSE
	BEGIN

    DECLARE @ShowTimeStart datetime2;
    DECLARE @HoursLeftToStartMovie int;
   
    
    -- Get the showtime start
    SELECT @ShowTimeStart = st.Start 
    FROM ShowTimes st
    INNER JOIN MovieBookings mb ON st.id = mb.ShowTimeID
    WHERE mb.Id = @BookingID;
    
    IF(@ShowTimeStart IS NULL) 
        RETURN NULL;
    
    -- Calculate hours until showtime
    SET @HoursLeftToStartMovie = DATEDIFF(HOUR, GETDATE(), @ShowTimeStart);
    
    -- Get the booking cost
    SELECT @Refund = amount  - case 
			when RefundAmount is not null then RefundAmount else 0
		END
    FROM Payments
    WHERE BookingID = @BookingID and status in (1 , 2);
    
    -- Calculate refund based on hours remaining
    IF @HoursLeftToStartMovie >= 24
       BEGIN
			SET @Refund = @Refund;
	   END
    ELSE IF @HoursLeftToStartMovie >= 2
        Set @Refund =  @Refund * 0.80;
    ELSE
        Set @Refund = 0;
	END
    



		
			DECLARE @PrevBookingID bigint;
			SELECT @PrevBookingID = PrevBookingID From MovedMovieBookings Where NewBookingID = @BookingID;
			if(@PrevBookingID is not null and @GetPrevRefund  = 1)
				BEGIN 
					DECLARE @PrevRefund float;
					SET @PrevRefund = dbo.CalculateRefund (@PrevBookingID , @FullRefund,@GetPrevRefund );
					if(@PrevRefund is not null)
						SET @Refund = @Refund + @PrevRefund
					if(@Refund is null)
						SET @Refund = @PrevRefund;
				END

		
		return @Refund;
END;
GO
/****** Object:  UserDefinedFunction [dbo].[GetBookingCost]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[GetBookingCost]
(
	-- Add the parameters for the function here
	@BookingID bigint
	, @DiscountID smallint = null
)
RETURNS float
AS
BEGIN


	-- Declare the return variable here
	if(not exists (SELECT 1 FROM MovieBookings WHERE Id = @BookingID))
		

	if(not exists (SELECT 1 FROM MovieBookings WHERE Id = @BookingID 
	and Status = 0))
		

	DECLARE @IsMoved bit;

	SET @IsMoved = Case 

	when Exists(SELECT 1 FROm MovedMovieBookings WHERE NewBookingID = @BookingID)
	then 1 
	else  0
	END


	DECLARE @NumOfSeats smallint;
	if(@IsMoved = 1)
		 SELECT @NumOfSeats = Count(*) From MovieBookingSeats WHERE 
		MovieBookingID = (SELECT PrevBookingID FROM MovedMovieBookings WHERE NewBookingID = @BookingID);


	Declare @BookingCost float = -1;
	DECLARE @CurrentSeats smallint;
	SELECT @CurrentSeats = Count(*) FROM MovieBookingSeats WHERE MovieBookingID = @BookingID;



	if(@IsMoved =1)
	BEGIN 
		
		if @CurrentSeats = @NumOfSeats
		BEGIN
			set @BookingCost = 0;
		
		END
	
	
	END

	if(@BookingCost <>0)
		BEGIN

		SELECT @BookingCost= Sum (r1.AdditionalCost + r1.TicketPrice) from (
		SELECT st.AdditionalCost
		, sts.TicketPrice
			From SeatTypes st inner join Seats s on 
			st.id = s.SeatType
			inner join MovieBookingSeats mbs on
			mbs.SeatID = s.SeatID
			inner join MovieBookings mb on 
			mbs.MovieBookingID = mb.Id
			inner join ShowTimes sts on 
			mb.ShowTimeID = sts.id
			Where mb.Id = @BookingID
			
			)r1;
		END


	if(@DiscountID is not null)

		SELECT @BookingCost = @BookingCost - @BookingCost*DiscountPercentage 
		From Discounts Where DiscountID = @DiscountID;

	
	if(@BookingCost is null) set @BookingCost = 0;

	if(@IsMoved =1 and @CurrentSeats <> @NumOfSeats )
	BEGIN 
		DECLARE @PrevPayment float;

		SET @PrevPayment = dbo.CalculateRefund((SELECT PrevBookingID FROM MovedMovieBookings 
		WHERE NewBookingID = @BookingID),1,1)

		

		SET @BookingCost = @BookingCost - @PrevPayment;

	END

	SET @BookingCost = ROUND(@BookingCost * 2, 0) / 2

	Return @BookingCost;
	

END
GO
/****** Object:  UserDefinedFunction [dbo].[GetGenrasForMovieInOneLine]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create function [dbo].[GetGenrasForMovieInOneLine](@MovieID int) returns varchar(255)
as
begin

	Declare @Genras varchar(255);
	select @Genras = STRING_AGG(GenraName,',') From Genras
	Where GenraID in (Select GenraID From MovieGenras Where MovieID = @MovieID);

	return @Genras;
end
GO
/****** Object:  UserDefinedFunction [dbo].[GetShowTimeDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date, ,>
-- Description:	<Description, ,>
-- =============================================
CREATE FUNCTION [dbo].[GetShowTimeDiscountID] 
(
	-- Add the parameters for the function here
	@ShowTimeID BigINT
)
RETURNS int 
AS
BEGIN
	Declare @DiscountID INT;
	DECLARE @ShowTimeStart DateTime2;
	DECLARE @ShowTimeEnd DateTime2;
	DECLARE @GenraIDS TABLE (GenraID INT);
	DECLARE @MovieID BigINT ;




	-- Get the start and the end of the show
	SELECT @ShowTimeStart = st.[Start] , @ShowTimeEnd = st.[End]
	From ShowTimes st

	Where st.id = @ShowTimeID;


	-- get show genras
	Insert Into @GenraIDS (GenraID)
	
	(
		SELECT GenraID from MovieGenras mg inner join Movies m on 
		mg.MovieID = m.MovieID
		inner join ShowTimes st on 
		m.MovieID = st.MovieID
		
		where st.id = @ShowTimeID
	)

	
	-- get movie id
	SELECT @MovieID = st.MovieID From ShowTimes st

	where st.id = @ShowTimeID

	SELECT TOP 1 @DiscountID = r1.DiscountID  from 
	(
	SELECT d.DiscountID , d.DiscountPercentage From Discounts d
	WHERE d.DiscountType = 1 and 
	((Cast(@ShowTimeStart as Date) between [From] and [To] ) or (Cast(@ShowTimeEnd as Date)between [From] and [To]))
	and d.IsDeleted = 0



	Union all 
	SELECT d.DiscountID , d.DiscountPercentage From Discounts d
	inner join GenraBasedDiscount gd on 
	d.DiscountID = gd.DiscountID
	WHERE 
	((Cast(@ShowTimeStart as Date) between [From] and [To] ) or (Cast(@ShowTimeEnd as Date) between [From] and [To]))
	and gd.GenraID in (SELECT * FROM @GenraIDS)and d.IsDeleted = 0

	Union all 
	SELECT d.DiscountID , d.DiscountPercentage  From Discounts d 
	inner join MovieBasedDiscount md on 
	md.DiscountID = d.DiscountID
	Where ((Cast(@ShowTimeStart as Date) between [From] and [To] ) or (Cast(@ShowTimeEnd as Date) between [From] and [To]))
	and md.MovieID = @MovieID and d.IsDeleted = 0

	union all 
	SELECT d.DiscountID , d.DiscountPercentage  From Discounts d 
	inner join ShowTimeBasedDiscount sd on 
	sd.DiscountID = d.DiscountID 
	Where ((Cast(@ShowTimeStart as Date) between [From] and [To] ) or (Cast(@ShowTimeEnd as Date) between [From] and [To]))
	and ((Cast(@ShowTimeStart as time) between sd.TimeFrom and sd.TimeTo) or ((Cast(@ShowTimeEnd as time) between sd.TimeFrom and sd.TimeTo))
	and d.IsDeleted = 0
	))r1 Order by r1.DiscountPercentage DESC ;

	return @DiscountID;

END
GO
/****** Object:  UserDefinedFunction [dbo].[IsMovieStartAndEndTimesValid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Function [dbo].[IsMovieStartAndEndTimesValid] (@MovieID int , @Start datetime , @End datetime) returns bit
as
begin 

	if(@Start <= GETDATE()) return 0

	if(@End < @Start) return 0;

	if(Exists (Select 1 From ShowTimes Where (@Start Between Start and [end] and DATEDIFF(Minute, @Start , [end]) <> 0 ) or (@End Between Start And [End] And DATEDIFF(Minute, @End , Start) <> 0)))
	Begin
		return 0;
	END
	if(DATEDIFF(Day,@Start,@End) > 1 ) return 0;


	if(@MovieID is null) return 1

	Declare @Duration int;
	Select @Duration = DurationMinutes  From Movies where MovieID = @MovieID;

	 if(DATEDIFF(MINUTE,@Start,@End) < @Duration) return 0 ;

	 return 1;
end
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [dbo].[SP_AddNewDiscount] (@DiscountType smallint,@From date,@To date,@DiscountPercentage float,@Description nvarchar(max) )

As
BEGIN
	if(DATEDIFF(Day,GetDate() , @From) < 0) return;

	if(DATEDIFF(Day,@From,@To) <0) return ;



	Insert Into [Discounts]([DiscountType],[From],[To],[DiscountPercentage],[Description])
	Values (@DiscountType,@From,@To,@DiscountPercentage,@Description);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewEmailVerification]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewEmailVerification] (@Email varchar(max),@Code int,@ExpirationDate datetime2)

As
BEGIN
	Insert Into [EmailVerification]([Email],[Code],[ExpirationDate])
	Values (@Email,@Code,@ExpirationDate);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewEmalVerification]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewEmalVerification] (@Email varchar(max),@Code int,@ExpirationDate datetime2)

As
BEGIN
	Insert Into [EmailVerification]([Email],[Code],[ExpirationDate])
	Values (@Email,@Code,@ExpirationDate);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewGenra]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewGenra] (@GenraID smallint,@GenraName varchar(max))

As
BEGIN
	Insert Into [Genras]([GenraID],[GenraName])
	Values (@GenraID,@GenraName);

	
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewGenraBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [dbo].[SP_AddNewGenraBasedDiscount] (@From Date , @To Date ,@GenraID BigInt,@DiscountPercentage float,@Description nvarchar(max) , @DiscountID int output)

As
BEGIN

begin Transaction 
Begin Try

Declare @TempResult Table (DiscountID int)

INSERT INTO @TempResult
EXEC SP_AddNewDiscount 3 , @From, @To, @DiscountPercentage,@Description

   (SELECT @DiscountID =DiscountID FROM @TempResult)


	Insert Into [GenraBasedDiscount]([DiscountID],[GenraID])
	Values (@DiscountID,@GenraID);

	SELECT SCOPE_IDENTITY()
	Commit;

	End Try

	Begin Catch
		Rollback transaction;
		throw;
	End Catch



	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewMovie]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewMovie] (@MovieID bigint,@Name varchar(max),@Description nvarchar(max),@Rating float,@AgeRating int,@PosterPath varchar(max),@DurationMinutes smallint,@ReleaseDate date , @Genras varchar(255))

As
BEGIN
begin transaction

Begin try
	Insert Into [Movies]([MovieID],[Name],[Description],[Rating],[AgeRating],[PosterPath],[DurationMinutes],[ReleaseDate])
	Values (@MovieID,@Name,@Description,@Rating,@AgeRating,@PosterPath,@DurationMinutes,@ReleaseDate);
	
	Insert Into MovieGenras(GenraID,MovieID)
	Select GenraID , @MovieID From Genras
	Where GenraName in ( Select * From string_split(@Genras,','));

	Commit Transaction;

	SELECT 1 ;
	return;
END try

Begin catch
	Rollback Transaction;
	throw;
End catch
	
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewMovieBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewMovieBasedDiscount] (@From Date , @To Date ,@MovieID BigInt,@DiscountPercentage float,@Description nvarchar(max) , @DiscountID int output )

As
BEGIN

begin Transaction 
Begin Try

Declare @TempResult Table (DiscountID int)

INSERT INTO @TempResult
EXEC SP_AddNewDiscount 2, @From, @To, @DiscountPercentage,@Description

   (SELECT @DiscountID =DiscountID FROM @TempResult)



	Insert Into [MovieBasedDiscount]([DiscountID],[MovieID])
	Values (@DiscountID,@MovieID);

	SELECT SCOPE_IDENTITY()
	Commit;

	End Try

	Begin Catch
		Rollback transaction;
		throw;
	End Catch
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewMovieShowTime]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewMovieShowTime] (@MovieID bigint,@Start datetime,@End datetime,@TicketPrice float)

As
BEGIN

	if(dbo.IsMovieStartAndEndTimesValid(@MovieID , @Start,@End)= 0) return

	Insert Into [ShowTimes]([MovieID],[Start],[End],[TicketPrice])
	Values (@MovieID,@Start,@End,@TicketPrice);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSeat]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewSeat] (@SeatRow nvarchar(max),@SeatType tinyint,@IsLockedForMaintinance bit,@SeatNumber tinyint)

As
BEGIN
	Insert Into [Seats]([SeatRow],[SeatType],[IsLockedForMaintinance],[SeatNumber])
	Values (@SeatRow,@SeatType,@IsLockedForMaintinance,@SeatNumber);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSeatType]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_AddNewSeatType] (@SeatType varchar(max),@AdditionalCost tinyint)

As
BEGIN
	Insert Into [SeatTypes]([SeatType],[AdditionalCost])
	Values (@SeatType,@AdditionalCost);

	SELECT SCOPE_IDENTITY()
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewShowTimeBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewShowTimeBasedDiscount] (@From Date , @To Date,@TimeFrom time,@TimeTo time ,@DiscountPercentage float,@Description nvarchar(max) , @DiscountID int output)

As
BEGIN
begin Transaction 
Begin Try

Declare @TempResult Table (DiscountID int)

INSERT INTO @TempResult
EXEC SP_AddNewDiscount 4 , @From, @To, @DiscountPercentage,@Description

   (SELECT @DiscountID =DiscountID FROM @TempResult)


	Insert Into [ShowTimeBasedDiscount]([DiscountID],[TimeFrom],[TimeTo])
	Values (@DiscountID,@TimeFrom,@TimeTo);

	SELECT SCOPE_IDENTITY()
	Commit;

	End Try

	Begin Catch
		Rollback transaction;
		throw;
	End Catch

	
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUser]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [dbo].[SP_AddNewUser] (@UserName varchar(max),@HashedPassword nvarchar(max),@RoleID smallint,@Email varchar(max),@IsActive bit , @EmailCode int)

As
BEGIN


	if(Exists (Select 1 From EmailVerification
	where @EmailCode in (Select Code From EmailVerification
	Where @Email = Email and DATEDIFF(SECOND,GetDate() , ExpirationDate) >=0)))
	Begin

	Insert Into [Users]([UserName],[HashedPassword],[RoleID],[Email],[IsActive])
	Values (@UserName,@HashedPassword,@RoleID,@Email,@IsActive);

	SELECT SCOPE_IDENTITY()


	END
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUserRefreshToken]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_AddNewUserRefreshToken] (@Token nvarchar(max),@ExpirationDate date,@IsActive bit , @UserID INT)

As
BEGIN
	
	EXEC SP_DeleteUserRefreshTokenByUserID @UserID;


	Insert Into [RefreshTokens]([Token],[ExpirationDate],[IsActive])
	Values (@Token,@ExpirationDate,@IsActive);

	Declare @TokenID Int;
	SELECT @TokenID= SCOPE_IDENTITY();


	Insert Into [UserRefreshToken] (UserID , TokenID)
	Values (@UserID , @TokenID);

	SELECT SCOPE_IDENTITY();
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_AddSeatToMovieBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_AddSeatToMovieBooking](@MovieBookingID Bigint , @SeatID smallint )
	-- Add the parameters for the stored procedure here
	
AS
BEGIN

if(Exists (SELECT 1 From MovieBookings where Id = @MovieBookingID
	and status =3))
		throw 50012 , 'Booking is time out',1;

	if(not exists (SELECT 1 From MovieBookings where ID = @MovieBookingID and Status = 0))
		throw 50014 , 'Booking is invalid or not pending' , 1;

	
DECLARE @HasActiveBooking bit;
	WITH SeatBookingsCTE AS 
(
    SELECT 1 AS Result 
    FROM MovieBookingSeats ms 
    INNER JOIN MovieBookings m ON ms.MovieBookingID = m.Id
    WHERE ms.SeatID = @SeatID
      AND (m.Status = 1 
           OR (m.Status = 0))
	and ShowTimeID = (SELECT ShowTimeID From MovieBookings where Id = @MovieBookingID)
)

SELECT @HasActiveBooking = CASE 
    WHEN EXISTS (SELECT 1 FROM SeatBookingsCTE) THEN 1 
    ELSE 0 
END;



IF ( EXISTS (SELECT 1 FROM Seats WHERE SeatID = @SeatID AND IsLocked <> 1)
    OR @HasActiveBooking = 1)

    THROW 50015, 'Seat is not available', 1;

		

	Declare @NumberOfSeats int ;
	SELECT @NumberOfSeats = Count(*) From MovieBookingSeats
	where MovieBookingID = @MovieBookingID;

	if(@NumberOfSeats>=5)
		throw 50013 , 'can''t book more than 5 seats',1;


	insert into MovieBookingSeats(MovieBookingID,SeatID)
	values (@MovieBookingID,@SeatID);

	SELECT SCOPE_IDENTITY();

	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_CalculateBookingCost]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_CalculateBookingCost](@BookingID bigint )
	-- Add the parameters for the stored procedure here
	
AS
BEGIN

if(not exists (SELECT 1 From MovieBookings where ID = @BookingID and status in (1,0) ))
		throw 50014 , 'Booking is invalid' , 1;




	DECLARE @DiscountID smallint ;
	DECLARE @BookingStatus int;
	SELECT @BookingStatus = [Status] from MovieBookings
	where Id = @BookingID


	
	
	if(@BookingStatus =0)
		SET @DiscountID = dbo.GetShowTimeDiscountID((SELECT Top 1 ShowTimeID from MovieBookings
		Where Id = @BookingID));
	else
		SELECT @DiscountID = DiscountID from MovieBookings
		where Id = @BookingID

	DECLARE @DiscountPercentage float;
	if(@DiscountID is not null)
		SELECT @DiscountPercentage = DiscountPercentage from  Discounts
		where DiscountID = @DiscountID;



	DECLARE @Cost float;

	if(@BookingStatus =0)
		set @Cost = dbo.GetBookingCost(@BookingID,@DiscountID);

	else
		SELECT @Cost = Cost From MovieBookings
		where id = @BookingID


	select Cost = @Cost,DiscountPercentage = @DiscountPercentage;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_CancelBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_CancelBooking]  (@BookingID bigint , @FullRefund bit = 0)
	-- Add the parameters for the stored procedure here

AS
BEGIN

	DECLARE @Status tinyint; 

	SELECT @Status = Status from MovieBookings where id = @BookingID;

if(@Status =0)

BEGIN 
	BEGIN TRY
		BEGIN TRANSACTION 
			DELETE FROM MovedMovieBookings WHERE NewBookingID = @BookingID;
			DELETE FROM MovieBookingSeats WHERE MovieBookingID = @BookingID;
			DELETE FROM Payments WHERE BookingID = @BookingID;
			DELETE FROM MovieBookings WHERE Id = @BookingID;
			COMMIT TRANSACTION
	END TRY
	BEGIN CATCH
		ROLLBACK TRANSACTION;
		throw;
	END CATCH


END
ELSE if(@Status in (1,5))
BEGIN
	if
	(not exists (SELECT 1 From Payments where BookingID = @BookingID and status =2) 
	and (SELECT top 1 Cost From MovieBookings where ID = @BookingID and Status in (1,5)) <>0)
		throw 50041 , 'the payment didnt refundded',1;
	BEGIN TRY
	Begin Transaction ;
	

	if(@Status =5)

	BEGIN 
		DECLARE @NewBooking bigint;
		SELECT @NewBooking = NewBookingID From MovedMovieBookings Where PrevBookingID = @BookingID;
		if(@NewBooking is not null)
		 BEGIN 
			EXEC SP_CancelBooking @NewBooking;
		 END
	END

	DECLARE @RefundValue float = dbo.CalculateRefund(@BookingID , @FullRefund , 0);
	if(@RefundValue is not null) 
	BEGIN

	Insert into MovieBookingRefunds(BookingId,Refund)
	values (@BookingID , @RefundValue );

	END


	UPDATE MovieBookings
	set status = 2
	where id = @BookingID;
	Commit Transaction;
	END TRY
	BEGIN Catch
		Rollback transaction;
		throw;
	END Catch

	
	
END 



END
GO
/****** Object:  StoredProcedure [dbo].[SP_ChangeUserPassword]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ChangeUserPassword] (@UserID smallint , @OldPassword char(64) , @NewPassword char(64))
AS
BEGIN
	Update Users set HashedPassword = @NewPassword
	Where UserID = @UserID AND HashedPassword = @OldPassword;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ChangeUserPasswordByEmail]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ChangeUserPasswordByEmail] (@Email varchar(255) , @Code int , @NewPassword char(64))
AS
BEGIN
	if(Exists(SELECT 1 From EmailVerification WHERE Email = @Email and Code = @Code and GETDATE() < ExpirationDate))
	BEGIN 
		Delete From EmailVerification WHERE Email = @Email;
		Update Users Set HashedPassword = @NewPassword
		Where Email = @Email;
	END

END
GO
/****** Object:  StoredProcedure [dbo].[SP_ConfirmBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_ConfirmBooking]
	-- Add the parameters for the stored procedure here
	(@BookingID BigInt )
AS
BEGIN

	if( exists (SELECT 1 FROM MovieBookings WHERE Id = @BookingID 
	and Status = 3))
		Throw 50021 , 'Booking is time out' , 1


	if(not exists (SELECT 1 FROM MovieBookings WHERE Id = @BookingID and status = 0))
		throw 50020 , 'can''t find booking',1;


	
	DECLARE @NumberOfSeats int;
	SELECT @NumberOfSeats  = COUNT(*) From MovieBookingSeats 
	where MovieBookingID = @BookingID;
	if(@NumberOfSeats not between 0 and 5)
		throw	50022 , 'You have to book between 1 to 5 seats',1;


	declare @ShowTimeID bigint;
	SELECT @ShowTimeID = ShowTimeID from MovieBookings
	where Id = @BookingID;

	declare @DiscountID smallint;
	set @DiscountID = dbo.GetShowTimeDiscountID(@ShowTimeID);

	declare @Cost float;
	set @Cost = dbo.GetBookingCost(@BookingID , @DiscountID);

	BEGIN Transaction;
	BEGIN TRY

	DEClare @prevBookingID bigint;
	select @prevBookingID = PrevBookingID From MovedMovieBookings where NewBookingID = @BookingID;
	if(@prevBookingID is not null)
	BEGIN
		Update MovieBookings 
		set status = 4 
		where ID = @prevBookingID;
	END

	if(@Cost <0 or @Cost is null) 
		SET @Cost = 0;

		Update MovieBookings 
		set Status = 1 
		, Cost = @Cost
		, DiscountID = @DiscountID
		where id = @BookingID;

		Commit Transaction;

	END TRY
	BEGIN Catch 
		rollback transaction ;
		throw
	end catch

END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_DeleteDiscount] (@DiscountID int)
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
		Update Discounts
		set IsDeleted = 1 
		where DiscountID = @DiscountID
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
	Delete From [Discounts] Where DiscountID = @DiscountID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteGenraBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteGenraBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
Begin Transaction
Begin Try
	exec SP_DeleteDiscountByDiscountID @DiscountID;

	Delete From [GenraBasedDiscount] Where DiscountID = @DiscountID
End Try

Begin Catch
	Rollback Transaction;
	throw;
End Catch

END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteGenraBasedDiscountByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteGenraBasedDiscountByid]
(@id int) AS
BEGIN
	Begin Transaction
	begin try
	Declare @DiscountID int;
	 Select @DiscountID=DiscountID From MovieBasedDiscount Where id = @id;
	 Exec SP_DeleteDiscountByDiscountID @DiscountID;

	Delete From [GenraBasedDiscount] Where id = @id 
	commit;

	end try

	begin catch

	Rollback transaction;
	Throw;
	end catch

END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteMovieBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteMovieBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN

Begin Transaction
Begin Try
	exec SP_DeleteDiscountByDiscountID @DiscountID;
	Delete From [MovieBasedDiscount] Where  DiscountID = @DiscountID 
End Try

Begin Catch
	Rollback Transaction;
	throw;
End Catch
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteMovieBasedDiscountByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteMovieBasedDiscountByid]
(@id int) AS
BEGIN
	Begin Transaction
	begin try
	Declare @DiscountID int;
	 Select @DiscountID=DiscountID From MovieBasedDiscount Where id = @id;
	 Exec SP_DeleteDiscountByDiscountID @DiscountID;

	Delete From [MovieBasedDiscount] Where id = @id 
	commit;

	end try

	begin catch

	Rollback transaction;
	Throw;
	end catch
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteMovieShowTimeByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteMovieShowTimeByid]
(@id bigint) AS
BEGIN
	Delete From [ShowTimes] Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSeatBySeatID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteSeatBySeatID]
(@SeatID smallint) AS
BEGIN
	Delete From [Seats] Where SeatID = @SeatID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSeatBySeatRow]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteSeatBySeatRow]
(@SeatRow nvarchar(max)) AS
BEGIN
	Delete From [Seats] Where SeatRow = @SeatRow 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSeatTypeByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteSeatTypeByid]
(@id tinyint) AS
BEGIN
	Delete From [SeatTypes] Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSeatTypeBySeatType]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteSeatTypeBySeatType]
(@SeatType varchar(max)) AS
BEGIN
	Delete From [SeatTypes] Where SeatType = @SeatType 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteShowTimeBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteShowTimeBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
Begin Transaction
Begin Try
	exec SP_DeleteDiscountByDiscountID @DiscountID;

	Delete From [ShowTimeBasedDiscount] Where DiscountID = @DiscountID 
End Try

Begin Catch
	Rollback Transaction;
	throw;
End Catch
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteShowTimeBasedDiscountByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteShowTimeBasedDiscountByid]
(@id int) AS
BEGIN
Begin Transaction
	begin try
	Declare @DiscountID int;
	 Select @DiscountID=DiscountID From MovieBasedDiscount Where id = @id;
	 Exec SP_DeleteDiscountByDiscountID @DiscountID;

	Delete From [ShowTimeBasedDiscount] Where id = @id 
	commit;

	end try

	begin catch

	Rollback transaction;
	Throw;
	end catch
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUserByEmail]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteUserByEmail]
(@Email varchar(max)) AS
BEGIN
	Delete From [Users] Where Email = @Email 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUserByUserID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteUserByUserID]
(@UserID smallint) AS
BEGIN
	Delete From [Users] Where UserID = @UserID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUserByUserName]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_DeleteUserByUserName]
(@UserName varchar(max)) AS
BEGIN
	Delete From [Users] Where UserName = @UserName 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUserRefreshTokenByUserID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_DeleteUserRefreshTokenByUserID]
(@UserID bigint) AS
BEGIN
	Begin transaction
	Begin try

	DECLARE @ids Table (id INT);
	insert into @ids (id) SELECT TokenID From UserRefreshToken Where UserID = @UserID;
	Delete From UserRefreshToken Where UserID = @UserID;

	Delete r From RefreshTokens r
	inner join @ids i
	on r.id = i.id;
	Commit;
	end try

	begin catch
		rollback;
	end catch


END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
	SELECT * FROM [Discounts] Where DiscountID = @DiscountID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGenraBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindGenraBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
	SELECT * FROM [GenraBasedDiscount]
	inner join Discounts on 
	GenraBasedDiscount.DiscountID = Discounts.DiscountID
	Where GenraBasedDiscount.DiscountID = @DiscountID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGenraBasedDiscountByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindGenraBasedDiscountByid]
(@id int) AS
BEGIN
	SELECT * FROM [GenraBasedDiscount]
	inner join Discounts on 
	GenraBasedDiscount.DiscountID = Discounts.DiscountID
	Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGenraByGenraID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindGenraByGenraID]
(@GenraID smallint) AS
BEGIN
	SELECT * FROM [Genras] Where GenraID = @GenraID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindGenraByGenraName]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindGenraByGenraName]
(@GenraName varchar(max)) AS
BEGIN
	SELECT * FROM [Genras] Where GenraName = @GenraName 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindMovieBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
	SELECT * FROM [MovieBasedDiscount]
	inner join Discounts on MovieBasedDiscount.DiscountID = Discounts.DiscountID
	Where  MovieBasedDiscount.DiscountID  = @DiscountID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieBasedDiscountByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindMovieBasedDiscountByid]
(@id int) AS
BEGIN
	
	SELECT * FROM [MovieBasedDiscount]
	inner join Discounts on MovieBasedDiscount.DiscountID = Discounts.DiscountID
	Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieByMovieID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindMovieByMovieID]
(@MovieID bigint) AS
BEGIN
	Select *,Genras = dbo.GetGenrasForMovieInOneLine(MovieID) FROM [Movies] Where MovieID = @MovieID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieByName]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindMovieByName]
(@Name varchar(max)) AS
BEGIN
	Select *,Genras = dbo.GetGenrasForMovieInOneLine(MovieID) FROM [Movies] Where Name = @Name 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieByPosterPath]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindMovieByPosterPath]
(@PosterPath varchar(max)) AS
BEGIN
	SELECT * FROM [Movies] Where PosterPath = @PosterPath 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindMovieShowTimeByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindMovieShowTimeByid]
(@id bigint) AS
BEGIN
	SELECT * FROM [ShowTimes] Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindRoleByRole]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindRoleByRole]
(@Role varchar(max)) AS
BEGIN
	SELECT * FROM [Roles] Where Role = @Role 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindRoleByRoleID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindRoleByRoleID]
(@RoleID smallint) AS
BEGIN
	SELECT * FROM [Roles] Where RoleID = @RoleID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindSeatBySeatID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindSeatBySeatID]
(@SeatID smallint) AS
BEGIN
	SELECT * FROM [Seats] Where SeatID = @SeatID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindSeatBySeatRowAndSeatNumber]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindSeatBySeatRowAndSeatNumber]
(@SeatRow nvarchar(max),@SeatNumber tinyint) AS
BEGIN
	SELECT * FROM [Seats] Where SeatRow = @SeatRow AND SeatNumber = @SeatNumber 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindSeatTypeByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindSeatTypeByid]
(@id tinyint) AS
BEGIN
	SELECT * FROM [SeatTypes] Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindSeatTypeBySeatType]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindSeatTypeBySeatType]
(@SeatType varchar(max)) AS
BEGIN
	SELECT * FROM [SeatTypes] Where SeatType = @SeatType 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindShowTimeBasedDiscountBasedByid]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindShowTimeBasedDiscountBasedByid]
(@id int) AS
BEGIN
	SELECT * FROM [ShowTimeBasedDiscount] inner join Discounts on 
	[ShowTimeBasedDiscount].DiscountID = Discounts.DiscountID
	Where id = @id 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindShowTimeBasedDiscountByDiscountID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindShowTimeBasedDiscountByDiscountID]
(@DiscountID int) AS
BEGIN
	SELECT * FROM [ShowTimeBasedDiscount] inner join Discounts on 
	[ShowTimeBasedDiscount].DiscountID = Discounts.DiscountID
	Where [ShowTimeBasedDiscount].DiscountID = @DiscountID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindUserByEmail]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindUserByEmail]
(@Email varchar(max)) AS
BEGIN
	SELECT * FROM [Users] Where Email = @Email 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindUserByUserID]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure  [dbo].[SP_FindUserByUserID]
(@UserID smallint) AS
BEGIN
	SELECT * FROM [Users] Where UserID = @UserID 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindUserRefreshTokenByToken]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_FindUserRefreshTokenByToken]
(@Token nvarchar(max) ) AS
BEGIN
	SELECT [RefreshTokens].* , UserRefreshToken.UserID FROM [RefreshTokens]
	inner join UserRefreshToken on [RefreshTokens].id = UserRefreshToken.TokenID
	Where Token = @Token
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetCurrentPlayingMovies]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [dbo].[SP_GetCurrentPlayingMovies](@Page int , @Genra varchar(max) =null , @MovieName nvarchar(max)= null)
as
Begin

if(@Page <=0) set @Page = 1;


SELECT Distinct  Movies.*,Genras = dbo.GetGenrasForMovieInOneLine(Movies.MovieID) From Movies inner join ShowTimes
on Movies.MovieID =  ShowTimes.MovieID

Where Start > GetDate()
AND (
    (@MovieName IS NULL OR @MovieName = '') 
    OR 
    Movies.Name LIKE '%' + @MovieName + '%'
)
AND (
(@Genra IS NULL OR @Genra = '')
OR
(dbo.GetGenrasForMovieInOneLine(Movies.MovieID) like '%'+@Genra+'%')
)

order by MovieID DESC 


OFFSET (20*(@Page-1)) ROWS
	FETCH NEXT 20 ROWS ONLY;


end
GO
/****** Object:  StoredProcedure [dbo].[SP_GetMovieActiveShowTimes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_GetMovieActiveShowTimes](@MovieID BigINT)
as
Begin
	Select * From ShowTimes
	Where MovieID =@MovieID
	And DATEDIFF(minute , GetDate() , Start) >0
	Order By Start ;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetNumberOfPagesAndResultWhenSearchCurrentPlayingMovie]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetNumberOfPagesAndResultWhenSearchCurrentPlayingMovie]
(@MovieName nvarchar(max) = null , @Genra varchar(max) = null)
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	With cte as
	(SELECT Distinct  Movies.*,Genras = dbo.GetGenrasForMovieInOneLine(Movies.MovieID) From Movies inner join ShowTimes
on Movies.MovieID =  ShowTimes.MovieID
Where Start > GetDate() 
AND (
    (@MovieName IS NULL OR @MovieName = '') 
    OR 
    Movies.Name LIKE '%' + @MovieName + '%'
)
AND (
(@Genra IS NULL OR @Genra = '')
OR
(dbo.GetGenrasForMovieInOneLine(Movies.MovieID) like '%'+@Genra+'%')
) )

, CountAll as ( Select Count(*) as count From cte )

	Select count as NumberOfResult , Cast (CEILING(count/20.0) as int)as Pages from CountAll
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetNumberOfPagesAndResultWhenSearchMovie]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetNumberOfPagesAndResultWhenSearchMovie](@MovieName nvarchar(max))
	-- Add the parameters for the stored procedure here
	
AS
BEGIN
	With cte as
	(Select Count(*) as count from Movies where DIFFERENCE(@MovieName,Name)>=3 or Name like @MovieName+'%')

		Select count as NumberOfResult , Cast (CEILING(count/20.0) as int)as Pages from cte

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetReport]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[SP_GetReport]
as 
begin
Declare @TotalBookings bigint;
DECLARE @TotalRevenue decimal ;
DECLARE @ActiveShows int;
DECLARE @TotalUsers bigint;
SELECT @TotalBookings =  Count(*) From MovieBookings where status = 1



SELECT @TotalRevenue =  Sum(Amount) From Payments where Status in (1,2)

 if((select count (*) from Payments where status = 2 ) >=1)

SELECT @TotalRevenue -= Sum( case when RefundAmount is not null then RefundAmount else 0 end ) From Payments where status = 2

SELECT @ActiveShows = Count(*) From 
(
SELECT Distinct movieID from ShowTimes where ShowTimes.Start > GetDate()
) r1;


SELECT @TotalUsers = Count(*) From Customers

SELECT TotalBookings = @TotalBookings,TotalRevenue = @TotalRevenue,ActiveShows = @ActiveShows,
TotalUsers = @TotalUsers;
end
GO
/****** Object:  StoredProcedure [dbo].[SP_GetShowTimesInDay]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE Procedure [dbo].[SP_GetShowTimesInDay](@Day DateTime2)
As
Begin


SELECT * From ShowTimes 
Where  (Cast(@Day as Date) = Cast(Start as Date)) and ((DATEPART(Day,@Day) = DATEPART(Day,Start)) or (DATEPART(Day,@Day) = DATEPART(Day,[End])))

END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTicketReport]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[SP_GetTicketReport] ( @DateFrom Date,@DateTo Date,@Page smallint = 1, @MovieName nvarchar(max) =null
,@TotalCount bigint output , @TotalPages smallint output)
as
begin
if(DATEDIFF(Day,@DateFrom,@DateTO) <0)
	throw 50045,'DateFrom can''t be after DateTo',1;


DECLARE @Table table
(
	BookingID bigint,
	MovieName nvarchar(max),
	Seats nvarchar(max),
	Amount decimal,
	PosterPath nvarchar(max)
);

WITH MovieSeats AS 
(
    SELECT SeatNumber, SeatRow, MovieBookingID 
    FROM Seats 
    INNER JOIN MovieBookingSeats ON Seats.SeatID = MovieBookingSeats.SeatID
    INNER JOIN MovieBookings ON MovieBookingSeats.MovieBookingID = MovieBookings.Id
    WHERE MovieBookings.Status = 1
),
MovieBooking AS
(
    SELECT 
        MovieBookings.id,
        Amount = Payments.Amount +
		case
		when MovedMovieBookings .PrevBookingID is not null then
		(SELECT Amount - case
			when RefundAmount is not null then RefundAmount
			else 0 
			end from Payments where Payments.BookingID = MovedMovieBookings.PrevBookingID
		) else 0 end,
        Movies.Name,
		Movies.PosterPath,
        MovieBookings.BookingDate 
    FROM MovieBookings 
    INNER JOIN ShowTimes ON MovieBookings.ShowTimeID = ShowTimes.id 
    INNER JOIN Movies ON Movies.MovieID = ShowTimes.MovieID
    INNER JOIN Payments ON MovieBookings.Id = Payments.BookingID
	left join MovedMovieBookings on 
	MovieBookings.Id = MovedMovieBookings.NewBookingID
    WHERE Payments.Status = 1 
)
Insert into @Table 
SELECT 
    ms.MovieBookingID as BookingID,
    MAX(mb.Name) AS MovieName,
    STRING_AGG(CONCAT(SeatRow, SeatNumber), ', ') WITHIN GROUP (ORDER BY SeatRow, SeatNumber) AS Seats,
    MAX(mb.Amount) AS Amount,
	Max(PosterPath) as PosterPath
FROM MovieSeats ms 
INNER JOIN MovieBooking mb ON ms.MovieBookingID = mb.Id	
WHERE 
   Cast(mb.BookingDate as Date)between Cast(@DateFrom as Date)and Cast(@DateTo as Date)
   
GROUP BY ms.MovieBookingID
having 
CASE
WHEN @MovieName is not null
 then case when  Max(mb.Name) like '%'+@MovieName+'%' then 1 else 0 end
 else 1

END =1



SELECT @TotalCount = Count(*) From @Table;
SET @TotalPages = CEILING(@TotalCount/20.0);
SELECT * FROM @Table
ORDER BY BookingID desc
Offset (@Page-1)*20 rows
fetch next 20 rows only

end
GO
/****** Object:  StoredProcedure [dbo].[SP_GetTimesOverlappingWithStartAndEndTimes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_GetTimesOverlappingWithStartAndEndTimes](@Start DateTime2 , @End DateTime2)
As
Begin

if(@Start >= @End) return;

SELECT * From ShowTimes
Where (@Start between Start and [end]  and DATEDIFF(Minute, @Start , [end]) <> 0 ) Or (@End between Start and [end] and DATEDIFF(Minute, @End , Start) <> 0)

END
GO
/****** Object:  StoredProcedure [dbo].[SP_InitMovieBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_InitMovieBooking] (@CustomerID int , @ShowTimeID bigint)
AS
BEGIN
DECLARE @TimeOutTimes int;
SELECT @TimeOutTimes = Count(*) from 
(SELECT 1 as d from MovieBookings
	where CustomerID = @CustomerID and DATEDIFF(MINUTE,MovieBookings.BookingDate , GETDATE()) <=60 and 
	Status =3)r1;
--if(@TimeOutTimes >=3)
--	throw 50010 ,'Customer is banned now please come back later' , 1


if(not Exists (SELECT 1 From ShowTimes where id = @ShowTimeID and DATEDIFF(MINUTE,[start],GETDATE())<0  ))
	throw 50011 ,'Show time is not exists or ended',1

Insert into MovieBookings (CustomerID,ShowTimeID)
values (@CustomerID,@ShowTimeID);
select SCOPE_IDENTITY();
	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsEmailUsedBeforeInUsers]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsEmailUsedBeforeInUsers] (@Email varchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [Users]
	Where Email = @Email ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsMovieExists]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsMovieExists] 
(@MovieID bigint) AS
	-- Add the parameters for the stored procedure here
	Begin
	SELECT 1 FROM [Movies]
	Where MovieID = @MovieID ;
	return @@ROWCOUNT;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsNameUsedBeforeInMovies]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsNameUsedBeforeInMovies] (@Name varchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [Movies]
	Where Name = @Name ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsPosterPathUsedBeforeInMovies]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsPosterPathUsedBeforeInMovies] (@PosterPath varchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [Movies]
	Where PosterPath = @PosterPath ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSeatRowUsedBeforeInSeats]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsSeatRowUsedBeforeInSeats] (@SeatRow nvarchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [Seats]
	Where SeatRow = @SeatRow ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsSeatTypeUsedBeforeInSeatTypes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsSeatTypeUsedBeforeInSeatTypes] (@SeatType varchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [SeatTypes]
	Where SeatType = @SeatType ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsTokenUsedBeforeInRefreshTokens]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsTokenUsedBeforeInRefreshTokens] (@Token nvarchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [RefreshTokens]
	Where Token = @Token ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_IsUserIDExists]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_IsUserIDExists](@UserID smallint)
	
AS
BEGIN
	SELECT 1 FROM Users Where UserID = @UserID
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsUserNameUsedBeforeInUsers]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_IsUserNameUsedBeforeInUsers] (@UserName varchar(max))

AS

BEGIN 
	
	SELECT 1 FROM [Users]
	Where UserName = @UserName ;
	return @@ROWCOUNT;
	
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_ListDiscounts]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_ListDiscounts]
AS
BEGIN
	SELECT Discounts.*,DiscountTypes.Discount as DiscountTypeName From [Discounts] 
	inner join DiscountTypes on 
	Discounts.DiscountType = DiscountTypes.id
	Where Cast([To] as date) >= CAST(getdate() as date) and IsDeleted = 0
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListDiscountTypes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_ListDiscountTypes]
	
AS
BEGIN
	Select * From DiscountTypes;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListGenraBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListGenraBasedDiscount]
AS
BEGIN
	SELECT * From [GenraBasedDiscount]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListGenras]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListGenras]
AS
BEGIN
	SELECT * From [Genras]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListMovieBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListMovieBasedDiscount]
AS
BEGIN
	SELECT * From [MovieBasedDiscount]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListMovies]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_ListMovies]
@MovieName nvarchar(max),@Page int
AS
BEGIN
	if @Page<=0 set @Page =1;

	Select *,Genras = dbo.GetGenrasForMovieInOneLine(MovieID) From [Movies]
	Where Difference(Name,@MovieName) >=3 or Name like @MovieName+'%'
	Order By ReleaseDate DESC
	OFFSET (20*(@Page-1)) ROWS
	FETCH NEXT 20 ROWS ONLY;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListRoles]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListRoles]
AS
BEGIN
	SELECT * From [Roles]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListSeats]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListSeats]
AS
BEGIN
	SELECT * From [Seats]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListSeatTypes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListSeatTypes]
AS
BEGIN
	SELECT * From [SeatTypes]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListShowTimeBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[SP_ListShowTimeBasedDiscount]
AS
BEGIN
	SELECT * From [ShowTimeBasedDiscount]
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListShowTimes]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_ListShowTimes] 
AS
BEGIN


	SELECT * , Name From [ShowTimes] 
	inner join Movies on Movies.MovieID = ShowTimes.MovieID
	Order by Start DESC;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListShowTimeSeats]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_ListShowTimeSeats] (@ShowTimeID bigint)
	-- Add the parameters for the stored procedure here
	AS
BEGIN


	if(not exists (SELECT 1 FROM ShowTimes Where id =@ShowTimeID))
		Throw 50016 , 'Invalid show time ID',1;

WITH SeatBookings AS (
    SELECT 
        mbs.SeatID,
        mb.Status
    FROM MovieBookings mb
    INNER JOIN MovieBookingSeats mbs ON mb.Id = mbs.MovieBookingID
    WHERE mb.ShowTimeID = @ShowTimeID
      AND (mb.Status in ( 0,1,5) )
)
SELECT 
    s.SeatID,
    s.SeatNumber,
    s.SeatRow,
    st.SeatType,
    Status = 
        CASE 
            WHEN s.IsLocked <> 1 THEN 2 -- Locked (Without mensioning the reason)
            WHEN sb.SeatID IS NOT NULL THEN 
                CASE sb.Status
                    WHEN 0 THEN 3  -- Pending (<10 min)
                    WHEN 1 THEN 4  -- Confirmed
					when 5 then 5
                END
				ELSE 1 --Available
        END
FROM Seats s
INNER JOIN SeatTypes st ON s.SeatType = st.id
LEFT JOIN SeatBookings sb ON s.SeatID = sb.SeatID 
ORDER BY s.SeatID;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_ListUsers]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure [dbo].[SP_ListUsers]
AS
BEGIN
	SELECT Users.UserID , Users.UserName , Users.Email, Users.IsActive , Users.RoleID
	From Users;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_Login]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE Procedure  [dbo].[SP_Login]
(@UserName varchar(max) , @Password char(64)) AS
BEGIN
	SELECT * FROM [Users] Where UserName = @UserName  AND HashedPassword = @Password
END
GO
/****** Object:  StoredProcedure [dbo].[SP_RemoveSeatFromBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_RemoveSeatFromBooking]
	-- Add the parameters for the stored procedure here
	@BookingID Bigint , @SeatID smallint
AS
BEGIN
	if(exists (select 1 from MovieBookings where id = @BookingID and status =3))
		throw 50047 , 'timed out booking',1;

	if(not exists (SELECT 1 from MovieBookings where id = @BookingID
	and status = 0))
		throw 50011 , 'This booking is invalid or not pending',1;

	Delete from MovieBookingSeats 
	where MovieBookingID = @BookingID and SeatID = @SeatID;



END
GO
/****** Object:  StoredProcedure [dbo].[SP_SeatUrgengLock]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_SeatUrgengLock]
	-- Add the parameters for the stored procedure here
	(@SeatID smallint , @DateFrom smalldatetime , @DateTo smalldatetime)
AS
BEGIN
	DECLARE @MyTable Table 
	(
		ID bigint,
		Email nvarchar(max) , 
		MovieName nvarchar(max),
		Start smallDateTime
	);
with BookingsAfterCertainDate as
(
	SELECT MovieBookings.id ,MovieName = m.Name , ShowTimes.Start  from MovieBookings inner join ShowTimes on 
	MovieBookings.ShowTimeID = ShowTimes.id
	inner join Movies m on 
	ShowTimes.MovieID = m.MovieID
	where  @DateFrom <= ShowTimes.[End] and @DateTo >= ShowTimes.Start

	
) 
,BookingsWithCertainSeat as 
(
	SELECT bd.Id , bd.MovieName , s.SeatID,bd.Start from BookingsAfterCertainDate bd inner join MovieBookingSeats s
	on bd.Id = s.MovieBookingID 
	where s.SeatID = @SeatID
)
Insert into @MyTable
SELECT  mb.Id,Email , ms.MovieName,ms.Start FROM  MovieBookings mb inner join BookingsWithCertainSeat ms on
mb.Id = ms.Id 
inner join Customers c on mb.CustomerID = c.CustomerID
WHERE mb.Status =1
begin transaction ;
begin try

UPDATE MovieBookings 
set Status = 5
from MovieBookings mbs inner join @MyTable mt on 
mbs.Id = mt.ID;

Update Seats set IsLocked = 3 where Seats.SeatID = @SeatID;
 commit;
end try
begin catch
	Rollback transaction;
	throw 50050,'can''t update records',1;
end catch

SELECT * From @MyTable

	
END
GO
/****** Object:  StoredProcedure [dbo].[SP_TimeoutPendingBooking]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE [dbo].[SP_TimeoutPendingBooking] (@BookingID bigint)
AS
BEGIN
	if(not exists (SELECT 1 from MovieBookings where ID = @BookingID and status =0)) return;

	DELETE FROM MovedMovieBookings WHERE NewBookingID = @BookingID;
	Update MovieBookings SET Status = 3 WHERE ID = @BookingID;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateDiscount] (@DiscountID int,@From date,@To date,@DiscountPercentage float,@Description nvarchar(max))

AS

BEGIN 
	
UPDATE [dbo].[Discounts]
   SET
[From] = @From
,[To] = @To
,[DiscountPercentage] = @DiscountPercentage
,[Description] = @Description
		WHERE [DiscountID] = @DiscountID;
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateGenraBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateGenraBasedDiscount] (@From Date , @To Date , @DiscountPercentage float , @Description nvarchar(max),@id int,@GenraID smallint)

AS

BEGIN 

begin Transaction 
Begin Try
Declare @DiscountID int;
SElECT @DiscountID = DiscountID From GenraBasedDiscount Where id = @id;
EXEC SP_UpdateDiscount @DiscountID , @From,@To,@DiscountPercentage,@Description;
	
UPDATE [dbo].[GenraBasedDiscount]
   SET [DiscountID] = @DiscountID
,[GenraID] = @GenraID

		WHERE [id] = @id;
Commit;
End Try

Begin Catch
	RollBack Transaction;
	Throw;
End Catch
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateMovieBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateMovieBasedDiscount] (@DiscountID int,@From Date , @To Date , @DiscountPercentage float , @Description nvarchar(max),@id int,@MovieID bigint)

AS

BEGIN 
	

	
begin Transaction 
Begin Try

EXEC SP_UpdateDiscount @DiscountID , @From,@To,@DiscountPercentage,@Description;
	
UPDATE [dbo].[MovieBasedDiscount]
   SET [DiscountID] = @DiscountID
,[MovieID] = @MovieID

		WHERE [id] = @id;
Commit;
End Try

Begin Catch
	RollBack Transaction;
	Throw;
End Catch
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateMovieShowTime]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateMovieShowTime] (@id bigint,@MovieID bigint,@Start datetime,@End datetime,@TicketPrice float)

AS

BEGIN 

if(dbo.IsMovieStartAndEndTimesValid(@MovieID , @Start,@End)= 0) return;
	
UPDATE [dbo].[ShowTimes]
   SET [MovieID] = @MovieID
,[Start] = @Start
,[End] = @End
,[TicketPrice] = @TicketPrice

		WHERE [id] = @id;
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSeatAvailability]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create procedure [dbo].[SP_UpdateSeatAvailability] (@SeatID smallint,@IsLocked tinyint)

AS

BEGIN 
	
UPDATE [dbo].[Seats]
Set
[IsLocked] = @IsLocked

		WHERE [SeatID] = @SeatID;
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSeatType]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateSeatType] (@id tinyint,@AdditionalCost tinyint)

AS

BEGIN 
	
UPDATE [dbo].[SeatTypes]
   SET [AdditionalCost] = @AdditionalCost

		WHERE [id] = @id;
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSeatTypeForSeat]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateSeatTypeForSeat] (@SeatID smallint,@SeatType tinyint)

AS

BEGIN 
	
UPDATE [dbo].[Seats]
Set
[SeatType] = @SeatType

		WHERE [SeatID] = @SeatID;
END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateShowTimeBasedDiscount]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateShowTimeBasedDiscount] (@From Date , @To Date , @DiscountPercentage float , @Description nvarchar(max),@id int,@TimeFrom time,@TimeTo time)

AS

BEGIN 

begin Transaction 
Begin Try


Declare @DiscountID int;
SElECT @DiscountID = DiscountID From ShowTimeBasedDiscount Where id = @id;
EXEC SP_UpdateDiscount @DiscountID , @From,@To,@DiscountPercentage,@Description;
	
UPDATE [dbo].[ShowTimeBasedDiscount]
   SET [DiscountID] = @DiscountID
,[TimeFrom] = @TimeFrom
,[TimeTo] = @TimeTo

		WHERE [id] = @id;
Commit;
End Try

Begin Catch
	RollBack Transaction;
	Throw;
End Catch
	

END 
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateUser]    Script Date: 5/30/2026 7:24:29 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[SP_UpdateUser] (@UserID smallint,@UserName varchar(max),@RoleID smallint,@Email varchar(max),@IsActive bit)

AS

BEGIN 
	
UPDATE [dbo].[Users]
   SET [UserName] = @UserName
,[RoleID] = @RoleID
,[Email] = @Email
,[IsActive] = @IsActive

		WHERE [UserID] = @UserID;
END 
GO
