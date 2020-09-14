Create Or Alter Function [erp].[ufnGetProductID](@ERPProductID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select ProductID From [erp].[Products]
		Where ERPProductID=@ERPProductID)
	If @RetVal is null Set @RetVal=@ERPProductID
	Return @RetVal 
End
GO