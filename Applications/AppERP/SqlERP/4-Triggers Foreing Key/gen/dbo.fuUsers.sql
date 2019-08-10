IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbo].[fuUsers]'))
	Drop Trigger [dbo].[fuUsers]
GO

Create Trigger [dbo].[fuUsers] On [dbo].[Users] For Update As
Begin
	Set NoCount On
	Begin Try
		If Update(UserName)			
			Begin
				Update [sal].[UserAccess]
					Set UserName=z.UserName
					From [sal].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
				Update [pur].[UserAccess]
					Set UserName=z.UserName
					From [pur].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
				Update [fin].[UserAccess]
					Set UserName=z.UserName
					From [fin].[UserAccess] y,
					(Select i.UserName,UserOld=d.UserName From Inserted i
						Left Outer Join Deleted d On i.UserID=d.UserID
						Where i.UserName<>d.UserName) z
					Where y.UserName=z.UserOld
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO