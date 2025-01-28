Create Or Alter View [sal].[vTenders]
As
	Select a.docid,a.doctyp,a.docdate,
		a.invtypeid,a.factypeid,a.facitemid,
		a.CustomerID,a.CustInvID,a.CustPayID,a.SPersonID,
		a.stockid,a.purchaseorder,a.templateid,a.Priority,
		a.PerUtiMin,a.PerUtiSug,a.PerUtiVar,a.PerUtiApl,
		a.paytypeid,a.DaysDue,a.paymethid,a.daysval,
		a.fixprice,a.DecPrice,a.QtyFracc,a.QtyItems,
		a.fdiscount,a.discountg,
		a.TenderTypeID,a.TenderNum,a.TenDate,
		a.PriceUnit,a.PriceQPed,
		a.OpeDate,a.OpeHour,a.DaysBid,a.DaysDis,a.Expediente,
		a.AmountGar,a.AmountPli,a.AmountSel,
		a.NoteHeader,a.NoteFooter,a.NoteDispatch,a.NoteInvoice,
		a.note,a.StdID,a.StdCauseID,a.StdNote,a.StdWFlowID,
		a.upduser,a.upddate,a.creuser,a.credate,
		CustomerName=isnull(b.Name,''),
		Address=isnull(b.AddressStreet,''),
		ProvCode=isnull(b.ProvCode,''),
		CityName=isnull(b.CityName,''),
		PostalCode=isnull(b.PostalCode,''),
		Cuit=isnull(b.cuit,''),
		IvaName=isnull(b.IvaName,''),
		PayTypeName=isnull(e.Name,''),
		PayMethName=isnull(f.name,'')
		From [sal].[Tenders] a
		Left Outer Join [sal].[vCustomers] b On a.CustomerID=b.CustomerID
		Left Outer Join [acc].[PaymentTypes] e On a.PayTypeID=e.PayTypeID
		Left Outer Join [acc].[PaymentMethods] f On a.PayMethID=f.PayMethID
GO

Create Or Alter View [sal].[vDocTenders]
As
	Select a.*,
		Detour=isnull(x.Detour,''),DetourID=isnull(x.DetourID,0),
		Complaint=isnull(y.ComplaintID,''),ComplaintID=isnull(y.ComplaintID,0),
		Ticket=isnull(z.Ticket,''),TicketID=isnull(z.TicketID,0)
		From [sal].[vTenders] a
		Left Outer Join [qms].[vDetourDocs] x On a.DocTyp=x.DocTyp and a.DocID=x.DocID
		Left Outer Join [qms].[vComplaintDocs] y On a.DocTyp=y.DocTyp and a.DocID=y.DocID
		Left Outer Join [qms].[vTicketDocs] z On a.DocTyp=z.DocTyp 	and a.DocID=z.DocID
GO

Create Or Alter View [sal].[vDopTenders]
As
	Select a.DocID,b.DrugID,b.Power,b.MUnitID,b.DosageID,b.ProductID
		From [sal].[Tenders] a
		Left Outer Join [sal].[TendersDetail] b On a.DocID=b.DocID
		Group By a.DocID,b.DrugID,b.Power,b.MUnitID,b.DosageID,b.ProductID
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
