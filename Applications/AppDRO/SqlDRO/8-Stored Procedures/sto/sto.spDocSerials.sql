IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsSerialsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsSerialsDetail]
GO

Create Or Alter Procedure [sto].[uspGetDocsIngSerialsDetail]
(
	@Doc char(2),@DocID int,@UserLog varchar(20)
)
As
--'IC','IN','ID'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.ProductID,c.ProductName,c.Detail,c.Active,
			a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			Quantity=case when a.Quantity<0 then a.Quantity*-1 
				else a.Quantity end,a.SNTInf,a.TransNum,
			a.PackID,PackCode=isnull(d.LabelCode,'')
			From [sto].[Transactions] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocTyp=@Doc and a.DocTypID=@DocID and a.SerialID>0
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspGetDocsRecSerialsDetail]
(
	@Doc char(2),@DocID int,@UserLog varchar(20)
)
As
--'RC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.ProductID,c.ProductName,c.Detail,c.Active,
			a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			Quantity=case when a.Quantity<0 then a.Quantity*-1 
				else a.Quantity end,a.SNTInf,a.TransNum,
			a.PackID,PackCode=isnull(d.LabelCode,'')
			From [pur].[DispatchNotes] x
			Left Outer Join [pur].[Receivings] y On x.SupplierID=y.SupplierID
			and x.DocLet=y.RemLet and x.DocPto=y.RemPto and x.DocNum=y.RemNum
				Left Outer Join [pur].[ReceivingsDetail] z On y.DocID=z.DocID
			Left Outer Join [sto].[Transactions] a On a.DocTyp='IC'
				and a.DocTypID=z.DocID and z.ProductID=a.ProductID
				and a.BatchID=z.BatchID
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where x.DocID=@DocID and a.SerialID>0
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspGetDocsFacSerialsDetail]
(
	@Doc char(2),@DocID int,@UserLog varchar(20)
)
As
--'FC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.ProductID,c.ProductName,c.Detail,c.Active,
			a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			Quantity=case when a.Quantity<0 then a.Quantity*-1 
				else a.Quantity end,a.SNTInf,a.TransNum,
			a.PackID,PackCode=isnull(d.LabelCode,'')
			From [pur].[Invoices] x
			Left Outer Join [pur].[Receivings] y On x.SupplierID=y.SupplierID
			and x.DocLet=y.InvLet and x.DocPto=y.InvPto and x.DocNum=y.InvNum
				Left Outer Join [pur].[ReceivingsDetail] z On y.DocID=z.DocID
			Left Outer Join [sto].[Transactions] a On a.DocTyp='IC'
				and a.DocTypID=z.DocID and z.ProductID=a.ProductID
				and a.BatchID=z.BatchID
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where x.Doc='FC' and x.DocID=@DocID and a.SerialID>0
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspGetDocsSerSerialsDetail]
(
	@Doc char(2),@DocID int,@UserLog varchar(20)
)
As
--'OS'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.ProductID,c.ProductName,c.Detail,c.Active,
			a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			Quantity=case when a.Quantity<0 then a.Quantity*-1 
				else a.Quantity end,a.SNTInf,a.TransNum,
			a.PackID,PackCode=isnull(d.LabelCode,''),
			Transactions=(Select Count(SerialID) From [sto].[Transactions] 
				Where SerialID=a.SerialID and UpdDate>a.UpdDate)
			From [sto].[Transactions] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocTyp=@Doc and a.DocTypID=@DocID and a.SerialID>0
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspGetDocsVarSerialsDetail]
(
	@Doc char(2),@DocID int,@UserLog varchar(20)
)
As
--'RV','FV','DE','PE','AP',AN','TR','OT','OD'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WarehID,WarehName=isnull(b.Name,''),
			a.ProductID,c.ProductName,c.Detail,c.Active,
			a.BatchID,Batch=c.BatchName,c.VtoDate,c.Gtin,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			Quantity=case when a.Quantity<0 then a.Quantity*-1 
				else a.Quantity end,a.SNTInf,a.TransNum,
			a.PackID,PackCode=isnull(d.LabelCode,'')
			From [sto].[Transactions] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [pro].[ProdPacks] d On a.PackID=d.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.Doc=@Doc and a.DocID=@DocID and a.SerialID<>0
				and case when a.Doc in ('AN','TR','OT','OD') and a.Quantity<0 
				then 0 else 1 end=1
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
