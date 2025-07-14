IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Batchs_Product]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Batchs]'))
	ALTER TABLE [pro].[Batchs] DROP CONSTRAINT [CK_pro.Batchs_Product]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkBatchsProduct]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkBatchsProduct]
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
 GO
 
Create Or Alter Function [pro].[ufnChkBatchsProduct]
	(@Batch varchar(20),@Active bit,@ProductID int,@BatchID int)
Returns varchar(20)
AS
Begin
	Declare @RetVal varchar(20)
	Set @RetVal=(Select Top 1 Batch From [pro].[Batchs]
		Where Batch=@Batch and Active=@Active 
			and ProductID=@ProductID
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

Create Or Alter Function [pro].[ufnChkProductsTroquel]
	(@Troquel char(7),@Active bit,@ProductID int,@AlfaBetaID int)
Returns char(7)
AS
Begin
	Declare @RetVal char(7)
	Set @RetVal=(Select Top 1 Troquel From [pro].[Products]
		Where Troquel=@Troquel and Active=1 
			and ProductID<>@ProductID
			and AlfaBetaID<>@AlfaBetaID
			and @Active=1)
	If @RetVal is null Set @RetVal='9999999'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Troquel]
	Check (rtrim([Troquel])='' Or [Troquel]<>[pro].[ufnChkProductsTroquel]([Troquel],[Active],[ProductID],[AlfaBetaID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Troquel]
GO

Create Or Alter Function [pro].[ufnChkProductsBarCode]
	(@BarCode char(13),@Active bit,@ProductID int,@AlfaBetaID int)
Returns char(13)
AS
Begin
	Declare @RetVal char(13)
	Set @RetVal=(Select Top 1 BarCode From [pro].[Products]
		Where BarCode=@BarCode and Active=1 
			and ProductID<>@ProductID
			and AlfaBetaID<>@AlfaBetaID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_BarCode]
	Check ([BarCode]='' Or [BarCode]=space(13) Or 
		[BarCode]<>[pro].[ufnChkProductsBarCode]([BarCode],[Active],[ProductID],[AlfaBetaID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_BarCode]
GO

Create Or Alter Function [pro].[ufnChkProductsGtin]
	(@Gtin char(14),@Active bit,@ProductID int,@AlfaBetaID int)
Returns char(14)
AS
Begin
	Declare @RetVal char(14)
	Set @RetVal=(Select Top 1 Gtin From [pro].[Products]
		Where Gtin=@Gtin and Active=1 
			and ProductID<>@ProductID
			and AlfaBetaID<>@AlfaBetaID
			and @Active=1)
	If @RetVal is null Set @RetVal='XXXXXXXXXXXXXX'
	Return (@RetVal)
End
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_Gtin]
	Check ([Gtin]='' Or [Gtin]=space(14) Or 
		[Gtin]<>[pro].[ufnChkProductsGtin]([Gtin],[Active],[ProductID],[AlfaBetaID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_Gtin]
GO


IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[pro].[CK_pro.Products_AlfaBetaID]') 
	AND parent_object_id = OBJECT_ID(N'[pro].[Products]'))
	ALTER TABLE [pro].[Products] DROP CONSTRAINT [CK_pro.Products_AlfaBetaID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[pro].[ufnChkProductsAlfaBetaID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [pro].[ufnChkProductsAlfaBetaID]
GO
Create or Alter Function [pro].[ufnChkProductsAlfaBetaID]
	(@AlfaBetaID int,@Active bit,@ProductID int,@HTypeID int)
Returns Int
AS
--SE PERMITE QUE DOS PRODUCTOS PUEDAN TENER EL MISMO CODIGO DE ALFABETA
--ESTANDO AMBOS ACTIVOS SI PERTENECEN A OTRO TIPO DE PRODUCTOS
--EJ: NO PUEDE HABER DOS PRODUCTOS ETICOS CON EL MISMO CODIGO ALFABETA
--PERO SI QUE UNO SEA ETICO Y OTRO TROQUEL ANULADO
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 AlfaBetaID 
		From [pro].[Products] 
		Where AlfaBetaID=@AlfaBetaID and Active=1 
			and HTypeID=@HTypeID
			and ProductID<>@ProductID
			and @Active=1)
	If @RetVal is null Set @RetVal=99999999
	Return (@RetVal)
End
GO

Declare @RetVal int
Set @RetVal=[pro].[ufnChkProductsAlfaBetaID](46213,1,80808,3)
Select @RetVal
GO
Alter Table [pro].[Products]
	With NoCheck Add Constraint [CK_pro.Products_AlfaBetaID]
	Check ([AlfaBetaID]=0 Or [AlfaBetaID]<>[pro].[ufnChkProductsAlfaBetaID]([AlfaBetaID],[Active],[ProductID],[HTypeID]))
GO
ALTER TABLE [pro].[Products] CHECK CONSTRAINT [CK_pro.Products_AlfaBetaID]
GO
               