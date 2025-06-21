ALTER View [igm].[vOrders]
As
	Select a.DocID,a.UpdUser,a.UpdDate,a.ResUser,a.ResDate,
		FechaEntrega=c.DocDate,
		NumeroComprobanteRemito=case when c.DocNo is null then '' else 
			'R'+Right('00000'+Convert(varchar(5),c.SucNo),5)+
			Right('00000000'+Convert(varchar(8),c.DocNo),8) end,
		FechaFactura=e.DocDate,
		NumeroComprobanteFactura=case when e.DocNo is null then '' else 
			e.DocL+Right('00000'+Convert(varchar(5),e.SucNo),5)+
			Right('00000000'+Convert(varchar(8),e.DocNo),8) end
		From [ERPRosfar].[Sales].[Orders] a
		Left Outer Join [ERPRosfar].[Sales].[RemitDetails] b On a.DocID=b.OrdID
		Left Outer Join [ERPRosfar].[Sales].[Remits] c On b.DocID=c.DocID
			and c.State<>'A'
		Left Outer Join [ERPRosfar].[Sales].[InvoiceDetails] d On a.DocID=d.OrdID
		Left Outer Join [ERPRosfar].[Sales].[Invoices] e On d.DocID=e.DocID
			and c.State<>'A'
		Group By a.DocID,a.UpdUser,a.UpdDate,a.ResUser,a.ResDate,
			c.DocDate,c.SucNo,c.DocNo,e.DocDate,e.DocL,e.SucNo,e.DocNo
GO
