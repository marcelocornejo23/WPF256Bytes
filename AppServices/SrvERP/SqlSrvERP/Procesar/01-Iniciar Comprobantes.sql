Use [256DRO]
GO

IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_Troquel]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_Troquel]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsTroquel]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsTroquel]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_BarCode]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_BarCode]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsBarCode]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsBarCode]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_Gtin]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_Gtin]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsGtin]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsGtin]
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_AlfaBetaID]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_AlfaBetaID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsAlfaBetaID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsAlfaBetaID]
 GO

Delete From pur.DevOrders
Delete From pur.Devolutions
Delete From pur.Receivings
Delete From sto.AdjustmentsNeg
Delete From sto.AdjustmentsPos
Delete From sto.Losses
Delete From sto.SerOrders
Delete From sto.Transfers
Delete From sto.DesOrders
Delete From sto.Destructions
Delete From sto.Inventories
Delete From sal.DispatchNotes Where FromERP=1
Delete From sal.Invoices Where FromERP=1
Delete From sal.DispatchNotesDetail
Delete From sal.InvoicesDetail
Delete From sal.WorkOrders
Delete From sal.Orders
Delete From sal.DevOrders
Delete From sal.DevReceivings
Delete From sal.Devolutions
Delete From sal.DevRejected
Delete From snt.TransacInf
Delete From snt.TransacErr
Delete From snt.TransacAnn
GO

Delete From sto.ProductBatchs
Delete From sto.ProdExpBatchs
Delete From sto.ProductStock
Delete From pro.ProdSerials
Delete From sto.Transactions
Delete From pro.Batchs
Delete From pro.Products Where AlfaBetaID=0
GO

Update pur.Invoices Set FacItemID=1
From pur.Invoices where FacItemID=0
GO
Update sal.Invoices Set FacItemID=1
From sal.Invoices where FacItemID=0
GO
Update pur.FacTypesEnt set FacItemID=1 
Where FacItemID=0
GO
Update sal.FacTypesEnt set FacItemID=1 
Where FacItemID=0
GO

Update [pro].[Products]
	Set Active=0,Serialized=0,Labelled=0
	From [pro].[Products]
GO
Update [pro].[Products]
	Set Active=1
	From [pro].[Products]
	Where ProductID In (Select a.ProductID
	From [ERPBosch].[Products].[ProductStock] a
	Left Outer Join [ERPBosch].[Products].[Products] b On a.Productid=b.ProductID
	Where b.Active=1)
GO
Update [pro].[Products]
	Set Serialized=1
	From [pro].[Products]
	Where ProductID In (Select ProductID
		From [ERPBosch].[Products].[ProdItems] Group By ProductID)
		Or SntInf=1
GO

 
Create Function [pro].[ufnChkProductsTroquel]
	(@Troquel char(7),@Active bit,@ProductID int)
Returns char(7)
AS
Begin
	Declare @RetVal char(7)
	Set @RetVal=(Select Top 1 Troquel From [pro].[Products]
		Where Troquel=@Troquel and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='99999999'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Troquel]
	Check (rtrim([Troquel])='' Or [Troquel]<>[pro].[ufnChkProductsTroquel]([Troquel],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Troquel]
GO

Create Function [pro].[ufnChkProductsBarCode]
	(@BarCode char(13),@Active bit,@ProductID int)
Returns char(13)
AS
Begin
	Declare @RetVal char(13)
	Set @RetVal=(Select Top 1 BarCode From [pro].[Products]
		Where BarCode=@BarCode and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_BarCode]
	Check ([BarCode]='' Or [BarCode]=space(13) Or 
		[BarCode]<>[pro].[ufnChkProductsBarCode]([BarCode],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_BarCode]
GO

Create Function [pro].[ufnChkProductsGtin]
	(@Gtin char(14),@Active bit,@ProductID int)
Returns char(14)
AS
Begin
	Declare @RetVal char(14)
	Set @RetVal=(Select Top 1 Gtin From [pro].[Products]
		Where Gtin=@Gtin and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Gtin]
	Check ([Gtin]='' Or [Gtin]=space(14) Or 
		[Gtin]<>[pro].[ufnChkProductsGtin]([Gtin],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Gtin]
GO

           
Create Function [pro].[ufnChkProductsAlfaBetaID]
	(@AlfaBetaID int,@Active bit,@ProductID int)
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 AlfaBetaID From [pro].[Products]
		Where AlfaBetaID=@AlfaBetaID and Active=1 and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal=99999999
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_AlfaBetaID]
	Check ([AlfaBetaID]=0 Or [AlfaBetaID]<>[pro].[ufnChkProductsAlfaBetaID]([AlfaBetaID],[Active],[ProductID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_AlfaBetaID]
GO
           
USE [256DRO]
GO
ALTER DATABASE [256DRO]
SET RECOVERY SIMPLE;
GO
DBCC SHRINKFILE ([256DRO_Log], 1);
GO
ALTER DATABASE [256DRO]
SET RECOVERY FULL;
GO

DBCC SHRINKDATABASE(N'256DRO' )
GO

