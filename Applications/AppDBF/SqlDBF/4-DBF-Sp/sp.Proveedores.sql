IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdproAspBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdproAspBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdproCtpBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdproCtpBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdproProBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdproProBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdproRupBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdproRupBOS]
GO

Create Procedure [dbf].[uspUpdproAspBOS]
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
			Delete From [dbf].[proAspBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[proAspBOS]
				(COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD)
				Select COD,IMP,CDE,SDE,NDE,FDE,CCR,SCR,NCR,FCR,RBO,FRC,FRD
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD char(4),IMP money,CDE char(2),SDE int,NDE int,FDE datetime,
						CCR char(2),SCR int,NCR int,FCR datetime,RBO int,FRC datetime,FRD datetime)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'ASPBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdproCtpBOS]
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
			Delete From [dbf].[proCtpBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[proCtpBOS]
				(COD,COM,SUC,NRO,FEC,FVE,FER,IMP,GR1,IV1,GR2,IV2,PER,PIB,IIT,PAG,PAN,PGO,CIV,MES,YVA,SUB,ASI,FRG,TIP,IVF,OPE,FOP,HOR,IMV,PCC)
				Select COD,COM,SUC,NRO,FEC,FVE,FER,IMP,GR1,IV1,GR2,IV2,PER,PIB,IIT,PAG,PAN,PGO,CIV,MES,YVA,SUB,ASI,FRG,TIP,IVF,OPE,FOP,HOR,IMV,PCC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM Char(2),SUC int,NRO int,
						FEC DateTime,FVE DateTime,FER DateTime,
						IMP money,GR1 money,IV1 money,GR2 money,
						IV2 money,PER money,PIB money,IIT money,
						PAG money,PAN money,PGO char(1),CIV int,
						MES int,YVA int,SUB int,ASI int,FRG datetime,
						Tip char(1),IVF money,OPE int,FOP datetime,
						HOR char(5),IMV money,PCC money)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'CTPBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdproProBOS]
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
			Delete From [dbf].[proProBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[proProBOS]
				(COD,NOM,DOM,LOC,CPO,TEL,CUI,IVA,VTO,DE1,DE2,FI1,FI2,OB1,DEU,ACR,FCO,
					CIV,RUB,TFA,RET,IGA,CIT,NPR,PRV)
				Select COD,NOM,DOM,LOC,CPO,TEL,CUI,IVA,VTO,DE1,DE2,FI1,FI2,OB1,DEU,ACR,FCO,
					CIV,RUB,TFA,RET,IGA,CIT,NPR,PRV
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30),DOM char(30),LOC char(16),CPO int,TEL char(30),
						CUI char(13),IVA int,VTO int,DE1 money,DE2 money,FI1 money,FI2 money,
						OB1 char(30),DEU int,ACR int,FCO datetime,CIV int,RUB int,TFA int,
						RET int,IGA int,CIT int,NPR int,PRV char(2))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PROBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdproRupBOS]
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
			Delete From [dbf].[proRupBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[proRupBOS]
				(COD,NOM)
				Select COD,NOM
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NOM char(30))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'RUPBOS',@IniDate,@Rows,@UserLog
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

