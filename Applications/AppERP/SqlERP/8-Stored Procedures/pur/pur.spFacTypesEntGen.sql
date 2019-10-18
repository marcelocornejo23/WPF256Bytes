IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntCommercials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntCommercials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayTypeDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayTypeDaysExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayType]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayType]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayMeth]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayMeth]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntDaysExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntAccounting]
GO

Create Procedure [pur].[uspGetFacTypesEntCommercials]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI,
			PayTypeName,PayMethName,DaysExp
			From [pur].[vFacTypesEntCommercials]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayTypeDaysExp]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI
			From [pur].[vFacTypesEntPayTypeDaysExp]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayType]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayTypeID,Name,ItemsA,ItemsI
			From [pur].[vFacTypesEntPayType]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayMeth]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PayMethID,Name,ItemsA,ItemsI
			From [pur].[vFacTypesEntPayMeth]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntDaysExp]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select DaysExp,Name,ItemsA,ItemsI
			From [pur].[vFacTypesEntDaysExp]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntAccounting]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select FilterID,Name,ItemsA,ItemsI
			From [pur].[vFacTypesEntAccounting]
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
