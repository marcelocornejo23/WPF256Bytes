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

--REVISAR CLIENTES DE REMITOS
Select a.DocPto,a.DocNum,
		b.CustomerID,b.CustInvID,b.CustPayID
		From [256DRO].[sal].[DispatchNotes] a
		Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocPto=b.SucNo
			and a.DocNum=b.DocNo
		Where a.CustomerID<>b.CustomerID
GO

Update [256DRO].[sal].[DispatchNotes]
	Set CustomerID=z.CustomerID,CustInvID=z.CustInvID,CustPayID=z.CustPayID
	From [256DRO].[sal].[DispatchNotes] y,
	(Select a.DocPto,a.DocNum,
		b.CustomerID,b.CustInvID,b.CustPayID
		From [256DRO].[sal].[DispatchNotes] a
		Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocPto=b.SucNo
			and a.DocNum=b.DocNo
		Where a.CustomerID<>b.CustomerID) z
	Where y.DocPto=z.DocPto and y.DocNum=z.DocNum
GO


Select *
From [ERPBosch].[Sales].[Orders] a
Left Outer Join [256DRO].[sal].[Orders] b On a.DocID=b.DocID
Where b.DocID is null
Select *
From [ERPBosch].[Sales].[Remits] a
Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.SucNo=b.DocPto and a.DocNo=b.DocNum
Where b.DocID is null
Select *
From [ERPBosch].[Sales].[Remits] a
Left Outer Join [256DRO].[sal].[DispatchNotes] b On a.SucNo=b.DocPto and a.DocNo=b.DocNum
Where a.JobID<>b.WorkID
Select count(WorkID) From [256DRO].[sal].[WorkOrders]	--52297 
Select count(a.JobID)	--99594/47297
From [ERPBosch].[sales].[JobOrders] a
Left Outer Join [256DRO].[sal].[WorkOrders] b On a.JobID=b.WorkID
Where b.WorkID is null
GO

Update [256DRO].[sal].[DispatchNotes]
	Set InvTypeID=z.InvTypeID,FacTypeID=z.FacTypeID,FacItemID=Z.FacItemID
	From [256DRO].[sal].[DispatchNotes] y,
	(Select a.DocID,b.InvTypeID,b.FacTypeID,b.FacItemID
		From [256DRO].[sal].[DispatchNotes] a
		Left Outer Join [256DRO].[sal].[vCustomersBase] b On a.CustomerID=b.Customerid
		Where a.InvTypeID<>b.InvTypeID) z
	Where y.DocID=z.DocID
GO

Set Identity_Insert [256DRO].[sal].[WorkOrders] On
Insert Into [256DRO].[sal].[WorkOrders]
	(WorkID,InvTypeID,FacTypeID,FacItemID,
		CustomerID,AgentID,CarrierID,
		PrepType,ColdType,Priority,
		PackID,ShipID,ShipDate,
		PrnNum,PrnUser,PrnDate,PreUser,PreDate,
		UpdUser,UpdDate,CreUser,CreDate)
		Select a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
			a.CustomerID,a.AgentID,
			CarrierID=[256SRV].[erp].[ufnGetCarrierID](b.SCarrierID),
			b.PreType,b.ColType,b.Priority,
			b.SPackID,b.ShipID,c.UpdDate,
			b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
			b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
			From [ERPBosch].[Sales].[JobOrders] b 
			Left Outer Join (Select x.WorkID,x.InvTypeID,x.FacTypeID,x.FacItemID,x.CustomerID,x.AgentID,row_number()
				Over (Partition by x.WorkID Order by x.WorkID,x.InvTypeID,x.FacTypeID,x.FacItemID,x.CustomerID,x.AgentID,x.docnum) as rn
				From [256DRO].[sal].[DispatchNotes] x) a On b.JobID=a.WorkID and a.rn=1
			Left Outer Join [ERPBosch].[Logistics].[Shipments] c On b.ShipID=c.ShipID
			Left Outer Join [256DRO].[sal].[WorkOrders] z On b.JobID=z.WorkID
			Left Outer Join [256DRO].[log].[Packages] y On b.SPackID=y.PackID
			Where b.JobID>0 and z.WorkID is null 
				and a.WorkID is not null
				and y.packid is not null
			Group By a.WorkID,a.InvTypeID,a.FacTypeID,a.FacItemID,
				a.CustomerID,a.AgentID,b.SCarrierID,
				b.PreType,b.ColType,b.Priority,
				b.SPackID,b.ShipID,c.UpdDate,
				b.PrnID,b.PrnUser,b.PrnDate,b.PreUser,b.PreDate,
				b.UpdUser,b.UpdDate,b.ProUser,b.ProDate
