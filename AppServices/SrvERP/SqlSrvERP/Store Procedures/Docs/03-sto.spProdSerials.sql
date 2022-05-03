Create or Alter Procedure [pro].[uspUpdFromErpProdSerials]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Declare @WStoManID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
			Declare @WStoSntID tinyint=(Select WarehID From [256DRO].[sto].[Warehouses] Where ColName='WStoSnt') -- SNT PENDIENTE
			Set Identity_Insert [256DRO].[pro].[ProdSerials] On
			Insert Into [256DRO].[pro].[ProdSerials]
				(SerialID,Active,ProductID,BatchID,StockID,WarehID,Doc,IngID,
					SerieLength,TraceCode,LabelCode,PackID,SNTInf,CreUser,CreDate)
				Select a.ItemID,a.Active,ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.StockID,
					WarehID=case when c.SNTInf=1 then @WStoSntID else @WStoManID end,
					b.Doc,b.IngID,SerieLength=len(rtrim(substring(a.TraceCode,19,len(a.TraceCode)-18))),
					a.TraceCode,case when a.LabelCode='' then a.TraceCode else a.LabelCode end,a.PackID,
					SNTInf=a.Anmat,CreUser=a.printuser,
					CreDate=case when w.upddate<a.printdate then dateadd(ss,-2,w.upddate) else a.printdate end
					From [ERPBosch].[Products].[ProdItems] a
					Left Outer Join [256SRV].[pro].[vProdItemsIng] b On a.ItemID=b.ItemID
					Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.IngID=c.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=c.ProductID 
						and a.BatchID=c.BatchID
					Left Outer Join (Select a.ItemID,a.UpdDate,row_number()
						over (partition by ItemID Order By a.ItemID,a.UpdDate) as rn
						From [ERPBosch].[Products].[StockItems] a) as w 
							On a.ItemID=w.ItemID
					Left Outer Join [256DRO].[pro].[ProdSerials] z On a.ItemID=z.SerialID
					Where b.Doc='IC' 
						and w.rn=1
						and z.SerialID is null
				Union
				Select a.ItemID,a.Active,[256SRV].[erp].[ufnGetProductID](a.ProductID),
					a.BatchID,a.StockID,
					WarehID=case when c.SNTInf=1 then @WStoSntID else @WStoManID end,
					b.Doc,b.IngID,SerieLength=len(rtrim(substring(a.TraceCode,19,len(a.TraceCode)-18))),
					a.TraceCode,case when a.LabelCode='' then a.TraceCode else a.LabelCode end,a.PackID,
					SNTInf=a.Anmat,CreUser=a.printuser,CreDate=a.printdate
					From [ERPBosch].[Products].[ProdItems] a
					Left Outer Join [256SRV].[pro].[vProdItemsIng] b On a.ItemID=b.ItemID
					Left Outer Join [256DRO].[sto].[InventoriesDetail] c On b.IngID=c.DocID
						and [256SRV].[erp].[ufnGetProductID](a.ProductID)=c.ProductID 
						and a.BatchID=c.BatchID
					Left Outer Join [256DRO].[pro].[ProdSerials] z On a.ItemID=z.SerialID
					Where b.Doc='IN' and z.SerialID is null
			Set Identity_Insert [256DRO].[pro].[ProdSerials] Off
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO




