Delete From [gen].[VarParams]
Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('Clipper','PathData',EncryptByPassPhrase(@ClaveEncriptacion,'C:\BOSCHCLIP\DBF\'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('Clipper','RunClipper',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','NO'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('Clipper','DOSFilePath',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','Z:\WSRV\Clipper'))

Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','Testing',EncryptByPassPhrase(@ClaveEncriptacion,'0'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','Cuit',EncryptByPassPhrase(@ClaveEncriptacion,'33695415139'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','IvaID',EncryptByPassPhrase(@ClaveEncriptacion,'4'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','PtoVta',EncryptByPassPhrase(@ClaveEncriptacion,'3'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','CertificatePath',EncryptByPassPhrase(@ClaveEncriptacion,'Z:\WSRV\Certificado\DrogBosch.pfx'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','CertificatePathTest',EncryptByPassPhrase(@ClaveEncriptacion,'Z:\WSRV\Certificado\DrogBosch.pfx'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','FCE',EncryptByPassPhrase(@ClaveEncriptacion,'1'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','FCECBU',EncryptByPassPhrase(@ClaveEncriptacion,'3300004410040004121063'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','FCECBUAlias',EncryptByPassPhrase(@ClaveEncriptacion,'GRUPO.BOSCH.BSF'))
GO



Exec [gen].[uspGetVarParams] 'Clipper','mc'
GO

Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
Update gen.VarParams
	Set ParamValue=EncryptByPassPhrase(@ClaveEncriptacion,'C:\BOSCHCLIP\DBF\')
	From gen.VarParams
	Where ParamName='PathData'
Update gen.VarParams
	Set ParamValue=EncryptByPassPhrase(@ClaveEncriptacion,'NO')
	From gen.VarParams
	Where ParamName='RunClipper'
GO