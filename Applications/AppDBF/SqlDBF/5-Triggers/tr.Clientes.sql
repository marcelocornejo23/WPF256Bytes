IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficliCliBos]'))
	Drop Trigger [dbf].[ficliCliBos]
GO

Create Trigger [dbf].[ficliCliBos] On [dbf].[cliCliBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		--LOCALIDADES
		Update [256DRO].[sal].[Customers] Set CityID=14565 From [256DRO].[sal].[Customers] Where CustomerID=2658 and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=14550 From [256DRO].[sal].[Customers] Where CustomerID In (2673,2699,2742) and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=00791 From [256DRO].[sal].[Customers] Where CustomerID=2740 and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=02767 From [256DRO].[sal].[Customers] Where CustomerID=3029 and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=03466 From [256DRO].[sal].[Customers] Where CustomerID=3042 and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=11468 From [256DRO].[sal].[Customers] Where CustomerID In (3050,7000) and CityID=0
		Update [256DRO].[sal].[Customers] Set CityID=11579 From [256DRO].[sal].[Customers] Where CustomerID=7001 and CityID=0
		--ACTIVOS
		Update [256DRO].[sal].[Customers]
			Set Enabled=1,Active=1
			From [256DRO].[sal].[Customers] 
			Where CustomerID In
			(Select CustomerID From [256DRO].[sal].[Invoices] 
				Group By CustomerID)
		Update [256DRO].[sal].[Customers]
			Set Enabled=0
			From [256DRO].[sal].[Customers] 
			Where Active=0
		--RUBROS
		Update [256DRO].[sal].[Customers]
			Set CustTypeID=z.CustTypeID
			From [256DRO].[sal].[Customers] y,
			(Select CustomerID=cod,CustTypeID=case when rub=39 then 99 else isnull(rub,0) end
				From Inserted) z
			Where y.CustomerID=z.CustomerID
		--RETENCIONES DE GANANCIAS
		Declare @TaxID int=21 
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,@TaxID,1
				From [256DRO].[sal].[Customers] a
				Left Outer Join [256DRO].[acc].[TaxesCust] b On 
					a.CustomerID=b.CustomerID and b.TaxID=@TaxID
				Where a.Active=1 and b.TaxID is null
		--SUSS
		Set @TaxID=37
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,@TaxID,1
				From [256DRO].[sal].[Customers] a
				Left Outer Join [256DRO].[acc].[TaxesCust] b On 
					a.CustomerID=b.CustomerID and b.TaxID=@TaxID
				Where a.Active=1 and b.TaxID is null
		--DREI
		Set @TaxID=38
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,@TaxID,1
				From [256DRO].[sal].[Customers] a
				Left Outer Join [256DRO].[acc].[TaxesCust] b On 
					a.CustomerID=b.CustomerID and b.TaxID=@TaxID
				Where a.CustTypeID=1 and b.TaxID is null
		--IMPUESTO DE SELLOS
		Set @TaxID=39
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,@TaxID,1
				From [256DRO].[sal].[Customers] a
				Left Outer Join [256DRO].[acc].[TaxesCust] b On 
					a.CustomerID=b.CustomerID and b.TaxID=@TaxID
				Where a.CustTypeID in (1,25,26,32,34,35,40,41)
					and b.TaxID is null
		--RETENCIONES INGRESOS BRUTOS
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,b.TaxID,1
				From [256DRO].[sal].[vCustomers] a
				Left Outer Join [256DRO].[acc].[Taxes] b On 
					a.ProvinceID=b.ProvinceID and
					b.TaxGroupID=3 and b.TaxTypeID=10
				Left Outer Join [256DRO].[acc].[TaxesCust] c On 
					a.CustomerID=c.CustomerID and b.TaxID=c.TaxID
				Where b.TaxID Is Not Null and c.TaxID Is Null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

