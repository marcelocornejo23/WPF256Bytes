Exec [256SRV].[snt].[uspGetTransacInf] 'IC'	--21
Exec [256SRV].[snt].[uspGetTransacInf] 'IN'
Exec [256SRV].[snt].[uspGetTransacInf] 'DC'	--5
Exec [256SRV].[snt].[uspGetTransacInf] 'DE'	--207
Exec [256SRV].[snt].[uspGetTransacInf] 'ID'
Exec [256SRV].[snt].[uspGetTransacInf] 'DV'
Exec [256SRV].[snt].[uspGetTransacInf] 'RV'	--873/895
GO

GO


Select a.*,b.SNTInf
From [256DRO].sto.Transactions a
Left Outer Join [256DRO].pro.ProdSerials b On a.SerialID=b.SerialID
Where DocTyp in ('IC','ID','RV','PE','DE','FV')
	and a.SerialID>0
	and a.SNTInf<>b.SNTInf
GO
