IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspUpdDocsDestructionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspUpdDocsDestructionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDestructionsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDestructionsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspAddDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspAddDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspDelDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspDelDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspActDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspActDocsDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDocsDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDocsDestructions]
GO

Create Procedure [sto].[uspGetDocsDestructionsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.StockID,StockName=isnull(e.Name,''),
			a.WareHID,WareHName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity,a.SNTInf
			From [sto].[DestructionsDetail] a
			Left Outer Join [sto].[WareHouses] b On a.WareHID=b.WareHID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Left Outer Join [sto].[Stocks] e On a.StockID=e.StockID
			Where a.DocID=@DocID and a.PackID<>0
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


Create Procedure [sto].[uspUpdDocsDestructionsDetail]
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sto].[DestructionsDetail] 
				Where DocID=@DocID
			Insert Into [sto].[DestructionsDetail]
				(DocID,PackID,ProductID,BatchID,WareHID,
					SerialID,Quantity,SNTInf,OrdID)
				Select @DocID,x.PackID,x.ProductID,x.BatchID,
					x.WareHID,x.SerialID,x.Quantity,x.SNTInf,x.OrdID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,
						WareHID int,SerialID int,Quantity int,SNTInf bit,OrdID int) x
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

Create Procedure [sto].[uspGetDestructions]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [sto].[vDocDestructions]
End	
GO

Create Procedure [sto].[uspAddDocsDestructions]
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
			Insert Into [sto].[Destructions]
				(DocLet,DocPto,DocNum,StockID,WareHID,DocDate,SupplierID,EventTypeID,
					LogAgentID,ShipTypeID,SignDispatchNotes,Priority,NotDispatch,
					ColdType,LargeVolume,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
					Cai,CaiExp,Note,CreUser)
				Select DocLet,DocPto,DocNum,StockID,WareHID,DocDate,SupplierID,EventTypeID,
					LogAgentID,ShipTypeID,SignDispatchNotes,Priority,NotDispatch,
					ColdType,LargeVolume,FixCarrier,CarrierID,PackID,ShipID,ShipDate,
					Cai,CaiExp,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocLet char(1),DocPto int,DocNum int,StockID int,WareHID int,
						DocDate smalldatetime,SupplierID int,EventTypeID int,LogAgentID int,
						ShipTypeID int,SignDispatchNotes bit,Priority int,NotDispatch bit,
						ColdType int,LargeVolume bit,FixCarrier bit,CarrierID int,
						PackID int,ShipID int,ShipDate datetime,Cai char(14),CaiExp date,
						Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sto].[uspUpdDocsDestructionsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [sto].[uspDelDocsDestructions] 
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
		Delete From [sto].[Destructions]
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

Create Procedure [sto].[uspGetDocsDestructions] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Souser varchar(100),
			@Sql varchar(1000),@Index int=0
		Set @Souser='[sto].[vDopDestructions]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[sto].[vDosDestructions]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sto].[vDocDestructions]'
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

Create Procedure [sto].[uspActDocsDestructions] 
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
		Update [sto].[Destructions] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [sto].[Destructions]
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
