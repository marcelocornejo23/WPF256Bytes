IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsQuoteRequestsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsQuoteRequestsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsQuoteRequestsDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsQuoteRequestsDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsQuoteRequests]
GO

Create Procedure [pur].[uspGetDocsQuoteRequestsDetail]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,
			ProductName=isnull(b.Name,''),Detail=isnull(b.detail,''),
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,
			a.QtyOrd,a.QtyCot,a.NoCost,a.Canceled
			From [pur].[QuoteRequestsDetail] a
			Left Outer Join [pro].[Products] b On a.ProductID=b.ProductID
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

Create Procedure [pur].[uspUpdDocsQuoteRequestsDetail]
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
			Delete From [pur].[QuoteRequestsDetail] 
				Where DocID=@DocID
			Insert Into [pur].[QuoteRequestsDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,QtyOrd,QtyCot,NoCost,Canceled)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.QtyOrd,x.QtyCot,
					x.NoCost,x.Canceled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtyOrd int,QtyCot int,
						NoCost bit,Canceled bit) x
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

Create Procedure [pur].[uspGetQuoteRequests]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocQuoteRequests] a
End	
GO

Create Procedure [pur].[uspAddDocsQuoteRequests]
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
			Insert Into [pur].[QuoteRequests]
				(StockID,InvTypeID,FacTypeID,SupplierID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					DiscFinc,DecPrice,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					DiscFinc,DecPrice,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,LaboratoryID int,DecPrice tinyint,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,
						DiscFinc smallmoney,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsQuoteRequestsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspUpdDocsQuoteRequests]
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
			Update [pur].[QuoteRequests]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,DecPrice=x.DecPrice,
					LaboratoryID=x.LaboratoryID,PayTypeID=x.PayTypeID,
					DaysExp=x.DaysExp,DaysFin=x.DaysFin,DocDate=x.DocDate,
					DiscFinc=x.DiscFinc,StdID=x.StdID,Note=x.Note,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[QuoteRequests] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,DecPrice tinyint,
						DocDate smalldatetime,Priority tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsQuoteRequestsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsQuoteRequests] 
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
		Delete From [pur].[QuoteRequests]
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

Create Procedure [pur].[uspGetDocsQuoteRequests] 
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
				'[pur].[vDopQuoteRequests] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocQuoteRequests]'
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

Create Procedure [pur].[uspActDocsQuoteRequests] 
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
		Update [pur].[QuoteRequests] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[QuoteRequests]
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