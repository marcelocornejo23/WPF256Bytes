IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypeMethDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypeMethDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypeDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypeDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPriceList]
GO

Create Procedure [sal].[uspGetFacTypesEntPayTypeMethDays]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IdStr,a.Name,Items=count(z.CustomerID),
			PayTypeName=case when a.PayTypeName='' then 'SIN CLASIFICAR' else a.PayTypeName end,
			a.PayMethName,a.DaysExp,a.FDiscount,a.PListID
			From [sal].[vFacComPayTypeMethDays] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp and a.PayMethID=z.PayMethID
				and a.FDiscount=z.FDiscount and a.PListID=z.PListID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.PayMethName,a.DaysExp,a.FDiscount,a.PListID
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPayTypeDays]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IdStr,a.Name,Items=count(z.CustomerID),
			PayTypeName=case when a.PayTypeName='' then 'SIN CLASIFICAR' else a.PayTypeName end,
			a.DaysExp,a.FDiscount
			From [sal].[vFacComPayTypeDays] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp and a.FDiscount=z.FDiscount
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.DaysExp,a.FDiscount
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspGetFacTypesEntPriceList]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PListID,a.Name,Items=count(z.CustomerID)
			From [sal].[PriceList] a
			Left Outer Join [sal].[vCustomersBase] z On a.PListID=z.PListID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PListID,a.Name
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
