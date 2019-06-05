IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[fiproProBos]'))
	Drop Trigger [dbf].[fiproProBos]
GO

Create Trigger [dbf].[fiproProBos] On [dbf].[proProBos] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--LOCALIDAD
		Update [256DRO].[pur].[Suppliers] Set CityID=14475 From [256DRO].[pur].[Suppliers] Where SupplierID=195 and CityID=0
		Update [256DRO].[pur].[Suppliers] Set CityID=01803 From [256DRO].[pur].[Suppliers] Where SupplierID=284 and CityID=0
		Update [256DRO].[pur].[Suppliers] Set CityID=14550 From [256DRO].[pur].[Suppliers] Where SupplierID In (454,441,810,465,455,403) --and CityID=0
		Update [256DRO].[pur].[Suppliers] Set CityID=11468 From [256DRO].[pur].[Suppliers] Where SupplierID In (397,421) --and CityID=0
		Update [256DRO].[pur].[Suppliers] Set CityID=03466 From [256DRO].[pur].[Suppliers] Where SupplierID=275 --and CityID=0
		--ACTIVOS
		Update [256DRO].[pur].[Suppliers]
			Set Enabled=1,Active=1
			From [256DRO].[pur].[Suppliers] 
			Where SupplierID In
			(Select SupplierID From [256DRO].[pur].[Invoices] 
				Group By SupplierID)
		Update [256DRO].[pur].[Suppliers]
			Set Enabled=0
			From [256DRO].[pur].[Suppliers] 
			Where Active=0
		--RUBROS
		Update [256DRO].[pur].[Suppliers]
			Set SuppTypeID=z.SuppTypeID
			From [256DRO].[pur].[Suppliers] y,
			(Select SupplierID=cod,SuppTypeID=case when rub=40 then 99 else isnull(rub,0) end
				From Inserted) z
			Where y.SupplierID=z.SupplierID

		--PERCEPCIONES INGRESOS BRUTOS
		Insert Into [256DRO].[acc].[TaxesSupp]
			(SupplierID,TaxID,Active)
			Select a.SupplierID,b.TaxID,1
				From [256DRO].[pur].[Suppliers] a
				Left Outer Join [256DRO].[acc].[Taxes] b On 
					b.TaxGroupID=2 and b.TaxTypeID=3
				Left Outer Join [256DRO].[acc].[TaxesSupp] c On 
					a.SupplierID=c.SupplierID and b.TaxID=c.TaxID
				Where a.SuppTypeID In (2,4) and c.TaxID Is Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

