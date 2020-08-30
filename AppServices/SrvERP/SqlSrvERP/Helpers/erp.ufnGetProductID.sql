IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnGetProductID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnGetProductID]
GO

Create Function [erp].[ufnGetProductID](@ERPProductID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select ProductID From [erp].[Products]
		Where ERPProductID=@ERPProductID)
	If @RetVal is null Set @RetVal=@ERPProductID
	Return @RetVal 
End
GO