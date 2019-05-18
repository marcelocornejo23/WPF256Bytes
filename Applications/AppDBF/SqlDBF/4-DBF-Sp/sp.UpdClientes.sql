IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcliAscBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcliAscBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcliCliBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcliCliBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcliCtcBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcliCtcBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcliRubBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcliRubBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcliZonBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcliZonBOS]
GO

Create Procedure [dbf].[uspUpdcliAscBOS]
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
			Delete From [dbf].[cliAscBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[cliAscBOS]
				(COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD)
				Select COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD char(4),IMP money,CDE char(2),SDE int,NDE int,FDE datetime,
						CCR char(2),SCR int,NCR int,FCR datetime,RBO int,FRC datetime,FRD datetime)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ASCBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcliCliBOS]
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
			Delete From [dbf].[cliCliBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[cliCliBOS]
				(COD,NOM,DOM,LOC,CPO,TEL,CUI,IVA,VTO,VTH,DV2,DE1,DE2,DE3,RUB,VEN,PCO,
					DEU,CRE,ZON,OB1,DV3,ANE,DE4,DFC,LIS,NPR,LAN,PRV,PCH,NDR,IAP,OFE,
					LCR,LHO,DN1,DN2,LNM,PCC,PCZ,CRV,CXP,LPO)
				Select COD,NOM,DOM,LOC,CPO,TEL,CUI,IVA,VTO,VTH,DV2,DE1,DE2,DE3,RUB,VEN,PCO,
					DEU,CRE,ZON,OB1,DV3,ANE,DE4,DFC,LIS,NPR,LAN,PRV,PCH,NDR,IAP,OFE,
					LCR,LHO,DN1,DN2,LNM,PCC,PCZ,CRV,CXP,LPO
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),DOM char(30),LOC char(16),CPO int,TEL char(30),
						CUI char(13),IVA int,VTO int,VTH int,DV2 money,DE1 money,DE2 money,
						DE3 money,RUB int,VEN int,PCO money,DEU int,CRE money,ZON int,OB1 char(30),
						DV3 money,ANE char(1),DE4 money,DFC char(1),LIS int,NPR int,LAN int,
						PRV char(2),PCH money,NDR char(30),IAP char(9),OFE char(1),LCR char(1),
						LHO int,DN1 money,DN2 money,LNM int,PCC money,PCZ money,CRV money,
						CXP char(1),LPO int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CLIBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcliCtcBOS]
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
			Delete From [dbf].[cliCtcBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[cliCtcBOS]
				(COD,COM,SUC,NRO,TRA,CAT,MOT,FEC,FVE,IMP,GRA,IV1,COS,PAG,PAN,PGO,VEN,
					PCO,IMV,SUB,ASI,TIP,PIB,GAS,DES,PFI,DFI,VT2,DV2,OPE,FOP,HOR,PCH,
					PCC,IMC,PCZ,PRN,TMP,PCN)
				Select COD,COM,SUC,NRO,TRA,CAT,MOT,FEC,FVE,IMP,GRA,IV1,COS,PAG,PAN,PGO,VEN,
					PCO,IMV,SUB,ASI,TIP,PIB,GAS,DES,PFI,DFI,VT2,DV2,OPE,FOP,HOR,PCH,
					PCC,IMC,PCZ,PRN,TMP,PCN
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),SUC int,NRO int,TRA int,CAT int,MOT char(1),
						FEC datetime,FVE datetime,IMP money,GRA money,IV1 money,COS money,
						PAG money,PAN money,PGO char(1),VEN int,PCO money,IMV money,SUB int,
						ASI int,TIP char(1),PIB money,GAS money,DES char(13),PFI money,
						DFI char(1),VT2 int,DV2 money,OPE int,FOP datetime,HOR char(5),
						PCH money,PCC money,IMC money,PCZ money,PRN int,TMP int,PCN char(20))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CTCBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcliRubBOS]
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
			Delete From [dbf].[cliRubBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[cliRubBOS]
				(COD,NOM,DTO,FAC)
				Select COD,NOM,DTO,FAC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),DTO money,FAC char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'RUBBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcliZonBOS]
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
			Delete From [dbf].[cliZonBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[cliZonBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(32))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ZONBOS',@IniDate,@Rows,@UserLog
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
