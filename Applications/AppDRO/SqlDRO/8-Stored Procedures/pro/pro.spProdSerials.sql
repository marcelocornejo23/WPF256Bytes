IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProdSerials]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdDocsProdSerials]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdDocsProdSerials]
GO

Create Or Alter Procedure [pro].[uspGetProdSerials]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec [pro].[uspGetProdSerials] '01077953830004352109227282',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '0107790375000097171807101116071110BPUK21BPUK001634',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '0664172648',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '100051045',1,'marcelo'
--Exec [pro].[uspGetProdSerials] '0107791848424044215153749751',0,'marcelo'
Begin
	If @SearchByID=1
		Select *
			From [pro].[vProdSerials]	
			Where SerialID=Convert(int,@SearchText)
	Else
		Begin
			If len(@SearchText)<21
				Select *
					From [pro].[vProdSerials]
					Where TraceCode<>'' and
						rtrim(substring(TraceCode,19,len(TraceCode)-18))=@SearchText
						and Enabled=1
			Else
				Select *
					From [pro].[vProdSerials]
					Where LabelCode=@SearchText	or TraceCode=@SearchText				
		End
End	
GO


Create Or Alter Procedure [pro].[uspGetCrudProdSerials] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[vProdSerials]'
		Set @Columns='SerialID,productid,batchid,active,enabled,
			productname,detail,stockid,stockname,WarehID,warehname,
			troquel,barcode,gtin,tracecode,labelled,
			serielength,batchlength,
			packid,doc,ingid,unititem,sntinf,labelcode,batchname,vtodate,
			upduser,upddate,creuser,credate,laboratoryname,drugname' 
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

Create Or Alter Procedure [pro].[uspAddCrudProdSerials]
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
			Insert Into [pro].[ProdSerials]
				(ProductID,BatchID,Active,StockID,WarehID,PackID,Doc,IngID,
					TraceCode,LabelCode,UnitItem,SNTInf,Labelled,SerieLength,CreUser)
				Select ProductID,BatchID,Active,StockID,WarehID,
					PackID,Doc,IngID,TraceCode,LabelCode,UnitItem,
					SNTInf,Labelled,SerieLength,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					StockID tinyint,WarehID tinyint,PackID int,Doc char(2),
					IngID int,TraceCode varchar(38),LabelCode varchar(100),UnitItem int,
					SNTInf bit,Labelled bit,SerieLength tinyint)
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

Create Or Alter Procedure [pro].[uspUpdCrudProdSerials]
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
			Update [pro].[ProdSerials]
				Set ProductID=x.ProductID,BatchID=x.BatchID,Active=x.Active,
					StockID=x.StockID,WarehID=x.WarehID,PackID=x.PackID,
					Doc=x.Doc,IngID=x.IngID,UnitItem=x.UnitItem,
					SNTInf=x.SNTInf,Labelled=x.Labelled,
					SerieLength=x.SerieLength,
					TraceCode=x.TraceCode,LabelCode=x.LabelCode,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProdSerials] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					StockID tinyint,WarehID tinyint,PackID int,
					Doc char(2),IngID int,SerieLength tinyint,
					TraceCode varchar(38),LabelCode varchar(100),
					UnitItem int,SNTInf bit,Labelled bit,
					SerialID int) x
				Where a.SerialID=x.SerialID	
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

Create Or Alter Procedure [pro].[uspDelCrudProdSerials] 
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
		Delete From [pro].[ProdSerials]
			Where SerialID In (Select SerialID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SerialID int))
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

Create Or Alter Procedure [pro].[uspActCrudProdSerials] 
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
		Update [pro].[ProdSerials]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[ProdSerials]
			Where SerialID In (Select SerialID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (SerialID int))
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

Create Or Alter Procedure [pro].[uspUpdDocProdSerials]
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
			Update [pro].[ProdSerials]
				Set ProductID=x.ProductID,BatchID=x.BatchID,Active=x.Active,
					StockID=x.StockID,WarehID=x.WarehID,PackID=x.PackID,
					Doc=x.Doc,IngID=x.IngID,UnitItem=x.UnitItem,
					SNTInf=x.SNTInf,Labelled=x.Labelled,
					SerieLength=x.SerieLength,
					TraceCode=x.TraceCode,LabelCode=x.LabelCode,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProdSerials] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					StockID tinyint,WarehID tinyint,PackID int,
					Doc char(2),IngID int,SerieLength tinyint,
					TraceCode varchar(38),LabelCode varchar(100),
					UnitItem int,SNTInf bit,Labelled bit,
					SerialID int) x
				Where a.SerialID=x.SerialID	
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
