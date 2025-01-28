Create or Alter Procedure [sal].[uspGetDocsTenderProduct]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathPliego varchar(100),@XmlPathDetail varchar(100),
		@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Select x.DocID,x.Item,x.DrugID,x.DrugName,x.Power,
				x.MUnitID,x.MUnitName,x.DosageID,x.DosageName,
				x.DosageComp,x.DosageUnit,x.DecPrice,x.QtyOrd,
				y.ProductID,y.ProductName,y.Detail,
				UnitPrice=y.PPrice,Disc1=0,Disc2=0,UnitPCost=y.LastCost,
				y.AverageCost,y.SNTInf,y.Troquel,y.Certificate,
				y.BarCode,y.Gtin,y.Serialized,y.Labelled,y.ExpMinMonth,
				y.Units,y.TempLack,y.Fragile,y.PDrugID,
				y.CTempID,y.CTempNote,y.CTempName,
				y.LaboratoryID,y.LaboratoryName,
				y.HTypeID,y.HTypeName,
				y.CTypeID,y.CTypeName,
				y.STypeID,y.STypeName,
				y.UTypeID,y.UTypeName
				From OpenXml (@iDoc,@XmlPathPliego,2)	
				With (DocID int,Item int,DrugID int,DrugName varchar(50),
					Power char(16),MUnitID int,MUnitName varchar(50),
					DosageID int,DosageName varchar(50),
					DosageComp varchar(300),DosageUnit varchar(50),
					DecPrice int,QtyOrd int) x
				Left Outer Join [pro].[vProductsInf] y On x.DrugID=y.DrugID
					and x.Power=y.Power and x.MUnitID=y.MUnitID
					and x.DosageComp=y.DosageComp
				Left Outer Join OpenXml (@iDoc,@XmlPathDetail,2) 
					With (ProductID int) z On y.ProductID=z.ProductID
				Where z.ProductID is null 
					and y.Active=1 and y.Discontinued=0 and y.BaseCost>0
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Or Alter Procedure [sal].[uspGetDocsTendersDetail]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Item,a.ProductID,a.ItemAlt,a.ItemSup,
			ProductName=isnull(b.ProductName,''),
			Detail=isnull(b.Detail,''),
			UnitName=isnull(b.UnitName,''),
			a.DrugID,DrugName=isnull(c.name,''),
			a.DosageID,DosageName=isnull(d.name,''),
			DosageComp=case when isnull(d.DosageComp,'')='' then 
				Right('000'+Convert(varchar(3),a.DosageID),3) else d.DosageComp end,
			DosageUnit=case when isnull(d.unitname,'')='' 
				then isnull(d.name,'') else d.unitname end,
			a.MUnitID,MUnitName=isnull(e.name,''),
			b.CTempID,b.CTempName,b.CTempNote,
			b.Troquel,b.Certificate,b.BarCode,b.Gtin,
			b.Units,b.Power,b.ExpMinMonth,
			b.SNTInf,b.Serialized,b.Labelled,b.TempLack,
			b.Fragile,b.PDrugID,
			b.LaboratoryID,b.LaboratoryName,
			b.HTypeID,b.HTypeName,
			b.CTypeID,b.CTypeName,
			b.STypeID,b.STypeName,
			b.UTypeID,b.UTypeName,b.AverageCost,
			a.ExpDate,a.UnitPrice,a.Disc1,a.Disc2,
			a.DecPrice,a.PriceUnit,a.FixPrice,
			a.AverageCost,a.UnitPCost,a.PerUti,
			a.QtyOrd,a.QtyTen,a.Note
			From [sal].[TendersDetail] a
			Left Outer Join [pro].[vProductsInf] b On a.ProductID=b.ProductID
			Left Outer Join [alf].[Drugs] c On a.DrugID=c.DrugID
			Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
			Left Outer Join [alf].[UnitsOfMeasurement] e On a.MUnitID=e.MUnitID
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

