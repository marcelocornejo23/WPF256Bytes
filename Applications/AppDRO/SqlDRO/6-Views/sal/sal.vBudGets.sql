Create Or Alter View [sal].[vBudGets]
As
	Select a.docid,a.doctyp,
		a.invtypeid,a.factypeid,a.facitemid,
		a.CustomerID,a.CustInvID,a.CustPayID,a.SPersonID,
		a.stockid,a.agentid,a.purchaseorder,
		a.templateid,a.destyp,a.desid,
		a.Priority,a.PerUtiMin,a.PerUtiSug,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,
		a.fixprice,a.DecPrice,a.fdiscount,a.discountg,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.DaysBud,a.upduser,a.upddate,a.creuser,a.credate,
		CustomerName=isnull(b.Name,''),
		Address=isnull(b.AddressStreet,''),
		ProvCode=isnull(b.ProvCode,''),
		CityName=isnull(b.CityName,''),
		PostalCode=isnull(b.PostalCode,''),
		Cuit=isnull(b.cuit,''),
		IvaName=isnull(b.IvaName,''),
		PayTypeName=isnull(e.Name,''),
		PayMethName=isnull(f.name,''),
		AgentName=isnull(c.name,''),
		AgentAddress=isnull(c.Address,''),
		AgentProvCode=isnull(c.ProvCode,''),
		AgentCityName=isnull(c.CityName,''),
		AgentPostalCode=isnull(c.PostalCode,''),
		AgentCuit=isnull(c.cuit,''),
		AgentGln=isnull(c.Gln,'')
		From [sal].[BudGets] a
		Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
		Left Outer Join [snt].[vAgents] c On a.AgentID=c.AgentID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
GO

Create Or Alter View [sal].[vDocBudGets]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vBudGets] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopBudGets]
As
	Select a.DocID,b.ProductID
		From [sal].[BudGets] a
		Left Outer Join [sal].[BudGetsDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.ProductID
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
