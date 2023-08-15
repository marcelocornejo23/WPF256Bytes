Create Or Alter Procedure [soc].[uspUpdTransaction03S]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
	@XmlPathRecetas varchar(200),@XmlPathDetalle varchar(300),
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
			Insert Into [soc].[Respuesta03S]
				(MsgID,Credencial,Fecha,Hora,PrestadorCuit,RtaCod,RtaDescripcion,NroReferencia,CreUser)
				Select x.MsgID,x.Credencial,x.Fecha,x.Hora,x.PrestadorCuit,x.RtaCod,x.RtaDescripcion,x.NroReferencia,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (MsgID varchar(120),Fecha char(8),Hora varchar(10),PrestadorCuit varchar(11),
						RtaCod varchar(100),RtaDescripcion varchar(max),
						NroReferencia varchar(100),Credencial varchar(100)) x
					Left Outer Join [soc].[Respuesta03S] z On x.MsgID=z.MsgID
					Where z.MsgID is null
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
