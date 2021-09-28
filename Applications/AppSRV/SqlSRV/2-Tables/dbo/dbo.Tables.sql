Alter Table dbo.Parameters
	Add EmailSMTPHost VarBinary(500) Null
Alter Table dbo.Parameters
	Add EmailFromAddress VarBinary(500) Null
Alter Table dbo.Parameters
	Add EmailCredentialUser VarBinary(500) Null
Alter Table dbo.Parameters
	Add EmailCredentialPassword VarBinary(500) Null
Alter Table dbo.Parameters
	Add EmailCredentialDomain VarBinary(500) Null
Alter Table dbo.Parameters
	Add FacturasPtoVta int Null
GO

Insert Into dbo.Parameters
	(FacturasPtoVta) Values (3)
GO

Update dbo.Parameters 
	Set EmailSMTPHost=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','smtp.office365.com'),
		EmailFromAddress=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','servicios@256bytes.com.ar'),
		EmailCredentialUser=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','marcelo.cornejo@256bytes.com.ar'),
		EmailCredentialPassword=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','Alpinisto*50'),
		EmailCredentialDomain=EncryptByPassPhrase('Xochiyáoyotl, Guerra Florida','')
	From dbo.Parameters
GO

Select 
	EmailSMTPHost=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',EmailSMTPHost)),
	EmailFromAddress=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',EmailFromAddress)),
	EmailCredentialUser=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',EmailCredentialUser)),
	EmailCredentialPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',EmailCredentialPassword)), 
	EmailCredentialDomain=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',EmailCredentialDomain)) 
	From dbo.Parameters
GO
