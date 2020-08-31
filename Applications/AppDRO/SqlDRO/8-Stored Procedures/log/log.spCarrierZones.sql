IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarrierZones]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarrierZones]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspGetCarriersDispatch]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspGetCarriersDispatch]
GO

Create Or Alter Procedure [log].[uspGetCarriers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,
			a.DirDispatch,a.DCarrierZoneID
			From [log].[Carriers] a
			Where a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetCarriersDispatch]
(
	@Filter bit, @UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,a.Name,a.Active,a.OwnCarrier,a.DirDispatch,
			a.DCarrierZoneID,DCarrierName=isnull(d.Name,''),
			Address=rtrim(a.AddressStreet)+
			case when a.AddressNumber='' then '' else ' Nº '+a.AddressNumber end+
			case when a.AddressFloor=0 then '' else ' Piso '+
			Right('00'+Convert(varchar(2),a.AddressFloor),2) end,
			a.CityID,a.PostalCode,
			CityName=isnull(b.Name,''),ProvCode=isnull(b.provcode,''),
			a.PickupRequest
			From [log].[Carriers] a
			Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
			Left Outer Join [log].[CarrierZones] c On a.DCarrierZoneID=c.CarrierZoneID
			Left Outer Join [log].[Carriers] d On c.CarrierID=d.CarrierID
			Where ((@Filter=0 and a.CarrierID<>998) or 
				a.CarrierID in (Select CarrierID From [log].[Packages]
				Where StdID=' ' Group By CarrierID))
				and a.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [log].[uspGetCarrierZones]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierZoneID,CarrierZoneName=a.Name,b.Active,
			a.CarrierID,CarrierName=isnull(b.Name,''),DCarrierZoneID=isnull(b.DCarrierZoneID,0)
			From [log].[CarrierZones] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Where b.Enabled=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO