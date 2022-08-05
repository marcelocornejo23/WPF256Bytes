Create or Alter Function [log].[ufnGetDeliveryDay]
(
	@ShipDate datetime null,@CarrierID int,
	@AgentID int,@CityID int
)
Returns Date
As
Begin
	Declare @RetVal Date=@ShipDate,
		@DeliveryHour int
	If @RetVal is not null
		Begin
			Select Top 1 @DeliveryHour=b.DeliveryHour
				From [log].[Carriers] a
				Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
					and ((b.EntityType='A' and b.EntityID=@AgentID) or
						(b.EntityType='C' and b.EntityID=@CityID) or 
						(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=@CityID)))
				Where a.CarrierID=@CarrierID
				Order By case when b.EntityType='A' then 1
					when b.EntityType='C' then 2 else 3 end
			Set @RetVal=DATEADD(dd,@DeliveryHour/24,@ShipDate)
		End
	Return @RetVal
End
GO

Create or Alter Function [log].[ufnGetCarriersDest] 
(
	@AgentID int,@CityID int,
	@CarrierID int,@NotDispatch bit,
	@UserLog varchar(20)
)
Returns Table
As
Return
(
Select CarrierID,CarrierName,Active,CarrierZoneID,CarrierZoneName,
	DeliveryHour,CDay,CFri,CSat,PickupTime,PickupRequest,DeliveryPayment, 
	LargeVolumes,HighValue,Fragile,DevOrders,Documents,
	DMon,DTue,DWed,DThu,DFri,DSat,OrdNum From
	(Select y.*,row_number() over (partition by CarrierID Order By OrdNum) RowNum
		From
		(Select a.CarrierID,CarrierName=a.Name,a.Active,
			CarrierZoneID=isnull(b.CarrierZoneID,0),
			CarrierZoneName=isnull(c.Name,isnull(d.name,'')),
			DeliveryHour=isnull(b.DeliveryHour,0),
			CDay=isnull(b.CDay,0),CFri=isnull(b.CFri,0),
			CSat=isnull(b.CSat,0),
			PickupTime=isnull(a.PickupTime,0),
			PickupRequest=isnull(a.PickupRequest,0),
			DeliveryPayment=isnull(b.DeliveryPayment,0),
			LargeVolumes=isnull(b.LargeVolumes,0),
			HighValue=isnull(b.HighValue,0),
			Fragile=isnull(b.Fragile,0),
			DevOrders=isnull(b.DevOrders,0),
			Documents=isnull(b.Documents,0),
			DMon=isnull(b.DMon,0),
			DTue=isnull(b.DTue,0),
			DWed=isnull(b.DWed,0),
			DThu=isnull(b.DThu,0),
			DFri=isnull(b.DFri,0),
			DSat=isnull(b.DSat,0),
			OrdNum=case when x.OrdNum is not null then x.OrdNum
				when a.CarrierID=999 and @NotDispatch=1 then 9999
				when b.EntityType='A' then 1000
				when b.EntityType='C' then 2000 else 3000 end
			From [log].[Carriers] a
			Left Outer Join [log].[CarrierCoverage] b On a.CarrierID=b.CarrierID
				and ((b.EntityType='A' and b.EntityID=@AgentID) or
					(b.EntityType='C' and b.EntityID=@CityID) or 
					(b.EntityType='P' and b.EntityID=(Select ProvinceID From [gen].[Cities] Where CityID=@CityID)))
			Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
				and b.CarrierZoneID=c.CarrierZoneID
			Left Outer Join [log].[CarrierZones] d On d.CarrierID=a.CarrierID 
				and d.Name='GENERAL'
			Left Outer Join [log].[CarrierDelivery] x On a.CarrierID=x.CarrierID	
				and b.EntityType=x.EntityType and b.EntityID=x.EntityID
			Where a.CarrierID=@CarrierID or a.CarrierID=999
				--or (a.CarrierID=999 and @NotDispatch=1)
		Union
		Select a.CarrierID,CarrierName=b.Name,b.Active,
			a.CarrierZoneID,CarrierZoneName=isnull(c.name,''),
			a.DeliveryHour,a.CDay,a.CFri,a.CSat,
			b.PickupTime,b.PickupRequest,a.DeliveryPayment,
			a.LargeVolumes,a.HighValue,a.Fragile,
			a.DevOrders,a.Documents,
			a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
			OrdNum=case when x.OrdNum is not null then x.OrdNum
				when a.EntityType='A' then 1000
				when a.EntityType='C' then 2000 else 3000 end
			From [log].[CarrierCoverage] a
			Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
			Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
				and c.CarrierZoneID=a.CarrierZoneID
			Left Outer Join [log].[CarrierDelivery] x On a.CarrierID=x.CarrierID	
				and a.EntityType=x.EntityType and a.EntityID=x.EntityID
			Where (a.EntityType='A' and a.EntityID=@AgentID) Or
				(a.EntityType='C' and a.EntityID=@CityID) Or
				(a.EntityType='P' and a.EntityID=(Select ProvinceID
				From [gen].[Cities] Where CityID=@CityID))
				and b.Enabled=1
				and b.CarrierID<>@CarrierID
		) y 
	) z Where z.RowNum=1
)
GO

--Create Or Alter Procedure [log].[uspGetCarriersDest] 
----solo transportes posibles
--(
--	@AgentID int,@CityID int,
--	@CarrierID int,@NotDispatch bit,
--	@UserLog varchar(20)
--)
--As
--Begin
--	Set Xact_Abort, NoCount On
--	Declare @Flag int
--	Begin Try
--		Select * From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CarrierID,@NotDispatch,@UserLog)
--	Union
--	Select a.CarrierID,CarrierName=b.Name,b.Active,
--		a.CarrierZoneID,CarrierZoneName=isnull(c.name,''),
--		a.DeliveryHour,a.CDay,a.CFri,a.CSat,
--		b.PickupTime,b.PickupRequest,a.DeliveryPayment,
--		a.LargeVolumes,a.HighValue,a.Fragile,
--		a.DevOrders,a.Documents,
--		a.DMon,a.DTue,a.DWed,a.DThu,a.DFri,a.DSat,
--		OrdNum=case when a.EntityType='A' then 1
--			when a.EntityType='C' then 2 else 3 end
--		From [log].[Carriers] a 
--		Left Outer Join [log].[CarrierZones] c On c.CarrierID=a.CarrierID 
--			and c.CarrierZoneID=a.CarrierZoneID
--		Where a.CarrierID Not In 
--			(Select CarrierID From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CarrierID,@NotDispatch,@UserLog))
--		Set @Flag=@@Rowcount
--	End Try
--	Begin Catch
--		Set @Flag=-1
--		Declare @ErrorID int,@RaisError bit=1
--		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--Return @Flag
--GO

Create Or Alter Procedure [log].[uspGetCarriersDest] 
--transportes posibles y el resto activos
(
	@AgentID int,@CityID int,
	@CarrierID int,@NotDispatch bit,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select * From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CarrierID,@NotDispatch,@UserLog)
	Union
		Select a.CarrierID,CarrierName=a.Name,a.Active,
			b.CarrierZoneID,CarrierZoneName=isnull(b.name,''),
			DeliveryHour='24',CDay=1,CFri=1,CSat=1,
			PickupTime='19:00',PickupRequest=1,DeliveryPayment=1,
			LargeVolumes=1,HighValue=1,Fragile=1,
			DevOrders=1,Documents=1,
			DMon=1,DTue=1,DWed=1,DThu=1,DFri=1,DSat=1,OrdNum=8888
			From [log].[Carriers] a 
			Left Outer Join [log].[CarrierZones] b On a.CarrierID=b.CarrierID 
			Where a.CarrierID Not In 
				(Select CarrierID From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CarrierID,@NotDispatch,@UserLog))
				and a.Active=1 and a.Enabled=1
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


Create Or Alter Procedure [log].[uspGetCarrierDest] 
(
	@AgentID int,@CityID int,@ShipDate date,
	@CurCarrierID int,@FixCarrier bit,@NotDispatch bit,
	@ColdType int,@DeliveryPayment bit,@Priority int,
	@LargeVolumes bit,@HighValue bit,@Fragile bit,
	@UserLog varchar(20),
	@CarrierID int output,@SisCauseID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @SisCauseID=0
		If @NotDispatch=1
			Set @CarrierID=999
		Else
			Begin
				Declare @SelDeliveryPayment bit,@SelLargeVolumes bit,
					@SelHighValue bit,@SelFragile bit,
					@DeliveryNat bit,@DeliveryCol bit,
					@DW int=[dbo].[ufnGetWeekDay](@ShipDate)
				Select Top 1 @CarrierID=a.CarrierID,
					@SelDeliveryPayment=a.DeliveryPayment,
					@SelLargeVolumes=a.LargeVolumes,
					@SelHighValue=a.HighValue,
					@SelFragile=a.Fragile,
					@DeliveryNat=case 
						when @DW=1 then 0
						when @DW=2 then a.DMon
						when @DW=3 then a.DTue
						when @DW=4 then a.DWed
						when @DW=5 then a.DThu
						when @DW=6 then a.DFri 
						when @DW=7 then a.DSat 
						end,
					@DeliveryCol=case 
						when @ColdType=1 then 1
						when @DW=1 then 0
						when @DW=6 then a.CFri 
						when @DW=7 then a.CSat 
						else a.CDay end
					From [log].[ufnGetCarriersDest](@AgentID,@CityID,@CurCarrierID,@NotDispatch,@UserLog) a
					Order By case when @FixCarrier=1 and @CarrierID=a.CarrierID then 1 else 0 end Desc,
						case when @DeliveryPayment=1 then a.DeliveryPayment else 0 end Desc,
						case when @LargeVolumes=1 then a.LargeVolumes else 0 end Desc,
						case when @HighValue=1 then a.HighValue else 0 end Desc,
						case when @Fragile=1 then a.Fragile else 0 end Desc,
						a.OrdNum
				If @CarrierID is null
					Begin
						--TRANSPORTE NO DISPONIBLE
						Set @CarrierID=@CurCarrierID
						Set @SisCauseID=21
					End
				If @SisCauseID=0 and @DeliveryPayment=1 and @SelDeliveryPayment=0
					Set @SisCauseID=24 --TRANSPORTE NO CONTRA REEMBOLSO'
				If @SisCauseID=0 and @LargeVolumes=1 and @SelLargeVolumes=0
					Set @SisCauseID=25 --TRANSPORTE NO GRANDES VOLUMENES'
				If @SisCauseID=0 and @HighValue=1 and @SelHighValue=0
					Set @SisCauseID=26 --TRANSPORTE NO ALTO VALOR'
				If @SisCauseID=0 and @Fragile=1 and @SelFragile=0
					Set @SisCauseID=27 --TRANSPORTE NO FRAGILES'
				--If @SisCauseID=0 and @DeliveryNat=0 and @Priority>1
				--	Set @SisCauseID=22 --TRANSPORTE ENTREGA DIFERIDA
				--If @SisCauseID=0 and @DeliveryCol=0 and @Priority>1
				--	Set @SisCauseID=23 --TRANSPORTE DIFERIDO FRIO
			End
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


