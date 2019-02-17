--Controla que un Documento solo pueda tener asignado un Asiento Activo
IF  EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[acc].[CK_acc.Entries_DocID]') 
	AND parent_object_id = OBJECT_ID(N'[acc].[Entries]'))
	ALTER TABLE [acc].[Entries] DROP CONSTRAINT [CK_acc.Entries_DocID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnChkEntriesDocID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION  [acc].[ufnChkEntriesDocID]
GO

Create Function [acc].[ufnChkEntriesDocID]
	(@DocID int,@StdID char(1),@EntryID int)
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 DocID From [acc].[Entries]
		Where DocID=@DocID and StdID=' ' and EntryID<>@EntryID
			and @StdID=' ')
	If @RetVal is null Set @RetVal=99999999
	Return (@RetVal)
End
GO
Alter Table [acc].[Entries]
	With NoCheck Add Constraint [CK_acc.Entries_DocID]
	Check ([DocID]=0 Or [DocID]<>[acc].[ufnChkEntriesDocID]([DocID],[StdID],[EntryID]))
GO
ALTER TABLE [acc].[Entries] CHECK CONSTRAINT [CK_acc.Entries_DocID]
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fuEntries]'))
	Drop Trigger [acc].[fuEntries]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[acc].[fdEntries]'))
	Drop Trigger [acc].[fdEntries]
GO

Create Trigger [acc].[fuEntries] On [acc].[Entries] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(StdID)		
			Delete From [acc].[EntriesDetail] Where EntryID In
				(Select i.EntryID From Inserted i
					Left Outer Join Deleted d On i.EntryID=d.EntryID
					Where i.StdID='A' and d.StdID<>'A')
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [acc].[fdEntries] On [acc].[Entries] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [acc].[EntriesDetail] Where EntryID In
			(Select EntryID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboStdCauses_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboStdCauses_Cascade]	
IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdCauseDocs_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdCauseDocs] DROP CONSTRAINT [FK_dboStdCauseDocs_dboAppDocs_Cascade]
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauses' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboStdCauses_Cascade
		   FOREIGN KEY (StdCauseID) REFERENCES [dbo].[StdCauses](StdCauseID) ON DELETE CASCADE
	END
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdCauseDocs' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdCauseDocs]
		   ADD CONSTRAINT FK_dboStdCauseDocs_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[AppDocs](DocTyp) ON DELETE CASCADE
	END
GO

IF  EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_dboStdWFlows_dboAppDocs_Cascade')
	ALTER TABLE [dbo].[StdWFlows] DROP CONSTRAINT [FK_dboStdWFlows_dboAppDocs_Cascade]	
IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'AppDocs' AND TABLE_SCHEMA = 'dbo') and
	EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'StdWFlows' AND TABLE_SCHEMA = 'dbo')
	BEGIN
		ALTER TABLE [dbo].[StdWFlows]
		   ADD CONSTRAINT FK_dboStdWFlows_dboAppDocs_Cascade
		   FOREIGN KEY (DocTyp) REFERENCES [dbo].[StdWFlows](DocTyp) ON DELETE CASCADE
	END
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idAccountManagement]'))
	Drop Trigger [pur].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccountManagementDocs]'))
	Drop Trigger [pur].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccountManagementDocs]'))
	Drop Trigger [pur].[fdAccountManagementDocs]
GO

Create Trigger [pur].[idAccountManagement] On [pur].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[AccountManagementDocs] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fiAccountManagementDocs] On [pur].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=y.State
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Trigger [pur].[fdAccountManagementDocs] On [pur].[AccountManagementDocs] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [pur].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [pur].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAccounts]'))
	Drop Trigger [pur].[fuAccounts]
GO

Create Trigger [pur].[fuAccounts] On [pur].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [pur].[Accounts]
					Set State=y.State
					From [pur].[Accounts] x,
					(Select DocID,State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
						From Inserted) y
					Where x.DocID=y.DocID	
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAccRel]'))
	Drop Trigger [pur].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAccRel]'))
	Drop Trigger [pur].[fdAccRel]
GO


Create Trigger [pur].[fiAccRel] On [pur].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From inserted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdAccRel] On [pur].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [pur].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [pur].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Deleted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError		
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiAdjustmentsAcc]'))
	Drop Trigger [pur].[fiAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdAdjustmentsAcc]'))
	Drop Trigger [pur].[fdAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuAdjustmentsAcc]'))
	Drop Trigger [pur].[fuAdjustmentsAcc]
GO

