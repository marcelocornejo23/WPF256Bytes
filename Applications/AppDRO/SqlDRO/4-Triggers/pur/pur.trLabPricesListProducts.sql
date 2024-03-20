Create Or Alter Trigger [pur].[fiLabPricesListProducts] On [pur].[LabPricesListProducts] For Insert As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPricesListLabProds]
			Where Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
				BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic In 
				(Select Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
					BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic
					From Inserted Where ProductID=0)
		Update [pur].[LabPricesListLabProds]
			Set AlfaBetaID=case when z.AlfaBetaID=0 then y.AlfaBetaID else z.AlfaBetaID end,
				LabCode=case when z.LabCode='' then y.LabCode else z.LabCode end,
				DisCode=case when z.DisCode='' then y.DisCode else z.DisCode end,
				BarCode=case when z.BarCode='' then y.BarCode else z.BarCode end,
				Troquel=case when z.Troquel='' then y.Troquel else z.Troquel end,
				Gtin=case when z.Gtin='' then y.Gtin else z.Gtin end,
				LabProduct=case when z.LabProduct='' then y.LabProduct else z.LabProduct end,
				LabDetail=case when z.LabDetail='' then y.LabDetail else z.LabDetail end,
				DatAdic=case when z.DatAdic='' then y.DatAdic else z.DatAdic end
			From [pur].[LabPricesListLabProds] y,
			(Select b.LaboratoryID,a.ProductID,a.AlfaBetaID,
				a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
				a.LabProduct,a.LabDetail,a.DatAdic
				From Inserted a
				Left Outer Join [pur].[LabPricesList] b On a.DocID=b.DocID
				Group By b.LaboratoryID,a.ProductID,a.AlfaBetaID,
					a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
					a.LabProduct,a.LabDetail,a.DatAdic) z
			Where y.LaboratoryID=z.LaboratoryID
				and y.ProductID=z.ProductID
		Insert Into [pur].[LabPricesListLabProds] 
			(LaboratoryID,ProductID,AlfaBetaID,LabCode,DisCode,
				BarCode,Troquel,Gtin,LabProduct,LabDetail,DatAdic)
			Select b.LaboratoryID,a.ProductID,a.AlfaBetaID,
				a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
				a.LabProduct,a.LabDetail,a.DatAdic
				From Inserted a
				Left Outer Join [pur].[LabPricesList] b On a.DocID=b.DocID
				Left Outer Join [pur].[LabPricesListLabProds] c On 
					b.LaboratoryID=c.LaboratoryID and a.ProductID=c.ProductID
				Where a.ProductID<>0 and c.ProductID Is Null
				Group By b.LaboratoryID,a.ProductID,a.AlfaBetaID,
					a.LabCode,a.DisCode,a.BarCode,a.Troquel,a.Gtin,
					a.LabProduct,a.LabDetail,a.DatAdic
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO

Create Or Alter Trigger [pur].[fdLabPricesListProducts] On [pur].[LabPricesListProducts] For Delete As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Delete From [pur].[LabPricesListLabProds]
			Where Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
				BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic In 
				(Select Convert(char(5),AlfaBetaID)+'*'+LabCode+'*'+DisCode+'*'+
					BarCode+'*'+Troquel+'*'+Gtin+'*'+LabProduct+'*'+LabDetail+'*'+DatAdic
					From Deleted Where ProductID=0)
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO
