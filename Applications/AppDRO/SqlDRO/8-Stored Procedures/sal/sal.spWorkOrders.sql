Create Or Alter View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.FacTypeID,FacTypeName=isnull(d.Name,''),a.FacItemID,
		l.NoteDoc,l.RemCopies,l.RemCopDif,l.InvCopies,l.InvCopDif,
		a.InvTypeID,InvTypeName=ISNULL(i.Name,''),b.StockID,l.DocTypeID,
		a.CustomerID,CustomerName=e.name,CityName=e.CityName,Address=e.addressstreet,
			PostalCode=e.postalcode,Cuit=e.cuit,IvaName=e.ivaname,
		a.AgentID,AgentName=f.name,AgentCityID=f.CityID,
		AgentCityName=f.CityName,AgentAddress=f.addressstreet,
		AgentPostalCode=f.postalcode,AgentCuit=f.cuit,AgentGln=f.Gln,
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
	Left Outer Join [snt].[vAgents] f On a.AgentID=f.AgentID
	Left Outer Join [log].[Carriers] g On a.CarrierID=g.CarrierID
	Left Outer Join [pro].[Products] h On c.ProductID=h.ProductID
	Left Outer Join [sal].[InvTypes] i On a.InvTypeID=i.InvTypeID
	Left Outer Join [pro].[ConservationTemps] j On h.CTempID=j.CTempID
	Left Outer Join [sal].[FacTypesEnt] k On a.FacTypeID=k.FacTypeID
		and a.FacItemID=k.FacItemID
	Left Outer Join [sal].[FacDocuments] l On k.FacDocID=l.FacDocID
	Where a.UpdUser=''
GO

Create Or Alter Procedure [sal].[uspGetWorkOrders] 
(
	@WorkID int,
	@InvTypeID int,@CustomerID int,
	@AgentID int,@CarrierID int,
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 @AgentID=AgentID From [sal].[WorkOrders] 
			Where ((@WorkID=0 OR WorkID=@WorkID)
				and (@InvTypeID=0 Or InvTypeID=@InvTypeID)
				and (@CustomerID=0 Or CustomerID=@CustomerID)
				and (@AgentID=0 Or AgentID=@AgentID)
				and (@CarrierID=0 Or CarrierID=@CarrierID))
			and UpdUser='' Order By Priority,CreDate
		Select * From [sal].[vWorkOrdersPen]
			Where AgentID=@AgentID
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

Create or Alter Procedure [sal].[uspWorkOrders]
(
	@CustomerID int,@AgentID int,@CarrierID int,
	@InvTypeID int,@FacTypeID int,@FacItemID int,
	@ColdType int,@PrepType int,@Priority int,
	@DeliveryPayment bit,
	@UserLog varchar(20),@WorkID int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select @WorkID=WorkID,
			@PrepType=case when @PrepType<>PrepType then 3 else PrepType end,
			@ColdType=case when @ColdType<>ColdType then 3 else ColdType end,
			@Priority=case when @Priority<Priority then @Priority else Priority end,
			@DeliveryPayment=case when @DeliveryPayment=1 
				then @DeliveryPayment else DeliveryPayment end
			From [sal].[WorkOrders]
			Where CustomerID=@CustomerID and AgentID=@AgentID
				and InvTypeID=@InvTypeID
				and FacTypeID=@FacTypeID
				and FacItemID=@FacItemID
				and PrnUser=''
		If isnull(@WorkID,0)=0
			Begin
				Insert Into [sal].[WorkOrders]
					(CustomerID,AgentID,CarrierID,InvTypeID,FacTypeID,FacItemID,
						ColdType,PrepType,Priority,DeliveryPayment,CreUser) Values
					(@CustomerID,@AgentID,@CarrierID,@InvTypeID,@FacTypeID,@FacItemID,
						@ColdType,@PrepType,@Priority,@DeliveryPayment,@UserLog)
				Set @WorkID=(Select Scope_Identity())
			End
		Else
			Begin
				Update [sal].[WorkOrders]
					Set PrepType=@PrepType,ColdType=@ColdType,
						Priority=@Priority,CarrierID=@CarrierID
					Where WorkID=@WorkID
				Update [sal].[Orders]
					Set CarrierID=@CarrierID
					Where WorkID=@WorkID and CarrierID<>@CarrierID
			End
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

