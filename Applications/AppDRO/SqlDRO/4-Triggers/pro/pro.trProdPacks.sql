IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fuProdPacks]'))
	Drop Trigger [pro].[fuProdPacks]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pro].[fiProdPackSerials]'))
	Drop Trigger [pro].[fiProdPackSerials]
GO

Create Trigger [pro].[fuProdPacks] On [pro].[ProdPacks] For Update
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Cancel)
			Update [pro].[ProdSerials]
				Set PackID=0
				From [pro].[ProdSerials] 
				Where PackID In (Select PackID From Inserted Where Cancel=1) 			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pro].[fiProdPackSerials] On [pro].[ProdPackSerials] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pro].[ProdPacks] 
			Set Cancel=0,Active=1
			From [pro].[ProdPacks] a,
			(Select PackID From inserted	
				Group By PackID) x
			Where a.PackID=x.PackID	
		Update [pro].[ProdSerials]
			Set PackID=b.PackID
			From [pro].[ProdSerials] a
			Left Outer Join [pro].[ProdPackSerials] b On a.SerialID=b.SerialID
			Where a.SerialID=b.SerialID 			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
