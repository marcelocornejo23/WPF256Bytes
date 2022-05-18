Select GLN,Password=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',Password)) 
	From [MTSBosch].dbo.Parameters
GO
Update [MTSBosch].dbo.Parameters 
	Set Password=EncryptByPassPhrase('Serre-Montauban 24 de julio de 1916','TRAZA1605')
	From [MTSBosch].dbo.Parameters
GO


Update [256DRO].dbo.Parameters 
	Set SNTDateIni='20170101',SNTMaxTransmits=1000,GastoAdmFactura=150,GastoAdmCheques=250,
		SNTPassword=EncryptByPassPhrase('Serre-Montauban 24 de julio de 1916','TRAZA1605')
	From [256DRO].dbo.Parameters
GO

Select SNTDateIni,SNTMaxTransmits,GastoAdmFactura,GastoAdmCheques,
	SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',SNTPassword)) 
	From [256DRO].dbo.Parameters
GO

Use [256SRV]
GO

Update [srv].[ServiceParams]
	Set ParamValue=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','\\VSBOSCH02\HP-LJ-4015-01-2-GENERAL')
	From [srv].[ServiceParams]
	Where ParamName='PrnTrayName' and ServiceID=1
GO

Select ParamName,ParamValue=Convert(varchar(257),DecryptByPassPhrase(
	'Xochiyáoyotl, Guerra Florida',ParamValue))
	From [srv].[ServiceParams]
	Where ParamName='PrnTrayName' and ServiceID=1
GO