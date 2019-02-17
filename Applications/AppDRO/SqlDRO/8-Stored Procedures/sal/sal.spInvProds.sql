IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvDesProds]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvDesProds]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepDocsInvHeaders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepDocsInvHeaders]
GO

Create Procedure [sal].[uspGetDocsInvDesProds]
	(
		@DocID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocID,a.DisID,a.Item,a.ProductID,a.ProdDesc,
			a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			a.Batch,a.ExpDate,a.Obs,a.Note,a.AverageCost,a.DiscFinc,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.Quantity,
			a.IvaTasaID,a.IvaTasa,IvaTasaName=isnull(b.Name,''),
			RemDate=c.DocDate,RemPto=c.DocPto,RemNum=c.DocNum
			From [sal].[InvDesProds] a
			Left Outer Join [acc].[IvaTasas] b On a.IvaTasaID=b.IvaTasaID
			Left Outer Join [sal].[DispatchNotes] c On a.DisID=c.DocID
			Where a.DocID=@DocID
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspAddDocsInvDesProds]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20),
		@RetVal Varchar(100) output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspAddDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@RetVal output
			Declare @DocID int=convert(int,substring(@RetVal,1,12))
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [sal].[InvDesProds]
				(DocID,DisID,Item,ProductID,ProdDesc,LaboratoryID,
					LaboratoryName,DrugID,DrugName,Batch,ExpDate,
					Obs,Note,IvaTasaID,IvaTasa,UnitPrice,Disc1,Disc2,
					DecPrice,DiscFinc,Quantity,AverageCost)
				Select @DocID,x.DisID,x.Item,x.ProductID,x.ProdDesc,x.LaboratoryID,
					x.LaboratoryName,x.DrugID,x.DrugName,x.Batch,x.ExpDate,
					x.Obs,x.Note,x.IvaTasaID,x.IvaTasa,x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.DiscFinc,x.Quantity,x.AverageCost
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (DisID int,Item int,ProductID int,ProdDesc varchar(100),
						LaboratoryID int,LaboratoryName varchar(50),
						DrugID int,DrugName varchar(50),Batch varchar(20),
						ExpDate varchar(6),Obs char(1),Note varchar(5),
						IvaTasaID int,IvaTasa smallmoney,
						UnitPrice money,Disc1 money,Disc2 money,Quantity int,
						DecPrice int,DiscFinc bit,AverageCost money) x
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspUpdDocsInvDesProds]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@XmlPathEntry varchar(100),@XmlPathTaxes varchar(100),
		@XmlPathDetail varchar(100),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max),@DocID int	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Exec [sal].[uspUpdDocsInvoices] @XmlPath,@XmlEntity,
				@XmlPathEntry,@XmlPathTaxes,@UserLog,@DocID output
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [sal].[InvDesProds] 
				Where DocID=@DocID
			Insert Into [sal].[InvDesProds]
				(DocID,DisID,Item,ProductID,ProdDesc,LaboratoryID,
					LaboratoryName,DrugID,DrugName,Batch,ExpDate,
					Obs,Note,IvaTasaID,IvaTasa,UnitPrice,Disc1,Disc2,
					DecPrice,DiscFinc,Quantity,AverageCost)
				Select @DocID,x.DisID,x.Item,x.ProductID,x.ProdDesc,x.LaboratoryID,
					x.LaboratoryName,x.DrugID,x.DrugName,x.Batch,x.ExpDate,
					x.Obs,x.Note,x.IvaTasaID,x.IvaTasa,x.UnitPrice,x.Disc1,x.Disc2,
					x.DecPrice,x.DiscFinc,x.Quantity,x.AverageCost
					From OpenXml (@iDoc,@XmlPathDetail,2) 
					With (DisID int,Item int,ProductID int,ProdDesc varchar(100),
						LaboratoryID int,LaboratoryName varchar(50),
						DrugID int,DrugName varchar(50),Batch varchar(20),
						ExpDate varchar(6),Obs char(1),Note varchar(5),
						IvaTasaID int,IvaTasa smallmoney,
						UnitPrice money,Disc1 money,Disc2 money,Quantity int,
						DecPrice int,DiscFinc bit,AverageCost money) x
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [sal].[uspRepDocsInvDesProds]
(
	@CustomerID int,
	@InvTypeID tinyint,@CustGroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DisID,a.Item,a.ProductID,a.ProdDesc,
			a.LaboratoryID,a.LaboratoryName,a.DrugID,a.DrugName,
			a.Batch,a.ExpDate,a.Obs,a.Note,a.AverageCost,a.DiscFinc,
			a.UnitPrice,a.Disc1,a.Disc2,a.DecPrice,a.Quantity,
			RemDate=z.DocDate,RemPto=z.DocPto,RemNum=z.DocNum
			From [sal].[InvDesProds] a
			Left Outer Join [sal].[Invoices] b On a.DocID=b.DocID
			Left Outer Join [sal].[DispatchNotes] z On a.DisID=z.DocID
			Where a.DocID In (Select a.DocID
				From [sal].[Invoices] a
				Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
				Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
				Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
				Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
					and (@Doc='' Or a.Doc=@Doc)
					and (@CustomerID=0 Or a.CustomerID=@CustomerID)
					and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
					and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
					and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
					and (@ProvinceID='' Or c.ProvinceID=@ProvinceID))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [sal].[uspRepDocsInvHeaders]
(
	@CustomerID int,
	@InvTypeID tinyint,@CustGroupID tinyint,
	@CustTypeID tinyint,@PayTypeID tinyint,
	@ProvinceID char(2),@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DocTypeID,a.Concepto,
			a.DocLet,a.Doc,a.DocPto,a.DocNum,a.StdID,
			a.DocDate,a.ExpDate,a.PerSerIni,a.PerSerEnd,a.CustomerID,
			CustomerName=ISNULL(b.Name,''),IvaName=ISNULL(e.Name,''),
			b.CUIT,b.GLN,Address=rtrim(RTRIM(b.AddressStreet)+' '+
				b.AddressNumber+' '+case when b.AddressFloor>0 
				then Convert(char,b.AddressFloor) else '' end),
			CityName=ISNULL(c.Name,''),ProvinceName=ISNULL(d.Name,''),
			CodigoPostal=case when b.PostalCode<>'' then b.PostalCode
				else c.PostalCode end,PayTypeName=isnull(f.Name,''),
			a.NoteHeader,a.NoteFooter,a.Cai,a.CaiExp,a.DocTypeID,a.Amount,
			a.AmountIInt,a.AmountIva,a.AmountOTri,a.AmountPIBr,
			a.AmountPIva,a.AmountPMun,a.DiscFinc,a.Discount1,a.Discount2,
			z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
			z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
			Left Outer Join [acc].[Iva] e On b.IvaID=e.IvaID
			Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
			Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
			Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or a.Doc=@Doc)
				and (@CustomerID=0 Or a.CustomerID=@CustomerID)
				and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
				and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
				and (@PayTypeID=0 Or a.PayTypeID=@PayTypeID)
				and (@ProvinceID='' Or c.ProvinceID=@ProvinceID)
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
