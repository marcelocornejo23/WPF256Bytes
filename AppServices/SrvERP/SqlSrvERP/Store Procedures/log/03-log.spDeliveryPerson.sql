IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[log].[uspUpdFromErpDeliveryPerson]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [log].[uspUpdFromErpDeliveryPerson]
GO

Create Procedure [log].[uspUpdFromErpDeliveryPerson]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set Identity_Insert [256DRO].[log].[DeliveryPerson] On
			Insert Into [256DRO].[log].[DeliveryPerson]
				(DPersonID,Name,Active,UpdUser,UpdDate)
				Select a.DelEmplID,a.Name,a.Active,a.UpdUser,a.UpdDate
					From [ERPBosch].[Logistics].[DeliveryEmplo] a
					Left Outer Join [256DRO].[log].[DeliveryPerson] b On a.DelEmplID=b.DPersonID
				Where b.DPersonID is null
			Set Identity_Insert [256DRO].[log].[DeliveryPerson] Off
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