Create or Alter Procedure [sal].[uspUpdDocsTendersDetail]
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
			Delete y From [sal].[TendersDetail] y
				Left Outer Join OpenXml (@iDoc,@XmlPath,2)
					With (DrugID int,Power varchar(16),
						MUnitID int,DosageID int,ProductID int) z
					On y.DocID=@DocID 
					and y.DrugID=z.DrugID
					and y.Power=z.Power
					and y.MUnitID=z.MUnitID
					and y.DosageID=z.DosageID
					and y.ProductID=z.ProductID
				Where DocID=@DocID and z.ProductID is null
			Update [sal].[TendersDetail]
				Set Item=z.Item,ItemAlt=z.ItemAlt,ItemSup=z.ItemSup,
					Note=z.Note,ExpDate=z.ExpDate,
					UnitPrice=z.UnitPrice,Disc1=z.Disc1,Disc2=z.Disc2,
					DecPrice=z.DecPrice,Units=z.Units,
					PriceUnit=z.PriceUnit,FixPrice=z.FixPrice,
					AverageCost=z.AverageCost,UnitPCost=z.UnitPCost,
					PerUti=z.PerUti,QtyOrd=z.QtyOrd,QtyTen=z.QtyTen
				From [sal].[TendersDetail] y,
				(Select DocID=@DocID,ProductID=x.ProductID,
					DrugID=x.DrugID,Power=x.Power,
					MUnitID=x.MUnitID,DosageID=x.DosageID,
					ExpDate=x.ExpDate,UnitPrice=x.UnitPrice,
					Disc1=x.Disc1,Disc2=x.Disc2,
					DecPrice=x.DecPrice,Units=x.Units,
					PriceUnit=x.PriceUnit,FixPrice=x.FixPrice,
					AverageCost=x.AverageCost,UnitPCost=x.UnitPCost,
					QtyOrd=x.QtyOrd,QtyTen=x.QtyTen,
					ItemAlt=x.ItemAlt,ItemSup=x.ItemSup,
					PerUti=x.PerUti,Item=x.Item,Note=x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Power varchar(16),
						DosageID int,MUnitID int,ProductID int,
						Item int,ItemAlt char(1),
						ExpDate char(4),ItemSup char(1),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						AverageCost money,UnitPCost money,
						QtyOrd int,QtyTen int,Units int,
						PriceUnit bit,FixPrice bit,
						PerUti decimal(19,7),Note varchar(250)) x) z
				Where y.DocID=z.DocID 
					and y.DrugID=z.DrugID
					and y.Power=z.Power
					and y.MUnitID=z.MUnitID
					and y.DosageID=z.DosageID
					and y.ProductID=z.ProductID
			Insert Into [sal].[TendersDetail]
				(DocID,Item,ItemAlt,ItemSup,DrugID,Power,DosageID,MUnitID,
					ProductID,ExpDate,
					UnitPrice,Disc1,Disc2,
					DecPrice,PriceUnit,FixPrice,
					AverageCost,UnitPCost,PerUti,
					Units,QtyOrd,QtyTen,Note)
				Select @DocID,x.Item,x.ItemAlt,x.ItemSup,x.DrugID,x.Power,
					x.DosageID,x.MUnitID,
					x.ProductID,x.ExpDate,
					x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.PriceUnit,x.FixPrice,
					x.AverageCost,x.UnitPCost,x.PerUti,
					x.Units,x.QtyOrd,x.QtyTen,x.Note
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Power varchar(16),
						DosageID int,MUnitID int,ProductID int,
						Item int,ExpDate char(4),
						ItemAlt char(1),ItemSup char(1),
						UnitPrice money,DecPrice tinyint,
						Disc1 decimal(19,7),Disc2 decimal(9,2),
						AverageCost money,UnitPCost money,
						Units int,QtyOrd int,QtyTen int,
						PriceUnit bit,FixPrice bit,
						PerUti decimal(19,7),Note varchar(250)) x
					Left Outer Join [sal].[TendersDetail] y On @DocID=y.DocID
						and x.DrugID=y.DrugID
						and x.Power=y.Power
						and x.MUnitID=y.MUnitID
						and x.DosageID=y.DosageID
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

Create Or Alter Procedure [sal].[uspDelDocsTenders] 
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
		Delete From [sal].[Tenders]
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

Create Or Alter Procedure [sal].[uspActDocsTenders] 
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
		Update [sal].[Tenders] 
			Set StdID=@StdID,UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Tenders]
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

