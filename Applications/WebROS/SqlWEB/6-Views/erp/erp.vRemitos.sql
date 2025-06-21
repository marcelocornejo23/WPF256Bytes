ALTER View [erp].[vRemitos]
As
	Select DocID=b.OrdID,NumeroComprobanteRemito='R'+
		Right('00000'+Convert(varchar(5),a.SucNo),5)+
		Right('00000000'+Convert(varchar(8),a.DocNo),8),
		FechaEntrega=convert(date,a.DocDate),
		ProductID=b.ProductID,
		PrecioPublico=b.UnitPrice,PrecioReferencia=b.UnitPrice,
		PrecioFacturado=b.UnitPrice-round(b.UnitPrice*b.Disc1/100,2),
		CantidadEntregada=sum(b.Quantity)
		From [ERPRosfar].[sales].[Remits] a
		Left Outer Join [ERPRosfar].[sales].[RemitDetails] b On a.DocID=b.DocID
		Where a.InvTypeID in (Select InvTypeID From [igm].[Convenios])
			and a.State<>'A'
		Group By a.DocID,a.SucNo,a.DocNo,a.DocDate,
			b.OrdID,b.ProductID,b.UnitPrice,b.Disc1,b.Disc2
GO
