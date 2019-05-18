IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaAliBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaAliBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaCreBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaCreBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaDevBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaDevBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaFavBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaFavBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaLicBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaLicBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaNotBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaNotBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaNveBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaNveBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaPevBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaPevBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaPreBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaPreBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaRevBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaRevBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaVtaBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaVtaBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvtaMatBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvtaMatBOS]
GO

Create Procedure [dbf].[uspUpdvtaAliBOS]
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
			Delete From [dbf].[vtaAliBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaAliBOS]
				(COD,NRO,REN,ART,ALT,CAN,PUB,UTI,DE1,DE2,FEC,LIC,GAN)
				Select COD,NRO,REN,ART,ALT,CAN,PUB,UTI,DE1,DE2,FEC,LIC,GAN
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO char(8),REN int,ART int,ALT char(1),
						CAN int,PUB money,UTI money,DE1 money,DE2 money,
						FEC datetime,LIC char(1),GAN char(2))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ALIBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaCreBOS]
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
			Delete From [dbf].[vtaCreBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaCreBOS]
				(COD,FEC,NRO,PEN,CRE,IMP,CLA,OPE)
				Select COD,FEC,NRO,PEN,CRE,IMP,CLA,OPE
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,FEC datetime,NRO int,PEN money,CRE money,
						IMP money,CLA char(5),OPE int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CREBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaDevBOS]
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
			Delete From [dbf].[vtaDevBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaDevBOS]
				(COD,NRO,FEC,ART,PRE,CPR,DE1,DE2,CAN,PCO,RET,OBS,VTO,LOT,OPE,FOP,HOR,MST,UNL,DE3,DES)
				Select COD,NRO,FEC,ART,PRE,CPR,DE1,DE2,CAN,PCO,RET,OBS,VTO,LOT,OPE,FOP,HOR,MST,UNL,DE3,DES
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,PRE money,CPR money,DE1 money,DE2 money,
						CAN int,PCO money,RET char(1),OBS char(1),VTO char(7),LOT char(21),OPE int,
						FOP datetime,HOR char(5),MST int,UNL int,DE3 int,DES char(12))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'DEVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaFavBOS]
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
			Delete From [dbf].[vtaFavBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaFavBOS]
				(COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,CPR,PCO,OBS,REM,DV2,DV3,DFI,VTO,
					LOT,MD4,MST,UNL,DE3,SUC,CAT,ORV,FRV,HRV,OPV,FPV,HPV,XXX)
				Select COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,CPR,PCO,OBS,REM,DV2,DV3,DFI,VTO,
					LOT,MD4,MST,UNL,DE3,SUC,CAT,ORV,FRV,HRV,OPV,FPV,HPV,XXX
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),NRO int,FEC datetime,ART int,PRE money,
						DE1 money,DE2 money,CAN int,CPR money,PCO money,OBS char(1),
						REM int,DV2 int,DV3 int,DFI char(1),VTO char(7),LOT char(21),
						MD4 money,MST int,UNL int,DE3 int,SUC int,CAT int,ORV int,
						FRV datetime,HRV char(5),OPV int,FPV datetime,HPV char(5),XXX char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'FAVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaLicBOS]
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
			Delete From [dbf].[vtaLicBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaLicBOS]
				(COD,NRO,FEC,FEL,HOL,VAL,PLA,CON,NPE,FAC,RES,EXP,VTL,CPA,GAR,OB1,
					OB2,OB3,OB4,OB5,OB6,OB7,NPS)
				Select COD,NRO,FEC,FEL,HOL,VAL,PLA,CON,NPE,FAC,RES,EXP,VTL,CPA,GAR,OB1,
					OB2,OB3,OB4,OB5,OB6,OB7,NPS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO char(8),FEC datetime,FEL datetime,HOL char(5),
						VAL int,PLA int,CON int,NPE int,FAC char(1),RES char(1),
						EXP char(20),VTL int,CPA char(26),GAR money,OB1 char(68),
						OB2 char(68),OB3 char(68),OB4 char(68),OB5 char(68),
						OB6 char(68),OB7 char(68),NPS int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'LICBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaNotBOS]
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
			Delete From [dbf].[vtaNotBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaNotBOS]
				(COD,NRO,DES,GRA,IMP,SUC,CAT)
				Select COD,NRO,DES,GRA,IMP,SUC,CAT
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,DES char(62),GRA char(1),
						IMP money,SUC int,CAT int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'NOTBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaNveBOS]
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
			Delete From [dbf].[vtaNveBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaNveBOS]
				(DOC,SUC,NRO,COD,COM,TRA)
				Select DOC,SUC,NRO,COD,COM,TRA
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DOC char(1),SUC int,NRO int,COD int,COM char(2),TRA int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'NVEBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaPevBOS]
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
			Delete From [dbf].[vtaPevBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaPevBOS]
				(COD,NRO,FEC,ART,CAN,RES,RET,DES,ORD,TMO,CUM,STO,VTO,LOT,OPE,FOP,HOR,MST,UNL,DEP,ACC)
				Select COD,NRO,FEC,ART,CAN,RES,RET,DES,ORD,TMO,CUM,STO,VTO,LOT,OPE,FOP,HOR,MST,UNL,DEP,ACC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,CAN int,RES int,RET char(1),DES char(13),
						ORD char(20),TMO char(2),CUM char(1),STO char(1),VTO char(7),LOT char(21),OPE int,
						FOP datetime,HOR char(5),MST int,UNL int,DEP char(1),ACC char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PEVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaPreBOS]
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
			Delete From [dbf].[vtaPreBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaPreBOS]
				(COD,NRO,FEC,ART,PRE,CPR,DE1,DE2,CAN,PCO,LLE,PAG,OFE,OBS,NPV,OPE,FOP,HOR,UNL,DES,DE3,RET,NPS)
				Select COD,NRO,FEC,ART,PRE,CPR,DE1,DE2,CAN,PCO,LLE,PAG,OFE,OBS,NPV,OPE,FOP,HOR,UNL,DES,DE3,RET,NPS
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,PRE money,CPR money,DE1 money,DE2 money,CAN int,
						PCO money,LLE int,PAG int,OFE int,OBS char(1),NPV int,OPE int,FOP datetime,HOR char(5),
						UNL int,DES char(12),DE3 money,RET char(1),NPS int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PreBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaRevBOS]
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
			Delete From [dbf].[vtaRevBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaRevBOS]
				(COD,NRO,FEC,ART,CAN,RET,DES,TMO,CUM,ORD,PRE,DE1,DE2,PCO,CPR,OBS,VTO,
					LOT,OPE,FOP,HOR,MST,UNL,DE3,OPV,FPV,HPV,XXX,SUC)
				Select COD,NRO,FEC,ART,CAN,RET,DES,TMO,CUM,ORD,PRE,DE1,DE2,PCO,CPR,OBS,VTO,
					LOT,OPE,FOP,HOR,MST,UNL,DE3,OPV,FPV,HPV,XXX,SUC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,CAN int,RET char(1),
						DES char(13),TMO char(2),CUM char(1),ORD char(20),PRE money,
						DE1 money,DE2 money,PCO money,CPR money,OBS char(1),VTO char(7),
						LOT char(21),OPE int,FOP datetime,HOR char(5),MST int,UNL int,
						DE3 int,OPV int,FPV datetime,HPV char(5),XXX char(1),SUC int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'REVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaVtaBOS]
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
			Delete From [dbf].[vtaVtaBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaVtaBOS]
				(COD,COM,NRO,FEC,ART,PRE,DE1,DE2,OBS,CAN,CPR,PCO,COX,NRX,DES,TMO,ORD,CUM,LOT,VTO,MST,UNL,SUC,CAT,XXX)
				Select COD,COM,NRO,FEC,ART,PRE,DE1,DE2,OBS,CAN,CPR,PCO,COX,NRX,DES,TMO,ORD,CUM,LOT,VTO,MST,UNL,SUC,CAT,XXX
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),NRO int,FEC datetime,ART int,PRE money,DE1 money,DE2 money,OBS char(1),
						CAN int,CPR money,PCO money,COX char(2),NRX int,DES char(13),TMO char(2),ORD char(5),
						CUM char(1),LOT char(21),VTO char(7),MST int,UNL int,SUC int,CAT int,XXX char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'VTABOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvtaMatBOS]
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
			Delete From [dbf].[vtaMatBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[vtaMatBOS]
				(COD,ART,NOM,DE1,DE2,AUM)
				Select COD,ART,NOM,DE1,DE2,AUM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,ART int,NOM char(2),DE1 money,DE2 money,AUM money)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'MTABOS',@IniDate,@Rows,@UserLog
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


