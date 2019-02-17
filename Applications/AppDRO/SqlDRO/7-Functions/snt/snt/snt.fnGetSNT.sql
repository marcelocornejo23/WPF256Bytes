IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[snt].[ufnGetSNTInf]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [snt].[ufnGetSNTInf]
GO

Create Function [snt].[ufnGetSNTInf]
	(
		@DateIni char(8),@DateEnd char(8),@Doc char(2)
	)
Returns Table
As
Return
(	
	Select a.DocID,DocTyp=a.Doc,b.ProductID,b.BatchID,SerialID=a.ItemID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,
		VtoDate=case when b.VtoDate='' then d.ExpDate+'28' else b.VtoDate end,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else c.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [ERPBosch].[Products].[StockItems] a
		Left Outer Join [ERPBosch].[Products].[ProdItems] b On a.ItemID=b.ItemID
		Left Outer Join [ERPBosch].[Products].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [ERPBosch].[Products].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [snt].[TransacInf] x On a.Doc=x.Doc
			and a.DocID=x.DocID and a.ItemID=x.SerialID
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.Doc=@Doc 
			and a.InfAnmat=0 and b.Anmat=1
			and x.DocID is null
)
GO