Create Trigger [pur].[fiAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,supplierid,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,docdate,supplierid,amount	
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [pur].[AccRel] Where DocIDC In 
			(Select docid From Deleted)				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuAdjustmentsAcc] On [pur].[AdjustmentsAcc] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(DocDate)			
			Begin
				Update [gen].[Documents]
					Set Doc='AC'+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID														
			End
		If Update(InvTypeID) or Update(SupplierID)
			Begin
				Update [pur].[Accounts]
					Set InvTypeID=i.InvTypeID,SupplierID=i.SupplierID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdFacTypes]'))
	Drop Trigger [pur].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuFacTypes]'))
	Drop Trigger [pur].[fuFacTypes]
GO

Create Trigger [pur].[fuFacTypes] On [pur].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [pur].[FacTypeSupp]
					Set Active=0
					From [pur].[FacTypeSupp]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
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

Create Trigger [pur].[fdFacTypes] On [pur].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvoices]'))
	Drop Trigger [pur].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvoices]'))
	Drop Trigger [pur].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fuInvoices]'))
	Drop Trigger [pur].[fuInvoices]
GO

Create Trigger [pur].[fiInvoices] On [pur].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,SupplierID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,SuppPayID,amount	
				From Inserted Where StdID<>'A'				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvoices] On [sal].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesCheck] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fuInvoices] On [pur].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(SupplierID)		
			OR Update(DocDate) OR Update(ExpDate) 
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [pur].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.ExpDate
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [pur].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [pur].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [pur].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),SupplierID),5)+') '+i.SupplierName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.Doc,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.SupplierID,SupplierName=isnull(z.Name,'') From Inserted y
						Left Outer Join [pur].[Suppliers] z On y.SupplierID=z.SupplierID) i
					Where a.DocID=i.DocID																
			End
		If Update(InvTypeID) or Update(SuppPayID)
			Begin
				Update [pur].[Accounts]
					Set InvTypeID=i.InvTypeID,SupplierID=i.SuppPayID
					From [pur].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [pur].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [pur].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
		If Update(RegDate) or Update(DocDate) or Update(ExpDate)
			Begin
				Update [pur].[Accounts] 
					Set DocDate=i.DocDate,ExpDate=i.ExpDate
					From [pur].[Accounts] a,
					(Select DocID,DocDate,ExpDate From inserted) i
					Where a.DocID=i.DocID
				Update [acc].[Entries] 
					Set EntDate=i.RegDate,CreDate=i.RegDate
					From [acc].[Entries] a,
					(Select DocID,RegDate From inserted) i
					Where a.DocID=i.DocID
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdInvTypes]'))
	Drop Trigger [pur].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[idInvTypes]'))
	Drop Trigger [pur].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fiInvTypes]'))
	Drop Trigger [pur].[fiInvTypes]
GO

Create Trigger [pur].[fiInvTypes] On [pur].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [pur].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[idInvTypes] On [pur].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [pur].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [pur].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Compras Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [pur].[fdInvTypes] On [pur].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[pur].[fdSuppliers]'))
	Drop Trigger [pur].[fdSuppliers]
GO

Create Trigger [pur].[fdSuppliers] On [pur].[Suppliers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[FacTypeSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [pur].[AdmDocSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[RetencionesIBSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
		Delete From [acc].[TaxesSupp] Where SupplierID In 
			(Select SupplierID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idAccountManagement]'))
	Drop Trigger [sal].[idAccountManagement]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccountManagementDocs]'))
	Drop Trigger [sal].[fiAccountManagementDocs]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccountManagementDocs]'))
	Drop Trigger [sal].[fdAccountManagementDocs]
GO

Create Trigger [sal].[idAccountManagement] On [sal].[AccountManagement] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[AccountManagementDocs] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fiAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=y.State
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Inserted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAccountManagementDocs] On [sal].[AccountManagementDocs] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
			From [sal].[Accounts] x,
			(Select a.DocID,b.State From Deleted a
				Left Outer Join [sal].[AccountManagement] b	On a.ManageID=b.ManageID) y
			Where x.DocID=y.DocID			
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAccounts]'))
	Drop Trigger [sal].[fuAccounts]
GO

Create Trigger [sal].[fuAccounts] On [sal].[Accounts] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(AmountDoc) OR Update(AmountPay) OR Update(AmountPan)
			Begin
				Update [sal].[Accounts]
					Set State=y.State
					From [sal].[Accounts] x,
					(Select DocID,State=case when AmountPay+AmountPan>=AmountDoc then 'X' else ' ' end
						From Inserted) y
					Where x.DocID=y.DocID	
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


IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAccRel]'))
	Drop Trigger [sal].[fiAccRel]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAccRel]'))
	Drop Trigger [sal].[fdAccRel]
GO

Create Trigger [sal].[fiAccRel] On [sal].[AccRel] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Inserted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay+b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Inserted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAccRel] On [sal].[AccRel] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDD,SUM(Amount) as AmountPay
				From Deleted Group By DocIDD) b
			Where a.DocID=b.DocIDD	
		Update [sal].[Accounts]
			Set AmountPay=a.AmountPay-b.AmountPay
			From [sal].[Accounts] a,(Select DocIDC,SUM(Amount) as AmountPay
				From Deleted Group By DocIDC) b
			Where a.DocID=b.DocIDC				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiAdjustmentsAcc]'))
	Drop Trigger [sal].[fiAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdAdjustmentsAcc]'))
	Drop Trigger [sal].[fdAdjustmentsAcc]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuAdjustmentsAcc]'))
	Drop Trigger [sal].[fuAdjustmentsAcc]
GO

Create Trigger [sal].[fiAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,customerid,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,docdate,customerid,amount	
				From Inserted 				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)				
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuAdjustmentsAcc] On [sal].[AdjustmentsAcc] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(DocDate)			
			Begin
				Update [gen].[Documents]
					Set Doc='AV'+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.DocDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID														
			End
		If Update(InvTypeID) or Update(CustomerID)
			Begin
				Update [sal].[Accounts]
					Set InvTypeID=i.InvTypeID,CustomerID=i.CustomerID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomerGroups]'))
	Drop Trigger [sal].[fdCustomerGroups]
GO

Create Trigger [sal].[fdCustomerGroups] On [sal].[CustomerGroups] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[CustomerGroupUser] Where CustGroupID In 
			(Select CustGroupID From Deleted)
		Delete From [sal].[CustomerGroupCust] Where CustGroupID In 
			(Select CustGroupID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdCustomers]'))
	Drop Trigger [sal].[fdCustomers]
GO


Create Trigger [sal].[fdCustomers] On [sal].[Customers] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [sal].[AdmDocCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[PercepcionesIBCust] Where CustomerID In 
			(Select CustomerID From Deleted)
		Delete From [acc].[TaxesCust] Where CustomerID In 
			(Select CustomerID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdFacTypes]'))
	Drop Trigger [sal].[fdFacTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuFacTypes]'))
	Drop Trigger [sal].[fuFacTypes]
GO

Create Trigger [sal].[fuFacTypes] On [sal].[FacTypes] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(Active)
			Begin
				Update [sal].[FacTypeCust]
					Set Active=0
					From [sal].[FacTypeCust]
					Where FacTypeID In
						(Select FacTypeID From Inserted Where Active=0)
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

Create Trigger [sal].[fdFacTypes] On [sal].[FacTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypeCust] Where FacTypeID In 
			(Select FacTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvoices]'))
	Drop Trigger [sal].[fiInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvoices]'))
	Drop Trigger [sal].[fdInvoices]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fuInvoices]'))
	Drop Trigger [sal].[fuInvoices]
GO

