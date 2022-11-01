Create Or Alter Trigger [snt].[fiTransacInf] On [snt].[TransacInf] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @WStoManID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
		Declare @WRetDevID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev') -- DEV.VTA
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then @WStoManID
					when z.Doc='ID' then @WRetDevID else y.WarehID end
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

Create or Alter Trigger [snt].[fuTransacInf] On [snt].[TransacInf] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(State) or Update(ErrMsg)
			Begin	
				Declare @WStoManID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoMan') -- DISTRIBUCION
				Declare @WRetDevID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetDev') -- DEV.VTA
				Declare @WStoSntID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoSnt') -- INGRESOS SNT PENDIENTE
				Declare @WRetSnvID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetSnv') -- DEV.VTA SNT PENDIENTE
				Update [sto].[Transactions]	
					Set TransNum=case when z.ErrMsg<>'' or z.State='A' then 0 else z.TransNum end,
						WarehID=case 
							when z.State='' and (z.Doc='IC' or z.Doc='IN') then @WStoManID
							when z.State='' and z.Doc='ID' then @WRetDevID
							when z.State<>'' and (z.Doc='IC' or z.Doc='IN') then @WStoSntID
							when z.State<>'' and z.Doc='ID' then @WRetSnvID
							else y.WarehID end
					From [sto].[Transactions] y,
					(Select i.Doc,i.DocID,i.SerialID,i.TransNum,i.State,i.ErrMsg
						From Inserted i
						Left Outer Join Deleted d On i.Doc=d.Doc
							and i.DocID=d.DocID and i.SerialID=d.SerialID
						Where i.TransNum>0
							and (i.ErrMsg<>d.ErrMsg or i.State<>d.State)) z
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
		Declare @WStoSntID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WStoSnt') -- INGRESOS SNT PENDIENTE
		Declare @WRetSnvID tinyint=(Select WarehID From [sto].[Warehouses] Where ColName='WRetSnv') -- DEV.VTA SNT PENDIENTE
		Update [sto].[Transactions]	
			Set TransNum=z.TransNum,
				WarehID=case when z.Doc='IC' or z.Doc='IN' then @WStoSntID
					when z.Doc='ID' then @WRetSnvID else y.WarehID end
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
