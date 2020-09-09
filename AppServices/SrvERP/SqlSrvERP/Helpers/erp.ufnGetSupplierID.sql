Create Or Alter Function [erp].[ufnGetSupplierID](@ERPSupplierID int)
Returns Int
As
Begin
	Declare @RetVal int=case when @ERPSupplierID=10040 then 470
		else @ERPSupplierID end
	Return @RetVal 
End
GO