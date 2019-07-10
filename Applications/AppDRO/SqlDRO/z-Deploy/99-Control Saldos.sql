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

Select ClpSaldo=@Clp,SqlSaldo=@Sql,DifSaldo=@Clp-@Sql
GO


Select a.cod,a.pagclip,b.customerid,b.pagsql,dif=a.pagclip-b.pagsql,a.com,a.suc,a.nro,a.fec
From dbo.vPagdetCLP a
Left Outer Join dbo.vPagdetSQL b On a.cod=b.customerid and a.com=b.doc and a.suc=b.docpto and a.nro=b.docnum
where b.customerid is null and a.com<>'RE'
order by a.Cod
GO


Select a.cod,a.pagclip,b.customerid,b.pagsql,dif=a.pagclip-b.pagsql,a.com,a.suc,a.nro,a.fec
From dbo.vPagdetCLP a
Left Outer Join dbo.vPagdetSQL b On a.cod=b.customerid and a.com=b.doc and a.suc=b.docpto and a.nro=b.docnum
where a.pagclip<>b.pagsql and a.com<>'RE'
GO
