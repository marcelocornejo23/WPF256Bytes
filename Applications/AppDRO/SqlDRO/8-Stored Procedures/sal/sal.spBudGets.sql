Create Or Alter Procedure [sal].[uspGetDocsBudGetsDetail]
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
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,
			a.DecPrice,a.PriceUnit,a.FixPrice,
			a.AverageCost,a.UnitPCost,
			a.Quantity,a.Note
			From [sal].[BudGetsDetail] a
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

Create or Alter  Procedure [sal].[uspUpdDocsBudGetsDetail]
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
			Delete y From [sal].[BudGetsDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (ProductID int) z
					On y.DocID=@DocID 
					and y.ProductID=z.ProductID
				Where DocID=@DocID and z.ProductID is null
			Update [sal].[BudGetsDetail]
				Set Item=z.Item,Note=z.Note,ExpDate=z.ExpDate,
					UnitPrice=z.UnitPrice,Disc1=z.Disc1,Disc2=z.Disc2,
					DecPrice=z.DecPrice,PriceUnit=z.PriceUnit,FixPrice=z.FixPrice,
					AverageCost=z.AverageCost,UnitPCost=z.UnitPCost,
					Quantity=z.Quantity
				From [sal].[BudGetsDetail] y,
				(Select DocID=@DocID,ProductID=x.ProductID,
					ExpDate=x.ExpDate,UnitPrice=x.UnitPrice,
					Disc1=x.Disc1,Disc2=x.Disc2,
					DecPrice=x.DecPrice,PriceUnit=x.PriceUnit,FixPrice=x.FixPrice,
					AverageCost=x.AverageCost,UnitPCost=x.UnitPCost,
					Quantity=x.Quantity,Item=x.Item,Note=x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						PriceUnit bit,
						AverageCost money,UnitPCost money,
						Quantity int,FixPrice bit,
						Note varchar(250)) x) z
				Where y.DocID=z.DocID and y.ProductID=z.ProductID
			Insert Into [sal].[BudGetsDetail]
				(DocID,Item,ProductID,ExpDate,
					UnitPrice,Disc1,Disc2,
					DecPrice,PriceUnit,FixPrice,AverageCost,UnitPCost,
					Quantity,Note)
				Select @DocID,x.Item,x.ProductID,x.ExpDate,
					x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.PriceUnit,x.FixPrice,x.AverageCost,x.UnitPCost,
					x.Quantity,x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Item int,ProductID int,ExpDate char(4),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						PriceUnit bit,
						AverageCost money,UnitPCost money,
						Quantity int,FixPrice bit,Note varchar(250)) x
					Left Outer Join [sal].[BudGetsDetail] y On @DocID=y.DocID
						and x.ProductID=y.ProductID 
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


Create Or Alter Procedure [sal].[uspAddDocsBudGets]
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
			Insert Into [sal].[BudGets]
				(InvTypeID,FacTypeID,FacItemID,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,AgentID,
					PurchaseOrder,TemplateID,DesTyp,DesID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,FDiscount,DiscountG,
					DaysBud,Priority,PerUtiMin,PerUtiSug,Note,CreUser)
				Select InvTypeID,FacTypeID,FacItemID,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,AgentID,
					PurchaseOrder,TemplateID,DesTyp,DesID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,FDiscount,DiscountG,
					DaysBud,Priority,PerUtiMin,PerUtiSug,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						CustomerID int,CustInvID int,CustPayID int,
						SPersonID int,StockID int,AgentID int,DaysBud int,
						PurchaseOrder varchar(20),TemplateID int,DesTyp char(2),DesID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,FDiscount bit,DiscountG smallmoney,
						Priority tinyint,PerUtiMin smallmoney,PerUtiSug smallmoney,Note varchar(250))		
			Set @DocID=(Select Scope_Identity())
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsBudGetsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspUpdDocsBudGets]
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
			Update [sal].[BudGets]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					CustomerID=x.CustomerID,CustInvID=x.CustInvID,CustPayID=x.CustPayID,
					SPersonID=x.SPersonID,StockID=x.StockID,AgentID=x.AgentID,
					PurchaseOrder=x.PurchaseOrder,DaysBud=x.DaysBud,
					TemplateID=x.TemplateID,DesTyp=x.DesTyp,DesID=x.DesID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysDue=x.DaysDue,FixPrice=x.FixPrice,DecPrice=x.DecPrice,
					FDiscount=x.FDiscount,DiscountG=x.DiscountG,Priority=x.Priority,
					PerUtiMin=x.PerUtiMin,PerUtiSug=x.PerUtiSug,
					StdID=x.StdID,Note=x.Note,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[BudGets] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						CustomerID int,CustInvID int,CustPayID int,
						SPersonID int,StockID int,AgentID int,DaysBud int,
						PurchaseOrder varchar(20),TemplateID int,DesTyp char(2),DesID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,FDiscount bit,DiscountG smallmoney,
						Priority tinyint,PerUtiMin smallmoney,PerUtiSug smallmoney,
						Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsBudGetsDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspGetDocsBudGets] 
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
				'[sal].[vDopBudGets] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocBudGets]'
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

Create Or Alter Procedure [sal].[uspDelDocsBudGets] 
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
		Delete From [sal].[BudGets]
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

Create Or Alter Procedure [sal].[uspActDocsBudGets] 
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
		Update [sal].[BudGets] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[BudGets]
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
