Create Or Alter Procedure [pur].[uspGetDocsOrdersDetail]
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
			a.NoCost,a.Canceled,a.Note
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

Create Or Alter Procedure [pur].[uspUpdDocsOrdersDetail]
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
			Delete a From [pur].[OrdersDetail] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (DocID int,ProductID int,NoCost bit) x
					On a.DocID=x.DocID and a.ProductID=x.ProductID
						and a.NoCost=x.NoCost
				Where DocID=@DocID and x.ProductID is null
			Update [pur].[OrdersDetail]
				Set Item=z.Item,ExpDate=z.ExpDate,UnitPrice=z.UnitPrice,
					Disc1=z.Disc1,Disc2=z.Disc2,DecPrice=z.DecPrice,
					QtySeg=z.QtySeg,QtyRep=z.QtyRep,
					IngSeg=z.IngSeg,IngRep=z.IngRep,
					Canceled=z.Canceled,Note=z.Note
				From [pur].[OrdersDetail] y,
				(Select DocID=@DocID,Item=x.Item,ProductID=x.ProductID,
					ExpDate=x.ExpDate,UnitPrice=x.UnitPrice,
					Disc1=x.Disc1,Disc2=x.Disc2,DecPrice=x.DecPrice,
					QtySeg=x.QtySeg,QtyRep=x.QtyRep,
					IngSeg=x.IngSeg,IngRep=x.IngRep,NoCost=x.NoCost,
					Canceled=x.Canceled,Note=x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtySeg int,QtyRep int,IngSeg int,IngRep int,
						NoCost bit,Canceled bit,Note varchar(250)) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.NoCost=z.NoCost
			Insert Into [pur].[OrdersDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,QtySeg,QtyRep,IngSeg,IngRep,NoCost,Canceled,Note)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.QtySeg,x.QtyRep,
					x.IngSeg,x.IngRep,x.NoCost,x.Canceled,x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,Item int,ProductID int,ExpDate char(4),
						UnitPrice money,Disc1 smallmoney,
						Disc2 smallmoney,DecPrice tinyint,
						QtySeg int,QtyRep int,IngSeg int,IngRep int,
						NoCost bit,Canceled bit,Note varchar(250)) x
					Left Outer Join [pur].[OrdersDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID 
						and x.NoCost=y.NoCost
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

Create Or Alter Procedure [pur].[uspAddDocsOrders]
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
				(StockID,InvTypeID,FacTypeID,FacItemID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,PayMethID,DaysVal,DaysDue,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,FacItemID,SupplierID,SuppPayID,
					LaboratoryID,PayTypeID,PayMethID,DaysVal,DaysDue,DocDate,Priority,
					Discount1,Discount2,DiscFinc,DecPrice,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,
						FacTypeID int,FacItemID tinyint,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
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

Create Or Alter Procedure [pur].[uspUpdDocsOrders]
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
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,
					FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					SupplierID=x.SupplierID,SuppPayID=x.SuppPayID,
					LaboratoryID=x.LaboratoryID,PayTypeID=x.PayTypeID,
					PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysDue=x.DaysDue,DocDate=x.DocDate,
					Discount1=x.Discount1,Discount2=x.Discount2,
					DiscFinc=x.DiscFinc,StdID=x.StdID,Note=x.Note,
					DecPrice=x.DecPrice,UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Orders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,
						FacTypeID int,FacItemID tinyint,
						SupplierID int,SuppPayID int,LaboratoryID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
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

Create Or Alter Procedure [pur].[uspDelDocsOrders] 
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

Create Or Alter Procedure [pur].[uspGetDocsOrders] 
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

Create Or Alter Procedure [pur].[uspActDocsOrders] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@UserLog varchar(20)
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