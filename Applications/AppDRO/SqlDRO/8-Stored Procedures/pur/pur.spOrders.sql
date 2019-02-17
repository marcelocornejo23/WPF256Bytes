IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsOrdersDetail]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsOrdersDetail]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspAddDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspAddDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspDelDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspDelDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspActDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspActDocsOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDocsOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDocsOrders]
GO

Create Procedure [pur].[uspGetDocsOrdersDetail]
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
			a.QtySeg,a.QtyRep,QtyOrd=a.QtySeg+a.QtyRep,
			a.IngSeg,a.IngRep,IngOrd=a.IngSeg+a.IngRep,
			a.NoCost,a.Canceled
			From [pur].[OrdersDetail] a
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

Create Procedure [pur].[uspUpdDocsOrdersDetail]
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
			Delete From [pur].[OrdersDetail] 
				Where DocID=@DocID
			Insert Into [pur].[OrdersDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,QtySeg,QtyRep,IngSeg,IngRep,NoCost,Canceled)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.QtySeg,x.QtyRep,
					x.IngSeg,x.IngRep,x.NoCost,x.Canceled
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtySeg int,QtyRep int,IngSeg int,IngRep int,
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

Create Procedure [pur].[uspGetOrders]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocOrders] a
End	
GO

Create Procedure [pur].[uspAddDocsOrders]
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
			Insert Into [pur].[Orders]
				(StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,DaysExp,DaysFin,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,DecPrice tinyint,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspUpdDocsOrders]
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
			Update [pur].[Orders]
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,PayTypeID=x.PayTypeID,
					DaysExp=x.DaysExp,DaysFin=x.DaysFin,DocDate=x.DocDate,
					Discount1=x.Discount1,Discount2=x.Discount2,
					DiscFinc=x.DiscFinc,StdID=x.StdID,Note=x.Note,
					DecPrice=x.DecPrice,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Orders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,FacTypeID int,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,DaysExp int,DaysFin int,
						DocDate smalldatetime,Priority tinyint,DecPrice tinyint,
						Discount1 smallmoney,Discount2 smallmoney,
						DiscFinc smallmoney,Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [pur].[uspUpdDocsOrdersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Procedure [pur].[uspDelDocsOrders] 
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
		Delete From [pur].[Orders]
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

Create Procedure [pur].[uspGetDocsOrders] 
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
				'[pur].[vDopOrders] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[pur].[vDocOrders]'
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

Create Procedure [pur].[uspActDocsOrders] 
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
		Update [pur].[Orders] 
			Set StdID=case when @Active=0 then 'A' else ' ' end,
				UpdUser=@UserLog,UpdDate=getdate() 
			From [pur].[Orders]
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