IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[tmp].[ufnGetWareHID]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [tmp].[ufnGetWareHID]
GO
Create Function [tmp].[ufnGetWareHID](@SDepID int)
Returns Int
As
Begin
	Declare @RetVal int=case 
		when @SDepID=01 then 03	-- serializacion
		when @SDepID=02 then 05	-- reposicion
		when @SDepID=03 then 07	-- distribucion
		when @SDepID=04 then 08	-- automatico
		when @SDepID=05 then 11	-- devolucion de compras
		when @SDepID=06 then 09	-- devolucion de ventas
		when @SDepID=07 then 14	-- ingresos retenidos
		when @SDepID=09 then 12	-- destruccion
		when @SDepID=10 then 13	-- faltantes
		when @SDepID=11 then 06	-- segregados
		when @SDepID=12 then 06	-- revision
		when @SDepID=13 then 07	-- alto valor
		when @SDepID=14 then 07	-- psicofarmacos
		when @SDepID=15 then 04	-- snt pendintes aprobacion
		when @SDepID=16 then 16	-- snt rechazos
		end 
	Return @RetVal 
End
GO

--Select * From sto.WareHouses
--Select * From ws02.erpbosch.products.stockdep 