Create or Alter View [sal].[vDevOrdersDetSum]
As
Select a.DocID,a.DevID,a.DevLet,b.ProductID,b.BatchID,
	b.SerialID,QtyOrd=sum(b.QtyOrd),QtyIng=sum(b.QtyIng)	
	From [sal].[DevOrders] a
	Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
	Where a.StdID<>'A'
	Group By a.DocID,a.DevID,a.DevLet,b.ProductID,b.BatchID,b.SerialID
GO

Create or Alter Procedure [sal].[uspGetDevOrdersDoc]
(
	@DocLet char(1),@DocPto int,@DocNum int,
	@DocFCE bit,@SerialID int,@UserLog varchar(20)
)
As
--Exec [sal].[uspGetDevOrdersDoc] '',0,0,0,100332989,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @SerialID<>0
			Select Top 1 @DocFCE=case when a.Doc='FV' then 
				case when c.CbteTipo>199 then 1 else 0 end else 0 end,
				@DocLet=case when a.Doc='RV' then b.DocLet 
				when a.Doc='FV' then c.DocLet when a.Doc='AN' then 'X' end,
				@DocPto=case when a.Doc='RV' then b.DocPto 
				when a.Doc='FV' then c.DocPto when a.Doc='AN' then 0 end,
				@DocNum=case when a.Doc='RV' then b.DocNum 
				when a.Doc='FV' then c.DocNum when a.Doc='AN' then c.DocID end
				From [sto].[Transactions] a
				Left Outer Join [sal].[DispatchNotes] b On a.Doc='RV' and a.DocID=b.DocID
				Left Outer Join [sal].[Invoices] c On a.Doc='FV' and a.DocID=c.DocID
				Left Outer Join [sto].[AdjustmentsNeg] d On a.Doc='AN' and a.DocID=d.DocID
				Where a.SerialID=@SerialID
					and a.Doc In ('RV','FV','AN')
				Order By a.UpdDate Desc
		If @DocLet='R'
			Select a.DocID,a.DocLet,a.DocPto,a.DocNum,DocFCE=0,a.StockID,
				a.CustomerID,CustomerName=isnull(b.Name,''),Cuit=isnull(b.Cuit,''),
				a.AgentID,AgentName=isnull(c.Name,''),
				AgentAddress=isnull(c.Address,''),
				AgentAddressNote=isnull(c.AddressNote,''),
				AgentProvCode=isnull(c.ProvCode,''),
				AgentCityName=isnull(c.CityName,''),
				AgentPostalCode=isnull(c.PostalCode,''),
				AgentCuit=isnull(c.cuit,''),
				AgentGln=isnull(c.Gln,''),
				e.CarrierID,CarrierName=isnull(e.Name,''),
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.Quantity,QtyDev=isnull(y.QtyOrd,0),
				QtpDev=isnull(z.QtyOrd,0),f.SNTInf
				From [sal].[DispatchNotes] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
				Left Outer Join [sal].[WorkOrders] d On a.WorkID=d.WorkID
				Left Outer Join [log].[Carriers] e On d.CarrierID=e.CarrierID
				Left Outer Join [sal].[DispatchNotesDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') y On a.DocID=y.DevID 
						and f.ProductID=y.ProductID 
						and f.BatchID=y.BatchID and f.SerialID=y.SerialID
				Left Outer Join [sal].[vDevOrdersDetSum] z On z.DevLet='R'
					and a.DocID=z.DevID
					and f.ProductID=z.ProductID and f.BatchID=z.BatchID
					and f.SerialID<>0 and z.SerialID=0
				Where a.DocPto=@DocPto and a.DocNum=@DocNum
		If @DocLet='C' or @DocLet='A' or @DocLet='B' 
			Select a.DocID,a.DocLet,a.DocPto,a.DocNum,
				DocFCE=case when a.CbteTipo<200 then 0 else 1 end,a.StockID,
				a.CustomerID,CustomerName=isnull(b.Name,''),Cuit=isnull(b.Cuit,''),
				a.AgentID,AgentName=isnull(c.Name,''),
				AgentAddress=isnull(c.Address,''),
				AgentAddressNote=isnull(c.AddressNote,''),
				AgentProvCode=isnull(c.ProvCode,''),
				AgentCityName=isnull(c.CityName,''),
				AgentPostalCode=isnull(c.PostalCode,''),
				AgentCuit=isnull(c.cuit,''),
				AgentGln=isnull(c.Gln,''),
				e.CarrierID,CarrierName=isnull(e.Name,''),
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.Quantity,QtyDev=isnull(y.QtyOrd,0),
				QtpDev=isnull(z.QtyOrd,0),f.SNTInf
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
				Left Outer Join [sal].[WorkOrders] d On a.WorkID=d.WorkID
				Left Outer Join [log].[Carriers] e On d.CarrierID=e.CarrierID
				Left Outer Join [sal].[InvoicesDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') y On a.DocID=y.DevID 
						and f.ProductID=y.ProductID 
						and f.BatchID=y.BatchID and f.SerialID=y.SerialID
				Left Outer Join [sal].[vDevOrdersDetSum] z On z.DevLet In ('A','B','C')
					and a.DocID=z.DevID
					and f.ProductID=z.ProductID and f.BatchID=z.BatchID
					and f.SerialID<>0 and z.SerialID=0
				Where a.Doc='FC' and a.DocPto=@DocPto and a.DocNum=@DocNum
					and case when @DocFCE=0 and a.CbteTipo<200 then 1
						when @DocFCE=1 and a.CbteTipo>199 then 1 else 0 end=1
		If @DocLet='X'
			Select a.DocID,DocLet='X',DocPto=0,DocNum=a.DocID,DocFCE=0,a.StockID,
				CustomerID=0,CustomerName='',Cuit='',AgentID=0,AgentName='',
				AgentAddress='',AgentAddressNote='',AgentProvCode='',
				AgentCityName='',AgentPostalCode='',AgentCuit='',AgentGln='',
				CarrierID=0,CarrierName='',
				f.ProductID,ProductName=isnull(g.Name,''),Detail=isnull(g.Detail,''),
				f.BatchID,h.Batch,h.VtoDate,
				f.SerialID,i.TraceCode,i.LabelCode,i.SerieLength,i.UnitItem,
				QtyDoc=f.QtyNeg,QtyDev=isnull(y.QtyOrd,0),
				QtpDev=isnull(z.QtyOrd,0),SNTInf=0
				From [sto].[AdjustmentsNeg] a
				Left Outer Join [sto].[AdjustmentsNegDetail] f On a.DocID=f.DocID
				Left Outer Join [pro].[Products] g On f.ProductID=g.ProductID
				Left Outer Join [pro].[Batchs] h On f.BatchID=h.BatchID
				Left Outer Join [pro].[ProdSerials] i On f.SerialID=i.SerialID
				Left Outer Join (Select a.DevID,b.ProductID,b.BatchID,
					b.SerialID,b.QtyOrd	From [sal].[DevOrders] a
					Left Outer Join [sal].[DevOrdersDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A') y On a.DocID=y.DevID 
						and f.ProductID=y.ProductID 
						and f.BatchID=y.BatchID and f.SerialID=y.SerialID
				Left Outer Join [sal].[vDevOrdersDetSum] z On z.DevLet='X'
					and a.DocID=z.DevID
					and f.ProductID=z.ProductID and f.BatchID=z.BatchID
					and f.SerialID<>0 and z.SerialID=0
				Where a.DocID=@DocNum
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetDocsDevOrdersDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select x.DocID,x.DevID,x.ProductID,x.BatchID,x.SerialID,x.SNTInf,x.QtyDoc,
			ProductName=isnull(a.Name,''),Detail=isnull(a.Detail,''),
			Batch=isnull(b.Batch,''),VtoDate=b.VtoDate,
			TraceCode=isnull(c.TraceCode,''),LabelCode=isnull(c.LabelCode,''),
			SerieLength=isnull(c.SerieLength,0),UnitItem=isnull(c.UnitItem,0),
			QtyOrd=isnull(d.QtyOrd,0),QtyIng=isnull(d.QtyIng,0),
			QtpOrd=isnull(e.QtyOrd,0),QtpIng=isnull(e.QtyIng,0),
			QtyDev=isnull(f.QtyOrd,0),QtpDev=isnull(g.QtyOrd,0)
		From (
			Select a.DocID,a.DevID,b.ProductID,b.BatchID,b.SerialID,b.SNTInf,QtyDoc=b.Quantity
				From [sal].[DevOrders] a
				Left Outer Join [sal].[DispatchNotesDetail] b On a.DevID=b.DocID
				Where a.DocID=@DocID and a.DevLet='R'
			Union
			Select a.DocID,a.DevID,b.ProductID,b.BatchID,b.SerialID,b.SNTInf,QtyDoc=b.Quantity
				From [sal].[DevOrders] a
				Left Outer Join [sal].[InvoicesDetail] b On a.DevID=b.DocID
				Where a.DocID=@DocID and a.DevLet In ('A','B','C')
			Union
			Select a.DocID,a.DevID,b.ProductID,b.BatchID,b.SerialID,SNTInf=0,QtyDoc=b.QtyNeg
				From [sal].[DevOrders] a
				Left Outer Join [sto].[AdjustmentsNegDetail] b On a.DevID=b.DocID
				Where a.DocID=@DocID and a.DevLet='X'
			) x
		Left Outer Join [pro].[Products] a On x.ProductID=a.ProductID
		Left Outer Join [pro].[Batchs] b On x.BatchID=b.BatchID
		Left Outer Join [pro].[ProdSerials] c On x.SerialID=c.SerialID
		Left Outer Join [sal].[DevOrdersDetail] d On x.DocID=d.DocID
			and d.ProductID=x.ProductID and d.BatchID=x.BatchID
			and d.SerialID=x.SerialID
		Left Outer Join [sal].[DevOrdersDetail] e On x.DocID=e.DocID
			and e.ProductID=x.ProductID and e.BatchID=x.BatchID
			and e.SerialID=0 and x.SerialID>0
		Left Outer Join [sal].[vDevOrdersDetSum] f On x.DevID=f.DevID
			and f.DocID<>x.DocID
			and f.ProductID=x.ProductID and f.BatchID=x.BatchID
			and f.SerialID=x.SerialID
		Left Outer Join [sal].[vDevOrdersDetSum] g On x.DevID=g.DevID
			and g.DocID<>x.DocID
			and g.ProductID=x.ProductID and g.BatchID=x.BatchID
			and g.SerialID=0 and x.SerialID>0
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

Create Or Alter Procedure [sal].[uspUpdDocsDevOrdersDetail]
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
			Delete y From [sal].[DevOrdersDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int,BatchID int,SerialID int) z
					On y.DocID=@DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID and y.SerialID=z.SerialID
				Where DocID=@DocID and z.ProductID is null
			Update [sal].[DevOrdersDetail]
				Set QtyOrd=z.QtyOrd
				From [sal].[DevOrdersDetail] y,
				(Select ProductID=x.ProductID,BatchID=x.BatchID,
					SerialID=x.SerialID,QtyOrd=x.QtyOrd
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,
						SerialID int,QtyOrd int) x) z
				Where y.DocID=@DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID and y.SerialID=z.SerialID
			Insert Into [sal].[DevOrdersDetail]
				(DocID,PackID,ProductID,BatchID,SerialID,QtyOrd)
				Select @DocID,x.PackID,x.ProductID,x.BatchID,x.SerialID,x.QtyOrd
					From OpenXml (@iDoc,@XmlPath,2) 
					With (PackID int,ProductID int,BatchID int,
						SerialID int,QtyOrd int) x
					Left Outer Join [sal].[DevOrdersDetail] y On @DocID=y.DocID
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

Create Or Alter Procedure [sal].[uspAddDocsDevOrders]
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
			Insert Into [sal].[DevOrders]
				(DevLet,DevID,DocDate,StockID,CustomerID,AgentID,CarrierID,
					DOrdTypeID,Recall,DocCauseID,Priority,SNTCancel,InTransit,
					FileName,Note,CreUser)
				Select DevLet,DevID,DocDate,StockID,CustomerID,AgentID,CarrierID,
					DOrdTypeID,Recall,DocCauseID,Priority,SNTCancel,InTransit,
					FileName,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DevLet char(1),DevID int,DocDate datetime,StockID int,
						CustomerID int,AgentID int,CarrierID int,DOrdTypeID int,
						Recall bit,DocCauseID int,Priority int,
						SNTCancel bit,InTransit bit,
						FileName varchar(50),Note varchar(250))		
			Set @DocID=(Select Scope_Identity())	
			Set @RetVal=Convert(char(12),@DocID)
			Exec [sal].[uspUpdDocsDevOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspUpdDocsDevOrders]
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
			Select @DocID=DocID
				From OpenXml (@iDoc,@XmlPath,2) With (DocID int)
			Update [sal].[DevOrders]
				Set DevLet=x.DevLet,DevID=x.DevID,DocDate=x.DocDate,
					StockID=x.StockID,CustomerID=x.CustomerID,
					AgentID=x.AgentID,CarrierID=x.CarrierID,
					DOrdTypeID=x.DOrdTypeID,Priority=x.Priority,
					SNTCancel=x.SNTCancel,InTransit=x.InTransit,
					DocCauseID=x.DocCauseID,FileName=x.FileName,
					StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[DevOrders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,DevLet char(1),DevID int,DocDate datetime,
						StockID int,CustomerID int,AgentID int,CarrierID int,
						DOrdTypeID int,Recall bit,DocCauseID int,SNTCancel bit,
						InTransit bit,Priority int,FileName varchar(50),
						Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsDevOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspGetDocsDevOrders] 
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
				'[sal].[vDopDevOrders] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocDevOrders]'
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

Create Or Alter Procedure [sal].[uspDelDocsDevOrders] 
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
		Delete From [sal].[DevOrders]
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

Create Or Alter Procedure [sal].[uspActDocsDevOrders] 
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
		Update [sal].[DevOrders] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[DevOrders]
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

