IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetBatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudBatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudBatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudBatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudBatchs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudBatchs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudBatchs]
GO

Create Procedure [pro].[uspGetBatchs] 
	(
		@SearchText varchar(100),@SearchByID bit,
		@ParentID int,@UserLog varchar(20)
	)
As
--Exec pro.uspGetBatchs 'GB',0,0,'marcelo'
--Exec pro.uspGetBatchs '0045',0,0,'marcelo'
--Exec pro.uspGetBatchs 'GB',0,25582,'marcelo'
--Exec pro.uspGetBatchs '',0,14916,'marcelo'
--Exec pro.uspGetBatchs '2010',1,3195,'marcelo'
Begin
	Begin Try
		If @SearchByID=1
			Select * From [pro].[vBatchs]
			Where BatchID=Convert(int,@SearchText)
				and Enabled=1
		Else
			Begin
				If Len(@SearchText)>0
					Select * From [pro].[vBatchs]
					Where Substring(Batch,1,len(@SearchText))=@SearchText
						and (@ParentID=0 or @ParentID=ProductID)
						and Enabled=1
				Else
					Select * From [pro].[vBatchs]
					Where @ParentID=ProductID
						and Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [pro].[uspGetCrudBatchs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[vBatchs]'
		Set @Columns='BatchID,batch,productid,productname,detail,active,enabled,
			troquel,barcode,gtin,vtodate,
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

Create Procedure [pro].[uspAddCrudBatchs]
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
			Insert Into [pro].[Batchs]
				(Batch,Active,VtoDate,ProductID,
					Gtin,BarCode,Troquel,CreUser)
				Select Batch,Active,VtoDate,ProductID,
					Gtin,BarCode,Troquel,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Batch varchar(20),
						VtoDate date,ProductID int,
						Gtin char(14),BarCode char(13),
						Troquel int,Active bit)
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

Create Procedure [pro].[uspUpdCrudBatchs]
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
			Update [pro].[Batchs]
				Set Batch=x.Batch,
					VtoDate=x.VtoDate,ProductID=x.ProductID,
					Active=x.Active,Gtin=x.Gtin,
					BarCode=x.BarCode,Troquel=x.Troquel,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[Batchs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BatchID int,Batch varchar(20),
						VtoDate date,
						ProductID int,Gtin char(14),
						BarCode char(13),Troquel int,Active bit) x
				Where a.BatchID=x.BatchID	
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

Create Procedure [pro].[uspDelCrudBatchs] 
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
		Delete From [pro].[Batchs]
			Where BatchID In (Select BatchID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BatchID int))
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

Create Procedure [pro].[uspActCrudBatchs] 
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
		Update [pro].[Batchs] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[Batchs]
			Where BatchID In (Select BatchID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BatchID int))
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetConservationTemps]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudConservationTemps]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudConservationTemps]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudConservationTemps]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudConservationTemps]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudConservationTemps]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudConservationTemps]
GO

Create Procedure [pro].[uspGetConservationTemps]
As
Begin
	Select CTempID,Name,Note
		From [pro].[ConservationTemps]
End	
GO

Create Procedure [pro].[uspAddCrudConservationTemps]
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
			Insert Into [pro].[ConservationTemps]
				(Name,Note,CreUser)
				Select Name,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Note varchar(50))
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

Create Procedure [pro].[uspUpdCrudConservationTemps]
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
			Update [pro].[ConservationTemps]
				Set Name=x.Name,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ConservationTemps] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CTempID int,Name varchar(50),
					Note varchar(50)) x
				Where a.CTempID=x.CTempID	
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

Create Procedure [pro].[uspDelCrudConservationTemps] 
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
		Delete From [pro].[ConservationTemps]
			Where CTempID In (Select CTempID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CTempID int))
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

Create Procedure [pro].[uspGetCrudConservationTemps] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[ConservationTemps]'
		Set @Columns='CTempID,name,note,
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

Create Procedure [pro].[uspGetProdPacks]
As
Begin
	Select *
		From [pro].[vProdPacks]
		Where Enabled=1
End	
GO

Create Procedure [pro].[uspAddCrudProdPacks]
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
					LabelCode,StockID,WareHID,UnitPack,CreUser)
				Select ProductID,BatchID,Active,Cancel,
					LabelCode,StockID,WareHID,UnitPack,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					Cancel bit,LabelCode varchar(100),
					StockID tinyint,WareHID tinyint,UnitPack int)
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

Create Procedure [pro].[uspUpdCrudProdPacks]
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
					StockID=x.StockID,WareHID=x.WareHID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProdPacks] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,
					Active bit,Cancel bit,StockID tinyint,
					WareHID tinyint,LabelCode varchar(100),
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

Create Procedure [pro].[uspDelCrudProdPacks] 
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

Create Procedure [pro].[uspActCrudProdPacks] 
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

Create Procedure [pro].[uspGetCrudProdPacks] 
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
			stockid,stockname,WareHID,warehname,unitpack,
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
GO

Create Procedure [pro].[uspGetProdSerials]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec [pro].[uspGetProdSerials] '01077953830004352109227282',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '0107790375000097171807101116071110BPUK21BPUK001634',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '0664172648',0,'marcelo'
--Exec [pro].[uspGetProdSerials] '100051045',1,'marcelo'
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
					Where LabelCode=@SearchText					
		End
End	
GO


Create Procedure [pro].[uspGetCrudProdSerials] 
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
			productname,detail,stockid,stockname,WareHID,warehname,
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

Create Procedure [pro].[uspAddCrudProdSerials]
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
				(ProductID,BatchID,Active,StockID,WareHID,PackID,Doc,IngID,
					TraceCode,LabelCode,UnitItem,SNTInf,Labelled,SerieLength,CreUser)
				Select ProductID,BatchID,Active,StockID,WareHID,
					PackID,Doc,IngID,TraceCode,LabelCode,UnitItem,
					SNTInf,Labelled,SerieLength,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					StockID tinyint,WareHID tinyint,PackID int,Doc char(2),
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

Create Procedure [pro].[uspUpdCrudProdSerials]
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
					StockID=x.StockID,WareHID=x.WareHID,PackID=x.PackID,
					Doc=x.Doc,IngID=x.IngID,UnitItem=x.UnitItem,
					SNTInf=x.SNTInf,Labelled=x.Labelled,
					SerieLength=x.SerieLength,
					TraceCode=x.TraceCode,LabelCode=x.LabelCode,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProdSerials] a,
					OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,Active bit,
					StockID tinyint,WareHID tinyint,PackID int,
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

Create Procedure [pro].[uspDelCrudProdSerials] 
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

Create Procedure [pro].[uspActCrudProdSerials] 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupLabo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupLabo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupLabo]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupLabo]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupDrug]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupDrug]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupDrug]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupDrug]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupProT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupProT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupProT]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupProT]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupCTem]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupCTem]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupCTem]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupCTem]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupAmoG]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupAmoG]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroupUser]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroupUser]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProductGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductGroups]') AND Type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductGroups]
GO

Create Procedure [pro].[uspGetProductGroups]
(
	@UserLog varchar(20)
)
As
Begin
	Select a.ProdGroupID,a.Name
		From [pro].[ProductGroups] a
		Left Outer Join [pro].[ProductGroupUser] b On a.ProdGroupID=b.ProdGroupID
		Where b.ProdGroupID Is Null Or
			(@UserLog In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pro].[ProductGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=1 
					and (b.UserName=@UserLog Or c.UserName=@UserLog))
			and
				@UserLog Not In (Select UserLog=case when c.UserName is not null 
				then c.UserName else b.UserName end
				From [pro].[ProductGroupUser] a
				Left Outer Join [dbo].[Users] b On a.UserGroupID=b.UserGroupID
					and (a.UserLevelID=0 Or b.UserLevelID<=a.UserLevelID)
				Left Outer Join [dbo].[Users] c On a.UserID=c.UserID
				Where a.Include=0
					and (b.UserName=@UserLog Or c.UserName=@UserLog)))
		Group By a.ProdGroupID,a.Name
End	
GO

Create Procedure [pro].[uspGetCrudProductGroupLabo] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupLabo] a
		Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupDrug] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.DrugID,DrugName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupDrug] a
		Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupProT] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.PTypeID,PTypeName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupProT] a
		Left Outer Join [pro].[ProductTypes] b On a.PTypeID=b.PTypeID
		Where a.ProdGroupID=@EntityID 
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

Create Procedure [pro].[uspGetCrudProductGroupCTem] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.CTempID,CTempName=isnull(b.Name,''),a.Include
		From [pro].[ProductGroupCTem] a
		Left Outer Join [pro].[ConservationTemps] b On a.CTempID=b.CTempID
		Where a.ProdGroupID=@EntityID 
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


Create Procedure [pro].[uspGetCrudProductGroupAmoG] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select ProdGroupID=@EntityID,
			a.AmountID,AmountName=a.Name,
			b.AmountMin,b.AmountMax,b.Include
		From [gen].[AmountGroups] a
		Left Outer Join [pro].[ProductGroupAmoG] b On a.AmountID=b.AmountID
			and b.ProdGroupID=@EntityID
		Where a.AmountID In (1,2)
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

Create Procedure [pro].[uspGetCrudProductGroupUser] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.ProdGroupID,
			a.UserGroupID,UserGroupName=isnull(b.Name,''),
			a.UserLevelID,UserLevelName=isnull(c.Name,''),
			a.UserID,UserName=isnull(d.UserName,''),a.Include
		From [pro].[ProductGroupUser] a
		Left Outer Join [dbo].[UserGroups] b On a.UserGroupID=b.UserGroupID
		Left Outer Join [dbo].[UserLevels] c On a.UserLevelID=c.UserLevelID
		Left Outer Join [dbo].[Users] d On a.UserID=d.UserID
		Where a.ProdGroupID=@EntityID 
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


Create Procedure [pro].[uspUpdCrudProductGroupLabo]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupLabo]
				Where ProdGroupID=@EntityID and LaboratoryID Not In
					(Select LaboratoryID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LaboratoryID int)) 
			Update [pro].[ProductGroupLabo]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupLabo] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.LaboratoryID=x.LaboratoryID
			Insert Into [pro].[ProductGroupLabo]
				(ProdGroupID,LaboratoryID,Include,UpdUser)
				Select @EntityID,x.LaboratoryID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Include bit) x
					Left Outer Join [pro].[ProductGroupLabo] y On 
						@EntityID=y.ProdGroupID 
						and x.LaboratoryID=y.LaboratoryID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupDrug]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupDrug]
				Where ProdGroupID=@EntityID and DrugID Not In
					(Select DrugID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (DrugID int)) 
			Update [pro].[ProductGroupDrug]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupDrug] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.DrugID=x.DrugID
			Insert Into [pro].[ProductGroupDrug]
				(ProdGroupID,DrugID,Include,UpdUser)
				Select @EntityID,x.DrugID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Include bit) x
					Left Outer Join [pro].[ProductGroupDrug] y On 
						@EntityID=y.ProdGroupID 
						and x.DrugID=y.DrugID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupProT]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupProT]
				Where ProdGroupID=@EntityID and PTypeID Not In
					(Select PTypeID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (PTypeID int)) 
			Update [pro].[ProductGroupProT]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupProT] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.PTypeID=x.PTypeID
			Insert Into [pro].[ProductGroupProT]
				(ProdGroupID,PTypeID,Include,UpdUser)
				Select @EntityID,x.PTypeID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Include bit) x
					Left Outer Join [pro].[ProductGroupProT] y On 
						@EntityID=y.ProdGroupID 
						and x.PTypeID=y.PTypeID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupCTem]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupCTem]
				Where ProdGroupID=@EntityID and CTempID Not In
					(Select CTempID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (CTempID char(2))) 
			Update [pro].[ProductGroupCTem]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupCTem] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CTempID char(2),Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.CTempID=x.CTempID
			Insert Into [pro].[ProductGroupCTem]
				(ProdGroupID,CTempID,Include,UpdUser)
				Select @EntityID,x.CTempID,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (CTempID char(2),Include bit) x
					Left Outer Join [pro].[ProductGroupCTem] y On 
						@EntityID=y.ProdGroupID 
						and x.CTempID=y.CTempID
					Where y.ProdGroupID Is Null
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


