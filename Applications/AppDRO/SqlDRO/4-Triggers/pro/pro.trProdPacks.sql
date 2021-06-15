Create Or Alter Trigger [pro].[fiProdPacks] On [pro].[ProdPacks] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pro].[ProdPacks]
			Set LabelCode=z.LabelCode
			From [pro].[ProdPacks] y,
			(Select i.PackID,LabelCode=p.GS1CodePack+p.GLN+p.GS1CodeSerie+
				Right('0000000'+Convert(varchar(7),PackID),7)
				From Inserted i
				Left Outer Join [dbo].[Parameters] p On p.ParameterID=1) z
			Where y.PackID=z.PackID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pro].[fuProdPacks] On [pro].[ProdPacks] For Update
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

Create Or Alter Trigger [pro].[fiProdPackSerials] On [pro].[ProdPackSerials] For Insert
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
