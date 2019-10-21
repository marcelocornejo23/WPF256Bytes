IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntCommissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntCommissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntAccounting]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypeMethDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypeMethDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypeDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypeDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntPayMeths]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntPayMeths]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntDaysExp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypesEntFDiscount]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypesEntFDiscount]
GO

Create Procedure [sal].[uspGetFacTypesEntCommissions]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.SPersonID,a.Name,Items=count(z.CustomerID)
			From [sal].[SalesPersons] a
			Left Outer Join [sal].[vCustomersBase] z On a.SPersonID=z.SPersonID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.SPersonID,a.Name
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

Create Procedure [sal].[uspGetFacTypesEntAccounting]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.FacAccID,
			Name=case when rtrim(b.AccAcrName)<>'' then b.AccAcrName else z.AccAcrName end,
			Items=count(a.EntityID),
			AccAcrID=case when rtrim(b.AccAcrID)<>'' then b.AccAcrID else z.AccAcrID end,
			AccAcrName=case when rtrim(b.AccAcrName)<>'' then b.AccAcrName else z.AccAcrName end,
			b.AccDeuID,b.AccDeuName
			From [sal].[FacTypesEnt] a
			Left Outer Join [sal].[vFacAccounting] b On a.FacAccID=b.FacAccID
			Left Outer Join [sal].[vCustomers] z On a.EntityID=z.CustomerID
			Where case 
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.FacAccID,b.AccDeuID,b.AccDeuName,
				b.AccAcrID,b.AccAcrName,z.AccAcrID,z.AccAcrName
			Having count(a.EntityID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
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
			a.PayMethName,a.DaysExp
			From [sal].[vFacComPayTypeMethDays] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp and a.PayMethID=z.PayMethID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.PayMethName,a.DaysExp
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
			a.DaysExp
			From [sal].[vFacComPayTypeDays] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.DaysExp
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

Create Procedure [sal].[uspGetFacTypesEntPayTypes]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PayTypeID,a.Name,Items=count(z.CustomerID)
			From [sal].[vFacComPayTypes] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayTypeID=z.PayTypeID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayTypeID,a.Name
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

Create Procedure [sal].[uspGetFacTypesEntPayMeths]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PayMethID,a.Name,Items=count(z.CustomerID)
			From [sal].[vFacComPayMeths] a
			Left Outer Join [sal].[vCustomersBase] z On a.PayMethID=z.PayTypeID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayMethID,a.Name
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

Create Procedure [sal].[uspGetFacTypesEntDaysExp]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DaysExp,a.Name,Items=count(z.CustomerID)
			From [sal].[vFacComDaysExp] a
			Left Outer Join [sal].[vCustomersBase] z On a.DaysExp=z.DaysExp
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.DaysExp,a.Name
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

Create Procedure [sal].[uspGetFacTypesEntFDiscount]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IdInt,a.Name,Items=count(z.CustomerID)
			From [sal].[vFacComFDiscount] a
			Left Outer Join [sal].[vCustomersBase] z On a.FDiscount=z.FDiscount
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdInt,a.Name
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
