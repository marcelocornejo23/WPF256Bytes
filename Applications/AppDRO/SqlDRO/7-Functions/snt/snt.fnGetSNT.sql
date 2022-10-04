IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[snt].[uspGetSNTInf]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [snt].[uspGetSNTInf]
GO

Create or Alter Function [snt].[ufnGetSNTInf]
(
	@DateIni char(8),@DateEnd char(8),@Doc char(2)
)
Returns Table
As
Return
(	
	Select a.DocTypID,a.DocTyp,b.ProductID,b.BatchID,a.SerialID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,d.VtoDate,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else d.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [sto].[Transactions] a
		Left Outer Join [pro].[ProdSerials] b On a.SerialID=b.SerialID
		Left Outer Join [pro].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [pro].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [snt].[TransacInf] x On a.DocTyp=x.Doc
			and a.DocTypID=x.DocID and a.SerialID=x.SerialID
			and x.State<>'A'
		Left Outer Join [snt].[TransacAnn] y On a.DocTyp=y.Doc
			and a.DocTypID=y.DocID and a.SerialID=y.SerialID
			and y.AnnTransNum>0 and y.ErrMsg=''
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.DocTyp=@Doc
			and a.SerialID>0
			and a.SNTInf=1
			and a.TransNum=0 
			and x.DocID is null
			and y.DocID is null -- NUNCA TRANSMITE SERIES ANULADAS
)
GO



