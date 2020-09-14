Update [ERPBosch].[Sales].[Devolutions] 
	Set UpdDate='20120521 05:35:31.440'
	From [ERPBosch].[Sales].[Devolutions] 
	Where DocID=4
Update [ERPBosch].[Sales].[DevolutionDetails]
	Set QtyDev=1
	From [ERPBosch].[Sales].[DevolutionDetails]
	Where ItemID>0 and
		QtyDev+QtyCli+QtyMan+QtySeg+QtyDes+QtyVal+QtyPsc=0
Update [ERPBosch].[Sales].[InvoiceDetails]
	Set RemID=6
	From [ERPBosch].[Sales].[InvoiceDetails]
	Where DocID=94 and ItemID=100010703
GO
