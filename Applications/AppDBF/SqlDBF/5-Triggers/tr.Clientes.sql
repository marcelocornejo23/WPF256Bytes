IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficliCtcBos]'))
	Drop Trigger [dbf].[ficliCliBos]
GO

Create Trigger [dbf].[ficliCliBos] On [dbf].[cliCliBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		-- ACTIVOS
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
		-- RUBROS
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
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

