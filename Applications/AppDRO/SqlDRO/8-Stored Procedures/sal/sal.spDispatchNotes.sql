Create Or Alter Procedure [sal].[uspGetDocsDispatchNotesDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,ProductName=isnull(b.ProductName,''),
			Detail=isnull(b.detail,''),BarCode=isnull(b.BarCode,''),
			a.BatchID,Batch=isnull(c.Batch,''),c.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',
			SerieLength=0,UnitItem=0,
			a.WarehID,a.SNTInf,
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,
			b.HTypeID,b.CTypeID,b.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0)
			From [sal].[DispatchNotesDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='RV'
				and a.DocID=s.DocID
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and a.SerialID=s.SerialID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			a.SerialID,b.TraceCode,b.LabelCode,
			b.SerieLength,b.UnitItem,
			a.WarehID,a.SNTInf,
			c.CTempID,c.CTempName,c.CTempNote,
			b.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0)
			From [sal].[DispatchNotesDetail] a
			Left Outer Join [pro].[vProdSerials] b On a.SerialID=b.SerialID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='RV'
				and a.DocID=s.DocID
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and a.SerialID=s.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack=b.LabelCode,
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			a.SerialID,TraceCode='',LabelCode='',
			SerieLength=0,UnitItem=0,
			a.WarehID,SNTInf=isnull(s.SNTInf,0),
			c.CTempID,c.CTempName,c.CTempNote,
			c.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			c.LaboratoryName,c.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,a.Quantity,a.Note,
			TransNum=isnull(s.TransNum,0)
			From [sal].[DispatchNotesDetail] a
			Left Outer Join [pro].[vProdPacks] b On a.PackID=b.PackID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join (Select x.PackID,y.SNTInf,y.TransNum,row_number()
				Over (Partition by x.PackID,y.SNTInf,y.TransNum 
					Order By y.TransNum) as rn
				From [pro].[ProdPackSerials] x
				Left Outer Join [sto].[Transactions] y On y.DocTyp='RV'
					and y.DocID=y.DocID
					and x.SerialID=y.SerialID
					Group By x.PackID,y.SNTInf,y.TransNum) s On a.PackID=s.PackID
						and s.rn=1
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

Create Or Alter Procedure [sal].[uspGetDocsDispatchNotesDPacks]
(
	@DocID int,@PackID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.OrdID,a.DesTyp,a.DesID,a.Item,
			a.PackID,LabelPack='',
			a.ProductID,b.ProductName,b.Detail,b.BarCode,
			a.BatchID,Batch=b.BatchName,b.VtoDate,
			b.SerialID,b.TraceCode,b.LabelCode,
			b.SerieLength,b.UnitItem,
			a.WarehID,b.SNTInf,
			c.CTempID,c.CTempName,c.CTempNote,
			b.Troquel,c.Certificate,
			c.HTypeID,c.CTypeID,c.Units,
			b.LaboratoryName,b.DrugName,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.AverageCost,a.UnitPCost,Quantity=b.UnitItem,a.Note,
			TransNum=isnull(s.TransNum,0)
			From [sal].[DispatchNotesDetail] a
			Left Outer Join [pro].[ProdPackSerials] p On a.PackID=p.PackID
			Left Outer Join [pro].[vProdSerials] b On p.SerialID=b.SerialID
			Left Outer Join [pro].[vProductsInf] c On a.ProductID=c.ProductID
			Left Outer Join [sto].[Transactions] s On s.DocTyp='RV'
				and a.DocID=s.DocID
				and a.ProductID=s.ProductID and a.BatchID=s.BatchID
				and b.SerialID=s.SerialID
			Where a.DocID=@DocID and a.PackID=@PackID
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

Create Or Alter Procedure [sal].[uspDelDocsDispatchNotes] 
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
		Delete From [sal].[DispatchNotes]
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

Create Or Alter Procedure [sal].[uspGetDocsDispatchNotes] 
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
				'[sal].[vDopDispatchNotes] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocDispatchNotes]'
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

Create Or Alter Procedure [sal].[uspActDocsDispatchNotes] 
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
		Update [sal].[DispatchNotes] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[DispatchNotes]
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
