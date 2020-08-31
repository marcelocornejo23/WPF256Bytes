IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetProdExpDisp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetProdExpDisp]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductsInf]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductsInf]
IF EXISTS(SELECT 1 from sys.views where name='vProductsInf' and type='v')
	DROP VIEW [pro].[vProductsInf]
GO

Create Or Alter View [pro].[vProductsInf]
As
	Select a.ProductID,a.Name,a.Detail,a.Active,a.Enabled,
		a.Gtin,a.BarCode,a.Troquel,a.Certificate,
		a.LaboratoryID,LaboratoryName=ISNULL(b.Name,''),
		a.DrugID,DrugName=ISNULL(c.Name,''),
		a.DosageID,DosageName=ISNULL(d.Name,''),
		DosageUnit=case when isnull(d.singular,'')='' then isnull(d.name,'') else d.singular end,
		a.MUnitID,MUnitName=ISNULL(e.Name,''),a.Power,
		a.Units,a.UTypeID,UTypeName=ISNULL(i.Name,''),
		a.CTempID,CTempName=ISNULL(f.Name,''),a.CTempNote,
		a.CTypeID,CTypeName=ISNULL(g.Name,''),
		a.STypeID,STypeName=ISNULL(h.Name,''),
		a.SNTInf,a.Labelled,a.Serialized,a.TempLack,a.Fragile,a.HTypeID,z.PDrugID
	From [pro].[Products] a
	Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
	Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
	Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
	Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
	Left Outer Join [pro].[ConservationTemps] f On a.CTempID=f.CTempID
	Left Outer Join [alf].[ControlTypes] g On a.CTypeID=g.CTypeID
	Left Outer Join [alf].[SaleTypes] h On a.STypeID=h.STypeID
	Left Outer Join [alf].[UnitTypes] i On a.UTypeID=i.UTypeID
	Left Outer Join [alf].[ProductDrugs] z On a.DrugID=z.DrugID
		and a.Power=z.Power and a.MUnitID=z.MUnitID
		and a.DosageID=z.DosageID and a.AMethID=z.AMethID
GO


Create Or Alter Procedure [pro].[uspGetProductsInf]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--exec [pro].[uspGetProductsInf] '671',0,'marcelo'
--exec [pro].[uspGetProductsInf] '7793742009594',0,'marcelo'
--exec [pro].[uspGetProductsInf] '07790375000578',0,'marcelo'
--exec [pro].[uspGetProductsInf] 'L',0,'marcelo'
--exec [pro].[uspGetProductsInf] '644068',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
				Select * From [pro].[vProductsInf]
				Where (@SearchText='' 
					OR Substring(Name,1,len(@SearchText))=@SearchText)
					and Enabled=1
		Else
			Begin
				If Len(@SearchText)<6
						Select * From [pro].[vProductsInf]
						Where Convert(int,@SearchText)=ProductID
							and Enabled=1
				Else
						Select * From [pro].[vProductsInf]
						Where ((Len(@SearchText)<9 and Substring(Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and BarCode=@SearchText)
							or (Len(@SearchText)=14 and Gtin=@SearchText))
							and Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sto].[uspGetProdExpDisp]
	(
		@StockID int,@ProductID int,
		@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select StockID,ProductID,ExpDate,QtyDisp
			From [sto].[ProdExpBatchs]
			Where StockID=@StockID and ProductID=@ProductID
				and QtyDisp>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

