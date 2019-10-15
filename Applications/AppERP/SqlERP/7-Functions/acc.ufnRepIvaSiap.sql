IF EXISTS (SELECT * FROM sysobjects WHERE id = 
	object_id(N'[acc].[ufnRepIvaSiap]') 
    AND xtype IN (N'FN', N'IF', N'TF'))
    DROP FUNCTION [acc].[ufnRepIvaSiap]
GO

Create Function [acc].[ufnRepIvaSiap]
	(
		@DateIni char(8),@DateEnd char(8)
	)
Returns Table
As
Return
(	
	Select a.Periodo,TasaIva=a.TasaIva,Orden=1,Tipo='VENTAS',Concepto=a.Iva,
		Iva=sum(a.ImporteIva),Importe=SUM(a.Gravado+a.ImporteIva)
	From [acc].[vIvaVentas] a
	Where a.Gravado<>0 
		and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
	Group By a.Periodo,a.TasaIva,a.Iva
	Union
	Select a.Periodo,TasaIva=a.TasaDif,Orden=1,Tipo='VENTAS',Concepto=a.Iva,
		Iva=sum(a.ImpIvaDif),Importe=SUM(a.GravDif+a.ImpIvaDif)
	From [acc].[vIvaVentas] a
	Where a.GravDif<>0
		and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
	Group By a.Periodo,a.TasaDif,a.Iva
	Union
	Select z.Periodo,z.TasaIva,z.Orden,z.Tipo,z.Concepto,
		Iva=SUM(Iva),Importe=SUM(Importe)
		From (
			Select a.Periodo,TasaIva=0,Orden=2,Tipo='COMPRAS',
				Concepto=case when c.AccAcrID is not null then 'BIENES' else 'SERVICIOS' end,
				Iva=sum(a.ImporteIva+a.ImpIvaDif),
				Importe=SUM(a.Gravado+a.ImporteIva+a.GravDif+a.ImpIvaDif)
			From [acc].[vIvaCompras] a
			Left Outer Join [pur].[vSuppliers] b On a.Codigo=b.SupplierID
			Left Outer Join [dbo].[Parameters] c On b.AccDeuID=c.AccAcrID
			Where (a.Gravado<>0 Or a.GravDif<>0)
				and a.FechaReg>=@DateIni and a.FechaReg<DATEADD(dd,1,@DateEnd)
			Group By a.Periodo,a.TasaDif,a.Iva,c.AccAcrID) z
		Group By z.Periodo,z.TasaIva,z.Orden,z.Tipo,z.Concepto
)
GO
