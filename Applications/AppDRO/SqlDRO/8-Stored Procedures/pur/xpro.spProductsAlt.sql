IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetProductsAlt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetProductsAlt]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetProductsAlt]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetProductsAlt]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnGetProductsAlt]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnGetProductsAlt]
GO

Create Or Alter Function [pro].[ufnGetProductsAlt]
	(
		@ProductID int
	)
Returns Table
As
Return
	(
	Select a.ProductID,a.Name,a.Detail,a.Units,
		a.Gtin,a.BarCode,a.Troquel,a.Certificate,
		a.LaboratoryID,LaboratoryName=ISNULL(b.Name,''),
		a.CTempID,CTempName=ISNULL(f.Name,''),a.CTempNote,
		a.CTypeID,CTypeName=ISNULL(g.Name,''),
		a.STypeID,STypeName=ISNULL(h.Name,''),
		a.SNTInf,a.Labelled,a.Serialized,a.TempLack,a.Fragile,a.HTypeID
	From [pro].[Products] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pro].[ConservationTemps] f On a.CTempID=f.CTempID
	Left Outer Join [alf].[ControlTypes] g On a.CTypeID=g.CTypeID
	Left Outer Join [alf].[SaleTypes] h On a.STypeID=h.STypeID
	Left Outer Join [pro].[Products] z On z.ProductID=@ProductID
	Where a.DrugID=z.DrugID and a.DosageID=z.DosageID
		and a.MUnitID=z.MUnitID and rtrim(a.Power)=rtrim(z.Power)
		and a.ProductID<>@ProductID
		and a.Enabled=1 
		--and a.Active=1
	)
GO

Create Or Alter Procedure [sal].[uspGetProductsAlt]
	(
		@CustomerID int,@FacTypeID int,@DesID int,
		@ProductID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select * From [pro].[ufnGetProductsAlt](@ProductID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pur].[uspGetProductsAlt]
	(
		@SupplierID int,@FacTypeID int,@DesID int,
		@ProductID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select * From [pro].[ufnGetProductsAlt](@ProductID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
