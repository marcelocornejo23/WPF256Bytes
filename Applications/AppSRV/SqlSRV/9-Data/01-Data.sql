Set Identity_Insert [srv].[Services] On
Insert Into [srv].[Services]
	(ServiceID,Name,Prioridad,Note,Testing,CreUser)
	Values (1,'FACTURACION ELECTRONICA',1,'EJECUTAR DIARIAMENTE CADA DIEZ MINUTOS',1,'MARCELO.CORNEJO')
Insert Into [srv].[Services]
	(ServiceID,Name,Prioridad,Note,Testing,CreUser)
	Values (2,'ACTUALIZACION ALFABETA',1,'EJECUTAR DIARIAMENTE A LAS 10HS Y 17HS, TAMBIEN MENSUALMENTE BASE COMPLETA',1,'MARCELO.CORNEJO')
Set Identity_Insert [srv].[Services] Off
GO
Delete From [srv].[Notifications]
Insert Into [srv].[Notifications]
	(ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
	Values (1,'marcelo.cornejo@256bytes.com.ar',1,1,1)
Insert Into [srv].[Notifications]
	(ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
	Values (1,'servicios@drogueriabosch.com.ar',1,1,0)
Insert Into [srv].[Notifications]
	(ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
	Values (2,'marcelo.cornejo@256bytes.com.ar',1,1,1)
Insert Into [srv].[Notifications]
	(ServiceID,Email,NotifyOK,NotifyErr,NotifyLog)
	Values (2,'servicios@drogueriabosch.com.ar',1,1,0)
Select * From [srv].[Notifications]
GO

Update [srv].[Services] Set Testing=1  From [srv].[Services] Where ServiceID=1
Delete From [srv].[ServiceParams]	
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'WsAfipCuit',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','23178498479'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnTrayName',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','\\WS02\PDFCreator'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnEnabled',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','YES'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnCopies',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','12'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PathClipperData',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','C:\BOSCHCLIP\'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'CertificatePath',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','C:\256Bytes\Applications\FacEClip\FacEClip\Certificates\Test\256bytes.pfx'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'UpdClipper',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','NO'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'DOSFileName',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','CCLIPPER.BAT'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'DOSFilePath',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','C:\256Bytes'))
--Insert Into [srv].[ServiceParams]
--	(ServiceID,ParamName,ParamValue)
--	Values (1,'ProClipper',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','YES'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'WsIvaID',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','1'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCE',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','0'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCECBU',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida',''))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCECBUAlias',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida',''))
GO

Update [srv].[Services] Set Testing=0  From [srv].[Services] Where ServiceID=1
Delete From [srv].[ServiceParams]	
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'WsAfipCuit',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','33695415139'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnTrayName',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','\\VSBOSCH02\HP-LJ-4015-01-2-GENERAL'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnEnabled',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','YES'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PrnCopies',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','12'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'PathClipperData',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','Z:\Drog\DAT\'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'CertificatePath',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','Z:\WSRV\Certificado\DrogBosch.pfx'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'UpdClipper',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','YES'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'DOSFileName',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','CCLIPPER.EXE'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'DOSFilePath',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','Z:\WSRV\Clipper'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'ProClipper',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','YES'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'WsIvaID',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','4'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCE',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','1'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCECBU',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','3300004410040004121063'))
Insert Into [srv].[ServiceParams]
	(ServiceID,ParamName,ParamValue)
	Values (1,'FCECBUAlias',EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','GRUPO.BOSCH.BSF'))
GO
