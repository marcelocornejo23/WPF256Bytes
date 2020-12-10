Create Or Alter Procedure [sal].[uspRepPPrnInvHeaders]
(
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DocTypeID,a.Concepto,
			a.DocLet,a.Doc,a.DocPto,a.DocNum,a.CbteTipo,a.StdID,
			a.DocDate,a.DueDate,a.PerSerIni,a.PerSerEnd,a.CustomerID,
			CustomerName=ISNULL(b.Name,''),IvaName=ISNULL(e.Name,''),
			b.CUIT,Address=rtrim(RTRIM(b.AddressStreet)+' '+
				b.AddressNumber+' '+case when b.AddressFloor>0 
				then Convert(char,b.AddressFloor) else '' end),
			CityName=ISNULL(c.Name,''),ProvinceName=ISNULL(d.Name,''),
			CodigoPostal=case when b.PostalCode<>'' then b.PostalCode
				else c.PostalCode end,a.DaysVal,
			PayTypeName=isnull(f.Name,''),PayMethName=isnull(g.Name,''),
			Gln=isnull((Select Top 1 n.Gln From [256DRO].[sal].[AgentsCust] m
				Left Outer Join [snt].[Agents] n On m.AgentID=n.AgentID
				Where m.CustomerID=a.CustomerID Order By m.OrdNum),''),
			NoteHeader=case 
			when substring(a.Note,1,4)='98  ' and len(rtrim(a.Note))>4 then 'ORDEN DE COMPRA '+substring(a.Note,5,len(a.Note)-4)
			when substring(a.Note,1,3)='98 ' and len(rtrim(a.Note))>3 then 'ORDEN DE COMPRA '+substring(a.Note,4,len(a.Note)-3)
			when substring(a.Note,1,2)='98' and len(rtrim(a.Note))>2 then 'ORDEN DE COMPRA '+substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='00' and  len(rtrim(a.Note))=2 then ''
			when substring(a.Note,1,2)='00' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='97' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			else a.Note end,
			a.NoteFooter,a.Cai,a.CaiExp,a.DocTypeID,a.Amount,
			a.AmountIInt,a.AmountIva,a.AmountOTri,a.AmountPIBr,
			a.AmountPIva,a.AmountPMun,a.DiscFinc,a.DiscountG,
			z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
			z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6,
			a.TmpPto,a.TmpNum
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
			Left Outer Join [acc].[Iva] e On b.IvaID=e.IvaID
			Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
			Left Outer Join [acc].[PaymentMethods] g On a.PayMethID=g.PayMethID
			Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
			Where a.Printed=0
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepDocsInvHeaders]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocID,a.DocTypeID,a.Concepto,
			a.DocLet,a.Doc,a.DocPto,a.DocNum,a.CbteTipo,a.StdID,
			a.DocDate,a.DueDate,a.PerSerIni,a.PerSerEnd,a.CustomerID,
			CustomerName=ISNULL(b.Name,''),IvaName=ISNULL(e.Name,''),
			b.CUIT,Address=rtrim(RTRIM(b.AddressStreet)+' '+
				b.AddressNumber+' '+case when b.AddressFloor>0 
				then Convert(char,b.AddressFloor) else '' end),
			CityName=ISNULL(c.Name,''),ProvinceName=ISNULL(d.Name,''),
			CodigoPostal=case when b.PostalCode<>'' then b.PostalCode
				else c.PostalCode end,a.DaysVal,
			PayTypeName=isnull(f.Name,''),PayMethName=isnull(g.Name,''),
			Gln=isnull((Select Top 1 n.Gln From [256DRO].[sal].[AgentsCust] m
				Left Outer Join [snt].[Agents] n On m.AgentID=n.AgentID
				Where m.CustomerID=a.CustomerID Order By m.OrdNum),''),
			NoteHeader=case 
			when substring(a.Note,1,4)='98  ' and len(rtrim(a.Note))>4 then 'ORDEN DE COMPRA '+substring(a.Note,5,len(a.Note)-4)
			when substring(a.Note,1,3)='98 ' and len(rtrim(a.Note))>3 then 'ORDEN DE COMPRA '+substring(a.Note,4,len(a.Note)-3)
			when substring(a.Note,1,2)='98' and len(rtrim(a.Note))>2 then 'ORDEN DE COMPRA '+substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='00' and  len(rtrim(a.Note))=2 then ''
			when substring(a.Note,1,2)='00' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			when substring(a.Note,1,2)='97' and len(rtrim(a.Note))>2 then substring(a.Note,3,len(a.Note)-2)
			else a.Note end,
			a.NoteFooter,a.Cai,a.CaiExp,a.DocTypeID,a.Amount,
			a.AmountIInt,a.AmountIva,a.AmountOTri,a.AmountPIBr,
			a.AmountPIva,a.AmountPMun,a.DiscFinc,a.DiscountG,
			z.ObsAdicionales1,z.ObsAdicionales2,z.ObsAdicionales3,
			z.ObsAdicionales4,z.ObsAdicionales5,z.ObsAdicionales6
			From [sal].[Invoices] a
			Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
			Left Outer Join [gen].[Cities] c On b.CityID=c.CityID
			Left Outer Join [gen].[Provinces] d On c.ProvinceID=d.ProvinceID
			Left Outer Join [acc].[Iva] e On b.IvaID=e.IvaID
			Left Outer Join [acc].[PaymentTypes] f On a.PayTypeID=f.PayTypeID
			Left Outer Join [acc].[PaymentMethods] g On a.PayMethID=g.PayMethID
			Left Outer Join [dbo].[Parameters] z On z.ParameterID=1
			Where a.DocDate>=@DateIni and a.DocDate<DATEADD(dd,1,@DateEnd)
				and (@Doc='' Or a.Doc=@Doc)
				and (@CustomerID=0 Or a.CustomerID=@CustomerID)
				and (@InvTypeID=0 Or a.InvTypeID=@InvTypeID)
				and (@CustTypeID=0 Or b.CustTypeID=@CustTypeID)
				and (@SPersonID=0 or @SPersonID=a.SPersonID)
				and (@ProvinceID=0 Or c.ProvinceID=@ProvinceID)
				and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
				and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspRepDocsInvDesProds]
(
	@CustomerID int,
	@InvTypeID int,@SPersonID int,
	@GroupID int,@CustTypeID int,
	@ProvinceID int,@Doc char(2),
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
					and (@SPersonID=0 Or a.SPersonID=@SPersonID)
					and (@ProvinceID='' Or c.ProvinceID=@ProvinceID)
					and (@GroupID=0 or a.CustomerID In (Select CustomerID From [sal].[ufnGetCustomerGroups](@GroupID)))
					and a.CustomerID Not In (Select CustomerID From [sal].[ufnGetUserCustRestrictions](@UserLog)))
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO
