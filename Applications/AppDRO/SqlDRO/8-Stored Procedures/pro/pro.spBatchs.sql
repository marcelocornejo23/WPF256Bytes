Create Or Alter Procedure [pro].[uspGetDocsBatchs] 
(
	@ProductID int,@BatchID int,
	@ExpDate char(4),@StockID int,
	@UserLog varchar(20)
)
As
--Exec [pro].[uspGetDocsBatchs] 14636,11525,'0101',0,'mc'
Begin
	Begin Try
		If @StockID=0
			--se usa en ID,ID,IN se puede cargar cualquier lote
			--o en todos los comprobantes en modo busqueda
			Select a.BatchID,a.Batch,a.VtoDate,a.ExpDate,
				a.ProductID,a.ProductName,a.Detail,a.Active,
				a.Gtin,a.BarCode,a.Troquel,QtySto=0 
			From [pro].[vBatchs] a
			Where a.ProductID=@ProductID
				and (@BatchID=0 or a.BatchID=@BatchID)
				and a.ExpDate>=@ExpDate
				and a.Enabled=1
		Else
			-- se aplica en modo edicion
			-- en el resto de los comprobantes solo se cargan
			-- lotes que tengan unidades disponibles y que
			-- no esten serializadas
			Select a.BatchID,a.Batch,a.VtoDate,a.ExpDate,
				a.ProductID,a.ProductName,a.Detail,a.Active,
				a.Gtin,a.BarCode,a.Troquel,
				QtySto=isnull(b.Units,0)-isnull(z.Series,0)
			From [pro].[vBatchs] a
			Left Outer Join [sto].[ProductBatchs] b On a.BatchID=b.BatchID
				and b.StockID=@StockID
			Left Outer Join (Select ProductID,BatchID,StockID,Series=count(SerialID)
				From [pro].[ProdSerials] Where Active=1
				Group By ProductID,BatchID,StockID) z
				On a.ProductID=z.ProductID and a.BatchID=z.BatchID
					and b.StockID=z.StockID
			Where a.ProductID=@ProductID
				and (@BatchID=0 or a.BatchID=@BatchID)
				and a.ExpDate>=@ExpDate
				and isnull(b.Units,0)-isnull(z.Series,0)>0		
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO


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

Create Or Alter Procedure [pro].[uspGetBatchs] 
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

Create Or Alter Procedure [pro].[uspGetCrudBatchs] 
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

Create Or Alter Procedure [pro].[uspAddCrudBatchs]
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

Create Or Alter Procedure [pro].[uspUpdCrudBatchs]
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

Create Or Alter Procedure [pro].[uspDelCrudBatchs] 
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

Create Or Alter Procedure [pro].[uspActCrudBatchs] 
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

