Create or Alter View [erp].[vAnmatTransc]
AS
	Select DocTypID=b.DocNo,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Left Outer Join [ERPBosch].[Purchasing].[Receivings] b On a.DocID=b.DocID
		Where a.Doc='IC'
	Union
	Select DocTypID=b.DocNo,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Left Outer Join [ERPBosch].[Purchasing].[Devolutions] b On a.DocID=b.DocID
		Where a.Doc='DC'
	Union
	Select DocTypID=b.DocNo,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Left Outer Join [ERPBosch].[Products].[StockDest] b On a.DocID=b.DocID
		Where a.Doc='DE'
	Union
	Select DocTypID=b.DocNo,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Left Outer Join [ERPBosch].[Products].[StockPerd] b On a.DocID=b.DocID
		Where a.Doc='PE'
	Union
	Select DocTypID=a.DocID,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Where a.Doc In ('DV','FV')
	Union
	Select DocTypID=c.DocID,a.*
		From [MTSBosch].[Trace].[AnmatTransc] a
		Left Outer Join [ERPBosch].[Sales].[Remits] b On a.DocID=b.DocID
		Left Outer Join [256DRO].[sal].[DispatchNotes] c On b.SucNo=c.DocPto
			and b.DocNo=c.DocNum
		Where a.Doc='RV'
GO
