Use [256DRO]
GO

IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Batchs_Product]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Batchs]'))
	ALTER TABLE [pro].[Batchs] DROP CONSTRAINT [CK_pro.Batchs_Product]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkBatchsProduct]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
	DROP FUNCTION  [pro].[ufnChkBatchsProduct]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_ProdFoxID' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_ProdFoxID] ON [pro].[Products]
CREATE NONCLUSTERED INDEX [IN_pro.Products_ProdFoxID]
	ON [pro].[Products] ([ProdFoxID])
GO

Use [256SRV]
GO
Exec [sto].[uspUpdFromErpInventories] 'MC'

Exec [pur].[uspUpdFromErpReceivings] 'MC'

Exec [pur].[uspUpdFromErpIncomesControl] 'MC'

Exec [pro].[uspUpdFromErpProdSerials] 'MC'

Exec [pur].[uspUpdFromErpPurDevOrders] 'MC'

Exec [pur].[uspUpdFromErpPurDevolutions] 'MC'

Exec [sto].[uspUpdFromErpStoAdjustmentsNeg] 'MC'

Exec [sto].[uspUpdFromErpStoAdjustmentsPos] 'MC'

Exec [sto].[uspUpdFromErpStoDesOrders] 'MC'

Exec [sto].[uspUpdFromErpStoDestructions] 'MC'

Exec [sto].[uspUpdFromErpStoTransfers] 'MC'

Exec [sto].[uspUpdFromErpStoLosses] 'MC'

Exec [sal].[uspUpdFromErpOrders] 'MC'

Exec [sal].[uspUpdFromErpWorkOrders] 'MC'

Exec [sal].[uspUpdFromErpDispatchNotes] 'MC'

Exec [sal].[uspUpdFromErpInvoices] 'MC'

Exec [sal].[uspUpdFromErpDispatchInvoices] 'MC'

Exec [sal].[uspUpdFromErpDevOrders] 'MC'

Exec [sal].[uspUpdFromErpDevReceivings] 'MC'

Exec [sal].[uspUpdFromErpDevolutions] 'MC'
GO

Update [256DRO].[sal].[DispatchNotes]
	Set DocTypeID=99
	From [256DRO].[sal].[DispatchNotes] y,
	(Select b.DocID
		From [ERPBosch].[Sales].[Remits] a
		Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.SucNo=b.DocPto
			and a.DocNo=b.DocNum
		Where a.InvType=255) z
	Where y.DocID=z.DocID
GO


--SE BUSCAN LOTES REPETIDOS
Use [256DRO]
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_pro.Products_ProdFoxID' 
    AND object_id = OBJECT_ID('[pro].[Products]'))
	DROP INDEX [IN_pro.Products_ProdFoxID] ON [pro].[Products]
GO


Select a.ProductID,a.Batch,a.VtoDate,a.ExpDate,a.GTin,a.BarCode,a.Troquel,a.CreDate,a.Active,a.BatchID,
row_number() over(partition by a.ProductID,a.Batch Order By a.CreDate) as rn
From [pro].[Batchs] a
Left Outer Join (Select productid,batch
From [pro].[Batchs]
--Where Active=1
Group By productid,batch
Having count(productid)>1) b On a.productid=b.productid and a.batch=b.batch
Where b.ProductID is not null


Update [pro].[Batchs] Set Active=0 Where BatchID In (
Select z.BatchID
From (
Select a.BatchID,a.ProductID,a.Batch,a.VtoDate,a.ExpDate,a.GTin,a.BarCode,a.Troquel,a.CreDate,
row_number() over(partition by a.ProductID,a.Batch Order By a.CreDate) as rn
From [pro].[Batchs] a
Left Outer Join (Select productid,batch
From [pro].[Batchs]
Group By productid,batch
Having count(productid)>1) b On a.productid=b.productid and a.batch=b.batch
Where b.ProductID is not null) z
Where z.rn=1)
GO



Create Or Alter Function [pro].[ufnChkBatchsProduct]
	(@Batch varchar(20),@Active bit,@ProductID int,@BatchID int)
Returns varchar(20)
AS
Begin
	Declare @RetVal varchar(20)
	Set @RetVal=(Select Top 1 Batch From [pro].[Batchs]
		Where Batch=@Batch and Active=@Active and ProductID=@ProductID
			and BatchID<>@BatchID)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Batchs]
	With NoCheck Add Constraint [CK_pro.Batchs_Product]
	Check ([Batch]<>[pro].[ufnChkBatchsProduct]([Batch],[Active],[ProductID],[BatchID]))
GO
ALTER TABLE [pro].[Batchs] CHECK CONSTRAINT [CK_pro.Batchs_Product]
GO


Alter Table pro.Batchs
Add  CONSTRAINT [UQ_pro.Batchs] UNIQUE NONCLUSTERED 
([ProductID] ASC,[Batch] ASC,[ExpDate] ASC, [Active] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
GO


Select ProductID,Batch,VtoDate,Count(BatchID) 
From pro.Batchs
Group By ProductID,Batch,VtoDate
Having Count(BatchID)>1

Select * From pro.Batchs
Where Batch in (Select batch
From pro.Batchs
Group By ProductID,Batch,VtoDate
Having Count(BatchID)>1)
order by batch
