--Exec [acc].[uspRepIvaSiap] '20170101','20180630',0,'mc'

Select a.docdate,a.doclet,a.docpto,a.docnum,a.customerid,a.CustomerName,a.amount,a.amountifac,a.amountgrav,a.amountiva
From sal.vInvoices a
Where a.DocDate>'20180101' Order By a.DocDate 

Select FechaDoc,Comprobante,Codigo,RazonSocial,Gravado,TasaIva,ImporteIva,GravDif,TasaDif,ImpIvaDif,Total
From [acc].[vIvaVentas] Where FechaReg>'20180101' Order By FechaReg