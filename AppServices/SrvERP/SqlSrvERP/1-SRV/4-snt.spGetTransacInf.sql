Create or Alter Procedure [snt].[uspGetTransacInf]
(
	@Doc char(2)
)
As
	Declare @DateIni char(8)='20111201',@DateEnd char(8)='20201231'
	Select a.DocTypID,a.DocTyp,b.ProductID,b.BatchID,a.SerialID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,d.VtoDate,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else d.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end,z.TransNo
		From [256DRO].[sto].[Transactions] a
		Left Outer Join [256DRO].[pro].[ProdSerials] b On a.SerialID=b.SerialID
		Left Outer Join [256DRO].[pro].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [256DRO].[pro].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [256SRV].[erp].[vAnmatTransc] z On 
			a.DocTyp=z.DocTyp and a.DocTypID=z.DocTypID 
			and a.SerialID=z.ItemID
			and z.State<>'A' 
			and z.ErrMsg=''
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and a.DocTyp=@Doc
			and a.SerialID>0
			and a.SNTInf=1
			and z.TransNo is null
GO