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
	OBJECT_ID(N'[pur].[uspGetFacTypesEntDaysDue]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetFacTypesEntDaysDue]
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
			PayTypeName=case when a.PayTypeName='' then 'SIN CLASIFICAR' else a.PayTypeName end,
			a.PayMethName,a.DaysDue
			From [pur].[vFacComPayTypeMethDays] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysDue=z.DaysDue and a.PayMethID=z.PayMethID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.PayMethName,a.DaysDue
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
			PayTypeName=case when a.PayTypeName='' then 'SIN CLASIFICAR' else a.PayTypeName end,
			a.DaysDue
			From [pur].[vFacComPayTypeDays] a
			Left Outer Join [pur].[vSuppliersBase] z On a.PayTypeID=z.PayTypeID
				and a.DaysDue=z.DaysDue
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.IdStr,a.Name,
				a.PayTypeName,a.DaysDue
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

Create Procedure [pur].[uspGetFacTypesEntDaysDue]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DaysDue,a.Name,Items=count(z.SupplierID)
			From [pur].[vFacComDaysDue] a
			Left Outer Join [pur].[vSuppliersBase] z On a.DaysDue=z.DaysDue
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.DaysDue,a.Name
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

