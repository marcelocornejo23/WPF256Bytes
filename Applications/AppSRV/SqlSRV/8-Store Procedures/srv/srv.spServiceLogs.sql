IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspUpdServiceLogs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspUpdServiceLogs]
GO

Create Procedure [srv].[uspUpdServiceLogs]
(
	@XmlPath varchar(50),@XmlData nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Begin Transaction
			Set @XmlDoc=substring(@XmlData,2,len(@XmlData)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [srv].[ServiceLogs]
				(ServiceID,Params,Response,ProcOK,Msg)			
				Select ServiceID,Params,Response,ProcOK,Msg
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ServiceID int,Params varchar(500),
						Response varchar(500),ProcOk bit,
						Msg varchar(800))	
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
