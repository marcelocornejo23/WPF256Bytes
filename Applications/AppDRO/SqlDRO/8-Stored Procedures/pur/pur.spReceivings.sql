Create Or Alter Procedure [pur].[uspGetDocsReceivingsDetail]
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
			From [pur].[vReceivingsDetail] a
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

Create or Alter Procedure [pur].[uspUpdDocsReceivingsDetail]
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
			Delete y From [pur].[ReceivingsDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int,BatchID int) z
					On y.DocID=@DocID
					and y.ProductID=z.ProductID
					and y.BatchID=z.BatchID
				Where DocID=@DocID and z.ProductID is null
			Update [pur].[ReceivingsDetail]
				Set Item=z.Item,QtyRem=z.QtyRem,
					SNTInf=z.SNTInf,Serialized=z.Serialized,
					Labelled=z.Labelled
				From [pur].[ReceivingsDetail] y,
				(Select DocID=@DocID,Item=x.Item,
					ProductID=x.ProductID,BatchID=x.BatchID,
					QtyRem=x.QtyRem,
					SNTInf=x.SNTInf,Serialized=x.Serialized,
					Labelled=x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WarehID int,Item int,ProductID int,
						BatchID int,QtyRem int,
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

			Insert Into [pur].[ReceivingsDetail]
				(DocID,WarehID,Item,ProductID,BatchID,QtyRem,
					SNTInf,Serialized,Labelled)
				Select @DocID,x.WarehID,x.Item,x.ProductID,z.BatchID,
					x.QtyRem,x.SNTInf,x.Serialized,x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WarehID int,Item int,ProductID int,
						BatchID int,QtyRem int,
						SNTInf bit,Serialized bit,Labelled bit,
						Batch varchar(20),ExpDate char(4)) x
					Left Outer Join [pur].[ReceivingsDetail] y On @DocID=y.DocID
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
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [pur].[uspAddDocsReceivings]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathOrders varchar(100),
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
			Insert Into [pur].[Receivings]
				(StockID,InvTypeID,FacTypeID,FacItemID,SupplierID,SuppPayID,
					LaboratoryID,AgentID,EventTypeID,DocDate,IngID,IngStd,
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,Priority,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,FacItemID,SupplierID,SuppPayID,
					LaboratoryID,AgentID,EventTypeID,DocDate,
					isnull(IngID,0),isnull(IngStd,0),
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,
					Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,
						FacTypeID int,FacItemID int,SupplierID int,
						SuppPayID int,LaboratoryID int,AgentID int,
						IngID int,IngStd bit,
						EventTypeID int,DocDate smalldatetime,Priority int,
						RemLet char(1),RemPto int,RemNum int,
						InvLet char(1),InvPto int,InvNum int,Note varchar(250),
						StdID char(1),StdCauseID int,StdNote varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [pur].[uspUpdDocsReceivings]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathDetail varchar(100),@XmlPathOrders varchar(100),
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
			Update [pur].[Receivings]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,
					FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,AgentID=x.AgentID,
					EventTypeID=x.EventTypeID,Priority=x.Priority,
					DocDate=x.DocDate,
					IngID=isnull(x.IngID,0),IngStd=isnull(x.IngStd,0),
					RemLet=x.RemLet,RemPto=x.RemPto,RemNum=x.RemNum,
					InvLet=x.InvLet,InvPto=x.InvPto,InvNum=x.InvNum,
					StdID=x.StdID,Note=x.Note,
					StdCauseID=x.StdCauseID,StdNote=x.StdNote,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Receivings] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WarehID int,InvTypeID tinyint,
						FacTypeID int,FacItemID tinyint,
						SupplierID int,SuppPayID int,LaboratoryID int,AgentID int,
						IngID int,IngStd bit,
						EventTypeID int,DocDate smalldatetime,Priority int,
						RemLet char(1),RemPto int,RemNum int,
						InvLet char(1),InvPto int,InvNum int,
						Note varchar(250),StdID char(1),StdCauseID int,StdNote varchar(250))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsReceivingsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [pur].[uspGetDocsReceivings] 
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
				'[pur].[vDopReceivings] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocReceivings]'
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

Create Or Alter Procedure [pur].[uspDelDocsReceivings] 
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
		Delete From [pur].[Receivings]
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

Create Or Alter Procedure [pur].[uspActDocsReceivings] 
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
		Update [pur].[Receivings] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Receivings]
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

Create Or Alter Procedure [pur].[uspGetRegsReceivingsControl]
(
	@InvTypeID int,@Cold bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select b.InvTypeID,InvTypeName=isnull(y.Name,''),
			b.StockID,StockName=isnull(z.Name,''),
			a.DocID,b.DocDate,b.Priority,
			a.ProductID,ProductName=c.Name,c.Detail,c.UnitName,
			a.BatchID,d.Batch,d.ExpDate,
			C.CTempID,CTempName=isnull(e.Name,''),
			c.Labelled,c.Serialized,c.SNTInf,c.HTypeID,c.CTypeID,
			a.QtyRem,a.QtyIng,a.QtyRet,a.QtyDev,
			a.SntApp,a.SntPen,a.SntErr,a.Controlled
		From [pur].[vReceivingsDetail] a
		Left Outer Join [pur].[Receivings] b On a.DocID=b.DocID
		Left Outer Join [pro].[Products] c On a.ProductID=c.ProductID
		Left Outer Join [pro].[Batchs] d On a.BatchID=d.BatchID
		Left Outer Join [pro].[ConservationTemps] e On c.CTempID=e.CTempID
		Left Outer Join [pur].[InvTypes] y On b.InvTypeID=y.InvTypeID
		Left Outer Join [sto].[Stocks] z On b.StockID=z.StockID
		Where a.Controlled=0 
			and b.StdID<>'A'
			and (b.InvTypeID=@InvTypeID or @InvTypeID=0)
			and (@Cold=0 or case when c.CTempID>1 then 1 else 0 end=1)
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

Create Or Alter Procedure [pur].[uspUpdRegsReceivingsControl]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [pur].[ReceivingsDetail]
				Set Controlled=z.Controlled,
					ConDate=case when z.Controlled=1 then getdate() else y.ConDate end,
					ConUser=case when z.Controlled=1 then @UserLog else y.ConUser end
				From [pur].[ReceivingsDetail] y,
				(Select DocID=x.DocID,ProductID=x.ProductID,
					BatchID=x.BatchID,Controlled=x.Controlled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,ProductID int,BatchID int,Controlled bit) x) z
					Where y.DocID=z.DocID
						and y.ProductID=z.ProductID
						and y.BatchID=z.BatchID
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

Create Or Alter Procedure [pur].[uspGetDocReg]
(
	@DocID int,@SupplierID int,
	@RemPto int,@RemNum int,
	@InvPto int,@InvNum int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 DocID,SupplierID,
			RemPto,RemNum,InvPto,InvNum,CreUser,CreDate
			From [pur].[Receivings]
			Where DocID<>@DocID and SupplierID=@SupplierID and
				((RemNum=@RemNum and @RemNum>0) or (InvNum=@InvNum and @InvNum>0))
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

