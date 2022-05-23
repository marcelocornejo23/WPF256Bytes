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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetRegsParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetRegsParameters]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdRegsParameters]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdRegsParameters]
GO

Create Procedure [snt].[uspGetRegsParameters] 
(
	@UserLog varchar(20)
)
With Encryption
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Select a.Gln,a.SNTDateIni,a.SNTMaxTransmits,
			a.SNTShipments,a.SNTUnlock,
			a.GS1CodeCant,a.GS1CodePack,a.GS1CodeSerie,
			SNTPassword=Convert(varchar(257),DecryptByPassPhrase(
			'Serre-Montauban 24 de julio de 1916',a.SNTPassword))
			From [dbo].[Parameters] a
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [snt].[uspUpdRegsParameters]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
)
With Encryption
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [dbo].[Parameters]
				Set Gln=x.Gln,SNTDateIni=x.SNTDateIni,SNTMaxTransmits=x.SNTMaxTransmits,
					SNTShipments=x.SNTShipments,SNTUnlock=x.SNTUnlock,
					GS1CodeCant=x.GS1CodeCant,GS1CodePack=x.GS1CodePack,
					GS1CodeSerie=x.GS1CodeSerie,
					SNTPassword=EncryptByPassPhrase('Serre-Montauban 24 de julio de 1916',x.SNTPassword)
				From [dbo].[Parameters] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (Gln char(14),SNTPassword varchar(20),SNTMaxTransmits int,
						SNTDateIni datetime,SNTShipments bit,
						SNTUnlock bit,GS1CodeCant varchar(3),
						GS1CodePack varchar(3),GS1CodeSerie varchar(3)) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
