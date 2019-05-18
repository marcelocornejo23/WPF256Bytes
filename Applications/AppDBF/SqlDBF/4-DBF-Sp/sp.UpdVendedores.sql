IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvenAsvBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvenAsvBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvenCtvBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvenCtvBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdvenVenBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdvenVenBOS]
GO

Create Procedure [dbf].[uspUpdvenAsvBOS]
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
			Delete From [dbf].[venAsvBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[venAsvBOS]
				(COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD)
				Select COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD char(4),IMP money,CDE char(2),SDE int,NDE int,FDE datetime,
						CCR char(2),SCR int,NCR int,FCR datetime,RBO int,FRC datetime,FRD datetime)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ASVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvenCtvBOS]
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
			Delete From [dbf].[venCtvBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[venCtvBOS]
				(COD,COM,SUC,NRO,FEC,IMP,PAG,PAN,PGO,SUB,ASI,MAL,OPE,FOP,HOR)
				Select COD,COM,SUC,NRO,FEC,IMP,PAG,PAN,PGO,SUB,ASI,MAL,OPE,FOP,HOR
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),SUC int,NRO int,FEC datetime,
						IMP money,PAG money,PAN money,PGO char(1),SUB int,
						ASI int,MAL char(1),OPE int,FOP datetime,HOR char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CTVBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdvenVenBOS]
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
			Delete From [dbf].[venVenBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[venVenBOS]
				(COD,NOM,DOM,LOC,CPO,PRO,TEL,DEU,OB1,OB2,OB3,OB4,OB5,OB6,OB7)
				Select COD,NOM,DOM,LOC,CPO,PRO,TEL,DEU,OB1,OB2,OB3,OB4,OB5,OB6,OB7
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),DOM char(20),LOC char(16),CPO int,
						PRO char(10),TEL char(15),DEU int,OB1 char(30),OB2 char(30),
						OB3 char(30),OB4 char(30),OB5 char(30),OB6 char(30),OB7 char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'VENBOS',@IniDate,@Rows,@UserLog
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
