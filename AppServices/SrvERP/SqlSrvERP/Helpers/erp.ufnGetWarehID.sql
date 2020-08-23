IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[erp].[ufnGetWarehID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [erp].[ufnGetWarehID]
GO

Create Schema erp
GO
Create Function [erp].[ufnGetWarehID](@SDepID int)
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

