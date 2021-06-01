Create Or Alter Procedure [pla].[uspGetOrdersInvTypes]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.InvTypeID,InvTypeName=isnull(b.Name,''),
			QtyCol=sum(case when a.ColdType<>1 then 1 else 0 end),
			QtyNat=sum(case when a.ColdType=1 then 1 else 0 end)
		From [sal].[Orders] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.StdID=''
			and a.InvDate>=@DateIni and a.InvDate<dateadd(dd,1,@DateEnd) 
		Group By a.InvTypeID,b.Name
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pla].[uspGetOrdersCarriers]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,CarrierName=isnull(b.Name,''),
			QtyCol=sum(case when a.ColdType<>1 then 1 else 0 end),
			QtyNat=sum(case when a.ColdType=1 then 1 else 0 end)
		From [sal].[Orders] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Where a.StdID=''
			and a.InvDate>=@DateIni and a.InvDate<dateadd(dd,1,@DateEnd)  
		Group By a.CarrierID,b.Name
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
