IF EXISTS (SELECT * FROM sys.check_constraints WHERE object_id = 
	OBJECT_ID(N'[fin].[CK_fin.CheckTBook_StdID]') 
	AND parent_object_id = OBJECT_ID(N'[fin].[CheckTBook]'))
	ALTER TABLE [fin].[CheckTBook] DROP CONSTRAINT [CK_fin.CheckTBook_StdID]
IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[fin].[ufnChkCheckTBook]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [fin].[ufnChkCheckTBook]
GO
-- solo puede haber un cheque con stdid=''
-- se puede tener el mismo cheque muchas veces registrado
-- pero con stdid<>'' ej: devolucion correccion de firma
Create Function [fin].[ufnChkCheckTBook]
	(@TBankID int,@BankID int,@CityID int,
		@CheckNum char(8),@CurrencyID int)
Returns Int
AS
Begin
	Declare @RetVal Int
	Set @RetVal=(Select Top 1 TBankID From [fin].[CheckTBook]
			Where BankID=@BankID and CityID=@CityID
				and CheckNum=@CheckNum
				and CurrencyID=@CurrencyID
				and StdID=''
				and TBankID<>@TBankID)
	If @RetVal is null Set @RetVal=0
	Return (@RetVal)
End
GO
Alter Table [fin].[CheckTBook]
	With NoCheck Add Constraint [CK_fin.CheckTBook_StdID]
	Check ([StdID]<>'' or [fin].[ufnChkCheckTBook]([TBankID],[BankID],[CityID],[CheckNum],[CurrencyID])=0)
GO
ALTER TABLE [fin].[CheckTBook] CHECK CONSTRAINT [CK_fin.CheckTBook_StdID]
GO
