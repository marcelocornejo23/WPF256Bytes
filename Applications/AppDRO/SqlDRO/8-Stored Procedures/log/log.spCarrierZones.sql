IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZone]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZone]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspAddCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspAddCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspDelCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspDelCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspActCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspActCrudCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCrudCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCrudCarrierZones]
GO

Create Procedure [log].[uspGetCarrierZones]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select CarrierZoneID,Name,Active,CarrierID
			From [log].[CarrierZones]
			Where Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [log].[uspGetCarrierZone]
	(
		@CarrierID int,
		@ProvinceID char(2),@CityID int,
		@LogType char(1),@LogAgentID int
	)
As
Begin
	Declare @CarrierZoneID int=(Select a.CarrierZoneID
		From [log].[CarrierZonesDetail]  a
		Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
		Where a.LogType=@LogType
			and a.LogAgentID=@LogAgentID
			and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
	If @CarrierZoneID is null
		Begin
			Set @CarrierZoneID=(Select a.CarrierZoneID
				From [log].[CarrierZonesDetail]  a
				Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
				Where a.CityID=@CityID and a.CityID<>0 and a.LogAgentID=0
					and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
			If @CarrierZoneID is null
				Begin
					Set @CarrierZoneID=(Select a.CarrierZoneID
						From [log].[CarrierZonesDetail]  a
						Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
						Where a.ProvinceID=@ProvinceID and a.ProvinceID<>'  ' and a.LogAgentID=0
							and b.CarrierID=@CarrierID and b.Active=1 and b.Enabled=1)
					If @CarrierZoneID is null
						Set @CarrierZoneID=(Select Top 1 CarrierZoneID
							From [log].[CarrierZones] 
							Where CarrierID=@CarrierID and ZonDefault=1)
				End
		End
	Select CarrierZoneID,Name
		From [log].[CarrierZones]
		Where CarrierZoneID=@CarrierZoneID and Enabled=1
End	
GO
Create Procedure [log].[uspAddCrudCarrierZones]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [log].[CarrierZones]
				(Name,Active,CarrierID,ZonDefault,PickupTime,CreUser)
				Select Name,Active,CarrierID,ZonDefault,PickupTime,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,CarrierID int,
						ZonDefault bit,PickupTime char(5))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [log].[uspUpdCrudCarrierZones]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [log].[CarrierZones]
				Set Name=x.Name,Active=x.Active,CarrierID=x.CarrierID,
					ZonDefault=x.ZonDefault,PickupTime=x.PickupTime,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [log].[CarrierZones] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CarrierZoneID int,Name varchar(50),Active bit,
						CarrierID int,ZonDefault bit,PickupTime char(5)) x
				Where a.CarrierZoneID=x.CarrierZoneID	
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

Create Procedure [log].[uspDelCrudCarrierZones] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [log].[CarrierZones]
			Where CarrierZoneID In (Select CarrierZoneID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [log].[uspActCrudCarrierZones] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [log].[CarrierZones] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [log].[CarrierZones]
			Where CarrierZoneID In (Select CarrierZoneID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CarrierZoneID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Procedure [log].[uspGetCrudCarrierZones] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[log].[CarrierZones]'
		Set @Columns='CarrierZoneID,name,active,enabled,carrierid,
			zondefault,pickuptime,upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
		Exec(@Sql)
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