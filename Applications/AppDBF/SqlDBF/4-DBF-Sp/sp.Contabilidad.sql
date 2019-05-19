IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconAsiBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconAsiBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconCasBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconCasBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconCflBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconCflBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconEsrBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconEsrBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconPcoBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconPcoBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconPlaBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconPlaBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconPrgBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconPrgBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdconRetBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdconRetBOS]
GO

Create Procedure [dbf].[uspUpdconAsiBOS]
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
			Delete From [dbf].[conAsiBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conAsiBOS]
				(NRO,FEC,SUB,CON,[NOT])
				Select NRO,FEC,SUB,CON,[NOT]
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NRO int,FEC datetime,SUB int,CON char(30),[NOT] varchar(250))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ASIBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconCasBOS]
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
			Delete From [dbf].[conCasBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conCasBOS]
				(NRO,FEC,SUB,COD,IMP,CLA)
				Select NRO,FEC,SUB,COD,IMP,CLA
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NRO int,FEC datetime,SUB int,COD int,IMP money,CLA char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CASBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconCflBOS]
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
			Delete From [dbf].[conCflBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conCflBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CFLBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconEsrBOS]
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
			Delete From [dbf].[conEsrBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conEsrBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ESRBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconPcoBOS]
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
			Delete From [dbf].[conPcoBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conPcoBOS]
				(IVACRE,IVADIF,IVABDU,IVAPER,IVADEB,IVARNI,CHEDEU,RGAACR,RIBACR,RIVACR,RGADEU,RIBDEU,RIVDEU,MOVEFE,AJUCEN,RECAUD,DESOBX)
				Select IVACRE,IVADIF,IVABDU,IVAPER,IVADEB,IVARNI,CHEDEU,RGAACR,RIBACR,RIVACR,RGADEU,RIBDEU,RIVDEU,MOVEFE,AJUCEN,RECAUD,DESOBX
					From OpenXml (@iDoc,@XmlPath,2) 
					With (IVACRE int,IVADIF int,IVABDU int,IVAPER int,IVADEB int,IVARNI int,CHEDEU int,RGAACR int,RIBACR int,
						RIVACR int,RGADEU int,RIBDEU int,RIVDEU int,MOVEFE int,AJUCEN int,RECAUD int,DESOBX int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PCOBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconPlaBOS]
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
			Delete From [dbf].[conPlaBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conPlaBOS]
				(COD,NOM,RAS,GRU,PAT,XXX)
				Select COD,NOM,RAS,GRU,PAT,XXX
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),RAS char(1),GRU int,PAT int,XXX int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PLABOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconPrgBOS]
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
			Delete From [dbf].[conPrgBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conPrgBOS]
				(TRIC01,TNIC01,MINC01,TRIC02,TNIC02,MINC02,MINC31,MINC32,MINC33,MINC34,MINC35,MINC36,
					MINC37,MONF31,MONF32,MONF33,MONF34,MONF35,MONF36,MONF37,TRIC31,TRIC32,TRIC33,TRIC34,
					TRIC35,TRIC36,TRIC37,TNIC03,MINC03,PRORET,IMPMIR)
				Select TRIC01,TNIC01,MINC01,TRIC02,TNIC02,MINC02,MINC31,MINC32,MINC33,MINC34,MINC35,MINC36,
					MINC37,MONF31,MONF32,MONF33,MONF34,MONF35,MONF36,MONF37,TRIC31,TRIC32,TRIC33,TRIC34,
					TRIC35,TRIC36,TRIC37,TNIC03,MINC03,PRORET,IMPMIR
					From OpenXml (@iDoc,@XmlPath,2) 
					With (TRIC01 money,TNIC01 money,MINC01 money,TRIC02 money,TNIC02 money,MINC02 money,
						MINC31 money,MINC32 money,MINC33 money,MINC34 money,MINC35 money,MINC36 money,
						MINC37 money,MONF31 money,MONF32 money,MONF33 money,MONF34 money,MONF35 money,
						MONF36 money,MONF37 money,TRIC31 money,TRIC32 money,TRIC33 money,TRIC34 money,
						TRIC35 money,TRIC36 money,TRIC37 money,TNIC03 money,MINC03 money,PRORET int,IMPMIR money)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PRGBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdconRetBOS]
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
			Delete From [dbf].[conRetBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[conRetBOS]
				(NRO,NOP,FEC,COD,TAS,MIN,PME,PAC,RAP,RET)
				Select NRO,NOP,FEC,COD,TAS,MIN,PME,PAC,RAP,RET
					From OpenXml (@iDoc,@XmlPath,2) 
					With (NRO int,NOP int,FEC datetime,COD int,TAS money,MIN money,
						PME money,PAC money,RAP money,RET money)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'RETBOS',@IniDate,@Rows,@UserLog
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

