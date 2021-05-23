Create or Alter Procedure [sal].[uspGetWorkOrdersPre]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.WorkID,a.PrnDate,
			a.CustomerID,CustomerName=isnull(b.Name,''),
			a.AgentID,AgentName=isnull(c.Name,''),
			AgentProvCode=isnull(c.ProvCode,''),
			AgentCityName=isnull(c.CityName,''),
			a.InvTypeID,InvTypeName=isnull(d.Name,'')
			From [sal].[WorkOrders] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [snt].[vAgents] c on a.AgentID=c.AgentID
			Left Outer Join [sal].[InvTypes] d On a.InvTypeID=d.InvTypeID
			Where a.UpdUser='' and a.PreUser=''
				and a.PrnNum<>0 and a.PrnDate is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [sal].[uspUpdWorkOrdersPre]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@UserLog varchar(20)
)
As
Begin
	Set Nocount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[WorkOrders] 
				Set PreUser=@UserLog,PreDate=getdate()
				Where WorkID In (Select WorkID 
				From OpenXml (@iDoc,@XmlPath,2) 
				With (WorkID int))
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

