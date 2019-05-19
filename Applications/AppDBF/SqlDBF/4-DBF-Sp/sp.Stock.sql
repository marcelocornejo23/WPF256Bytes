IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdstoLotBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdstoLotBOS]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdstoMstBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdstoMstBOS]
GO

Create Procedure [dbf].[uspUpdstoLotBOS]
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
			Delete From [dbf].[stoLotBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[stoLotBOS]
				(ART,LAB,NOM,CAN,RES,VTO,LOT,DEP,COD)
				Select ART,LAB,NOM,CAN,RES,VTO,LOT,DEP,COD
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ART int,LAB int,NOM char(2),CAN int,RES int,VTO char(7),LOT char(21),DEP char(1),COD int)
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'LOTBOS',@IniDate,@Rows,@UserLog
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

Create Procedure [dbf].[uspUpdstoMstBOS]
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
			Delete From [dbf].[stoMstBOS]
			Exec sp_xml_preparedocument @iDoc Output, @XmlCollection, 
				'<Root xmlns:updg="urn:schemas-microsoft-com:xml-updategram"></Root>'
			Insert Into [dbf].[stoMstBOS]
				(ART,TIP,FEC,CAN,OFE,COS,CPR,COD,COM,NRO,MAR,VTO,LOT,SUC,CAT,VER)
				Select ART,TIP,FEC,CAN,OFE,COS,CPR,COD,COM,NRO,MAR,VTO,LOT,SUC,CAT,VER
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ART int,TIP char(1),FEC datetime,CAN int,OFE int,COS money,
						CPR money,COD int,COM char(2),NRO int,MAR char(1),VTO char(7),
						LOT char(21),SUC int,CAT int,VER char(1))
			Set @Rows=@@ROWCOUNT
			Exec sp_xml_removedocument @iDoc
			Exec [dbf].[uspUpdActualizacion] 'MSTBOS',@IniDate,@Rows,@UserLog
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
