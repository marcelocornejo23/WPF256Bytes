Create Or Alter Procedure [sal].[uspGetDocsDevolutionsDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.PackID,a.ProductID,a.BatchID,a.SerialID,
			a.QtyDis,a.QtyRev,a.QtyDes,a.QtyRdv,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Batch=isnull(c.Batch,''),VtoDate=c.VtoDate,
			BarCode=isnull(c.BarCode,''),LabelPack=isnull(e.LabelCode,''),
			CTempID=isnull(b.CTempID,0),CTempName=isnull(t.Name,''),
			CTempNote=isnull(b.CTempNote,''),
			TraceCode=isnull(d.TraceCode,''),LabelCode=isnull(d.LabelCode,''),
			SerieLength=isnull(d.SerieLength,0),UnitItem=isnull(d.UnitItem,0)
			From [sal].[DevolutionsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [pro].[ProdSerials] d On a.SerialID=d.SerialID
			Left Outer Join [pro].[ProdPacks] e On a.PackID=e.PackID
			Left Outer Join [pro].[ConservationTemps] t On b.CTempID=t.CTempID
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

Create Or Alter Procedure [sal].[uspUpdDocsDevolutionsDetail]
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
			Delete y From [sal].[DevolutionsDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (PackID int,ProductID int,BatchID int,SerialID int) z
					On y.DocID=@DocID 
						and y.PackID=z.PackID and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID and y.SerialID=z.SerialID
				Where DocID=@DocID and z.ProductID is null
			Update [sal].[DevolutionsDetail]
				Set QtyDis=z.QtyDis,QtyRev=z.QtyRev,
					QtyDes=z.QtyDes,QtyRdv=z.QtyRdv
				From [sal].[DevolutionsDetail] y,
				(Select PackID=x.PackID,ProductID=x.ProductID,
					BatchID=x.BatchID,SerialID=x.SerialID,
					QtyDis=x.QtyIng-x.QtyRev-x.QtyDes-x.QtyRdv,
					QtyRev=x.QtyRev,QtyDes=x.QtyDes,QtyRdv=x.QtyRdv
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,SerialID int,
						QtyIng int,QtyRev int,QtyDes int,QtyRdv int) x) z
				Where y.DocID=@DocID 
					and y.PackID=z.PackID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID and y.SerialID=z.SerialID
			Insert Into [sal].[DevolutionsDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,QtyDis,QtyRev,QtyDes,QtyRdv)
				Select @DocID,x.PackID,x.ProductID,x.BatchID,x.SerialID,
					QtyDis=x.QtyIng-x.QtyRev-x.QtyDes-x.QtyRdv,
					x.QtyRev,x.QtyDes,x.QtyRdv
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,SerialID int,
						QtyIng int,QtyRev int,QtyDes int,QtyRdv int) x
					Left Outer Join [sal].[DevolutionsDetail] y On @DocID=y.DocID
						and x.PackID=y.PackID
						and x.ProductID=y.ProductID 
						and x.BatchID=y.BatchID
						and x.SerialID=y.SerialID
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

Create Or Alter Procedure [sal].[uspAddDocsDevolutions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),
	@UserLog varchar(20),@RetVal Varchar(12) output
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
			Insert Into [sal].[Devolutions]
				(IngID,OrdID,DocDate,StockID,CustomerID,Note,CreUser)
				Select IngID,OrdID,DocDate,StockID,CustomerID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (IngID int,OrdID int,DocDate datetime,StockID int,
						CustomerID int,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())	
			Set @RetVal=Convert(char(12),@DocID)
			Exec [sal].[uspUpdDocsDevolutionsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
			Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [sal].[uspUpdDocsDevolutions]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathDetail varchar(100),@UserLog varchar(20)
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
			Update [sal].[Devolutions]
				Set IngID=x.IngID,OrdID=x.OrdID,DocDate=x.DocDate,StockID=x.StockID,
					CustomerID=x.CustomerID,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Devolutions] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,IngID int,OrdID int,DocDate datetime,
						StockID int,CustomerID int,
						Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsDevolutionsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspGetDocsDevolutions] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Declare @Filter varchar(200)=' and CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions]('''+@UserLog+'''))'
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[sal].[vDopDevolutions] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocDevolutions]'
		Set @Sql='Select * From '+@Source+' Where '+@Condition+@Filter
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

Create Or Alter Procedure [sal].[uspDelDocsDevolutions] 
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
		Delete From [sal].[Devolutions]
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

Create Or Alter Procedure [sal].[uspActDocsDevolutions] 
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
		Update [sal].[Devolutions] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Devolutions]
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

Create or Alter View [sal].[vDocDevReceivings]
As
	Select IngID=a.DocID,a.DocDate,a.StockID,b.StdID,b.OrdID,
		c.CustomerID,c.CustomerName,c.CityName,c.ProvCode,
		c.AgentID,c.AgentName,a.Note,
		c.DevLet,c.DevFCE,c.DevPto,c.DevNum
		From [sal].[DevReceivings] a
		Left Outer Join [sal].[DevReceivingsDetail] b On a.DocID=b.DocID
		Left Outer Join [sal].[vDevOrders] c On b.OrdID=c.DocID
		Group By a.DocID,a.DocDate,a.StockID,b.StdID,b.OrdID,
			c.CustomerID,c.CustomerName,c.CityName,c.ProvCode,
			c.AgentID,c.AgentName,a.Note,
			c.DevLet,c.DevFCE,c.DevPto,c.DevNum
GO

Create or Alter Procedure [sal].[uspGetDevolutionsDoc]
(
	@CustomerID int,@AgentID int,
	@DevLet char(1),@DevPto int,@DevNum int,
	@DevFCE bit,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetDevolutionsDoc] 0,0,'',0,0,0,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.IngID,a.DocDate,a.StockID,a.OrdID,
			a.CustomerID,a.CustomerName,a.CityName,a.ProvCode,
			a.AgentID,a.AgentName,a.Note,
			a.DevLet,a.DevFce,a.DevPto,a.DevNum
			From [sal].[vDocDevReceivings] a
			Where a.StdID='' and a.DevNum>0 and
				((@CustomerID=0 or @CustomerID=a.CustomerID)
				or (@AgentID=0 or @AgentID=a.AgentID)
				or (@DevNum=0 or (a.DevLet=@DevLet and a.DevFce=@DevFce and a.DevPto=@DevPto and a.DevNum=@DevNum)))
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetDocsDevolutionsDetailDoc]
(
	@IngID int,@OrdID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.PackID,a.ProductID,a.BatchID,a.SerialID,a.Quantity,
			ProductName=isnull(b.Name,''),Detail=isnull(b.Detail,''),
			Batch=isnull(c.Batch,''),VtoDate=c.VtoDate,
			BarCode=isnull(c.BarCode,''),LabelPack=isnull(e.LabelCode,''),
			CTempID=isnull(b.CTempID,0),CTempName=isnull(t.Name,''),
			CTempNote=isnull(b.CTempNote,''),
			TraceCode=isnull(d.TraceCode,''),LabelCode=isnull(d.LabelCode,''),
			SerieLength=isnull(d.SerieLength,0),UnitItem=isnull(d.UnitItem,0)
			From [sal].[DevReceivingsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [pro].[ProdSerials] d On a.SerialID=d.SerialID
			Left Outer Join [pro].[ProdPacks] e On a.PackID=e.PackID
			Left Outer Join [pro].[ConservationTemps] t On b.CTempID=t.CTempID
			Where a.DocID=@IngID and a.OrdID=@OrdID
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
