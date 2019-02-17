EXEC SP_ADDLINKEDSERVER
@server = 'WS02\SQL2016',
@srvproduct = '',
@provider = 'MSDASQL',
@provstr = 'DRIVER={SQL Server};SERVER=WS02\SQL2016'
GO

EXEC SP_ADDLINKEDSERVER
@server = 'VSBOSCH03',
@srvproduct = '',
@provider = 'MSDASQL',
@provstr = 'DRIVER={SQL Server};SERVER=VSBOSCH03'
GO

--ERRORES
--select * from [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC] where doc='IC' and docid=9913 and itemid=100428662
--select * from [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC] where doc='IC' and docid=11974 and itemid=100464815

Delete From [snt].[TransacInf]
Insert Into [snt].[TransacInf]
	(Doc,DocID,SerialID,CreDate,CreUser,TransNum,
		gtin,numero_serial,f_evento,h_evento,
		gln_origen,cuit_origen,gln_destino,cuit_destino,
		n_remito,n_factura,vencimiento,lote,id_evento,
		ErrMsg,State,UpdUser,UpdDate)
	Select Doc,DocID,ItemID,UpdDate,UpdUser,TransNo,
			gtin,numero_serial,f_evento,h_evento,
			gln_origen,cuit_origen,gln_destino,cuit_destino,
			n_remito,n_factura,vencimiento,lote,id_evento,
			ErrMsg,State,
			UpdUser=case when state='' then '' else UpdUser end,
			UpdDate=case when state='' then null else UpdDate end
	From [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC]
	WHERE TRANSNO NOT IN (144090814,1636215467)
GO

Delete From [snt].[TransacAnn]
Insert Into [snt].[TransacAnn]
	(Doc,DocID,SerialID,CreDate,CreUser,TransNum,AnnTransNum,ErrMsg)
	Select Doc,DocID,ItemID,AnnDate,AnnUser,TransNo,AnnTransNo,AnnMsg
	From [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC]
	Where AnnTransNo>0
	Group By Doc,DocID,ItemID,AnnDate,AnnUser,TransNo,AnnTransNo,AnnMsg
GO

Update [snt].[TransacInf] Set id_evento='0'
From [snt].[TransacInf] where id_evento='*'
GO
