IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinBanBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinBanBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinBapBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinBapBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinCheBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinCheBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinChrBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinChrBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinDepBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinDepBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinGasBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinGasBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinIngBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinIngBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinLibBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinLibBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdfinLieBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdfinLieBOS]
GO

Create Procedure [dbf].[uspUpdfinBanBOS]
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
			Delete From [dbf].[finBanBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finBanBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD char(3),NOM char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'BANBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinBapBOS]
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
			Delete From [dbf].[finBapBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finBapBOS]
				(COD,NOM,DOM,LOC,CPO,PRO,TEL,CUE,SAL,NRI,NRS,ICH,AVI,PLZ,CNR,CLB,DAF,PRV)
				Select COD,NOM,DOM,LOC,CPO,PRO,TEL,CUE,SAL,NRI,NRS,ICH,AVI,PLZ,CNR,CLB,DAF,PRV
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),DOM char(20),LOC char(16),CPO int,PRO char(10),
						TEL char(15),CUE int,SAL char(1),NRI int,NRS int,ICH char(1),AVI char(1),
						PLZ int,CNR char(1),CLB int,DAF char(1),PRV char(2))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'BAPBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinCheBOS]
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
			Delete From [dbf].[finCheBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finCheBOS]
				(BAN,VIE,CHE,FEM,IMP,CLI,NRE,FRE,DES,BPV,NDE,FDE,OBS,PLZ)
				Select BAN,VIE,CHE,FEM,IMP,CLI,NRE,FRE,DES,BPV,NDE,FDE,OBS,PLZ
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BAN char(7),VIE int,CHE char(8),FEM datetime,IMP money,
						CLI int,NRE int,FRE datetime,DES char(1),BPV int,NDE int,
						FDE datetime,OBS char(20),PLZ int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CHEBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinChrBOS]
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
			Delete From [dbf].[finChrBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finChrBOS]
				(COD,NRO,BAN,CHE,FEM,IMP)
				Select COD,NRO,BAN,CHE,FEM,IMP
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,BAN char(7),CHE char(8),FEM datetime,IMP money)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CHRBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinDepBOS]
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
			Delete From [dbf].[finDepBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finDepBOS]
				(BAN,NRO,ASI,SUB,FEC,IMP,TRA,OPE,FOP,HOR)
				Select BAN,NRO,ASI,SUB,FEC,IMP,TRA,OPE,FOP,HOR
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BAN int,NRO int,ASI int,SUB int,FEC datetime,IMP money,
						TRA int,OPE int,FOP datetime,HOR char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'DEPBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinGasBOS]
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
			Delete From [dbf].[finGasBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finGasBOS]
				(NRO,ASI,SUB,FEC,DE1,DE2,DE3,IMP,OPE,FOP,HOR)
				Select NRO,ASI,SUB,FEC,DE1,DE2,DE3,IMP,OPE,FOP,HOR
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NRO int,ASI int,SUB int,FEC datetime,DE1 char(20),
						DE2 char(20),DE3 char(20),IMP money,OPE int,
						FOP datetime,HOR char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'GASBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinIngBOS]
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
			Delete From [dbf].[finIngBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finIngBOS]
				(NRO,ASI,SUB,FEC,DE1,DE2,DE3,IMP,OPE,FOP,HOR)
				Select NRO,ASI,SUB,FEC,DE1,DE2,DE3,IMP,OPE,FOP,HOR
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NRO int,ASI int,SUB int,FEC datetime,DE1 char(20),
						DE2 char(20),DE3 char(20),IMP money,OPE int,
						FOP datetime,HOR char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'INGBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinLibBOS]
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
			Delete From [dbf].[finLibBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finLibBOS]
				(BAN,FEC,COM,NRO,FCH,CHE,IMP,FAC,DES,CON)
				Select BAN,FEC,COM,NRO,FCH,CHE,IMP,FAC,DES,CON
					From OpenXml (@iDoc,@XmlPath,2) 
					With (BAN int,FEC datetime,COM char(2),NRO int,FCH datetime,
						CHE char(8),IMP money,FAC datetime,DES char(30),CON char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'LIBBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdfinLieBOS]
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
			Delete From [dbf].[finLieBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[finLieBOS]
				(FEC,COM,NRO,IMP,DES)
				Select FEC,COM,NRO,IMP,DES
					From OpenXml (@iDoc,@XmlPath,2) 
					With (FEC datetime,COM char(2),NRO int,IMP money,DES char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'LIEBOS',@IniDate,@Rows,@UserLog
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

