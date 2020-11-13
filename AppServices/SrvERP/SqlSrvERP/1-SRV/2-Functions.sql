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

Create Or Alter Function [erp].[ufnGetEventTypeID](@EventID int)
Returns Int
As
Begin
	Declare @RetVal int=(Select b.EventTypeID
		From [256DRO].[snt].[Events] a
		Left Outer Join [256DRO].[snt].[EventTypes] b On a.EventTypeID=b.EventTypeID
		Where a.EventID=@EventID)
	Return case when @RetVal is null then 0 else @RetVal end
End
GO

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

Create Or Alter Function [erp].[ufnGetSupplierID](@ERPSupplierID int)
Returns Int
As
Begin
	Declare @RetVal int=case when @ERPSupplierID=10040 then 470
		else @ERPSupplierID end
	Return @RetVal 
End
GO

Create Or Alter Function [erp].[ufnGetWarehID](@SDepID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @SDepID=01 then 03	-- serializacion			/ serializacion
		when @SDepID=02 then 05	-- reposicion				/ reposicion
		when @SDepID=03 then 07	-- distribucion				/ distribucion
		when @SDepID=04 then 08	-- automatico				/ automatico
		when @SDepID=05 then 11	-- devolucion de compras	/ dev.compras
		when @SDepID=06 then 09	-- devolucion de ventas		/ dev.ventas
		when @SDepID=07 then 14	-- ingresos retenidos		/ ingresos retenidos
		when @SDepID=09 then 12	-- destruccion				/ destruccion
		when @SDepID=10 then 13	-- faltantes				/ faltantes	
		when @SDepID=11 then 06	-- segregados				/ revision
		when @SDepID=12 then 06	-- revision					/ revision
		when @SDepID=13 then 07	-- alto valor				/ distribucion
		when @SDepID=14 then 07	-- psicofarmacos			/ distribucion
		when @SDepID=15 then 04	-- snt pendintes aprobacion	/ snt ingresos
		when @SDepID=16 then 16	-- snt rechazos				/ snt rechazados
		end 
	Return @RetVal 
End
GO

Create Or Alter Function [pur].[ufnGetLogAgentID](@ERPLogAgentID int)
Returns Int
As
Begin
	Declare @RetVal int
	Select @RetVal=LogAgentID From [pur].[GLN] 
		Where ERPLogAgentID=@ERPLogAgentID
	Return isnull(@RetVal,@ERPLogAgentID) 
End
GO

Create Or Alter Function [sal].[ufnGetLogAgentID](@ERPLogAgentID int)
Returns Int
As
Begin
	Declare @RetVal int
	Select @RetVal=LogAgentID From [sal].[GLN] 
		Where ERPLogAgentID=@ERPLogAgentID
	Return isnull(@RetVal,@ERPLogAgentID) 
End
GO
