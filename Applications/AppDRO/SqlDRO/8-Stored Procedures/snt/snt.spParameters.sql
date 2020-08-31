IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetParameters]
GO

Create Or Alter Procedure [snt].[uspGetParameters]
With Encryption
As
Begin
	Select SNTDateIni,SNTMaxTransmits,
		SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',SNTPassword)) 
		From [dbo].[Parameters]
End	
GO