Create Or Alter Procedure [pur].[uspGetAccountsPen]
(
	@SupplierID int,@FlagPay bit,@DocID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,b.RecDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=isnull(b.AmountPIbr+b.AmountPMun+b.AmountPIva+b.AmountIInt+b.AmountOTri+
				case when b.AmountIva>0 then b.AmountIva when b.AmountIFac>0 then b.AmountIFac else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaE/100)))*c.GciaIvaE/100,2) end,0),
			AmountIvc=isnull(case when b.AmountIva+b.AmountIFac>0 then 0 else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaM/100)))*c.GciaIvaM/100,2) end,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan,
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where (a.SupplierID=@SupplierID or (@FlagPay=1 and a.SupplierID in 
			(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
			(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@SupplierID))))
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,b.RecDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=isnull((b.AmountPIbr+b.AmountPMun+b.AmountPIva+b.AmountIInt+b.AmountOTri+
				case when b.AmountIva>0 then b.AmountIva when b.AmountIFac>0 then b.AmountIFac else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaE/100)))*c.GciaIvaE/100,2) end)*-1,0),
			AmountIvc=isnull((case when b.AmountIva+b.AmountIFac>0 then 0 else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaM/100)))*c.GciaIvaM/100,2) end)*-1,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [pur].[Accounts] a
		Left Outer Join [pur].[Invoices] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where (a.SupplierID=@SupplierID or (@FlagPay=1 and a.SupplierID in 
			(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
			(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@SupplierID))))
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan,
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[Accounts] a
		Left Outer Join [pur].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where (a.SupplierID=@SupplierID or (@FlagPay=1 and a.SupplierID in 
			(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
			(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@SupplierID))))
			and substring(a.Doc,3,1)='X'
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[Accounts] a
		Left Outer Join [pur].[AdjustmentsAcc] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where (a.SupplierID=@SupplierID or (@FlagPay=1 and a.SupplierID in 
			(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
			(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@SupplierID))))
			and substring(a.Doc,3,1)='X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate='19000101',	DiscFinc=0,
			AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[Accounts] a
		Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where (a.SupplierID=@SupplierID or (@FlagPay=1 and a.SupplierID in 
			(Select SuppPayID From [pur].[SubAccounts] Where SupplierID=
			(Select SupplierID From [pur].[SubAccounts] Where SuppPayID=@SupplierID))))
			and substring(a.Doc,1,2)='OP'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocID<>@DocID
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


