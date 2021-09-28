IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspGetServiceParams]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspGetServiceParams]
GO

Create Procedure [srv].[uspGetServiceParams]
(
	@ServiceID int,@UserLog varchar(20)
)
With Encryption
As
Begin
	Begin Try
	Select a.ServiceID,Name,a.Prioridad,a.Testing,
		a.LogResponse,a.InProcess,a.Automatic,
		b.Email,b.NotifyOk,b.NotifyErr,b.NotifyLog,
		c.ParamName,ParamValue=Convert(varchar(257),DecryptByPassPhrase(
			'Xochiyáoyotl, Guerra Florida',c.ParamValue))
		From [srv].[Services] a
		Left Outer Join [srv].[Notifications] b On a.ServiceID=b.ServiceID
		Left Outer Join [srv].[ServiceParams] c On a.ServiceID=c.ServiceID
		Where a.ServiceID=@ServiceID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspGetServiceProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspGetServiceProcess]
GO

Create Procedure [srv].[uspGetServiceProcess]
(
	@ServiceID int,@UserLog varchar(20)
)
With Encryption
As
Begin
	Begin Try
	Select a.ServiceID,a.ItemID
		From [srv].[ServiceProcess] a
		Where a.ServiceID=@ServiceID and State=''
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspAddServiceProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspAddServiProcess]
GO

Create Procedure [srv].[uspAddServiceProcess]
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
			Insert Into [srv].[ServiceProcess]
				(ServiceID,ItemID,IniDate)			
				Select y.ServiceID,y.ItemID,GetDate()
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ServiceID int,ItemID varchar(100)) y
					Left Outer Join [srv].[ServiceProcess] z On 
						y.ServiceID=z.ServiceID and y.ItemID=z.ItemID
					Where z.ItemID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[srv].[uspUpdServiceProcess]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [srv].[uspUpdServiProcess]
GO

Create Procedure [srv].[uspUpdServiceProcess]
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
			Update [srv].[ServiceProcess]
				Set EndDate=GetDate(),State='X'
				From [srv].[ServiceProcess] y,
				(Select ServiceID,ItemID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (ServiceID int,ItemID varchar(100))) z
				Where y.ServiceID=z.ServiceID
					and y.ItemID=z.ItemID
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