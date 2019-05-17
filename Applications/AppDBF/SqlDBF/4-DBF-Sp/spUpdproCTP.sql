IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[dbf].[uspUpdproCtpBOS]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [dbf].[uspUpdproCtpBOS]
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
