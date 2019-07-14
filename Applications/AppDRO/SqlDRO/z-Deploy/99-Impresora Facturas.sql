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

Use [256DRO]
GO

Update [gen].[AppDocs]
	Set PrintFormName='GENERAL'
	From [gen].[AppDocs]
	Where DocTyp='FV'
GO

