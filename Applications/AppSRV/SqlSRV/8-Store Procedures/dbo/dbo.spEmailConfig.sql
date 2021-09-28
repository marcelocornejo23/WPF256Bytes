IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbo].[uspGetEmailConfig]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbo].[uspGetEmailConfig]
GO

Create Procedure [dbo].[uspGetEmailConfig]
With Encryption
As
Begin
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
		From [dbo].[Parameters]
End	
GO