IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsInventoriesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsInventoriesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsInventoriesDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsInventoriesDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsInventories]
GO

Create Or Alter Procedure [sto].[uspGetDocsInventoriesDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,a.WarehID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			a.QtyInv,a.QtyIng,a.QtyRet,
			a.Controlled,a.ConUser,a.ConDate,
			a.SNTInf,a.Serialized,a.Labelled,
			b.Gtin,b.Troquel,b.Certificate,b.CTempID,b.CTypeID,
			b.HTypeID,b.Units,DrugName=isnull(d.Name,''),
			LaboratoryName=isnull(e.Name,'')
			From [sto].[InventoriesDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [alf].[Drugs] d On b.DrugID=d.DrugID
			Left Outer Join [alf].[Laboratories] e On b.LaboratoryID=e.LaboratoryID
			Where a.DocID=@DocID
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

Create or Alter Procedure [sto].[uspUpdDocsInventoriesDetail]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete y From [sto].[InventoriesDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int,BatchID int) z
					On y.DocID=@DocID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
				Where DocID=@DocID and z.ProductID is null
			Update [sto].[InventoriesDetail]
				Set Item=z.Item,QtyInv=z.QtyInv,
					SNTInf=z.SNTInf,Serialized=z.Serialized,
					Labelled=z.Labelled
				From [sto].[InventoriesDetail] y,
				(Select DocID=@DocID,Item=x.Item,
					ProductID=x.ProductID,BatchID=x.BatchID,
					QtyInv=x.QtyInv,
					SNTInf=x.SNTInf,Serialized=x.Serialized,
					Labelled=x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WarehID int,Item int,ProductID int,
						BatchID int,QtyInv int,
						SNTInf bit,Serialized bit,Labelled bit) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID

			Insert Into [pro].[Batchs]
				(ProductID,Batch,Active,VtoDate,
					Gtin,BarCode,Troquel,CreUser)
				Select x.ProductID,x.Batch,Active=1,
					VtoDate=[pro].[ufnSetExpDateToVtoDate](x.ExpDate),
					y.Gtin,y.BarCode,y.Troquel,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,
						Batch varchar(20),ExpDate char(4)) x
					Left Outer Join [pro].[Products] y On x.ProductID=y.ProductID
					Left Outer Join [pro].[Batchs] z On x.ProductID=z.ProductID
						and x.Batch=z.Batch and x.ExpDate=z.ExpDate
						and z.Active=1
					Where x.BatchID=0 and z.BatchID is null

			Insert Into [sto].[InventoriesDetail]
				(DocID,WarehID,Item,ProductID,BatchID,QtyInv,
					SNTInf,Serialized,Labelled)
				Select @DocID,x.WarehID,x.Item,x.ProductID,z.BatchID,
					x.QtyInv,x.SNTInf,x.Serialized,x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WarehID int,Item int,ProductID int,
						BatchID int,QtyInv int,
						SNTInf bit,Serialized bit,Labelled bit,
						Batch varchar(20),ExpDate char(4)) x
					Left Outer Join [sto].[InventoriesDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID
						and x.BatchID=y.BatchID
					Left Outer Join [pro].[Batchs] z On x.ProductID=z.ProductID
						and x.Batch=z.Batch and x.ExpDate=z.ExpDate
						and z.Active=1
					Where y.DocID is null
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


Create Or Alter Procedure [sto].[uspAddDocsInventories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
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
			Declare @DocID int
			Insert Into [sto].[Inventories]
				(StockID,LaboratoryID,DocDate,Note,CreUser)
				Select StockID,LaboratoryID,DocDate,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,LaboratoryID int,
						DocDate smalldatetime,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsInventoriesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspUpdDocsInventories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int,@DocID int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Set @DocID=(Select DocID From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int))
			Update [sto].[Inventories]
				Set StockID=x.StockID,LaboratoryID=x.LaboratoryID,
					DocDate=x.DocDate,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sto].[Inventories] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,LaboratoryID int,
						DocDate smalldatetime,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsInventoriesDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sto].[uspDelDocsInventories] 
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
		Delete From [sto].[Inventories]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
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

Create Or Alter Procedure [sto].[uspGetDocsInventories] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('serialid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[sto].[vDopInventories] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocInventories]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition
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

Create Or Alter Procedure [sto].[uspActDocsInventories] 
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@StdID char(1),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sto].[Inventories] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Inventories]
			Where DocID In (Select DocID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DocID int))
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
