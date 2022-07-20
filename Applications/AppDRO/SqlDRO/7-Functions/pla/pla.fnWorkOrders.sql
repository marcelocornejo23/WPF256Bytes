Create or Alter Function [pla].[ufnGetScheduleID]
(
	@Date smalldatetime
)
Returns TinyInt
As
Begin
	Declare @RetVal tinyint,@WD tinyint,@Hour char(5)
	Set @Hour=Convert(varchar(5),@Date,108) 
	Set @WD=dbo.ufnGetWeekDay(GETDATE())
	Set @RetVal=(Select Top 1 ScheduleID
		From [pla].[OrdScheduling]
		Where Active=1 and case 
			when @WD=2 and DMon=1 then 1
			when @WD=3 and DTue=1 then 1
			when @WD=4 and DWed=1 then 1
			when @WD=5 and DThu=1 then 1
			when @WD=6 and DFri=1 then 1
			when @WD=7 and DSat=1 then 1
			else 0 end=1 and case
			when @Hour>=HourIni and @Hour<=HourEnd then 1
			when HourIni='' and HourEnd='' then 1 else 0 end=1
		Order By HourIni Desc)
	Return isnull(@RetVal,1)
End
GO

Create or Alter View [pla].[vOrdSchedulingDetail]
As
	Select a.*,b.CarrierID
		From [pla].[OrdSchedulingDetail] a
		Left Outer Join [log].[CarrierZones] b On a.CarrierZoneID=b.CarrierZoneID
GO

