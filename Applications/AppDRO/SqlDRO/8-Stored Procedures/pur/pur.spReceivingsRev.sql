Create or Alter Procedure [pur].[uspGetReceivingsRev]
(
	@IngID int,@UserLog varchar(20)
)
As
--Exec [pur].[uspGetReceivingsRev] 0,'MC'
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select IngID=DocID,InvTypeID,FacTypeID,FacItemID,EventTypeID,StockID,
			DocDate,SupplierID,SupplierName,SuppPayID,CityName,ProvCode,
			AgentID,AgentName,AgentCityName,AgentProvCode,AgentAddress,
			AgentAddressNote,AgentPostalCode,AgentCuit,AgentGln,AgentTypeName,
			LaboratoryID,LaboratoryName,CarrierID,CarrierName,
			RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,Priority,Note
			From [pur].[vDocReceivings]
			Where DocID in 
				(Select a.DocID 
					From [pur].[Receivings] a
					Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
					Where a.StdID<>'A' and b.Controlled=0
						and a.DocID In (
						Select a.DocID 
							From [pur].[Receivings] a
							Left Outer Join [pur].[ReceivingsDetail] b On a.DocID=b.DocID
							Where a.StdID<>'A' 
								and (b.Incidence=1 or (@IngID>0 and a.DocID=@IngID))
						)
					Group By a.DocID)
				and (@IngID=0 or @IngID=DocID)
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pur].[uspGetDocsReceivingsRevDetailDoc]
(
	@IngID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			b.Gtin,b.Troquel,b.Certificate,b.CTempID,b.CTypeID,
			b.HTypeID,b.Units,DrugName=isnull(d.Name,''),
			LaboratoryName=isnull(e.Name,'')
			From [pur].[vReceivingsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
			Left Outer Join [alf].[Drugs] d On b.DrugID=d.DrugID
			Left Outer Join [alf].[Laboratories] e On b.LaboratoryID=e.LaboratoryID
			Where a.DocID=@IngID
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

Create Or Alter Procedure [pur].[uspGetDocsReceivingsRevDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.*,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			b.Gtin,b.Troquel,b.Certificate,b.CTempID,b.CTypeID,
			b.HTypeID,b.Units,DrugName=isnull(d.Name,''),
			LaboratoryName=isnull(e.Name,'')
			From [pur].[vReceivingsRevDetail] a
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

Create or Alter Procedure [pur].[uspUpdDocsReceivingsRevDetail]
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
			Delete y From [pur].[ReceivingsRevDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int,BatchID int,SerialID int) z
					On y.DocID=@DocID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
					and y.SerialID=z.SerialID
				Where DocID=@DocID and z.ProductID is null
			Update [pur].[ReceivingsRevDetail]
				Set QtyAnn=z.QtyAnn,QtyDev=z.QtyDev,
					QtyDes=z.QtyDes,QtySto=z.QtySto,
					Finalized=z.Finalized
				From [pur].[ReceivingsRevDetail] y,
				(Select DocID=@DocID,ProductID=x.ProductID,
					BatchID=x.BatchID,SerialID=x.SerialID,
					QtyAnn=x.QtyAnn,QtyDev=x.QtyDev,
					QtyDes=x.QtyDes,QtySto=x.QtySto,
					Finalized=x.Finalized
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,SerialID int,
						QtyAnn int,QtyDev int,QtyDes int,QtySto int,
						Finalized bit) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID and y.SerialID=z.SerialID

			Insert Into [pur].[ReceivingsRevDetail]
				(DocID,ProductID,BatchID,SerialID,
					QtyAnn,QtyDev,QtyDes,QtySto,Finalized)
				Select @DocID,x.ProductID,x.BatchID,x.SerialID,
					x.QtyAnn,x.QtyDev,x.QtyDes,x.QtySto,x.Finalized
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ProductID int,BatchID int,SerialID int,
						QtyAnn int,QtyDev int,QtyDes int,QtySto int,
						Finalized bit) x
					Left Outer Join [pur].[ReceivingsRevDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID
						and x.BatchID=y.BatchID
						and x.SerialID=y.SerialID
					Where (x.QtyAnn+x.QtyDev+x.QtyDes+x.QtySto>0 or x.Finalized=1)
						and y.DocID is null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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

Create Or Alter Procedure [pur].[uspAddDocsReceivingsRev]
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
			Insert Into [pur].[ReceivingsRev]
				(IngID,Note,CreUser)
				Select IngID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (IngID int,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsRevDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [pur].[uspUpdDocsReceivingsRev]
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
			Update [pur].[ReceivingsRev]
				Set IngID=x.IngID,StdID=x.StdID,Note=x.Note,
					StdCauseID=x.StdCauseID,StdNote=x.StdNote,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[ReceivingsRev] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,IngID int,Note varchar(250),
						StdID char(1),StdCauseID int,StdNote varchar(250))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsRevDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [pur].[uspDelDocsReceivingsRev] 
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
		Delete From [pur].[ReceivingsRev]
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

Create Or Alter Procedure [pur].[uspGetDocsReceivingsRev] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Sql varchar(1000),@Index int=0
		Set @Index=CharIndex('productid',Lower(@Condition))
		if @Index>0
			Set @Condition=substring(@Condition,1,@Index-1)+
				'DocID In (Select DocID From '+
				'[pur].[vDopReceivingsRev] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocReceivingsRev]'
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

Create Or Alter Procedure [pur].[uspActDocsReceivingsRev] 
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
		Update [pur].[ReceivingsRev] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[ReceivingsRev]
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

