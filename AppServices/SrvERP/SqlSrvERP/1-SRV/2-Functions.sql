Create or Alter Function [erp].[ufnGetCarrierID](@CarrierID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @CarrierID=02 then 999	-- despacho a cargo del cliente		/ retiro en drogueria
		when @CarrierID=58 then 999	-- despacho a cargo del proveedor	/ retiro en drogueria
		when @CarrierID=03 then 998	-- transporte sin asignar			/ transporte sin asignar
		when @CarrierID=05 then 64	-- colectivo cata					/ colectivo cata
		else @CarrierID end 
	Return @RetVal 
End
GO
