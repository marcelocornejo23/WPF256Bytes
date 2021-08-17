Create Or Alter Procedure [pur].[uspGetDocsDevolutionsDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.OrdID,a.Item,a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack='',a.ProductID,ProductName=isnull(c.Name,''),
			Detail=isnull(c.detail,''),BarCode=isnull(c.BarCode,''),
			LaboratoryID=isnull(c.LaboratoryID,0),LaboratoryName=isnull(c.LaboratoryName,''),
			CTempID=isnull(c.CTempID,0),CTempName=isnull(c.CTempName,''),CTempNote=isnull(c.CTempNote,''),
			HTypeID=isnull(c.HTypeID,0),
			CTypeID=isnull(c.CTypeID,0),
			STypeID=isnull(c.STypeID,0),
			a.BatchID,Batch=isnull(d.Batch,''),VtoDate=d.VtoDate,
			a.SerialID,a.PListID,
			TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=0,a.Quantity,a.SNTInf,a.OrdID,
			TransNum=0
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProducts] c On a.ProductID=c.ProductID
			Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
			Where a.DocID=@DocID and a.PackID=0 and a.SerialID=0
		Union
		Select a.DocID,a.OrdID,a.Item,a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack='',
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			LaboratoryID=isnull(c.LaboratoryID,0),LaboratoryName=isnull(c.LaboratoryName,''),
			CTempID=isnull(c.CTempID,0),CTempName=isnull(c.CTempName,''),CTempNote=isnull(c.CTempNote,''),
			HTypeID=isnull(c.HTypeID,0),
			CTypeID=isnull(c.CTypeID,0),
			STypeID=isnull(c.STypeID,0),
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,a.PListID,
			c.TraceCode,c.LabelCode,c.SerieLength,
			c.UnitItem,a.Quantity,a.SNTInf,a.OrdID,
			TransNum=isnull(z.TransNum,0)
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdSeries] c On a.SerialID=c.SerialID
			Left Outer Join [sto].[Transactions] z On z.Doc='DC'
				and a.DocID=z.DocID and a.SerialID=z.SerialID
			Where a.DocID=@DocID and a.SerialID<>0
		Union
		Select a.DocID,a.OrdID,a.Item,a.WarehID,WarehName=isnull(b.Name,''),
			a.PackID,LabelPack=c.LabelCode,
			a.ProductID,c.ProductName,c.Detail,c.BarCode,
			LaboratoryID=isnull(c.LaboratoryID,0),LaboratoryName=isnull(c.LaboratoryName,''),
			CTempID=isnull(c.CTempID,0),CTempName=isnull(c.CTempName,''),CTempNote=isnull(c.CTempNote,''),
			HTypeID=isnull(c.HTypeID,0),
			CTypeID=isnull(c.CTypeID,0),
			STypeID=isnull(c.STypeID,0),
			a.BatchID,Batch=c.BatchName,c.VtoDate,
			a.SerialID,a.PListID,
			TraceCode='',LabelCode='',SerieLength=0,
			UnitItem=UnitPack,a.Quantity,a.SNTInf,a.OrdID,
			TransNum=isnull(z.TransNum,0)
			From [pur].[DevolutionsDetail] a
			Left Outer Join [sto].[Warehouses] b On a.WarehID=b.WarehID
			Left Outer Join [pro].[vProdPacks] c On a.PackID=c.PackID
			Left Outer Join [sto].[Transactions] z On z.Doc='DC'
				and a.DocID=z.DocID and a.SerialID=z.SerialID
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

Create Or Alter Procedure [pur].[uspDelDocsDevolutions] 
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
		Delete From [pur].[Devolutions]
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

Create Or Alter Procedure [pur].[uspGetDocsDevolutions] 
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
		Set @Souser='[pur].[vDopDevolutions]'
		Set @Index=CharIndex('packid',Lower(@Condition))
		if @Index<=0
			Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index<=0
			Begin
				Set @Index=CharIndex('serialid',Lower(@Condition))
				Set @Souser='[pur].[vDosDevolutions]'
			End
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+ @Souser + ' Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocDevolutions]'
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

Create Or Alter Procedure [pur].[uspActDocsDevolutions] 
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
		Update [pur].[Devolutions] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Devolutions]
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

