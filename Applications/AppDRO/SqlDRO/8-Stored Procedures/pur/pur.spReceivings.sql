IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsReceivingsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsReceivingsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsReceivingsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsReceivingsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsReceivings]
GO

Create Procedure [pur].[uspGetDocsReceivingsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,a.WareHID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.BatchID,Batch=isnull(c.Batch,''),ExpDate=c.ExpDate,
			a.QtyRem,a.QtyIng,a.QtyDev,a.QtySer,
			a.Controlled,a.ConUser,a.ConDate,a.Retained,
			a.SNTInf,a.Serialized,a.Labelled
			From [pur].[ReceivingsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
			Left Outer Join [pro].[Batchs] c On a.BatchID=c.BatchID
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

Create Procedure [pur].[uspUpdDocsReceivingsDetail]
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
			Delete From [pur].[ReceivingsDetail] 
				Where DocID=@DocID
			Insert Into [pur].[ReceivingsDetail]
				(DocID,WareHID,Item,ProductID,BatchID,QtyRem,QtyIng,QtyDev,
					SNTInf,Serialized,Labelled)
				Select @DocID,x.WareHID,x.Item,x.ProductID,x.BatchID,
					x.QtyRem,x.QtyIng,x.QtyDev,
					x.SNTInf,x.Serialized,x.Labelled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (WareHID int,Item int,ProductID int,
						BatchID int,QtyRem int,QtyIng int,QtyDev int,
						SNTInf bit,Serialized bit,Labelled bit) x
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

Create Procedure [pur].[uspGetReceivings]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,
		stdid,detour,complaint,ticket
		From [pur].[vDocReceivings] a
End	
GO

Create Procedure [pur].[uspAddDocsReceivings]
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
				(StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,LogAgentID,CarrierID,EventTypeID,DocDate,
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,Priority,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,LogAgentID,CarrierID,EventTypeID,DocDate,
					RemLet,RemPto,RemNum,InvLet,InvPto,InvNum,
					StdID,StdCauseID,StdNote,
					Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,SupplierID int,
						SuppPayID int,LaboratoryID int,LogAgentID int,CarrierID int,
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

Create Procedure [pur].[uspUpdDocsReceivings]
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
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,LogAgentID=x.LogAgentID,
					EventTypeID=x.EventTypeID,Priority=x.Priority,DocDate=x.DocDate,
					RemLet=x.RemLet,RemPto=x.RemPto,RemNum=x.RemNum,
					InvLet=x.InvLet,InvPto=x.InvPto,InvNum=x.InvNum,
					CarrierID=x.CarrierID,StdID=x.StdID,Note=x.Note,
					StdCauseID=x.StdCauseID,StdNote=x.StdNote,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Receivings] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,WareHID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,LogAgentID int,
						CarrierID int,EventTypeID int,DocDate smalldatetime,Priority int,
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

Create Procedure [pur].[uspDelDocsReceivings] 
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

Create Procedure [pur].[uspGetDocsReceivings] 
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

Create Procedure [pur].[uspActDocsReceivings] 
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
		Update [pur].[Receivings] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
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