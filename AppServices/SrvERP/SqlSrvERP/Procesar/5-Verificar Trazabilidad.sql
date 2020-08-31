Exec [snt].[uspGetTransacInf] 'IC'	--21
Exec [snt].[uspGetTransacInf] 'IN'
Exec [snt].[uspGetTransacInf] 'DC'	--5
Exec [snt].[uspGetTransacInf] 'DE'	--207
Exec [snt].[uspGetTransacInf] 'ID'
Exec [snt].[uspGetTransacInf] 'DV'
Exec [snt].[uspGetTransacInf] 'RV'	--873/895
GO


Select a.*,b.SNTInf
From sto.Transactions a
Left Outer Join pro.ProdSerials b On a.SerialID=b.SerialID
Where DocTyp in ('IC','ID','RV','PE','DE','FV')
	and a.SerialID>0
	and a.SNTInf<>b.SNTInf
GO
