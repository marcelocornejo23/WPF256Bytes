IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[snt].[ufnGetSNTInf]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [snt].[ufnGetSNTInf]
GO

Create Function [snt].[ufnGetSNTInf]
(
	@DateIni char(8),@DateEnd char(8),@Doc char(2)
)
Returns Table
As
Return
(	
	Select a.DocID,DocTyp=a.Doc,b.ProductID,b.BatchID,a.SerialID,a.UpdDate,b.TraceCode,
		ProductName=c.name,c.Detail,d.Batch,d.VtoDate,
		Gtin=case when SUBSTRING(b.TraceCode,1,2)='01' then SUBSTRING(b.TraceCode,3,14) else d.gtin end,
		SerialNum=case when substring(b.TraceCode,1,3)='414' then 
				substring(b.TraceCode,4,13)+SUBSTRING(b.TraceCode,19,7) else SUBSTRING(b.TraceCode,19,20) end
		From [sto].[Transactions] a
		Left Outer Join [pro].[ProdSerials] b On a.SerialID=b.SerialID
		Left Outer Join [pro].[Products] c On b.ProductID=c.ProductID
		Left Outer Join [pro].[Batchs] d On b.BatchID=d.BatchID
		Left Outer Join [snt].[TransacInf] x On a.Doc=x.Doc
			and a.DocID=x.DocID and a.SerialID=x.SerialID
			and x.State<>'A'
		Where a.UpdDate>=@DateIni and a.UpdDate<DATEADD(dd,1,@DateEnd)
			and case when @Doc='IC' and a.Ing='IC' and a.WarehID=4 then 1
					when @Doc='ID' and a.WarehID=10 then 1
					when @Doc=a.Doc then 1 else 0 end=1
			and a.SerialID>0
			and a.TransNum=0 and b.SNTInf=1
			and x.DocID is null
)
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[snt].[fiTransacInf]'))
	Drop Trigger [snt].[fiTransacInf]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[snt].[fuTransacInf]'))
	Drop Trigger [snt].[fuTransacInf]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[snt].[fdTransacInf]'))
	Drop Trigger [snt].[fdTransacInf]
GO

Create Trigger [snt].[fiTransacInf] On [snt].[TransacInf] For Insert As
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
				Where i.TransNum>0 and i.ErrMsg='') z
			Where y.Doc=z.Doc and y.DocID=z.DocID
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

Create Trigger [snt].[fuTransacInf] On [snt].[TransacInf] For Update As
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
					Where y.Doc=z.Doc and y.DocID=z.DocID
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

Create Trigger [snt].[fdTransacInf] On [snt].[TransacInf] For Delete As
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
			Where y.Doc=z.Doc and y.DocID=z.DocID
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

--IF EXISTS (SELECT * FROM sys.triggers 
--	WHERE object_id = OBJECT_ID(N'[snt].[fiTransacAnn]'))
--	Drop Trigger [snt].[fiTransacAnn]
--IF EXISTS (SELECT * FROM sys.triggers 
--	WHERE object_id = OBJECT_ID(N'[snt].[fdTransacAnn]'))
--	Drop Trigger [snt].[fdTransacAnn]
--GO

--Create Trigger [snt].[fiTransacAnn] On [snt].[TransacAnn] For Insert As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Update [snt].[TransacInf]
--			Set State='A',UpdUser=z.CreUser,UpdDate=z.CreDate
--			From [snt].[TransacInf] y,
--			(Select i.Doc,i.DocID,i.SerialID,i.AnnTransNum,
--				i.CreDate,i.CreUser
--				From Inserted i
--				Where i.TransNum>0 and i.ErrMsg='') z
--			Where y.Doc=z.Doc and y.DocID=z.DocID
--				and y.SerialID=z.SerialID
--				and y.TransNum=z.AnnTransNum
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--GO

--Create Trigger [snt].[fdTransacAnn] On [snt].[TransacAnn] For Delete As
--Begin
--	Set Xact_Abort, NoCount On
--	Begin Try
--		Update [snt].[TransacInf]
--			Set State='',UpdUser='',UpdDate=null
--			From [snt].[TransacInf] y,
--			(Select d.Doc,d.DocID,d.SerialID,d.AnnTransNum
--				From Deleted d
--				Where d.TransNum>0 and d.ErrMsg='') z
--			Where y.Doc=z.Doc and y.DocID=z.DocID
--				and y.SerialID=z.SerialID
--				and y.TransNum=z.AnnTransNum
--	End Try
--	Begin Catch
--		If @@Trancount>0 Rollback Transaction
--		Declare @ErrorID int,@RaisError bit=0
--		Exec [dbo].[uspErrorLog] @ErrorID Output
--		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
--	End Catch
--End
--GO