Create Procedure [pro].[uspUpdCrudProductGroupAmoG]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupAmoG]
				Where ProdGroupID=@EntityID and AmountID Not In
					(Select AmountID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AmountID int)) 
			Update [pro].[ProductGroupAmoG]
				Set AmountMin=x.AmountMin,AmountMax=x.AmountMax,
					Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupAmoG] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,AmountMin money,
						AmountMax money,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.AmountID=x.AmountID
			Insert Into [pro].[ProductGroupAmoG]
				(ProdGroupID,AmountID,AmountMin,AmountMax,Include,UpdUser)
				Select @EntityID,x.AmountID,x.AmountMin,x.AmountMax,
					x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AmountID int,Include bit,
						AmountMin money,AmountMax money) x
					Left Outer Join [pro].[ProductGroupAmoG] y On 
						@EntityID=y.ProdGroupID 
						and x.AmountID=y.AmountID
					Where y.ProdGroupID Is Null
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

Create Procedure [pro].[uspUpdCrudProductGroupUser]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [pro].[ProductGroupUser]
				Where ProdGroupID=@EntityID 
					and str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3) Not In
					(Select str(UserGroupID,2)+str(UserLevelID,2)+str(UserID,3)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (UserGroupID int,UserLevelID int,UserID int)) 
			Update [pro].[ProductGroupUser]
				Set Include=x.Include,UpdDate=getdate()
				From [pro].[ProductGroupUser] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
				Where a.ProdGroupID=@EntityID 
					and a.UserGroupID=x.UserGroupID
					and a.UserLevelID=x.UserLevelID
					and a.UserID=x.UserID
			Insert Into [pro].[ProductGroupUser]
				(ProdGroupID,UserGroupID,UserLevelID,UserID,Include,UpdUser)
				Select @EntityID,x.UserGroupID,x.UserLevelID,
					x.UserID,x.Include,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserGroupID int,UserLevelID int,UserID int,Include bit) x
					Left Outer Join [pro].[ProductGroupUser] y On 
						@EntityID=y.ProdGroupID 
						and x.UserGroupID=y.UserGroupID
						and x.UserLevelID=y.UserLevelID
						and x.UserID=y.UserID
					Where y.ProdGroupID Is Null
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


Create Procedure [pro].[uspAddCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathLaboypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathConvervationTemps varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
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
			Insert Into [pro].[ProductGroups]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [pro].[uspUpdCrudProductGroupLabo] @XmlPathLaboypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupDrug] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupProT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupCTem] @XmlPathConvervationTemps,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pro].[uspUpdCrudProductGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathLaboypes varchar(100),
	@XmlPathCustomerTypes varchar(100),
	@XmlPathPaymentTypes varchar(100),
	@XmlPathConvervationTemps varchar(100),
	@XmlPathAmountGroups varchar(100),
	@XmlPathGroupLevelUsers varchar(100),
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
			Update [pro].[ProductGroups]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ProdGroupID int,Name char(30),Active bit) x
				Where a.ProdGroupID=x.ProdGroupID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Declare @EntityID int=(Select ProdGroupID 
				From OpenXml (@iDoc,@XmlPath,2) With (ProdGroupID int))
			Exec [pro].[uspUpdCrudProductGroupLabo] @XmlPathLaboypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupDrug] @XmlPathCustomerTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupProT] @XmlPathPaymentTypes,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupCTem] @XmlPathConvervationTemps,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupAmoG] @XmlPathAmountGroups,@XmlEntity,@EntityID,@UserLog
			Exec [pro].[uspUpdCrudProductGroupUser] @XmlPathGroupLevelUsers,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [pro].[uspDelCrudProductGroups] 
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
		Delete From [pro].[ProductGroups]
			Where ProdGroupID In (Select ProdGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProdGroupID int))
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

Create Procedure [pro].[uspGetCrudProductGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[ProductGroups]'
		Set @Columns='ProdGroupID,name,active,,upduser,upddate,creuser,credate' 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProducts]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProducts]