Create Or Alter Procedure [pur].[uspGetAccountsDoc]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,b.RecDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			AmountTax=isnull(b.AmountPIbr+b.AmountPMun+b.AmountPIva+b.AmountIInt+b.AmountOTri+
				case when b.AmountIva>0 then b.AmountIva when b.AmountIFac>0 then b.AmountIFac else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaE/100)))*c.GciaIvaE/100,2) end,0),
			AmountIvc=isnull(case when b.AmountIva+b.AmountIFac>0 then 0 else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaM/100)))*c.GciaIvaM/100,2) end,0),
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay-sum(z.Amount),
			AmountPan=a.AmountPan,AmountPag=sum(z.Amount),
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [pur].[AccRel] z
		Left Outer Join [pur].[Accounts] a On a.DocID=z.DocIDD
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where z.DocID=@DocID
			and substring(a.Doc,3,1)<>'X'
		Group By z.DocIDD,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.SupplierID,c.Name,b.Note,b.CbteTipo,
			b.FinDate,b.DiscFinc,a.AmountDoc,a.AmountPay,a.AmountPan,
			b.AmountPIbr,b.AmountPMun,b.AmountPIva,b.AmountIInt,b.AmountOTri,
			b.AmountIva,b.AmountIFac,c.GciaIvaE,c.GciaIvaM,
			d.Name,e.Name,b.DaysVal,b.RecDate
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,b.RecDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			AmountTax=isnull((b.AmountPIbr+b.AmountPMun+b.AmountPIva+b.AmountIInt+b.AmountOTri+
				case when b.AmountIva>0 then b.AmountIva when b.AmountIFac>0 then b.AmountIFac else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaE/100)))*c.GciaIvaE/100,2) end)*-1,0),
			AmountIvc=isnull((case when b.AmountIva+b.AmountIFac>0 then 0 else
					round(((a.AmountDoc-b.AmountPIbr-b.AmountPMun-b.AmountPIva-b.AmountIInt-b.AmountOTri)/(1+(c.GciaIvaM/100)))*c.GciaIvaM/100,2) end)*-1,0),
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [pur].[AccRel] z
		Left Outer Join [pur].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [pur].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where z.DocID=@DocID 
			and substring(a.Doc,3,1)<>'X'
			and substring(z.DocC,1,2)='NC'
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.SupplierID,c.Name,b.Note,b.CbteTipo,
			b.FinDate,b.DiscFinc,a.AmountDoc,a.AmountPay,a.AmountPan,
			b.AmountPIbr,b.AmountPMun,b.AmountPIva,b.AmountIInt,b.AmountOTri,
			b.AmountIva,b.AmountIFac,c.GciaIvaE,c.GciaIvaM,
			d.Name,e.Name,b.DaysVal,b.RecDate
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay-sum(z.Amount),
			AmountPan=a.AmountPan,AmountPag=sum(z.Amount),
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[AccRel] z
		Left Outer Join [pur].[Accounts] a On a.DocID=z.DocIDD
		Left Outer Join [pur].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where z.DocID=@DocID
			and substring(a.Doc,3,1)='X'
		Group By z.DocIDD,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.SupplierID,c.Name,b.Note,
			a.AmountDoc,a.AmountPay,a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=isnull(c.SupplierID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[AccRel] z
		Left Outer Join [pur].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [pur].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where z.DocID=@DocID 
			and substring(a.Doc,3,1)='X'
			and substring(z.DocC,1,2)='NC'
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.SupplierID,c.Name,b.Note,
			a.AmountDoc,a.AmountPay,a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,RecDate=a.DocDate,
			EntityID=b.SupplierID,EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			AmountTax=0,AmountIvc=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName='',PayMethName='',DaysVal=0
		From [pur].[AccRel] z
		Left Outer Join [pur].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [pur].[Payments] b On a.DocID=b.DocID
		Left Outer Join [pur].[Suppliers] c On b.SupplierID=c.SupplierID
		Where z.DocID=@DocID and substring(z.DocC,1,2)='OP' and z.DocIDC<>@DocID
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			b.SupplierID,c.Name,b.Note,
			a.AmountDoc,a.AmountPay,a.AmountPan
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


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdDocsAccRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdDocsAccRel]
GO

Create or Alter Procedure [pur].[uspUpdDocsAccRel]
(
	@DocAccount char(16),@DocID int,@SuppPayID int,
	@XmlPath varchar(100),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete a From [pur].[AccRel] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (DocIDD int,DocIDC int) b
				On a.DocID=@DocID
					and a.DocIDD=b.DocIDD 
					and a.DocIDC=case when b.DocIDC=0 then @DocID else b.DocIDC end
				Where a.DocID=@DocID and b.DocIDD Is Null
			Update [pur].[AccRel]
				Set Amount=b.Amount,UpdDate=getdate()
				From [pur].[AccRel] a,
				(Select DocIDD=x.DocIDD,DocIDC=x.DocIDC,Amount=x.Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocIDD int,DocIDC int,Amount money) x) b
				Where a.DocID=@DocID
					and a.DocIDD=b.DocIDD
					and a.DocIDC=case when b.DocIDC=0 then @DocID else b.DocIDC end
					and a.Amount<>b.Amount
			Insert Into [pur].[AccRel]
				(DocID,DocD,DocIDD,Amount,DocC,DocIDC)
				Select @DocID,x.DocD,x.DocIDD,x.Amount,
					DocC=case when x.DocIDC=0 then @DocAccount else x.DocC end,
					DocIDC=case when x.DocIDC=0 then @DocID else x.DocIDC end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocD char(16),DocIDD int,
						DocC char(16),DocIDC int,Amount money) x
					Left Outer Join [pur].[AccRel] y On y.DocID=@DocID
						and y.DocIDD=x.DocIDD 
						and y.DocIDC=case when x.DocIDC=0 then @DocID else x.DocIDC end
					Where y.DocID Is Null
				Update [pur].[Accounts] Set SupplierID=@SuppPayID
					Where DocID In 
					(Select DocIDD From [pur].[AccRel] Where DocID=@DocID and @DocID>0	
						Union Select DocIDC From [pur].[AccRel] Where DocID=@DocID and @DocID>0)
					and SupplierID<>@SuppPayID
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
