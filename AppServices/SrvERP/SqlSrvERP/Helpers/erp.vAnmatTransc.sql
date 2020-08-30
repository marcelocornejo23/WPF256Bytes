Create View [erp].[vAnmatTransc]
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
		Where a.Doc In ('DV','RV','FV')
GO
