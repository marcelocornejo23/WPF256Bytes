IF EXISTS (SELECT * FROM sys.triggers 
	WHERE object_id = OBJECT_ID(N'[dbf].[ficliCtcBos]'))
	Drop Trigger [dbf].[ficliCtcBos]
GO

Create Trigger [dbf].[ficliCtcBos] On [dbf].[cliCtcBOS] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		-- ACTIVOS
		Declare @TaxID int=21 --RETENCIONES DE GANANCIAS
		Insert Into [256DRO].[acc].[TaxesCust]
			(CustomerID,TaxID,Active)
			Select a.CustomerID,@TaxID,1
				From [256DRO].[sal].[Customers] a
				Left Outer Join [256DRO].[sal].[TaxesCust] b On 
					a.CustomerID=b.CustomerID and b.TaxID=@TaxID
				Where a.Active=1 and b.TaxID is null
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

