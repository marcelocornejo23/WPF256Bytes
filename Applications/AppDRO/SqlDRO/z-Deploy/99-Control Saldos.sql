-- CONTROL SALDO CLIENTES CLIPPER/SQL
-- PROCESAR NC POR ANULACION, NC POR FACTURAS DUPLICADAS, CONCILIACION CLIPPER, CONCILIACION COBRANZAS
-- NCND, SRVDBF, BACKUPS 256DRO Y 256DBF
Declare @Clp money,@Sql money
SELECT @Clp=sum(case when com='FC' OR com='ND' then imp-isnull(pag,0)-isnull(pan,0) else (imp-isnull(pag,0)-isnull(pan,0))*-1 end)
FROM dbf.cliCtcBOS
where isnull(pgo,' ')=' '
Select @Sql=sum(case when substring(doc,1,2)='FC' OR substring(doc,1,2)='ND' then amountdoc-amountpay-amountpan  else (amountdoc-amountpay-amountpan)*-1 end)
From [256DRO].sal.Accounts a
Where amountdoc>amountpay-amountpan

Declare @SaldoRes money,@SaldoPen money
Select @SaldoRes=sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan else (amountdoc-amountpan)*-1 end)
From [256DRO].sal.Accounts
Select @SaldoPen=sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan-amountpay else (amountdoc-amountpan-amountpay)*-1 end)
From [256DRO].sal.Accounts
Select 'CONTROL CLIPPER/SQL',ClpSaldo=@Clp,SqlSaldo=@Sql,DifSaldo=@Clp-@Sql,
	'CONTROL SQL BALANCE-PENDIENTE',@SaldoRes,@SaldoPen,DifSañdo=@SaldoRes-@SaldoPen
GO


-- TODOS TIENEN QUE DAR VACIOS
Select a.cod,a.pagclip,b.customerid,b.pagsql,dif=a.pagclip-b.pagsql,a.com,a.suc,a.nro,a.fec
From dbo.vPagdetCLP a
Left Outer Join dbo.vPagdetSQL b On a.cod=b.customerid and a.com=b.doc and a.suc=b.docpto and a.nro=b.docnum
where b.customerid is null and a.com<>'RE' and a.pagclip>0
order by a.Cod
GO
Select a.cod,a.pagclip,b.customerid,b.pagsql,dif=a.pagclip-b.pagsql,a.com,a.suc,a.nro,a.fec
From dbo.vPagdetCLP a
Left Outer Join dbo.vPagdetSQL b On a.cod=b.customerid and a.com=b.doc and a.suc=b.docpto and a.nro=b.docnum
where a.pagclip<>b.pagsql and a.com<>'RE'
GO
Select c.DocNum,b.CustomerID,a.DocIDC,a.DocC,b.AmountDoc,b.AmountPay,Amount=sum(a.Amount)
From [256DRO].sal.AccRel a
Left Outer Join [256DRO].sal.Accounts b On a.DocIDC=b.DocID
Left Outer Join [256DRO].sal.Payments c On a.DocID=c.DocID
Group By c.DocNum,b.CustomerID,a.DocIDC,a.DocC,b.AmountDoc,b.AmountPay
Having b.AmountPay<>sum(a.Amount)
Select c.DocNum,b.CustomerID,a.DocIDD,a.DocD,b.AmountDoc,b.AmountPay,Amount=sum(a.Amount)
From [256DRO].sal.AccRel a
Left Outer Join [256DRO].sal.Accounts b On a.DocIDD=b.DocID
Left Outer Join [256DRO].sal.Payments c On a.DocID=c.DocID
Group By c.DocNum,b.CustomerID,a.DocIDD,a.DocD,b.AmountDoc,b.AmountPay
Having b.AmountPay<>sum(a.Amount)
GO
Select CustomerID,
	SaldoRes=sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan else (amountdoc-amountpan)*-1 end),
	SaldoPen=sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan-amountpay else (amountdoc-amountpan-amountpay)*-1 end),
	SaldoDif=sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan else (amountdoc-amountpan)*-1 end)-
	sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan-amountpay else (amountdoc-amountpan-amountpay)*-1 end)
