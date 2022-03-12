IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockExpsPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockExpsPro]
GO
Create Or Alter Procedure [sto].[uspRepStockExpsPro]
(
	@ExpIni char(4),@ExpEnd char(4),
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=d.Name,
			a.WarehID,WarehName=e.Name,WareHOrd=e.OrdNum,
			a.ProductID,ProductName=b.Name,Detail=b.Detail,
			c.Batch,c.ExpDate,Units=SUM(a.Quantity),
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			b.CTempID,CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where c.ExpDate>=@ExpIni and c.ExpDate<=@ExpEnd
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.WarehID,a.ProductID,
			b.Name,b.Detail,b.CTempID,c.Batch,c.ExpDate,d.Name,e.Name,e.OrdNum,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockExpsSer]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockExpsSer]
GO
Create Or Alter Procedure [sto].[uspRepStockExpsSer]
(
	@ExpIni char(4),@ExpEnd char(4),
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,@ProductID int,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=d.Name,
			a.WarehID,WarehName=e.Name,WareHOrd=e.OrdNum,
			a.ProductID,ProductName=b.Name,Detail=b.Detail,
			c.Batch,c.ExpDate,a.TraceCode,a.LabelCode,Units=a.UnitItem,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			b.CTempID,CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [pro].[ProdSerials] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where a.Active=1
			and c.ExpDate>=@ExpIni and c.ExpDate<=@ExpEnd
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

