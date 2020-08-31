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

Delete From sto.Transactions
Delete From sto.ProductBatchs
Delete From sto.ProdExpBatchs
Delete From sto.ProductStock
Delete From pro.ProdSerials
Set Identity_Insert pro.Products On
Insert Into pro.Products
	(ProductID,Name,Detail,Active,Troquel,BarCode,Gtin,Certificate,AlfaBetaID,
		PTypeID,LaboratoryID,DrugID,DosageID,AMethID,TClassID,MUnitID,CTypeID,
		STypeID,UTypeID,ZTypeID,Power,CTempID,CTempNote,Fragile,Units,
		UnitPack,UnitFrac,AnexoID,SntInf,IvaTasaID,PriceList,
		PPrice,PPriceDate,UPrice,UPriceDate,
		LastCost,LastCostDate,AverageCost,EspecialCost,EspecialCostDate,
		SizeHeight,SizeLength,SizeWeight,SizeWidth,Discontinued,TempLack,
		Labelled,Serialized,Imported,AlfUser,AlfDate,PriceUnit,
		TasaIva,TasaImpInt,UpdUser,UpdDate,CreUser,CreDate)
	Select ProductID,Name,Detail,Active,Troquel,BarCode,Gtin,Certificate,
		AlfaBetaID=case when ProductID<60000 then productid else 0 end,
		PTypeID,LaboratoryID,DrugID,
		DosageID=case when pshapeid=9999 then 99 else pshapeid end,AMethID=awayid,
		TClassID=pactid,MUnitID=punitid,
		CTypeID=case when ctypeid='A' then 1 when ctypeid='S' then 5 else ctypeid end,
		STypeID,UTypeID,ZTypeID,Power,
		CTempID=case when cold=0 then 1 else 2 end,CTempNote='',Fragile=0,Units,
		UnitPack,UnitFrac,AnexoID=0,SntInf=infanmat,IvaTasaID=0,PriceList=0,
		PPrice=isnull(unitprice,0),PPriceDate=datevalidity,UPrice=isnull(unitprice,0),
		UPriceDate=datevalidity,LastCost=lcost,LastCostDate=datelcost,
		AverageCost=acost,EspecialCost=ecost,EspecialCostDate=dateecost,
		SizeHeight=0,SizeLength=0,SizeWeight=0,SizeWidth=0,Discontinued=0,
		TempLack=0,Labelled=0,Serialized=0,Imported=0,AlfUser='',AlfDate=null,
		PriceUnit=0,TasaIva=0,TasaImpInt=0,
		UpdUser,UpdDate,UpdUser,UpdDate
		From WS02.ERPBosch.Products.Products
		Where ProductID Not In (Select ProductID From pro.Products)
Set Identity_Insert pro.Products Off
GO

Update pro.Products Set SNTInf=z.SNTInf
	From pro.Products y,
	(Select ProductID,SNTInf=infanmat From WS02.ERPBosch.Products.Products) z
	Where y.ProductID=z.ProductID
GO

Create Or Alter Function [pro].[ufnChkProductsTroquel]
	(@Troquel char(7),@Active bit,@ProductID int)
Returns char(7)
AS
Begin
	Declare @RetVal Int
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

Create Or Alter Function [pro].[ufnChkProductsBarCode]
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

Create Or Alter Function [pro].[ufnChkProductsGtin]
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

           
Create Or Alter Function [pro].[ufnChkProductsAlfaBetaID]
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
     