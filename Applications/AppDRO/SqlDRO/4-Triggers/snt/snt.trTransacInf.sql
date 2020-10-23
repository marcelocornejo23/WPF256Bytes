Create Or Alter Trigger [snt].[fiTransacInf] On [snt].[TransacInf] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then 7
					when z.Doc='ID' then 9 else y.WarehID end
			From [sto].[Transactions] y,
			(Select i.Doc,i.DocID,i.SerialID,i.TransNum
				From Inserted i
				Where i.TransNum>0 and i.ErrMsg='' and i.State='') z
			Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Trigger [snt].[fuTransacInf] On [snt].[TransacInf] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(State)
			Begin	
				Update [sto].[Transactions]	
					Set TransNum=case when z.State='A' then 0 else z.TransNum end,
						WarehID=case 
							when z.State='' and (z.Doc='IC' or z.Doc='IN') then 7
							when z.State='' and z.Doc='ID' then 9 
							when z.State<>'' and (z.Doc='IC' or z.Doc='IN') then 4
							when z.State<>'' and z.Doc='ID' then 10
							else y.WarehID end
					From [sto].[Transactions] y,
					(Select i.Doc,i.DocID,i.SerialID,i.TransNum,i.State
						From Inserted i
						Left Outer Join Deleted d On i.Doc=d.Doc
							and i.DocID=d.DocID and i.SerialID=d.SerialID
						Where i.TransNum>0
							and i.State<>d.State) z
					Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
						and y.SerialID=z.SerialID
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

Create Or Alter Trigger [snt].[fdTransacInf] On [snt].[TransacInf] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then 4
					when z.Doc='ID' then 10 else y.WarehID end
			From [sto].[Transactions] y,
			(Select d.Doc,d.DocID,d.SerialID,d.TransNum
				From Deleted d
				Where d.TransNum>0 and d.ErrMsg='') z
			Where y.DocTyp=z.Doc and y.DocTypID=z.DocID
				and y.SerialID=z.SerialID
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO
