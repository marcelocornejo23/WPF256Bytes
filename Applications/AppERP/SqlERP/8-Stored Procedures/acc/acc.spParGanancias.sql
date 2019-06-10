IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspGetRegsParGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspGetRegsParGanancias]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[acc].[uspUpdRegsParGanancias]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [acc].[uspUpdRegsParGanancias]
GO

Create Procedure [acc].[uspGetRegsParGanancias] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.RetGciaID,a.GciaTypeID,GciaTypeName=b.Name,a.GciaInscID,GciaInscName=c.Name,
			a.MinimoNoImponible,a.MinimoRetencion,a.Tasa,a.EscalaMinimo,a.EscalaMaximo,a.EscalaMontoFijo
			From [acc].[ParGanancias] a
			Left Outer Join [acc].[InscGciasTypes] b On a.GciaTypeID=b.GciaTypeID
			Left Outer Join [acc].[GciasInscTypes] c On a.GciaInscID=c.GciaInscID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [acc].[uspUpdRegsParGanancias]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [acc].[ParGanancias]
				Set MinimoNoImponible=z.MinimoNoImponible,MinimoRetencion=z.MinimoRetencion,
					Tasa=z.Tasa,EscalaMinimo=z.EscalaMinimo,EscalaMaximo=z.EscalaMaximo,
					EscalaMontoFijo=z.EscalaMontoFijo,UpdUser=@UserLog,UpdDate=getdate()
				From [acc].[ParGanancias] y,
				OpenXml (@iDoc,@XmlPath,2) 
					With (RetGciaID int,MinimoNoImponible money,
					MinimoRetencion money,Tasa smallmoney,EscalaMinimo money,
					EscalaMaximo money,EscalaMontoFijo money) z
				Where y.RetGciaID=z.RetGciaID
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

