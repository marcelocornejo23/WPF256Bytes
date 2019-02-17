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

