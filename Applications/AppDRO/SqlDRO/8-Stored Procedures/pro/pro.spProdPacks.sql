IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProdPacks]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProdPacks]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProdPacks]
GO

Create Or Alter Procedure [pro].[uspGetProdPacks]
As
Begin
	Select *
		From [pro].[vProdPacks]
		Where Enabled=1
End	
GO

Create Or Alter Procedure [pro].[uspAddCrudProdPacks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [pro].[ProdPacks]
				(ProductID,BatchID,Active,Cancel,
					LabelCode,StockID,WarehID,UnitPack,CreUser)
				Select ProductID,BatchID,Active,Cancel,
					LabelCode,StockID,WarehID,UnitPack,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					Cancel bit,LabelCode varchar(100),
					StockID tinyint,WarehID tinyint,UnitPack int)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pro].[uspUpdCrudProdPacks]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pro].[ProdPacks]
				Set ProductID=x.ProductID,BatchID=x.BatchID,
					Active=x.Active,Cancel=x.Cancel,
					LabelCode=x.LabelCode,UnitPack=x.UnitPack,
					StockID=x.StockID,WarehID=x.WarehID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProdPacks] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,
					Active bit,Cancel bit,StockID tinyint,
					WarehID tinyint,LabelCode varchar(100),
					UnitPack int) x
				Where a.PackID=x.PackID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pro].[uspDelCrudProdPacks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [pro].[ProdPacks]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pro].[uspActCrudProdPacks] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [pro].[ProdPacks] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[ProdPacks]
			Where PackID In (Select PackID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PackID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pro].[uspGetCrudProdPacks] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[vProdPacks]'
		Set @Columns='PackID,productid,ProductName,Detail,
			batchid,batchname,vtodate,active,enabled,cancel,labelcode,
			stockid,stockname,WarehID,warehname,unitpack,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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