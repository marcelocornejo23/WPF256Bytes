IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'VarParams' AND TABLE_SCHEMA = 'gen')
    DROP TABLE  [gen].[VarParams]
GO
CREATE TABLE [gen].[VarParams](
	[ParamGroup] [varchar] (20) NOT NULL,
	[ParamName] [varchar] (50) NOT NULL,
	[ParamValue] VarBinary(500) Null,
 CONSTRAINT [PK_gen.VarParams] PRIMARY KEY CLUSTERED 
([ParamGroup] ASC, [ParamName] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetVarParams]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetVarParams]
GO

Create Procedure [gen].[uspGetVarParams] 
(
	@ParamGroup varchar(20),@UserLog varchar(20)
)
With Encryption
As
Begin
	Begin Try
		Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
		Select ParamName,ParamValue=Convert(varchar(200),DecryptByPassPhrase(@ClaveEncriptacion,ParamValue))
			From [gen].[VarParams]
			Where ParamGroup=@ParamGroup
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Delete From [gen].[VarParams]
Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','Testing',EncryptByPassPhrase(@ClaveEncriptacion,'0'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','Cuit',EncryptByPassPhrase(@ClaveEncriptacion,'23178498479'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','IvaID',EncryptByPassPhrase(@ClaveEncriptacion,'1'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','PtoVta',EncryptByPassPhrase(@ClaveEncriptacion,'3'))
--Insert Into [gen].[VarParams]
--	(ParamGroup,ParamName,ParamValue)
--	Values ('WsAfip','CertificatePath',EncryptByPassPhrase(@ClaveEncriptacion,'C:\256Bytes\Certificates\256Bytes2018\256bytes.pfx'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','CertificatePath',EncryptByPassPhrase(@ClaveEncriptacion,'C:\256Bytes\Certificates\256Bytes2020\256bytes2020.pfx'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','CertificatePathTest',EncryptByPassPhrase(@ClaveEncriptacion,'C:\256Bytes\Certificates\256BytesTesting\256bytes.pfx'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','FCE',EncryptByPassPhrase(@ClaveEncriptacion,'0'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)
	Values ('WsAfip','FCECBU',EncryptByPassPhrase(@ClaveEncriptacion,'0150506101000116365179'))
Insert Into [gen].[VarParams]
	(ParamGroup,ParamName,ParamValue)                                      
	Values ('WsAfip','FCECBUAlias',EncryptByPassPhrase(@ClaveEncriptacion,'CORNEJO0150506101000'))
GO


--------------------------CERTIFICADO SE CAMBIA EN 256ERP
Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
Select ParamName,ParamValue=Convert(varchar(200),DecryptByPassPhrase(@ClaveEncriptacion,ParamValue))
	From [gen].[VarParams]
	Where ParamName='CertificatePath'
GO

Declare @ClaveEncriptacion varchar(250)='Xochiyáoyotl, Guerra Florida'
Update [gen].[VarParams]
	Set ParamValue=EncryptByPassPhrase(@ClaveEncriptacion,'C:\256Bytes\Certificates\256Bytes2022\256bytes2022.pfx')
	From [gen].[VarParams]
	Where ParamName='CertificatePath'
GO
