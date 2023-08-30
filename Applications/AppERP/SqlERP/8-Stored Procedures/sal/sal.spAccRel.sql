Create Or Alter Procedure [sal].[uspGetAccountsPen]
(
	@CustomerID int,@FlagPay bit,@DocID int,
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=b.AmountPIbr+b.AmountPMun+
				b.AmountIva+b.AmountPIva+b.AmountIInt+b.AmountOTri,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan,
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where (a.CustomerID=@CustomerID or (@FlagPay=1 and a.CustomerID in 
			(Select CustPayID From [sal].[SubAccounts] Where CustomerID=
			(Select CustomerID From [sal].[SubAccounts] Where CustPayID=@CustomerID))))
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=(b.AmountPIbr+b.AmountPMun+
				b.AmountIva+b.AmountPIva+b.AmountIInt+b.AmountOTri)*-1,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [sal].[Accounts] a
		Left Outer Join [sal].[Invoices] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where (a.CustomerID=@CustomerID or (@FlagPay=1 and a.CustomerID in 
			(Select CustPayID From [sal].[SubAccounts] Where CustomerID=
			(Select CustomerID From [sal].[SubAccounts] Where CustPayID=@CustomerID))))
			and substring(a.Doc,3,1)<>'X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay,AmountPan=a.AmountPan,
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[Accounts] a
		Left Outer Join [sal].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On a.CustomerID=c.CustomerID
		Where (a.CustomerID=@CustomerID or (@FlagPay=1 and a.CustomerID in 
			(Select CustPayID From [sal].[SubAccounts] Where CustomerID=
			(Select CustomerID From [sal].[SubAccounts] Where CustPayID=@CustomerID))))
			and substring(a.Doc,3,1)='X' 
			and substring(a.Doc,1,2) In ('FC','ND')
			and a.AmountDoc<>a.AmountPay+a.AmountPan
			and a.DocDate>@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[Accounts] a
		Left Outer Join [sal].[AdjustmentsAcc] b On b.Doc='NC' and a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On a.CustomerID=c.CustomerID
		Where (a.CustomerID=@CustomerID or (@FlagPay=1 and a.CustomerID in 
			(Select CustPayID From [sal].[SubAccounts] Where CustomerID=
			(Select CustomerID From [sal].[SubAccounts] Where CustPayID=@CustomerID))))
			and substring(a.Doc,3,1)='X'
			and substring(a.Doc,1,2)='NC'
			and a.AmountDoc<>a.AmountPay+a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate='19000101',	DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=a.AmountPay*-1,AmountPan=a.AmountPan*-1,
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[Accounts] a
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where (a.CustomerID=@CustomerID or (@FlagPay=1 and a.CustomerID in 
			(Select CustPayID From [sal].[SubAccounts] Where CustomerID=
			(Select CustomerID From [sal].[SubAccounts] Where CustPayID=@CustomerID))))
			and substring(a.Doc,1,2)='RE'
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



Create Or Alter Procedure [sal].[uspGetAccountsDoc]
(
	@DocID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=b.AmountPIbr+b.AmountPMun+
				b.AmountIva+b.AmountPIva+b.AmountIInt+b.AmountOTri,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay-sum(z.Amount),
			AmountPan=a.AmountPan,AmountPag=sum(z.Amount),
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [sal].[AccRel] z
		Left Outer Join [sal].[Accounts] a On a.DocID=z.DocIDD
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where z.DocID=@DocID
			and substring(a.Doc,3,1)<>'X'
		Group By z.DocIDD,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.CustomerID,c.Name,b.Note,b.CbteTipo,
			b.FinDate,b.DiscFinc,a.AmountDoc,a.AmountPay,a.AmountPan,
			b.AmountPIbr,b.AmountPMun,b.AmountIva,
			b.AmountPIva,b.AmountIInt,b.AmountOTri,
			d.Name,e.Name,b.DaysVal
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=isnull(b.CbteTipo,0),
			FinDate=case when b.FinDate is null then '19000101' else b.FinDate end,
			DiscFinc=isnull(b.DiscFinc,0),
			AmountTax=(b.AmountPIbr+b.AmountPMun+
				b.AmountIva+b.AmountPIva+b.AmountIInt+b.AmountOTri)*-1,
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName=isnull(d.Name,''),PayMethName=isnull(e.Name,''),b.DaysVal
		From [sal].[AccRel] z
		Left Outer Join [sal].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Left Outer Join [acc].[PaymentTypes] d On b.PayTypeID=d.PayTypeID
		Left Outer Join [acc].[PaymentMethods] e On b.PayMethID=e.PayMethID
		Where z.DocID=@DocID 
			and substring(a.Doc,3,1)<>'X'
			and substring(z.DocC,1,2)='NC'
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.CustomerID,c.Name,b.Note,b.CbteTipo,
			b.FinDate,b.DiscFinc,a.AmountDoc,a.AmountPay,a.AmountPan,
			b.AmountPIbr,b.AmountPMun,b.AmountIva,
			b.AmountPIva,b.AmountIInt,b.AmountOTri,
			d.Name,e.Name,b.DaysVal
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc,AmountPay=a.AmountPay-sum(z.Amount),
			AmountPan=a.AmountPan,AmountPag=sum(z.Amount),
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[AccRel] z
		Left Outer Join [sal].[Accounts] a On a.DocID=z.DocIDD
		Left Outer Join [sal].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where z.DocID=@DocID
			and substring(a.Doc,3,1)='X'
		Group By z.DocIDD,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.CustomerID,c.Name,b.Note,
			a.AmountDoc,a.AmountPay,a.AmountPan
		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=isnull(c.CustomerID,0),EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate=a.DueDate,DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[AccRel] z
		Left Outer Join [sal].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [sal].[AdjustmentsAcc] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where z.DocID=@DocID 
			and substring(a.Doc,3,1)='X'
			and substring(z.DocC,1,2)='NC'
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			c.CustomerID,c.Name,b.Note,
			a.AmountDoc,a.AmountPay,a.AmountPan

		Union
		Select a.DocID,a.Doc,a.DocDate,a.DueDate,
			EntityID=b.CustomerID,EntityName=isnull(c.Name,''),
			Note=isnull(b.Note,''),CbteTipo=0,
			FinDate='19000101',	DiscFinc=0,AmountTax=0,
			AmountDoc=a.AmountDoc*-1,AmountPay=(a.AmountPay-sum(z.Amount))*-1,
			AmountPan=a.AmountPan*-1,AmountPag=sum(z.Amount*-1),
			PayTypeName='',PayMethName='',DaysVal=0
		From [sal].[AccRel] z
		Left Outer Join [sal].[Accounts] a On a.DocID=z.DocIDC 
		Left Outer Join [sal].[Payments] b On a.DocID=b.DocID
		Left Outer Join [sal].[Customers] c On b.CustomerID=c.CustomerID
		Where z.DocID=@DocID and substring(z.DocC,1,2)='RE' and z.DocIDC<>@DocID
		Group By z.DocIDC,a.DocID,a.Doc,a.DocDate,a.DueDate,
			b.CustomerID,c.Name,b.Note,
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
	OBJECT_ID(N'[sal].[uspUpdDocsAccRel]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsAccRel]
GO

Create or Alter Procedure [sal].[uspUpdDocsAccRel]
(
	@DocAccount char(16),@DocID int,@CustPayID int,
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
			Delete a From [sal].[AccRel] a
				Left Outer Join OpenXml (@iDoc,@XmlPath,2) 
					With (DocIDD int,DocIDC int) b
				On a.DocID=@DocID
					and a.DocIDD=b.DocIDD 
					and a.DocIDC=case when b.DocIDC=0 then @DocID else b.DocIDC end
				Where a.DocID=@DocID and b.DocIDD Is Null
			Update [sal].[AccRel]
				Set Amount=b.Amount,UpdDate=getdate()
				From [sal].[AccRel] a,
				(Select DocIDD=x.DocIDD,DocIDC=x.DocIDC,Amount=x.Amount
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocIDD int,DocIDC int,Amount money) x) b
				Where a.DocID=@DocID
					and a.DocIDD=b.DocIDD 
					and a.DocIDC=case when b.DocIDC=0 then @DocID else b.DocIDC end
					and a.Amount<>b.Amount
			Insert Into [sal].[AccRel]
				(DocID,DocD,DocIDD,Amount,DocC,DocIDC)
				Select @DocID,x.DocD,x.DocIDD,x.Amount,
					DocC=case when x.DocIDC=0 then @DocAccount else x.DocC end,
					DocIDC=case when x.DocIDC=0 then @DocID else x.DocIDC end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocD char(16),DocIDD int,
						DocC char(16),DocIDC int,Amount money) x
					Left Outer Join [sal].[AccRel] y On y.DocID=@DocID
						and y.DocIDD=x.DocIDD 
						and y.DocIDC=case when x.DocIDC=0 then @DocID else x.DocIDC end
					Where y.DocID Is Null
			Update [sal].[Accounts] Set CustomerID=@CustPayID
				Where DocID In 
				(Select DocIDD From [sal].[AccRel] Where DocID=@DocID and @DocID>0	
					Union Select DocIDC From [sal].[AccRel] Where DocID=@DocID and @DocID>0)
				and CustomerID<>@CustPayID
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

