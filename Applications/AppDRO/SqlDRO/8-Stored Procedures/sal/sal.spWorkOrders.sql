Create Or Alter View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.FacTypeID,FacTypeName=isnull(e.Name,''),a.FacItemID,
		m.NoteDoc,m.RemCopies,m.RemCopDif,m.InvCopies,m.InvCopDif,m.DocTypeID,
		a.InvTypeID,InvTypeName=ISNULL(j.Name,''),b.StockID,
		a.CustomerID,CustomerName=f.name,CityName=f.CityName,Address=f.addressstreet,
			PostalCode=f.postalcode,Cuit=f.cuit,IvaName=f.ivaname,
		a.AgentID,AgentName=g.name,AgentCityID=g.CityID,
		AgentCityName=g.CityName,AgentProvCode=g.ProvCode,
		AgentAddress=g.addressstreet,AgentPostalCode=g.postalcode,
		AgentCuit=g.cuit,AgentGln=g.Gln,AgentAddressNote=g.AddressNote,
		a.Priority,a.ColdType,a.ShipTypeID,a.CarrierID,CarrierName=ISNULL(h.Name,''),
		a.DeliveryPayment,a.PrepType,a.PreDate,a.PreUser,b.DocID,
		b.Fragile,b.NotDispatch,b.LargeVolumes,
		c.ProductID,QtyOrd=c.Quantity,c.ExpDate,d.DecPrice,
		ProductName=i.Name,Detail=i.Detail,d.UnitPrice,d.Disc1,d.Disc2,
		CTempName=ISNULL(k.Name,''),i.CTempNote
	From [sal].[WorkOrders] a
	Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
	Left Outer Join [sal].[OrdersProcess] c On b.DocID=c.DocID
	Left Outer Join [sal].[OrdersDetail] d On b.DocID=d.DocID
		and c.ProductID=d.ProductID 
	Left Outer Join [sal].[FacTypes] e On a.FacTypeID=e.FacTypeID
	Left Outer Join [sal].[vCustomers] f On a.CustomerID=f.Customerid
	Left Outer Join [snt].[vAgents] g On a.AgentID=g.AgentID
	Left Outer Join [log].[Carriers] h On a.CarrierID=h.CarrierID
	Left Outer Join [pro].[Products] i On c.ProductID=i.ProductID
	Left Outer Join [sal].[InvTypes] j On a.InvTypeID=j.InvTypeID
	Left Outer Join [pro].[ConservationTemps] k On i.CTempID=k.CTempID
	Left Outer Join [sal].[FacTypesEnt] l On a.CustomerID=l.EntityID
		and a.FacTypeID=l.FacTypeID and a.FacItemID=l.FacItemID
	Left Outer Join [sal].[FacDocuments] m On l.FacDocID=m.FacDocID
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

Create or Alter Procedure [sal].[uspUpdWorkOrders]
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
