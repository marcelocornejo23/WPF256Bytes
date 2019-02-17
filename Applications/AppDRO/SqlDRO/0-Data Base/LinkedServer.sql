select * from snt.TransacInf

Select * From [WS02\SQL2016].[MTSBOSCH].[TRACE].[ANMATTRANSC]


EXEC SP_ADDLINKEDSERVER
@server = 'WS02\SQL2016',
@srvproduct = '',
@provider = 'MSDASQL',
@provstr = 'DRIVER={SQL Server};SERVER=WS02\SQL2016'
