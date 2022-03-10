IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgBat]
GO
Create Or Alter Procedure [sto].[uspRepStockValWgBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhBat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhBat]
GO
Create Or Alter Procedure [sto].[uspRepStockValWhBat]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WarehID,WarehName=isnull(e.Name,''),WarehOrd=e.OrdNum,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			BatchName=isnull(c.Batch,''),ExpDate=isnull(c.ExpDate,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.WarehID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.Batch,c.ExpDate,d.Name,e.Name,e.OrdNum,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgExp]
GO
Create Or Alter Procedure [sto].[uspRepStockValWgExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.ExpDate,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhExp]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhExp]
GO
Create Or Alter Procedure [sto].[uspRepStockValWhExp]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WarehID,WarehName=isnull(e.Name,''),WarehOrd=e.OrdNum,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			ExpDate=isnull(c.ExpDate,''),Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.WarehID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,c.ExpDate,d.Name,e.Name,e.OrdNum,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWgPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWgPro]
GO
Create Or Alter Procedure [sto].[uspRepStockValWgPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,d.Name,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspRepStockValWhPro]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspRepStockValWhPro]
GO
Create Or Alter Procedure [sto].[uspRepStockValWhPro]
(
	@Report tinyint,@Filter tinyint,
	@ProductID int,@BatchID int,
	@StockID tinyint,@WarehID tinyint,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@GroupID tinyint,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.StockID,StockName=isnull(d.Name,''),
			a.WarehID,WarehName=isnull(e.Name,''),WarehOrd=e.OrdNum,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Units=SUM(a.Quantity),
			DPrice=b.UPrice-round(b.UPrice*31.03/100,2),
			b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			LaboratoryName=isnull(f.Name,'SIN CLASIFICAR'),
			DrugName=isnull(g.Name,'SIN CLASIFICAR'),
			PTypeName=isnull(h.Name,'SIN CLASIFICAR'),
			CTempName=isnull(i.Name,'SIN CLASIFICAR')
		From [sto].[Transactions] a
		Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
		Left Outer Join [sto].[Stocks] d On a.StockID=d.StockID
		Left Outer Join [sto].[Warehouses] e On a.WarehID=e.WarehID
		Left Outer Join [alf].[Laboratories] f On b.LaboratoryID=f.LaboratoryID
		Left Outer Join [alf].[Drugs] g On b.DrugID=g.DrugID
		Left Outer Join [pro].[ProductTypes] h On b.PTypeID=h.PTypeID
		Left Outer Join [pro].[ConservationTemps] i On b.CTempID=i.CTempID
		Where ((a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)) or @Report>2)
			and (@StockID=0 or @StockID=a.StockID)
			and (@WarehID=0 or @WarehID=a.WarehID)
			and (@ProductID=0 or @ProductID=a.ProductID)
			and (@BatchID=0 or @BatchID=a.BatchID)
			and (@LaboratoryID=0 or @LaboratoryID=b.LaboratoryID or (@LaboratoryID=10000 and f.Name Is Null))
			and (@DrugID=0 or @DrugID=b.DrugID or (@DrugID=10000 and g.Name Is Null))
			and (@PTypeID=0 or @PTypeID=b.PTypeID or (@PTypeID=100 and h.Name Is Null))
			and (@CTempID=0 or @CTempID=b.CTempID or (@CTempID=100 and i.Name Is Null))
			and (@GroupID=0 or a.ProductID In (Select ProductID From [pro].[ufnGetProductGroups](@GroupID)))
		Group By a.StockID,a.WarehID,a.ProductID,b.PPrice,b.UPrice,b.LastCost,b.AverageCost,
			b.Name,b.Detail,d.Name,e.Name,e.OrdNum,f.Name,g.Name,h.Name,i.Name
		Having SUM(Quantity)>0 or @Filter=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
