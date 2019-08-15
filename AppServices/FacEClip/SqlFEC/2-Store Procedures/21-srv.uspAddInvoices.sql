IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspGetInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspGetInvoices]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspAddInvoices]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspAddInvoices]
GO

Create Procedure [srv].[uspGetInvoices] 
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
		Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)					
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Select Doc,DocLet,DocPto,DocNum,Cai,CaiExp,TmpNum,DBSave=1
			From [256DRO].[sal].[Invoices]
			Where TmpNum In 
			(Select TmpNum 
				From OpenXml (@iDoc,@XmlPath,2) 
				With (TmpNum int))
		Union
		Select Doc,DocLet,DocPto,DocNum,Cai,CaiExp,TmpNum,DBSave=0
			From [256SRV].[srv].[AfipAutorizaciones]
			Where TmpNum In 
			(Select TmpNum 
				From OpenXml (@iDoc,@XmlPath,2) 
				With (TmpNum int))
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [srv].[uspAddInvoices]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathInvoices varchar(100),@XmlPathCustomers varchar(100),
		@XmlPathCities varchar(100),@XmlPathDetails varchar(100),
		@XmlPathProdFav varchar(100),@XmlPathProducts varchar(100),
		@XmlPathChecks varchar(100),@UserLog varchar(20)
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
			Insert Into [256DRO].[gen].[Documents]
				(Doc,YDocDate,EntityID)
				Select x.Doc+x.DocLet+Right('0000'+Convert(varchar(4),x.DocPto),4)+
					Right('00000000'+Convert(varchar(8),DocNum),8),
					substring(convert(char(4),datepart(year,x.DocDate)),3,2),0
					From OpenXml (@iDoc,@XmlPathInvoices,2) 
					With (Doc char(2),DocLet char(1),DocPto int,DocNum int,
						DocDate datetime,Cai varchar(14),Repeat bit) x
					Left Outer Join [256DRO].[gen].[Documents] z On  x.Doc+x.DocLet+
						Right('0000'+Convert(varchar(4),x.DocPto),4)+
						Right('00000000'+Convert(varchar(8),x.DocNum),8)=z.Doc
						and substring(convert(char(4),datepart(year,DocDate)),3,2)=z.YDocDate
					Where z.DocID Is Null and rtrim(x.Cai)<>'' and x.Repeat=0

			Insert Into [256DRO].[sal].[Invoices]
				(DocID,InvTypeID,FacTypeID,DocTypeID,DocLet,Doc,DocPto,DocNum,Trans,
					CustomerID,CustPayID,SPersonID,PayTypeID,DocDate,ExpDate,FinDate,
					Concepto,Amount,AmountPIBr,DiscFinc,Cai,CaiExp,
					Note,NoteHeader,NoteFooter,CreUser,CreDate,IvaTasas,
					AmountGrav,AmountIFac,AmountIInt,AmountIva,AmountNGra,
					AmountOTri,AmountPIva,AmountPMun,TmpPto,TmpNum,Printed)
				Select z.DocID,case when w.InvTypeID is null then x.InvTypeID else w.InvTypeID end,
					case when w.InvTypeID is null then x.FacTypeID else 
						case when w.InvTypeID=1 then 1 else 4 end end,
					x.DocTypeID,x.DocLet,x.Doc,x.DocPto,x.DocNum,x.Trans,
					x.CustomerID,case when w.CustPayID<>0 then w.CustPayID else x.CustomerID end,
					isnull(x.SPersonID,0),x.PayTypeID,x.DocDate,x.ExpDate,x.FinDate,
					x.Concepto,x.Amount,x.AmountPIBr,x.DiscFinc,x.Cai,x.CaiExp,
					x.Note,x.NoteHeader,x.NoteFooter,x.CreUser,CreDate=getdate(),
					IvaTasas=0,AmountGrav=0,AmountIFac=0,AmountIInt=0,
					AmountIva=0,AmountNGra=0,AmountOTri=0,AmountPIva=0,AmountPMun=0,
				    x.TmpPto,x.TmpNum,
					Printed=case when x.DocPto=2 then 1 else 0 end
					From OpenXml (@iDoc,@XmlPathInvoices,2) 
					With (InvTypeID tinyint,FacTypeID int,DocTypeID tinyint,
						DocLet char(1),Doc char(2),DocPto int,DocNum int,Trans int,
						DocDate smalldatetime,ExpDate smalldatetime,FinDate smalldatetime,
						CustomerID int,CustPayID int,PayTypeID tinyint,SPersonID int,
						Amount money,AmountPIBr money,DiscFinc smallmoney,
						Cai char(14),CaiExp smalldatetime,Note varchar(250),
						NoteHeader varchar(250),NoteFooter varchar(250),Concepto int,
						CreUser varchar(20),CreDate datetime,TmpPto int,TmpNum int,Repeat bit) x
					Left Outer Join [256DRO].[gen].[Documents] z On  x.Doc+x.DocLet+
						Right('0000'+Convert(varchar(4),x.DocPto),4)+
						Right('00000000'+Convert(varchar(8),x.DocNum),8)=z.Doc
						and substring(convert(char(4),datepart(year,DocDate)),3,2)=z.YDocDate
					Left Outer Join [256DRO].[sal].[Invoices] y On z.DocID=y.DocID
					Left Outer Join [256DRO].[sal].[Customers] w On x.CustomerID=w.CustomerID
					Where z.DocID Is Not Null and y.DocID Is Null
						 and x.Repeat=0 and rtrim(x.Cai)<>''
			Set @Flag=@@Rowcount

			Update [256DRO].[sal].[Accounts]
				Set AmountPay=z.AmountPay,AmountPan=z.AmountPan
				From [256DRO].[sal].[Accounts] y,
				(Select z.DocID,x.AmountPay,x.AmountPan
					From OpenXml (@iDoc,@XmlPathInvoices,2) 
					With (DocLet char(1),Doc char(2),DocPto int,DocNum int,
						DocDate smalldatetime,AmountPay money,AmountPan money) x
					Left Outer Join  [256DRO].[gen].[Documents] z On  x.Doc+x.DocLet+
						Right('0000'+Convert(varchar(4),x.DocPto),4)+
						Right('00000000'+Convert(varchar(8),x.DocNum),8)=z.Doc
						and substring(convert(char(4),datepart(year,DocDate)),3,2)=z.YDocDate) z
				Where y.DocID=z.DocID

			Set Identity_Insert [256DRO].[sal].[Customers] On
			Insert Into [256DRO].[sal].[Customers]
				(CustomerID,Name,TaxName,AddressStreet,IvaID,Cuit,PayTypeID,SPersonID,CustTypeID,CityID)
				Select x.CustomerID,x.Name,x.Name,x.AddressStreet,x.IvaID,x.Cuit,x.PayTypeID,isnull(x.SPersonID,0),0,0
				From OpenXml (@iDoc,@XmlPathCustomers,2) 
					With (CustomerID int,Name varchar(50),AddressStreet varchar(200),
						CityName varchar(30),IvaID int,Cuit char(11),PayTypeID int,SPersonID int) x
				Left Outer Join [256DRO].[sal].[Customers] y On x.CustomerID=y.CustomerID
				Where y.CustomerID Is Null
				Group By x.CustomerID,x.Name,x.Name,x.AddressStreet,x.IvaID,x.Cuit,x.PayTypeID,x.SPersonID
			Set Identity_Insert [256DRO].[sal].[Customers] Off

			Insert Into [256DRO].[sal].[InvDesDetail]	
				(DocID,Item,Description,IvaTasaID,IvaTasa,Price,Quantity)
				Select z.DocID,x.Item,x.Description,IvaTasaID=0,IvaTasa=0,x.Amount,Quantity=1
					From OpenXml (@iDoc,@XmlPathDetails,2) 
					With (CustomerID int,DocPto int,DocNum int,
						Description varchar(200),Amount money,Item int) x
					Left Outer Join [256DRO].[sal].[Invoices] z On x.CustomerID=z.CustomerID
						and x.DocNum=z.TmpNum
					Left Outer Join [256DRO].[sal].[InvDesDetail] y On z.DocID=y.DocID
					Where z.DocID Is Not Null and y.DocID Is Null

			Insert Into [256DRO].[sal].[DispatchNotes]
				(InvTypeID,FacTypeID,DocTypeID,DocPto,DocNum,Trans,DocDate,CustomerID,
					CustInvID,CustPayID,LogAgentID,PayTypeID,DaysExp,DaysFin,
					CreUser,CreDate,WorkID)
				Select y.InvTypeID,FacTypeID=0,DocTypeID=0,RemPto=2,x.RemNum,Trans=0,
					x.RemDate,x.LogAgentID,x.LogAgentID,x.LogAgentID,x.LogAgentID,
					y.PayTypeID,DaysExp=0,DaysFin=0,x.RemUser,x.RemDate,WorkID=0
					From OpenXml (@iDoc,@XmlPathProdFav,2) 
					With (CustomerID int,Doc char(2),DocPto int,DocNum int,RemPto int,RemNum int,
						RemDate datetime,RemUser varchar(20),ProductID int,LaboratoryID int,
						DrugID int,ProdDesc varchar(100),LaboratoryName varchar(50),
						DrugName varchar(50),Units int,Note varchar(10),Batch varchar(20),
						ExpDate char(6),UnitPrice money,Discount1 money,Discount2 money,
						AverageCost money,Quantity int,Item int,LogAgentID int) x
					Left Outer Join [256DRO].[sal].[Invoices] y On x.CustomerID=y.CustomerID 
						and y.TmpNum=x.DocNum
					--Left Outer Join [256DRO].[sal].[DispatchNotes] z On x.LogAgentID=z.LogAgentID 
					--	and x.RemNum=z.DocNum
					Left Outer Join [256DRO].[sal].[DispatchNotes] z On x.RemNum=z.DocNum
					Where x.Doc='FC' and x.RemNum>0 and y.DocID Is Not Null and z.DocID Is Null
					Group By y.InvTypeID,x.RemPto,x.RemNum,
						x.RemDate,x.LogAgentID,y.PayTypeID,x.RemUser

			Insert Into [256DRO].[sal].[InvDesProds]
				(DocID,DisID,Item,ProductID,ProdDesc,LaboratoryID,LaboratoryName,
					DrugID,DrugName,Batch,ExpDate,Obs,UnitPrice,Disc1,Disc2,AverageCost,
					Quantity,DecPrice,DiscFinc,Units)
				Select y.DocID,isnull(z.DocID,0),x.Item,x.ProductID,x.ProdDesc,x.LaboratoryID,
					x.LaboratoryName,x.DrugID,DrugName='',x.Batch,x.ExpDate,x.Obs,
					x.UnitPrice,x.Discount1,x.Discount2,x.AverageCost,
					x.Quantity,x.DecPrice,x.DiscFinc,x.Units
					From OpenXml (@iDoc,@XmlPathProdFav,2) 
					With (CustomerID int,DocPto int,DocNum int,RemPto int,RemNum int,
						RemDate datetime,RemUser varchar(20),ProductID int,LaboratoryID int,
						DrugID int,ProdDesc varchar(100),LaboratoryName varchar(50),
						DrugName varchar(50),Units int,Obs char(1),Batch varchar(20),
						ExpDate char(6),UnitPrice money,Discount1 money,Discount2 money,
						AverageCost money,Quantity int,Item int,LogAgentID int,
						DecPrice int,DiscFinc bit) x
					Left Outer Join [256DRO].[sal].[Invoices] y On x.CustomerID=y.CustomerID 
						and y.TmpNum=x.DocNum
					--Left Outer Join [256DRO].[sal].[DispatchNotes] z On x.LogAgentID=z.LogAgentID 
					--	and x.RemNum=z.DocNum
					Left Outer Join [256DRO].[sal].[DispatchNotes] z On x.RemNum=z.DocNum
					Left Outer Join [256DRO].[sal].[InvDesProds] w On y.DocID=w.DocID
					Where y.DocID Is Not Null and w.DocID Is Null 
						--and x.ProductID Not In (99001,95818,95573,98123,99071,99072,98967,99073,
						--	98968,98969,98970,99076,98971,99078,98972,99079,98973,99192,
						--	98974,98975,98976,99083,97784,97875,97874,97579,97781,98830,95807,
						--	95800,98564,98632,97731,95804,95801,98693)

			Update [256DRO].[sal].[InvDesProds]
				Set ProdDesc=case when y.Units>1 then z.UnitDesc else z.ProdDesc end,
					LaboratoryID=z.LaboratoryID,LaboratoryName=z.LaboratoryName,
					DrugID=z.DrugID,DrugName=z.DrugName,Note=z.Note
				From [256DRO].[sal].[InvDesProds] y,
				(Select x.ProductID,x.ProdDesc,x.UnitDesc,x.LaboratoryID,x.LaboratoryName,
					x.DrugID,DrugName='',Note=x.Note+case when isnull(w.Gtin,'')='' then '' else 'S' end
					From  OpenXml (@iDoc,@XmlPathProducts,2) 
					With (ProductID int,ProdDesc varchar(100),UnitDesc varchar(100),LaboratoryID int,
					LaboratoryName varchar(50),DrugID int,DrugName varchar(50),
					Note varchar(5)) x
					Left Outer Join [256DRO].[pro].[Products] w On x.ProductID=w.ProductID) z
				Where y.ProductID=z.ProductID and rtrim(y.ProdDesc)=''

			Insert Into [256DRO].[fin].[CheckTBook]
				(BankID,CityID,CurrencyID,CheckNum,CheckDate,
					DepoDate,Amount,DocI,DocIDI,DocO,DocIDO)
				Select x.BankID,CityID=(Select Top 1 CityID From [256DRO].[gen].[Cities] Where PostalCode=x.PostalCode),
					CurrencyID=1,x.CheckNum,x.CheckDate,x.CheckDate,x.Amount,'',0,'',0
					From OpenXml (@iDoc,@XmlPathChecks,2)
					With (BankID int,PostalCode char(4),CheckNum char(8),
						CheckDate datetime,Amount money) x
					Left Outer Join [256DRO].[fin].[CheckTBook] y On x.BankID=y.BankID and x.CheckNum=y.CheckNum
					Where y.CheckNum Is Null

			 Insert Into [256DRO].[sal].[InvDesCheck]
				(DocID,Item,TBankID,AmountExp,IvaTasa,IvaTasaID)
				Select z.DocID,x.Item,y.TBankID,x.AmountExp,0,0
					From OpenXml (@iDoc,@XmlPathChecks,2)
					With (BankID int,PostalCode char(4),CheckNum char(8),
						CheckDate datetime,Amount money,
						CustomerID int,DocNum int,Item int,AmountExp money) x
					Left Outer Join [256DRO].[fin].[CheckTBook] y On x.BankID=y.BankID and x.CheckNum=y.CheckNum
					Left Outer Join [256DRO].[sal].[Invoices] z On x.CustomerID=z.CustomerID
						and x.DocNum=z.TmpNum and z.Doc='ND'
					Left Outer Join [256DRO].[sal].[InvDesCheck] w On z.DocID=w.DocID
					Where z.DocID Is Not Null and w.DocID Is Null

			Update [256DRO].[sal].[Invoices]
				Set DocTypeID=case when z.Remitos=0 and z.Amount>0 then 91 else 92 end
				From [256DRO].[sal].[Invoices] y,
				(Select x.DocID,x.Amount,Remitos=SUM(x.DisID) From
					(Select a.DocID,a.Amount,DisID=COUNT(b.DisID)
						From [256DRO].[sal].[Invoices] a
						Left Outer Join [256DRO].[sal].[InvDesProds] b On a.DocID=b.DocID 
						Where a.DocTypeID=99
						Group By a.DocID,a.Amount,b.DisID) x
					Group By x.DocID,x.Amount) z
				Where y.DocID=z.DocID

			Update [256DRO].[sal].[Invoices]
				Set StdID='A',UpdUser=y.CreUser,
					UpdDate=dateadd(ss,1,y.CreDate)
				From [256DRO].[sal].[Invoices] y
				Where y.Amount=0 and y.StdID=''

			Update [256DRO].[sal].[DispatchNotes]
				Set DocTypeID=z.DocTypeID,FacTypeID=z.FacTypeID
				From [256DRO].[sal].[DispatchNotes] y,
				(Select a.DisID,b.DocTypeID,b.FacTypeID
					From [256DRO].[sal].[InvDesProds] a
					Left Outer Join [256DRO].[sal].[Invoices] b On a.DocID=b.DocID
					Where a.DisID>0
					Group By a.DisID,b.DocTypeID,b.FacTypeID) z
				Where y.DocID=z.DisID

			Insert Into [256DRO].[sal].[FacTypeCust]
				(CustomerID,FacTypeID,Active,AccAcrID,OrdNum)
				Select a.CustomerID,a.FacTypeID,0,'',99
					From [256DRO].[sal].[Invoices] a
					Left Outer Join [256DRO].[sal].[FacTypeCust] b On a.CustomerID=b.CustomerID
						and a.FacTypeID=b.FacTypeID
					Where b.CustomerID Is Null
					Group By a.CustomerID,a.FacTypeID

			-- Percepciones Ingresos Brutos Entre Rios 
			Insert Into [256DRO].[acc].[TaxBook]
				(DocID,TaxID,Tasa,AmountGrav,AmountTax,Coeficiente)
				Select a.DocID,TaxID=5,Tasa=round(a.AmountPIBr*100/(a.Amount-a.AmountPIBr),2),
					(a.Amount-a.AmountPIBr),a.AmountPIBr,0
					From [256DRO].[sal].[Invoices] a
					Left Outer Join [256DRO].[acc].[TaxBook] b On a.DocID=b.DocID
					Where a.AmountPIbr>0 and b.DocID Is Null

			Exec sp_xml_removedocument @idoc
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