GO

Create Procedure [pro].[uspGetProducts]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--exec [pro].[uspGetProducts] '671',0,'marcelo'
--exec [pro].[uspGetProducts] '7793742009594',0,'marcelo'
--exec [pro].[uspGetProducts] '07790375000578',0,'marcelo'
--exec [pro].[uspGetProducts] 'L',0,'marcelo'
--exec [pro].[uspGetProducts] '644068',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.ProductID,a.Name,a.Detail,
				a.LaboratoryID,LaboratoryName=isnull(b.name,''),
				a.DrugID,DrugName=isnull(c.name,''),a.Active,
				a.BarCode,a.Troquel,a.Gtin,
				a.SNTInf,a.Serialized,a.Labelled,a.HTypeID
				From [pro].[Products] a
				Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
				Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
		Else
			Begin
				If Len(@SearchText)<6
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Where Convert(int,@SearchText)=a.ProductID
							and a.Enabled=1
				Else
					Select a.ProductID,a.Name,a.Detail,
						a.LaboratoryID,LaboratoryName=isnull(b.name,''),
						a.DrugID,DrugName=isnull(c.name,''),a.Active,
						a.BarCode,a.Troquel,a.Gtin,
						a.SNTInf,a.Serialized,a.Labelled,a.HTypeID
						From [pro].[Products] a
						Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
						Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
						Where ((Len(@SearchText)<9 and Substring(a.Troquel,1,len(@SearchText))=@SearchText)
							or (Len(@SearchText)=13 and a.BarCode=@SearchText)
							or (Len(@SearchText)=14 and a.Gtin=@SearchText))
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [pro].[uspAddCrudProducts]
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
			Insert Into [pro].[Products]
				(Name,Detail,Active,Troquel,BarCode,Gtin,
					Certificate,AlfaBetaID,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,
					CTempNote,Units,UnitFrac,UnitPack,UnitItem,AnexoID,
					SNTInf,IvaTasaID,PriceList,PPrice,PPriceDate,
					UPrice,UPriceDate,LastCost,LastCostDate,
					AverageCost,EspecialCost,EspecialCostDate,Discontinued,
					TempLack,Labelled,Serialized,Imported,PTypeID,
					SizeHeight,SizeLength,SizeWeight,SizeWidth,HTypeID,
					PriceUnit,TasaIva,TasaImpInt,CreUser)
				Select Name,Detail,Active,Troquel,BarCode,Gtin,
					Certificate,AlfaBetaID,LaboratoryID,DrugID,
					DosageID,AMethID,TClassID,MUnitID,CTypeID,
					STypeID,UTypeID,ZTypeID,Power,CTempID,
					CTempNote,Units,UnitFrac,UnitPack,UnitItem,AnexoID,
					SNTInf,IvaTasaID,PriceList,PPrice,PPriceDate,
					UPrice,UPriceDate,LastCost,LastCostDate,
					AverageCost,EspecialCost,EspecialCostDate,Discontinued,
					TempLack,Labelled,Serialized,Imported,PTypeID,
					SizeHeight,SizeLength,SizeWeight,SizeWidth,HTypeID,
					PriceUnit,TasaIva,TasaImpInt,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Detail varchar(50),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,
						CTempNote varchar(50),Units int,UnitFrac int,UnitItem int,
						UnitPack int,AnexoID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,HTypeID int,
						LastCost money,LastCostDate date,PTypeID int,
						AverageCost money,EspecialCost money,EspecialCostDate date,
						Discontinued bit,TempLack bit,Labelled bit,Serialized bit,
						Imported bit,SizeHeight int,SizeLength int,SizeWeight int,
						SizeWidth int,PriceUnit bit,
						TasaIva smallmoney,TasaImpInt smallmoney)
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

