IF EXISTS(SELECT 1 from sys.views where name='vWorkOrdersPen' and type='v')
	DROP VIEW [sal].[vWorkOrdersPen]
GO

Create Or Alter View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.FacTypeID,FacTypeName=isnull(d.Name,''),a.FacItemID,
		l.NoteDoc,l.RemCopies,l.RemCopDif,l.InvCopies,l.InvCopDif,
		a.InvTypeID,InvTypeName=ISNULL(i.Name,''),b.StockID,l.DocTypeID,
		a.CustomerID,CustomerName=e.name,CusCityName=e.CityName,CusAddress=e.addressstreet,
			CusPostalCode=e.postalcode,CusCuit=e.cuit,CusIvaName=e.ivaname,
		a.LogAgentID,LogAgentName=f.name,LogCityName=f.CityName,LogAddress=f.addressstreet,
			LogPostalCode=f.postalcode,LogCuit=e.cuit,LogGln=e.Gln,
		a.Priority,a.ColdType,a.ShipTypeID,a.CarrierID,CarrierName=ISNULL(g.Name,''),
		a.Fragile,a.SignDispatchNotes,a.DeliveryPayment,a.NotDispatch,a.LargeVolumes,
		a.PrepType,a.PreDate,a.PreUser,b.DocID,
		c.ProductID,QtyOrd=c.QtyRes,c.ExpDate,c.DecPrice,
		ProductName=h.Name,Detail=h.Detail,c.UnitPrice,c.Disc1,c.Disc2,
		CTempName=ISNULL(j.Name,''),h.CTempNote
	From [sal].[WorkOrders] a
	Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
	Left Outer Join [sal].[OrdersDetail] c On b.DocID=c.DocID
	Left Outer Join [sal].[FacTypes] d On a.FacTypeID=d.FacTypeID
	Left Outer Join [sal].[vCustomers] e On a.CustomerID=e.Customerid
	Left Outer Join [sal].[vCustomers] f On a.LogAgentID=f.Customerid
	Left Outer Join [log].[Carriers] g On a.CarrierID=g.CarrierID
	Left Outer Join [pro].[Products] h On c.ProductID=h.ProductID
	Left Outer Join [sal].[InvTypes] i On a.InvTypeID=i.InvTypeID
	Left Outer Join [pro].[ConservationTemps] j On h.CTempID=j.CTempID
	Left Outer Join [sal].[FacTypesEnt] k On a.FacTypeID=k.FacTypeID
		and a.FacItemID=k.FacItemID
	Left Outer Join [sal].[FacDocuments] l On k.FacDocID=l.FacDocID
	Where a.UpdUser=''
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetWorkOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetWorkOrders]
GO

Create Or Alter Procedure [sal].[uspGetWorkOrders] 
	(
		@WorkID int,
		@InvTypeID int,@CustomerID int,
		@LogAgentID int,@CarrierID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 @LogAgentID=LogAgentID From [sal].[WorkOrders] 
			Where ((@WorkID=0 OR WorkID=@WorkID)
				and (@InvTypeID=0 Or InvTypeID=@InvTypeID)
				and (@CustomerID=0 Or CustomerID=@CustomerID)
				and (@LogAgentID=0 Or LogAgentID=@LogAgentID)
				and (@CarrierID=0 Or CarrierID=@CarrierID))
			and UpdUser='' Order By Priority,CreDate
		Select * From [sal].[vWorkOrdersPen]
			Where LogAgentID=@LogAgentID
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

--exec [sal].[uspGetWorkOrders] 0,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 44574,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 0,0,1676,0,0,'marcelo'