Create Or Alter Procedure [sal].[uspAddDocsTenders]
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
			Insert Into [sal].[Tenders]
				(InvTypeID,FacTypeID,FacItemID,DocDate,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,PurchaseOrder,TemplateID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,QtyFracc,QtyItems,
					FDiscount,DiscountG,Priority,
					TenderTypeID,TenderNum,TenDate,
					PriceUnit,PriceQPed,
					OpeDate,OpeHour,DaysBid,DaysDis,Expediente,
					PerUtiMin,PerUtiSug,PerUtiVar,PerUtiApl,
					AmountGar,AmountSel,AmountPli,
					NoteHeader,NoteFooter,
					NoteDispatch,NoteInvoice,
					Note,CreUser)
				Select InvTypeID,FacTypeID,FacItemID,DocDate,
					CustomerID,CustInvID,CustPayID,
					SPersonID,StockID,PurchaseOrder,TemplateID,
					PayTypeID,PayMethID,DaysVal,DaysDue,
					FixPrice,DecPrice,QtyFracc,QtyItems,
					FDiscount,DiscountG,Priority,
					TenderTypeID,TenderNum,TenDate,
					PriceUnit,PriceQPed,
					OpeDate,OpeHour,DaysBid,DaysDis,Expediente,
					PerUtiMin,PerUtiSug,PerUtiVar,PerUtiApl,
					AmountGar,AmountSel,AmountPli,
					NoteHeader,NoteFooter,
					NoteDispatch,NoteInvoice,
					Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						CustomerID int,CustInvID int,CustPayID int,DocDate smalldatetime,
						SPersonID int,StockID int,PurchaseOrder varchar(20),TemplateID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,QtyFracc tinyint,QtyItems int,
						FDiscount bit,DiscountG smallmoney,PerUtiApl char(1),
						PerUtiMin smallmoney,PerUtiSug smallmoney,PerUtiVar smallmoney,
						TenderTypeID int,TenderNum varchar(20),TenDate date,
						PriceUnit bit,PriceQPed bit,
						OpeDate date,OpeHour char(5),DaysBid int,DaysDis int,
						Expediente varchar(20),Priority tinyint,AmountGar money,
						AmountSel money,AmountPli money,NoteHeader varchar(250),
						NoteFooter varchar(250),NoteDispatch varchar(250),
						NoteInvoice varchar(250),Note varchar(250))		
			Set @DocID=(Select Scope_Identity())								
			Set @RetVal=Convert(char(12),@DocID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsTendersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspUpdDocsTenders]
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
			Update [sal].[Tenders]
				Set InvTypeID=x.InvTypeID,FacTypeID=x.FacTypeID,FacItemID=x.FacItemID,
					CustomerID=x.CustomerID,CustInvID=x.CustInvID,CustPayID=x.CustPayID,
					SPersonID=x.SPersonID,StockID=x.StockID,DocDate=x.DocDate,
					PurchaseOrder=x.PurchaseOrder,TemplateID=x.TemplateID,
					PayTypeID=x.PayTypeID,PayMethID=x.PayMethID,DaysVal=x.DaysVal,
					DaysDue=x.DaysDue,FixPrice=x.FixPrice,DecPrice=x.DecPrice,
					QtyFracc=x.QtyFracc,QtyItems=x.QtyItems,
					PerUtiMin=x.PerUtiMin,PerUtiSug=x.PerUtiSug,
					PerUtiVar=x.PerUtiVar,PerUtiApl=x.PerUtiApl,
					FDiscount=x.FDiscount,DiscountG=x.DiscountG,Priority=x.Priority,
					TenderTypeID=x.TenderTypeID,TenderNum=x.TenderNum,
					TenDate=x.TenDate,PriceUnit=x.PriceUnit,PriceQPed=x.PriceQPed,
					OpeDate=x.OpeDate,OpeHour=x.OpeHour,DaysBid=x.DaysBid,
					DaysDis=x.DaysDis,Expediente=x.Expediente,
					AmountGar=x.AmountGar,AmountPli=x.AmountPli,AmountSel=x.AmountSel,
					NoteHeader=x.NoteHeader,NoteFooter=x.NoteFooter,
					NoteDispatch=x.NoteDispatch,NoteInvoice=x.NoteInvoice,
					StdID=x.StdID,Note=x.Note,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Tenders] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocID int,InvTypeID tinyint,FacTypeID int,FacItemID tinyint,
						CustomerID int,CustInvID int,CustPayID int,DocDate smalldatetime,
						SPersonID int,StockID int,PurchaseOrder varchar(20),TemplateID int,
						PayTypeID tinyint,PayMethID tinyint,DaysVal int,DaysDue int,
						FixPrice int,DecPrice tinyint,QtyFracc tinyint,QtyItems int,
						FDiscount bit,DiscountG smallmoney,PerUtiApl char(1),
						PerUtiMin smallmoney,PerUtiSug smallmoney,PerUtiVar smallmoney,
						TenderTypeID int,TenderNum varchar(20),TenDate date,
						PriceUnit bit,PriceQPed bit,
						OpeDate date,OpeHour char(5),DaysBid int,DaysDis int,
						Expediente varchar(20),Priority tinyint,AmountGar money,
						AmountSel money,AmountPli money,NoteHeader varchar(250),
						NoteFooter varchar(250),NoteDispatch varchar(250),
						NoteInvoice varchar(250),Note varchar(250),StdID char(1))  x
				Where a.DocID=x.DocID	
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdDocsTendersDetail] @XmlPathDetail,@XmlEntity,@DocID,@UserLog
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

Create Or Alter Procedure [sal].[uspGetDocsTenders] 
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
				'[sal].[vDopTenders] Where '+
				substring(@Condition,@Index,len(@Condition)-@Index+1)+')'
		Set @Source='[sal].[vDocTenders]'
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