Create Trigger [sal].[fiInvoices] On [sal].[Invoices] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[Accounts]
			(doc,docid,invtypeid,docdate,expdate,CustomerID,amountdoc)
			Select Doc+DocLet+Right('0000'+Convert(varchar(4),DocPto),4)+
				Right('00000000'+Convert(varchar(8),DocNum),8),
				docid,invtypeid,docdate,expdate,CustPayID,amount	
				From Inserted Where StdID<>'A'					
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvoices] On [sal].[Invoices] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [gen].[Documents] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[Accounts] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDD In 
			(Select docid From Deleted)
		Delete From [sal].[AccRel] Where DocIDC In 
			(Select docid From Deleted)		
		Delete From [acc].[TaxBook] Where DocID In 
			(Select docid From Deleted)		
		Delete From [acc].[Entries] Where DocID In 
			(Select docid From Deleted)
		Delete From [sal].[InvDesDetail] Where DocID In 
			(Select docid From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fuInvoices] On [sal].[Invoices] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If Update(DocLet) OR Update(Doc) OR Update(DocPto) OR Update(DocNum) OR Update(CustomerID)		
			OR Update(DocDate) OR Update(ExpDate)
			Begin
				Update [gen].[Documents]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						YDocDate=substring(convert(char(4),datepart(year,i.DocDate)),3,2)
					From [gen].[Documents] a, Inserted i
					Where a.DocID=i.DocID
				Update [sal].[Accounts]
					Set Doc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8),
						DocDate=i.DocDate,ExpDate=i.ExpDate
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
				Update [sal].[AccRel]
					Set DocD=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDD=i.DocID	
				Update [sal].[AccRel]
					Set DocC=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)
					From [sal].[AccRel] a, Inserted i
					Where a.DocIDC=i.DocID		
				Update [acc].[Entries]
					Set EntDesc=i.Doc+i.DocLet+Right('0000'+Convert(varchar(4),i.DocPto),4)+
						Right('00000000'+Convert(varchar(8),i.DocNum),8)+
						' ('+Right('00000'+Convert(varchar(5),CustomerID),5)+') '+i.CustomerName,
						EntDate=i.DocDate
					From [acc].[Entries] a,(Select y.DocID,y.Doc,y.DocLet,y.DocPto,y.DocNum,
						y.DocDate,y.CustomerID,CustomerName=isnull(z.Name,'') From Inserted y
						Left Outer Join [sal].[Customers] z On y.CustomerID=z.CustomerID) i
					Where a.DocID=i.DocID																	
			End
		If Update(InvTypeID) or Update(CustPayID)
			Begin
				Update [sal].[Accounts]
					Set InvTypeID=i.InvTypeID,CustomerID=i.CustPayID
					From [sal].[Accounts] a, Inserted i
					Where a.DocID=i.DocID	
			End
		If Update(StdID) or Update(StdCauseID) or Update(StdNote) or Update(StdWFlowID)
			Begin
				Insert Into [gen].[DocStates]
					(DocTyp,DocID,StdID,StdCauseID,StdNote,StdWFlowID,UpdUser,UpdDate)
					Select i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
						From Inserted i
						Left Outer Join Deleted d On i.DocID<>d.DocID
						Where i.UpdDate<>d.UpdDate OR d.UpdDate is Null
						Group By i.DocTyp,i.DocID,i.StdID,i.StdCauseID,
						i.StdNote,i.StdWFlowID,i.UpdUser,i.UpdDate
			End
		If Update(StdID)
			If (Select Count(docid) From Inserted Where StdID='A')>0
				Begin
					Delete From [sal].[Accounts] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDD In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [sal].[AccRel] Where DocIDC In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
					Delete From [acc].[TaxBook] Where DocID In 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')	
					Update [acc].[Entries]
						Set StdID='A'
						From [acc].[Entries]
						Where DocID in 
						(Select i.docid From Inserted i
							Left Outer Join Deleted d On i.DocID=d.DocID
							Where i.StdID='A' and d.StdID<>'A')
				End
		If Update(DocDate) or Update(ExpDate)
			Begin
				Update [sal].[Accounts] 
					Set DocDate=i.DocDate,ExpDate=i.ExpDate
					From [sal].[Accounts] a,
					(Select DocID,DocDate,ExpDate From inserted) i
					Where a.DocID=i.DocID
				Update [acc].[Entries] 
					Set EntDate=i.DocDate,CreDate=i.DocDate
					From [acc].[Entries] a,
					(Select DocID,DocDate From inserted) i
					Where a.DocID=i.DocID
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

IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fdInvTypes]'))
	Drop Trigger [sal].[fdInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[idInvTypes]'))
	Drop Trigger [sal].[idInvTypes]
IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[sal].[fiInvTypes]'))
	Drop Trigger [sal].[fiInvTypes]
GO

Create Trigger [sal].[fiInvTypes] On [sal].[InvTypes] For Insert
As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Insert Into [sal].[FacTypes]
			(Name,InvTypeID,Active,UpdUser,UpdDate)
			Select rtrim(Name)+' GENERAL',InvTypeID,Active,CreUser,CreDate
				From Inserted
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[idInvTypes] On [sal].[InvTypes] Instead Of Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		If (Select IsNull(Count(InvTypeID),0) From [sal].[Invoices]
				Where InvTypeID In (Select InvTypeID From Deleted))=0
			Delete [sal].[InvTypes] Where InvTypeID In
				(Select InvTypeID From Deleted)
		Else
			RaisError('No Pueden Eliminarse Tipos de Ventas Que Hayan Sido Utilizados',12,1)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Trigger [sal].[fdInvTypes] On [sal].[InvTypes] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [sal].[FacTypes] Where InvTypeID In 
			(Select InvTypeID From Deleted)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