Create Procedure [pro].[uspUpdCrudProducts]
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
			Update [pro].[Products]
				Set Name=x.Name,Detail=x.Detail,Active=x.Active,
					Troquel=x.Troquel,BarCode=x.BarCode,
					Gtin=x.Gtin,Certificate=x.Certificate,
					PTypeID=x.PTypeID,HTypeID=x.HTypeID,
					AlfaBetaID=x.AlfaBetaID,LaboratoryID=x.LaboratoryID,
					DrugID=x.DrugID,DosageID=x.DosageID,AMethID=x.AMethID,
					TClassID=x.TClassID,MUnitID=x.MUnitID,
					CTypeID=x.CTypeID,STypeID=x.STypeID,UTypeID=x.UTypeID,
					ZTypeID=X.ZTypeID,Power=x.Power,CTempID=x.CTempID,
					CTempNote=x.CTempNote,Units=x.Units,
					UnitFrac=x.UnitFrac,UnitPack=x.UnitPack,UnitItem=x.UnitItem,
					AnexoID=x.AnexoID,SNTInf=x.SNTInf,IvaTasaID=x.IvaTasaID,
					PriceList=x.PriceList,AverageCost=x.AverageCost,
					PPrice=x.PPrice,PPriceDate=x.PPriceDate,
					UPrice=x.UPrice,UPriceDate=x.UPriceDate,
					LastCost=x.LastCost,LastCostDate=x.LastCostDate,
					EspecialCost=x.EspecialCost,EspecialCostDate=x.EspecialCostDate,
					Discontinued=x.Discontinued,TempLack=x.TempLack,
					Labelled=x.Labelled,Serialized=x.Serialized,Imported=x.Imported,
					SizeHeight=x.SizeHeight,SizeLength=x.SizeLength,
					SizeWeight=x.SizeWeight,SizeWidth=x.SizeWidth,
					PriceUnit=x.PriceUnit,
					TasaIva=x.TasaIva,TasaImpInt=x.TasaImpInt,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[Products] a,
				    OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,Name varchar(50),Detail varchar(50),Active bit,
						Troquel char(7),BarCode char(13),Gtin char(14),PTypeID int,
						Certificate char(7),AlfaBetaID int,LaboratoryID int,
						DrugID int,DosageID int,AMethID int,TClassID int,
						MUnitID int,CTypeID int,STypeID int,UTypeID int,
						ZTypeID int,Power char(16),CTempID int,AverageCost money,
						CTempNote varchar(50),Units int,UnitFrac int,UnitItem int,
						UnitPack int,AnexoID int,SNTInf bit,IvaTasaID int,
						PriceList bit,PPrice money,PPriceDate date,
						UPrice money,UPriceDate date,
						LastCost money,LastCostDate date,
						EspecialCost money,EspecialCostDate date,HTypeID int,
						Discontinued bit,TempLack bit,Labelled bit,Serialized bit,Imported bit,
						SizeHeight int,	SizeLength int,SizeWeight int,SizeWidth int,
						PriceUnit bit,TasaIva smallmoney,TasaImpInt smallmoney) x
				Where a.ProductID=x.ProductID	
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

Create Procedure [pro].[uspDelCrudProducts] 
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
		Delete From [pro].[Products]
			Where ProductID In (Select ProductID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProductID int))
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

Create Procedure [pro].[uspActCrudProducts] 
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
		Update [pro].[Products] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[Products]
			Where ProductID In (Select ProductID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ProductID int))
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

Create Procedure [pro].[uspGetCrudProducts] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(1000)
		Set @Source='[pro].[vProducts]'
		Set @Columns='productid,Name,Detail,Active,Enabled,Troquel,BarCode,Gtin,
			Certificate,AlfaBetaID,LaboratoryID,DrugID,DosageID,AMethID,
			TClassID,MUnitID,CTypeID,STypeID,UTypeID,ZTypeID,Power,CTempID,
			CTempNote,Units,UnitFrac,UnitPack,UnitItem,AnexoID,SNTInf,IvaTasaID,
			PriceList,PPrice,PPriceDate,UPrice,UPriceDate,LastCost,LastCostDate,
			AverageCost,EspecialCost,EspecialCostDate,Discontinued,TempLack,Labelled,Serialized,
			Imported,SizeHeight,SizeLength,SizeWeight,SizeWidth,PTypeID,
			laboratoryname,drugname,dosagename,dosageunit,munitname,priceunit,
			tasaiva,tasaimpint,HTypeID,
			alfuser,alfdate,upduser,upddate,creuser,credate' 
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspRepProducts]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspRepProducts]
GO
Create Procedure [pro].[uspRepProducts]
(
	@Filter int,
	@LaboratoryID int,@DrugID int,
	@PTypeID tinyint,@CTempID tinyint,
	@ProdGroupID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.ProductID,a.Name,a.Detail,a.BarCode,a.Troquel,a.Certificate,a.Gtin,
			a.AlfaBetaID,a.Serialized,a.Labelled,a.SNTInf,a.Active,a.HTypeID,
			a.LaboratoryID,LaboratoryName=isnull(b.Name,'SIN CLASIFICAR'),
			a.DrugID,DrugName=isnull(c.Name,'SIN CLASIFICAR'),
			a.PTypeID,PTypeName=isnull(d.Name,'SIN CLASIFICAR'),
			a.CTempID,CTempName=isnull(e.Name,'SIN CLASIFICAR')
			From [pro].[Products] a
			Left Outer Join [alf].[Laboratories] b On a.LaboratoryID=b.LaboratoryID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [pro].[ProductTypes] d On a.PTypeID=d.PTypeID
			Left Outer Join [pro].[ConservationTemps] e On a.CTempID=e.CTempID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@LaboratoryID=0 or @LaboratoryID=a.LaboratoryID or (@LaboratoryID=10000 and b.Name Is Null))
				and (@DrugID=0 or @DrugID=a.DrugID or (@DrugID=10000 and c.Name Is Null))
				and (@PTypeID=0 or @PTypeID=a.PTypeID or (@PTypeID=100 and d.Name Is Null))
				and (@CTempID=0 or @CTempID=a.CTempID or (@CTempID=100 and e.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO



IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspActCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspActCrudProductTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudProductTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudProductTypes]
GO

Create Procedure [pro].[uspGetProductTypes]
As
Begin
	Select PTypeID,Name,Active
		From [pro].[ProductTypes]
		Where Enabled=1
End	
GO

Create Procedure [pro].[uspAddCrudProductTypes]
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
			Insert Into [pro].[ProductTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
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

Create Procedure [pro].[uspUpdCrudProductTypes]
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
			Update [pro].[ProductTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[ProductTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PTypeID int,Name varchar(50),Active bit) x
				Where a.PTypeID=x.PTypeID	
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

Create Procedure [pro].[uspDelCrudProductTypes] 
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
		Delete From [pro].[ProductTypes]
			Where PTypeID In (Select PTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PTypeID int))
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

Create Procedure [pro].[uspGetCrudProductTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[ProductTypes]'
		Set @Columns='PTypeID,name,active,enabled,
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

Create Procedure [pro].[uspActCrudProductTypes] 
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
		Update [pro].[ProductTypes]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [pro].[ProductTypes]
			Where PTypeID In (Select PTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DrugID int))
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetSaleTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetSaleTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspAddCrudSaleTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspAddCrudSaleTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspUpdCrudSaleTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspUpdCrudSaleTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspDelCrudSaleTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspDelCrudSaleTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pro].[uspGetCrudSaleTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pro].[uspGetCrudSaleTypes]
GO

Create Procedure [pro].[uspGetSaleTypes]
As
Begin
	Select HTypeID,Name
		From [pro].[SaleTypes]
End	
GO

Create Procedure [pro].[uspAddCrudSaleTypes]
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
			Insert Into [pro].[SaleTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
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

Create Procedure [pro].[uspUpdCrudSaleTypes]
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
			Update [pro].[SaleTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pro].[SaleTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (HTypeID int,Name varchar(50)) x
				Where a.HTypeID=x.HTypeID	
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

Create Procedure [pro].[uspDelCrudSaleTypes] 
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
		Delete From [pro].[SaleTypes]
			Where HTypeID In (Select HTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (HTypeID int))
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

Create Procedure [pro].[uspGetCrudSaleTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pro].[SaleTypes]'
		Set @Columns='HTypeID,name,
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

