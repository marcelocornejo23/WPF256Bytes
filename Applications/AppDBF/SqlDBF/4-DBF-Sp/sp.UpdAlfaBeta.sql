IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdalfAcfBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdalfAcfBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdalfLabBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdalfLabBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdalfMonBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdalfMonBOS]
GO

Create Procedure [dbf].[uspUpdalfAcfBOS]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Rows int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Declare @IniDate datetime=getdate()
			Delete From [dbf].[alfAcfBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[alfAcfBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(32))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ACFBOS',@IniDate,@Rows,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Rows=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Rows
GO

Create Procedure [dbf].[uspUpdalfLabBOS]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Rows int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Declare @IniDate datetime=getdate()
			Delete From [dbf].[alfLabBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[alfLabBOS]
				(COD,NOM,PCO)
				Select COD,NOM,PCO
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(32),PCO char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'LABBOS',@IniDate,@Rows,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Rows=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Rows
GO

Create Procedure [dbf].[uspUpdalfMonBOS]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Rows int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Begin Transaction
			Declare @IniDate datetime=getdate()
			Delete From [dbf].[alfMonBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[alfMonBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(32))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'MONBOS',@IniDate,@Rows,@UserLog
		Commit Transaction
	End Try
	Begin Catch
		Set @Rows=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		IF @@trancount > 0 ROLLBACK TRANSACTION
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Rows
GO