Create or Alter Function [pla].[ufnGetWorkOrdersPri]
(
	@CarrierID int,@InvTypeID int,@ScheduleID int,
	@PrepType int,@PrnQty int
)
Returns Table
As
Return
(
Select Distinct *
From (
	Select Top (@PrnQty) a.InvTypeID,a.CarrierID,a.CustomerID,
		ScheduleID=isnull(d.ScheduleID,99),Cold=isnull(d.Cold,0),
		Flag=0
		--Flag=case when @ScheduleID in (4,5) and a.Priority<3 then 0
		--	when @ScheduleID in (1,2,3) and a.Priority<3 and a.ColdType=1 then 0
		--	else 1 end
		From [sal].[WorkOrders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [log].[Carriers] c On a.CarrierID=c.CarrierID
		Left Outer Join [pla].[vOrdSchedulingDetail] d On a.CarrierID=d.CarrierID
			and d.ScheduleID=@ScheduleID
			and case when a.ColdType=1 then 0 else 1 end=d.Cold
		Where a.UpdUser='' and a.PrnUser=''
			and (@CarrierID=0 or @CarrierID=a.CarrierID)
			and (@InvTypeID=0 or @InvTypeID=a.InvTypeID)
			and a.PrnNum<>7	--Automated
			and case when @PrepType=0 then 1
				when @PrepType=1 and a.PrepType<>2 then 1
				when @PrepType=2 and a.PrepType=2 then 1
				else 0 end=1
		Order By 
			----SE PUEDE ESPECIFICAR UN ORDEN ESPECIAL
			----lunes a viernes turno tarde prioridad prioridad 1 y 2, frio y natural
			----lunes a viernes turno mañana prioridad prioridad 1 y 2, natural 
			--case when @ScheduleID in (4,5) and a.Priority<3 then 0
			--	when @ScheduleID in (1,2,3) and a.Priority<3 and a.ColdType=1 then 0
			--	else 1 end,
			--------------------------------------------------------------------------
			d.OrdPrioID,c.Name,a.Priority,b.Name,a.CustomerID,
			case when a.ColdType>1 then 1 else 0 end Desc,
			a.InvTypeID,a.WorkID
	) z
)
GO


Create or Alter Function [pla].[ufnGetWorkOrdersFil]
(
	@CarrierID int,@InvTypeID int,
	@PrepType int,@Printed int,@Prepared int
)
Returns Table
As
Return
(
	Select WorkID From [sal].[WorkOrders]
		Where UpdUser=''
			and (@CarrierID=0 or @CarrierID=CarrierID) 
			and (@InvTypeID=0 or @InvTypeID=InvTypeID)
			and case
				when @Printed=0 then 1
				when @Printed=1 and PrnNum<>0 then 1
				when @Printed=2 and PrnNum=0 then 1
				else 0 end=1 
			and case
				when @PrepType=0 then 1
				when @PrepType=1 and PrepType<>2 then 1
				when @PrepType=2 and PrepType=2 then 1
				else 0 end=1 
			and case
				when @Prepared=0 then 1
				when @Prepared=1 and PreUser<>'' then 1
				when @Prepared=2 and PreUser='' then 1
				else 0 end=1
)
GO

Create or Alter Function [pla].[ufnGetWorkOrdersQue]
(
	@CarrierID int,@InvTypeID int,
	@ScheduleID int,@PrnQty int,
	@PrepType int,@Printed int,@Prepared int
)
Returns Table
As
Return
(
	select workid,factypeid,facitemid,creuser,credate,
		customerid,customername,invtypeid,invtypename,carrierid,carriername,
		agentid,agentname,agentgln,agentaddress,agentprovcode,agentcityname,
		stockid,stockname,cuspriority,prnnum,prnuser,prndate,preuser,predate,
		preptype,coldtype,priority,coldord,scheduleid,flag,
		productid,automated,expdate,location,
		productname,detail,cold,laboratoryname,quantity
	from (
	Select a.WorkID,a.FacTypeID,a.FacItemID,a.CreUser,a.CreDate,
		a.CustomerID,CustomerName=isnull(b.Name,''),
		a.InvTypeID,InvTypeName=isnull(c.Name,''),
		a.CarrierID,CarrierName=isnull(d.Name,''),
		a.AgentID,AgentName=isnull(e.Name,''),
		AgentGln=isnull(e.Gln,''),AgentAddress=isnull(e.Address,''),
		AgentProvCode=isnull(e.ProvCode,''),AgentCityName=isnull(e.CityName,''),
		a.StockID,StockName=isnull(f.Name,''),
		CusPriority=x.Priority,
		y.PrnNum,y.PrnUser,y.PrnDate,y.PreUser,y.PreDate,
		y.PrepType,y.ColdType,y.Priority,
		ColdOrd=case when y.ColdType>1 then 1 else 0 end,
		ScheduleID=isnull(z.ScheduleID,99),Flag=isnull(z.Flag,0),
		g.ProductID,g.Automated,g.ExpDate,Location='',
		ProductName=isnull(h.Name,''),Detail=isnull(h.Detail,''),
	    Cold=case when h.CTempID=1 then 0 else 1 end,
		LaboratoryName=isnull(i.Name,''),Quantity=sum(g.Quantity)
		From [sal].[Orders] a
		Left Outer Join [sal].[Customers] b On a.CustomerID=b.CustomerID
		Left Outer Join [sal].[InvTypes] c On a.InvTypeID=c.InvTypeID
		Left Outer Join [log].[Carriers] d On a.CarrierID=d.CarrierID
		Left Outer Join [snt].[vAgents] e On a.AgentID=e.AgentID
		Left Outer Join [sto].[Stocks] f On a.StockID=f.StockID
		Left Outer Join [sal].[OrdersProcess] g On a.DocID=g.DocID
		Left Outer Join [pro].[Products] h On g.ProductID=h.ProductID
		Left Outer Join [alf].[Laboratories] i On h.LaboratoryID=i.LaboratoryID
		Left Outer Join (Select customerid,priority,row_number()
			over (partition by customerid Order by priority) as rn
			From [sal].[WorkOrders] Where UpdUser=''
			group by customerid,priority) as x
			On a.CustomerID=x.CustomerID
		Left Outer Join [sal].[WorkOrders] y On a.WorkID=y.WorkID
		Left Outer Join [pla].[ufnGetWorkOrdersPri](@CarrierID,@InvTypeID,@ScheduleID,@PrepType,@PrnQty) z On 
			a.CarrierID=z.CarrierID and a.InvTypeID=z.InvTypeID 
			and case when y.ColdType>1 then 1 else 0 end=z.Cold
		Where a.StdID=''
			and a.WorkID In (Select WorkID From [pla].[ufnGetWorkOrdersFil](@CarrierID,@InvTypeID,@PrepType,@Printed,@Prepared))
			and a.WorkID Not In (Select WorkID From [sal].[WorkOrdersInProcess])
			and rn=1
		Group By a.WorkID,a.CustomerID,b.Name,a.InvTypeID,c.Name,
			a.CarrierID,d.Name,a.AgentID,e.Name,e.Gln,e.Address,e.ProvCode,e.CityName,
			a.StockID,f.Name,x.Priority,
			a.FacTypeID,a.FacItemID,a.CreUser,a.CreDate,
			y.PrnNum,y.PrnUser,y.PrnDate,y.PreUser,y.PreDate,
			y.PrepType,y.ColdType,y.Priority,y.ColdType,
			z.ScheduleID,z.Flag,
			z.CustomerID,
			g.ProductID,g.Automated,g.ExpDate,h.Name,h.Detail,h.CTempID,i.Name) z
		group by workid,factypeid,facitemid,creuser,credate,
		customerid,customername,invtypeid,invtypename,carrierid,carriername,
		agentid,agentname,agentgln,agentaddress,agentprovcode,agentcityname,
		stockid,stockname,cuspriority,prnnum,prnuser,prndate,preuser,predate,
		preptype,coldtype,priority,coldord,scheduleid,flag,
		productid,automated,expdate,location,
		productname,detail,cold,laboratoryname,quantity
)
GO




