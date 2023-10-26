IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcomComBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcomComBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcomDecBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcomDecBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcomFacBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcomFacBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcomPecBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcomPecBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdcomRecBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdcomRecBOS]
GO

Create Procedure [dbf].[uspUpdcomComBOS]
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
			Delete From [dbf].[comComBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[comComBOS]
				(COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,COX,NRX,LOT,VTO,MST,SUC)
				Select COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,COX,NRX,LOT,VTO,MST,SUC
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),NRO int,FEC datetime,ART int,
						PRE money,DE1 money,DE2 money,CAN int,COX char(2),
						NRX int,LOT char(21),VTO char(7),MST int,SUC int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'COMBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcomDecBOS]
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
			Delete From [dbf].[comDecBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[comDecBOS]
				(COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,TRA,GUI,RET,VTO,LOT,OPE,FOP,HOR,MST)
				Select COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,TRA,GUI,RET,VTO,LOT,OPE,FOP,HOR,MST
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,PRE money,DE1 money,
					DE2 money,CAN int,TRA int,GUI char(10),RET char(1),VTO char(7),
					LOT char(21),OPE int,FOP datetime,HOR char(5),MST int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'DECBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcomPecBOS]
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
			Delete From [dbf].[comPecBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[comPecBOS]
				(COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,RET,OPE,FOP,HOR,VTO,LOT,MST,URG)
				Select COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,RET,OPE,FOP,HOR,VTO,LOT,MST,URG
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,PRE money,DE1 money,
						DE2 money,CAN int,RET char(1),OPE int,FOP datetime,HOR char(5),
						VTO char(7),LOT char(21),MST int,URG int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'PECBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcomRecBOS]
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
			Delete From [dbf].[comRecBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[comRecBOS]
				(COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,RET,VTO,LOT,OPE,FOP,HOR,MST,OPV,FPV,HPV)
				Select COD,NRO,FEC,ART,PRE,DE1,DE2,CAN,RET,VTO,LOT,OPE,FOP,HOR,MST,OPV,FPV,HPV
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,NRO int,FEC datetime,ART int,PRE money,DE1 money,DE2 money,
						CAN int,RET char(1),VTO char(7),LOT char(21),OPE int,FOP datetime,
						HOR char(5),MST int,OPV int,FPV datetime,HPV char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'RECBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdcomFacBOS]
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
			Delete From [dbf].[comFacBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[comFacBOS]
				(COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,COS,FI1,FI2,REM,VTO,LOT,MST,SUC,ORV,FRV,HRV,OPV,FPV,HPV)
				Select COD,COM,NRO,FEC,ART,PRE,DE1,DE2,CAN,COS,FI1,FI2,REM,VTO,LOT,MST,SUC,ORV,FRV,HRV,OPV,FPV,HPV
					From OpenXml (@iDoc,@XmlPath,2) 
					With (COD int,COM char(2),NRO int,FEC datetime,ART int,PRE money,DE1 money,DE2 money,
						CAN int,COS money,FI1 money,FI2 money,REM int,VTO char(7),LOT char(21),MST int,
						SUC int,ORV int,FRV datetime,HRV char(5),OPV int,FPV datetime,HPV char(5))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'FACBOS',@IniDate,@Rows,@UserLog

			Exec [dro].[uspUpdProdCostos] @UserLog
			Exec [dro].[uspUpdEstadisticas] @UserLog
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