From [256DRO].sal.Accounts
Group By CustomerID
Having sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan else (amountdoc-amountpan)*-1 end)<>
	sum(case when substring(doc,1,2) in ('FC','ND') then amountdoc-amountpan-amountpay else (amountdoc-amountpan-amountpay)*-1 end)

Select a.DocID,a.CustomerID,a.Doc,a.AmountDoc,a.AmountPay,a.AmountPan,Pago=isnull(sum(b.Amount),0)
From [256DRO].sal.Accounts a
Left Outer Join [256DRO].sal.AccRel b On a.DocID=b.DocIDD
Where substring(a.Doc,1,2) in ('FC','ND')
Group By a.DocID,a.CustomerID,a.Doc,a.AmountDoc,a.AmountPay,a.AmountPan
Having a.AmountPay<>isnull(sum(b.Amount),0)
Select a.DocID,a.CustomerID,a.Doc,a.AmountDoc,a.AmountPay,a.AmountPan,Pago=isnull(sum(b.Amount),0)
From [256DRO].sal.Accounts a
Left Outer Join [256DRO].sal.AccRel b On a.DocID=b.DocIDC
Where substring(a.Doc,1,2) in ('NC','RE')
Group By a.DocID,a.CustomerID,a.Doc,a.AmountDoc,a.AmountPay,a.AmountPan
Having a.AmountPay<>isnull(sum(b.Amount),0)
GO



----CORRECCIONES----------------


Select * From dbf.cliCtcBOS where suc=3 and nro=8094 and com='FC'
Select * From dbf.cliCtcBOS where suc=3 and nro=1177 and com='NC'
Select * From [256DRO].sal.Accounts Where doc in ('FCC000300008094','NCC000300001177')

Select * from [256DRO].sal.AccRel
where docidc=34317


Select sum(amount)
from [256DRO].sal.AccRel
where docidc=34317

Select c.DocNum,b.CustomerID,a.DocIDC,a.DocC,b.AmountDoc,b.AmountPay,Amount=sum(a.Amount)
From [256DRO].sal.AccRel a
Left Outer Join [256DRO].sal.Accounts b On a.DocIDC=b.DocID
Left Outer Join [256DRO].sal.Payments c On a.DocID=c.DocID
Group By c.DocNum,b.CustomerID,a.DocIDC,a.DocC,b.AmountDoc,b.AmountPay
Having b.AmountPay<>sum(a.Amount)

Select c.DocNum,b.CustomerID,a.DocIDD,a.DocD,b.AmountDoc,b.AmountPay,Amount=sum(a.Amount)
From [256DRO].sal.AccRel a
Left Outer Join [256DRO].sal.Accounts b On a.DocIDD=b.DocID
Left Outer Join [256DRO].sal.Payments c On a.DocID=c.DocID
Group By c.DocNum,b.CustomerID,a.DocIDD,a.DocD,b.AmountDoc,b.AmountPay
Having b.AmountPay<>sum(a.Amount)

Select * From dbf.cliCtcBOS where suc=2 and nro=55866 and com='FC'
Select * From dbf.cliCtcBOS where suc=2 and nro=55292 and com='NC'
Select *,AMOUNTPAY+AMOUNTPAN 
From [256DRO].sal.Accounts Where doc in ('FCC000200055866','NCC000200055292')

--Update [256DRO].sal.Accounts
--set amountpay=amountdoc,amountpan=0
--from [256DRO].sal.Accounts 
--Where docid=11273
--Update [256DRO].sal.Accounts
--set amountpay=497.64,amountpan=amountdoc-amountpay
--from [256DRO].sal.Accounts 
--Where docid=11848

select * from [256DRO].sal.accounts where amountdoc<amountpay+amountpan

select substring(doc,1,2)
from [256DRO].sal.accounts
group by substring(doc,1,2)