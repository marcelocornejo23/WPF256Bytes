IF EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[fin].[CK_fin.CheckPBook_StdID]') 
	AND parent_object_id = OBJECT_ID(N'[fin].[CheckPBook]'))
	ALTER TABLE [fin].[CheckPBook] DROP CONSTRAINT [CK_fin.CheckPBook_StdID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnChkCheckPBook]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnChkCheckPBook]
GO
-- solo puede haber un cheque con stdid=''
-- se puede tener el mismo cheque muchas veces registrado
-- pero con stdid<>'' ej: devolucion correccion de firma
Create Function [fin].[ufnChkCheckPBook]
	(@TBankID int,@BankID int,
		@CheckNum char(8))
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 TBankID From [fin].[CheckPBook]
			Where BankID=@BankID 
				and CheckNum=@CheckNum
				and StdID=''
				and TBankID<>@TBankID)
	If @RetVal is null Set @RetVal=0
	Return (@RetVal)
End
GO
Alter Table [fin].[CheckPBook]
	With NoCheck Add Constraint [CK_fin.CheckPBook_StdID]
	Check ([StdID]<>'' or [fin].[ufnChkCheckPBook]([TBankID],[BankID],[CheckNum])=0)
GO
ALTER TABLE [fin].[CheckPBook] CHECK CONSTRAINT [CK_fin.CheckPBook_StdID]
GO

