IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetProductsDrg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetProductsDrg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetProductsDrg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetProductsDrg]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnGetProductsDrg]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnGetProductsDrg]
GO

Create Or Alter Function [pro].[ufnGetProductsDrg]
	(
		@DrugID int,@Power varchar(20),
		@MunitID int,@DosageID int,
		@LaboratoryID int
	)
Returns Table
As
Return
	(
	Select a.ProductID,a.Name,a.Detail,a.Active,a.Units,
		a.Gtin,a.BarCode,a.Troquel,a.Certificate,
		a.LaboratoryID,LaboratoryName=ISNULL(b.Name,''),
		a.CTempID,CTempName=ISNULL(f.Name,''),a.CTempNote,
		a.CTypeID,CTypeName=ISNULL(g.Name,''),
		a.STypeID,STypeName=ISNULL(h.Name,''),
		a.SNTInf,a.Labelled,a.Serialized,a.TempLack,
		a.Fragile,a.HTypeID,a.Power,
		a.DrugID,DrugName=ISNULL(z.Name,''),
		a.DosageID,DosageName=ISNULL(y.Name,''),
		DosageUnit=case when isnull(y.singular,'')='' then isnull(y.name,'') else y.singular end,
		a.MUnitID,MUnitName=ISNULL(x.Name,'')
	From [pro].[Products] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [pro].[ConservationTemps] f On a.CTempID=f.CTempID
	Left Outer Join [alf].[ControlTypes] g On a.CTypeID=g.CTypeID
	Left Outer Join [alf].[SaleTypes] h On a.STypeID=h.STypeID
	Left Outer Join [alf].[Drugs] z On a.DrugID=z.DrugID
	Left Outer Join [alf].[DosageForms] y On a.DosageID=y.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] x On a.MUnitID=x.MUnitID
	Where a.DrugID=@DrugID 
		and (a.DosageID=@DosageID or @DosageID=0)
		and (a.MUnitID=@MUnitID or @MUnitID=0)
		and (rtrim(a.Power)=rtrim(@Power) or @Power='')
		and (a.LaboratoryID=@LaboratoryID or @LaboratoryID=0)
		and a.Enabled=1 
		--and a.Active=1
	)
GO

Create Or Alter Procedure [sal].[uspGetProductsDrg]
	(
		@CustomerID int,@FacTypeID int,@DesID int,
		@DrugID int,@Power varchar(20),
		@MunitID int,@DosageID int,@LaboratoryID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select * From [pro].[ufnGetProductsDrg](@DrugID,@Power,@MunitID,@DosageID,@LaboratoryID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [pur].[uspGetProductsDrg]
	(
		@SupplierID int,@FacTypeID int,@DesID int,
		@DrugID int,@Power varchar(20),
		@MunitID int,@DosageID int,@LaboratoryID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select * From [pro].[ufnGetProductsDrg](@DrugID,@Power,@MunitID,@DosageID,@LaboratoryID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
