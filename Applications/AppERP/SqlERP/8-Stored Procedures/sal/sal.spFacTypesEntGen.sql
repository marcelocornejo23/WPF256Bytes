IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntCommercials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntCommercials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypeDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypeDaysExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayType]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayType]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayMeth]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayMeth]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntDaysExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntFDiscount]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntFDiscount]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntCommissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntCommissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntAccounting]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPriceList]
GO

Create Procedure [sal].[uspGetFacTypesEntCommercials]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI,
			PayTypeName,PayMethName,DaysExp,FDiscount
			From [sal].[vFacTypesEntCommercials]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPayTypeDaysExp]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI,
			PayTypeName,DaysExp
			From [sal].[vFacTypesEntPayTypeDaysExp]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPayType]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayTypeID,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntPayType]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPayMeth]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayMethID,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntPayMeth]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntDaysExp]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DaysExp,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntDaysExp]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntAccounting]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntAccounting]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntFDiscount]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntFDiscount]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntCommissions]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI
			From [sal].[vFacTypesEntCommissions]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

