IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntAccounting]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayTypeMethDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayTypeMethDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayTypeDays]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayTypeDays]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntPayMeths]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntPayMeths]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetFacTypesEntDaysExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntDaysExp]
GO

Create Procedure [pur].[uspGetFacTypesEntAccounting]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.FacAccID,
			Name=b.AccAcrName,
			Items=count(a.EntityID),
			b.AccAcrID,b.AccAcrName,b.AccDeuID,b.AccDeuName
			From [pur].[FacTypesEnt] a
			Left Outer Join [pur].[vFacAccounting] b On a.FacAccID=b.FacAccID
			Left Outer Join [pur].[vSuppliers] z On a.EntityID=z.SupplierID
			Where case 
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.FacAccID,b.AccDeuID,b.AccDeuName,
				b.AccAcrID,b.AccAcrName,b.GciaTypeID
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

Create Procedure [pur].[uspGetFacTypesEntPayTypeMethDays]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IdStr,a.Name,Items=count(z.SupplierID),
			a.PayTypeName,a.PayMethName,a.DaysExp
			From [pur].[vFacComPayTypeMethDays] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp and a.PayMethID=z.PayMethID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.PayMethName,a.DaysExp
			Having count(z.SupplierID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayTypeDays]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IdStr,a.Name,Items=count(z.SupplierID),
			a.PayTypeName,a.DaysExp
			From [pur].[vFacComPayTypeDays] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysExp=z.DaysExp
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.DaysExp
			Having count(z.SupplierID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayTypes]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PayTypeID,a.Name,Items=count(z.SupplierID)
			From [pur].[vFacComPayTypes] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayTypeID=z.PayTypeID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayTypeID,a.Name
			Having count(z.SupplierID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [pur].[uspGetFacTypesEntPayMeths]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PayMethID,a.Name,Items=count(z.SupplierID)
			From [pur].[vFacComPayMeths] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayMethID=z.PayTypeID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PayMethID,a.Name
			Having count(z.SupplierID)>0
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
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DaysExp,a.Name,Items=count(z.SupplierID)
			From [pur].[vFacComDaysExp] a
			Left Outer Join [pur].[vSuppliersBase] z On a.DaysExp=z.DaysExp
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.DaysExp,a.Name
			Having count(z.SupplierID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