Set Identity_Insert [256DRO].[sal].[WorkOrders] Off
GO

--INCIDENCIAS CON CAUSAS 161 y 3 SIN CAUSAS
Insert Into [256DRO].[sto].[IncomesManagement]
	(Ing,IngID,ProductID,BatchID,Controlled,CreUser,CreDate,DocCauseID,Note)
	Select Ing='IC',c.DocID,c.ProductID,c.BatchID,a.Control,a.ConUser,a.ConDate,
		DocCauseID=[256SRV].[erp].[ufnGetCauseID](b.CauseID),b.Note
		From [ERPBosch].[Purchasing].[ReceivingDetails] a
		Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
			and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
			and a.BatchID=c.BatchID
		Where b.State<>'A' and a.Control=1 and c.Controlled=0
			and a.QtyRem=c.QtyRem and a.QtyIng=c.QtyIng
GO
--INCIDENCIAS SOLO QTYREM>0 23
Insert Into [256DRO].[sto].[IncomesManagement]
	(Ing,IngID,ProductID,BatchID,Controlled,CreUser,CreDate,DocCauseID,Note)
	Select Ing='IC',c.DocID,c.ProductID,c.BatchID,Controlled=1,b.UpdUser,b.UpdDate,
		DocCauseID=[256SRV].[erp].[ufnGetCauseID](b.CauseID),b.Note
		From [ERPBosch].[Purchasing].[ReceivingDetails] a
		Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[pur].[ReceivingsDetail] c On b.DocNo=c.DocID
			and c.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
			and a.BatchID=c.BatchID
		Where b.State<>'A' and a.Control=0 and c.Controlled=0
			and a.QtyIng=0
GO

Declare @OrdWorkID int,@SalWorkID int,@WorWorkID int
Select Top 1 @OrdWorkID=WorkID From [256DRO].[sal].[Orders] Order By WorkID Desc
Select Top 1 @SalWorkID=WorkID From [256DRO].[sal].[DispatchNotes] Order By WorkID Desc
Select Top 1 @WorWorkID=WorkID From [256DRO].[sal].[WorkOrders] Order By WorkID Desc
Select @OrdWorkID,@SalWorkID,@WorWorkID
DBCC CHECKIDENT ('[256DRO].[sal].[WorkOrders]', RESEED, 110001)
GO

Update [256DRO].[snt].[Agents] Set Enabled=1,Active=1 Where AgentID In 
(Select a.AgentID From [256DRO].[sal].[Orders] a
	Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
	Where a.CreDate>'20220101' and (b.Active=0 or b.Enabled=0)
	Group By a.AgentID)
GO
Update [256DRO].[snt].[Agents] Set Enabled=1,Active=1 Where AgentID In 
(Select a.AgentID From [256DRO].[pur].[Receivings] a
	Left Outer Join [256DRO].[snt].[Agents] b On a.AgentID=b.AgentID
	Where a.CreDate>'20220101' and (b.Active=0 or b.Enabled=0)
	Group By a.AgentID)
GO

Update [256DRO].[pur].[Receivings] Set SupplierID=11102,SuppPayID=11102 Where SupplierID=484
Update [256DRO].[pur].[DevOrders] Set SupplierID=11102 Where SupplierID=484
GO

Insert Into [256DRO].[pur].[LaboratoriesSupp]
	(SupplierID,LaboratoryID,SuppPayID,Active)
	Select a.SupplierID,c.LaboratoryID,a.SuppPayID,Active=1
	From [256DRO].[pur].[Receivings] a
	Left Outer Join [256DRO].[pur].[ReceivingsDetail] b On a.DocID=b.DocID
	Left Outer Join [256DRO].[pro].[Products] c On b.ProductID=c.ProductID
	Left Outer Join [256DRO].[pur].[LaboratoriesSupp] d On a.SupplierID=d.SupplierID
		and c.LaboratoryID=d.LaboratoryID
	Where d.LaboratoryID is null 
	Group By a.SupplierID,c.LaboratoryID,a.SuppPayID
GO

Update [256DRO].[pro].[Products] Set Serialized=1,SNTInf=1
	From [256DRO].[pro].[Products] y,
	(Select b.ProductID From [ERPBosch].[products].[Products] a
		Left Outer Join [256DRO].[pro].[Products] b On b.ProductID=[256SRV].[erp].[ufnGetProductID](a.ProductID)
		Where a.InfAnmat=1 and b.SNTInf=0 and a.active=1) z
	Where y.ProductID=z.ProductID
GO
