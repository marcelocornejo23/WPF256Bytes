Create OR Alter View [erp].[vDocDocID]
As
		Select Doc='IN',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockInv] a
	Union
		Select Doc='IC',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Purchasing].[Receivings] a
	Union
		Select Doc='OD',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Purchasing].[DevOrders] a
	Union
		Select Doc='DC',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Purchasing].[Devolutions] a
	Union
		Select Doc='AN',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockAdjNeg] a
	Union
		Select Doc='AP',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockAdjPos] a		
	Union
		Select Doc='DE',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockDest] a			
	Union
		Select Doc='TR',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockTransf] a	
	Union
			Select Doc='PE',DocID=a.DocNo,ERPDocID=a.DocID
			From [ERPBosch].[Products].[StockPerd] a	
	Union
		Select Doc='PD',DocID=DocID,ERPDocID=a.DocID
			From [ERPBosch].[Sales].[DevOrders] a	
	Union
		Select Doc='PV',DocID=DocID,ERPDocID=a.DocID
			From [ERPBosch].[Sales].[Orders] a	
	Union
		Select Doc='RV',DocID=isnull(z.DocID,0),ERPDocID=a.DocID
			From [ERPBosch].[Sales].[Remits] a
			Left Outer Join [256DRO].[sal].[DispatchNotes] z On a.SucNo=z.DocPto
					and a.DocNo=z.DocNum
	Union
		Select Doc='FV',DocID=isnull(z.DocID,0),ERPDocID=a.DocID
			From [ERPBosch].[Sales].[Invoices] a
			Left Outer Join [256DRO].[sal].[Invoices] z On z.Doc='FC'
					and a.SucNo=z.DocPto
					and a.DocNo=z.DocNum
	Union
		Select Doc='DV',DocID=DocID,ERPDocID=a.DocID
			From [ERPBosch].[Sales].[Devolutions] a
GO


Create or Alter Function [erp].[ufnGetDocDocID]
(
	@Doc char(2),@DocID int
)
Returns Int
As
Begin
	Declare @RetVal int
	If @Doc='IN'
		Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockInv] Where DocID=@DocID
	If @Doc='IC'
		Select @RetVal=DocNo
			From [ERPBosch].[Purchasing].[Receivings] Where DocID=@DocID
	If @Doc='OD'
		Select @RetVal=DocNo
			From [ERPBosch].[Purchasing].[DevOrders] Where DocID=@DocID
	If @Doc='DC'
		Select @RetVal=DocNo
			From [ERPBosch].[Purchasing].[Devolutions] Where DocID=@DocID
	If @Doc='AN'
		Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockAdjNeg] Where DocID=@DocID
	If @Doc='AP'
		Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockAdjPos] Where DocID=@DocID		
	If @Doc='DE'
		Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockDest] Where DocID=@DocID			
	If @Doc='TR'
		Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockTransf] Where DocID=@DocID	
	If @Doc='PE'
			Select @RetVal=DocNo
			From [ERPBosch].[Products].[StockPerd] Where DocID=@DocID	
	If @Doc='PD'
		Select @RetVal=DocID
			From [ERPBosch].[Sales].[DevOrders] Where DocID=@DocID	
	If @Doc='PV'
		Select @RetVal=DocID
			From [ERPBosch].[Sales].[Orders] Where DocID=@DocID	
	If @Doc='RV'
		Select @RetVal=isnull(z.DocID,0)
			From [ERPBosch].[Sales].[Remits] a
			Left Outer Join [256DRO].[sal].[DispatchNotes] z On a.SucNo=z.DocPto
					and a.DocNo=z.DocNum
			Where a.DocID=@DocID	
	If @Doc='FV' or @Doc='FC'
		Select @RetVal=isnull(z.DocID,0)
			From [ERPBosch].[Sales].[Invoices] a
			Left Outer Join [256DRO].[sal].[Invoices] z On z.Doc='FC'
					and a.SucNo=z.DocPto
					and a.DocNo=z.DocNum
			Where a.DocID=@DocID
	If @Doc='ID' or @Doc='DV'
		Select @RetVal=DocID
			From [ERPBosch].[Sales].[Devolutions] Where DocID=@DocID	
	Return isnull(@RetVal,0)
End
GO

