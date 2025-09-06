Create Or Alter Procedure [pur].[uspGetDocsQuoteRequestsDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,
			b.ProductName,b.Detail,
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,b.BarCode,b.Gtin,
			b.Units,b.Power,b.ExpMinMonth,
			b.SNTInf,b.Serialized,b.Labelled,b.TempLack,
			b.Fragile,b.PDrugID,
			b.LaboratoryID,b.LaboratoryName,
			b.DrugID,b.DrugName,
			b.HTypeID,b.HTypeName,
			b.CTypeID,b.CTypeName,
			b.STypeID,b.STypeName,
			b.MUnitID,b.MUnitName,
			b.DosageID,b.DosageName,b.DosageComp,b.DosageUnit,
			b.UTypeID,b.UTypeName,b.AverageCost,
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.PriceUnit,
			a.QtyOrd,a.QtyCot,a.Canceled,a.Note
			From [pur].[QuoteRequestsDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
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

Create or Alter Procedure [pur].[uspUpdDocsQuoteRequestsDetail]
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
			Delete y From [pur].[QuoteRequestsDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int,ExpDate char(4),
					UnitPrice money,Disc1 smallmoney,Disc2 smallmoney) z
					On y.DocID=@DocID 
					and y.ProductID=z.ProductID
					and y.ExpDate=z.ExpDate
					and y.UnitPrice=z.UnitPrice
					and y.Disc1=z.Disc1
					and y.Disc2=z.Disc2
				Where DocID=@DocID and z.ProductID is null
			Update [pur].[QuoteRequestsDetail]
				Set Item=z.Item,DecPrice=z.DecPrice,PriceUnit=z.PriceUnit,
					QtyOrd=z.QtyOrd,QtyCot=z.QtyCot,
					Canceled=z.Canceled,Note=z.Note
				From [pur].[QuoteRequestsDetail] y,
				(Select DocID=@DocID,Item=x.Item,ProductID=x.ProductID,
					ExpDate=x.ExpDate,UnitPrice=x.UnitPrice,
					Disc1=x.Disc1,Disc2=x.Disc2,
					DecPrice=x.DecPrice,PriceUnit=x.PriceUnit,
					QtyOrd=x.QtyOrd,QtyCot=x.QtyCot,
					Canceled=x.Canceled,Note=x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						QtyOrd int,QtyCot int,PriceUnit bit,
						Canceled bit,Note varchar(250)) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
					and y.ExpDate=z.ExpDate
					and y.UnitPrice=z.UnitPrice
					and y.Disc1=z.Disc1
					and y.Disc2=z.Disc2
			Insert Into [pur].[QuoteRequestsDetail]
				(DocID,Item,ProductID,ExpDate,UnitPrice,Disc1,Disc2,
					DecPrice,PriceUnit,QtyOrd,QtyCot,Canceled,Note)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,x.UnitPrice,
					x.Disc1,x.Disc2,x.DecPrice,x.PriceUnit,x.QtyOrd,x.QtyCot,
					x.Canceled,x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						QtyOrd int,QtyCot int,PriceUnit bit,
						Canceled bit,Note varchar(250)) x
					Left Outer Join [pur].[QuoteRequestsDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID 
						and x.ExpDate=y.ExpDate
						and x.UnitPrice=y.UnitPrice
						and x.Disc1=y.Disc1
						and x.Disc2=y.Disc2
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


Create Or Alter Procedure [pur].[uspAddDocsQuoteRequests]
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
				(StockID,InvTypeID,FacTypeID,FacItemID,DocDate,SupplierID,
					TemplateID,DesTyp,DesID,DaysDel,
					PayTypeID,PayMethID,DaysVal,DaysDue,DiscountG,DecPrice,
					LaboratoryID,Priority,Note,CreUser)
				Select StockID,InvTypeID,FacTypeID,FacItemID,DocDate,SupplierID,
					TemplateID,DesTyp,DesID,DaysDel,
					PayTypeID,PayMethID,DaysVal,DaysDue,DiscountG,DecPrice,
					LaboratoryID,Priority,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (StockID int,InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						DocDate smalldatetime,SupplierID int,
						TemplateID int,DesTyp char(2),DesID int,DaysDel int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						DiscountG smallmoney,DecPrice tinyint,
						LaboratoryID int,Priority tinyint,Note varchar(250))	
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

Create Or Alter Procedure [pur].[uspUpdDocsQuoteRequests]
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
				Set StockID=x.StockID,InvTypeID=x.InvTypeID,
					FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					DocDate=x.DocDate,SupplierID=x.SupplierID,
					TemplateID=x.TemplateID,DesTyp=x.DesTyp,DesID=x.DesID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,
					DaysVal=x.DaysVal,DaysDue=x.DaysDue,
					DiscountG=x.DiscountG,DecPrice=x.DecPrice,
					LaboratoryID=x.LaboratoryID,Priority=x.Priority,
					Note=x.Note,StdID=x.StdID,DaysDel=x.DaysDel,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[Orders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,StockID int,InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						DocDate smalldatetime,SupplierID int,
						TemplateID int,DesTyp char(2),DesID int,DaysDel int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						DiscountG smallmoney,DecPrice tinyint,
						LaboratoryID int,Priority tinyint,Note varchar(250),StdID char(1))  x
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

Create Or Alter Procedure [pur].[uspGetDocsQuoteRequests] 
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


Create Or Alter Procedure [pur].[uspDelDocsQuoteRequests] 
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

Create Or Alter Procedure [pur].[uspActDocsQuoteRequests] 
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
		Update [pur].[QuoteRequests] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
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