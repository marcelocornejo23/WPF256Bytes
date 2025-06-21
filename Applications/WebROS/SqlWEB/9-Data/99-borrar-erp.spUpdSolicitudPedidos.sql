ALTER Procedure [erp].[uspUpdSolicitudPedidos]
As
--EXEC [erp].[uspUpdSolicitudPedidos]
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Begin Transaction
			Declare @IdEstadoPedidoOk int=1
			Declare @State char(1)=''
			Declare @CreUser varchar(20)='WebRosfar',@CreDate datetime=getdate()
			--FARMACIAS---------------------------------------------------------------------------------------
			Declare @CityID int=13652
			Insert Into [ERPRosfar].[Sales].[Customers]
				(Name,TaxName,PamiCode,ProvCode,Gln,CityID,Active,DocType,UpdUser,Note)
				Select Name=case when len(b.Descripcion)>40 then substring(b.Descripcion,1,40) else b.Descripcion end,
					TaxName=case when len(b.Descripcion)>40 then substring(b.Descripcion,1,40) else b.Descripcion end,
					PamiCode=c.CodigoPami,ProvCode=convert(varchar(10),b.CodigoCliente),
					Gln=isnull(c.Gln,''),CityID=@CityID,Active=0,DocType=0,UpdUser=@CreUser,
					Note='LOCALIDAD: '+rtrim(c.Localidad)+' PROVINCIA: '+rtrim(c.Provincia)+
						' DIRECCION: '+c.Direccion
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Clientes] b On a.CodigoCliente=b.CodigoCliente
					Left Outer Join [igm].[Farmacias] c On a.CodigoCliente=convert(int,c.IdCliente)
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
						and b.CustomerID=0
					Group By b.Descripcion,b.CustomerID,c.CodigoPami,b.CodigoCliente,
						c.Localidad,c.Provincia,c.Direccion,c.GLN
		    --CLIENTES---------------------------------------------------------------------------------------
			Update [igm].[Clientes]
				Set CustomerID=z.CustomerID
				From [igm].[Clientes] y,
				(Select CodigoCliente=a.CodigoCliente,CustomerID=isnull(d.CustomerID,0)
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Clientes] b On a.CodigoCliente=b.CodigoCliente
					Left Outer Join [igm].[Farmacias] c On a.CodigoCliente=convert(int,c.IdCliente)
					Left Outer Join [ERPRosfar].[Sales].[Customers] d On 
						d.Name=case when len(b.Descripcion)>40 then substring(b.Descripcion,1,40) else b.Descripcion end
						and rtrim(d.ProvCode)=rtrim(convert(varchar(10),b.CodigoCliente))
						and d.Note='LOCALIDAD: '+rtrim(c.Localidad)+
							' PROVINCIA: '+rtrim(c.Provincia)+' DIRECCION: '+c.Direccion
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
						and b.CustomerID=0
					Group By a.CodigoCliente,d.CustomerID) z
				Where y.CodigoCliente=z.CodigoCliente and z.CustomerID>0
			--CONVENIOS CLIENTES------------------------------------------------------------------------------
			Insert Into [ERPRosfar].[Sales].[InvTypeCust]
				(InvTypeID,CustomerID,Active,OrderNo)
				Select b.InvTypeID,d.CustomerID,Active=1,OrderNo=1
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
					Left Outer Join [ERPRosfar].[Sales].[InvTypes] c On b.InvTypeID=c.InvTypeID
					Left Outer Join [igm].[Clientes] d On a.CodigoCliente=d.CodigoCliente
					Left Outer Join [ERPRosfar].[Sales].[InvTypeCust] z  On b.InvTypeID=z.InvTypeID
						and d.CustomerID=z.CustomerID
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
						and z.InvTypeID is null
					Group By b.InvTypeID,d.CustomerID

			--RECETA-----------------------------------------------------------------------------------------
			Insert Into [ERPRosfar].[MedInsurances].[Prescriptions]
				(invtype,minsid,regtype,presctype,prescno,datepre,authcode,dateaut)
				Select c.InvTypeID,c.MInsID,RegType=1,PrescType='M',
					PrescNo=convert(varchar(10),a.IdPedido),DatePre=a.CreDate,
					AuthCode=convert(varchar(20),a.NumeroPedido),DateAut=a.CreDate
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
					Left Outer Join [ERPRosfar].[Sales].[InvTypes] c On b.InvTypeID=c.InvTypeID
					Left Outer Join [ERPRosfar].[MedInsurances].[Prescriptions] z On 
						c.InvTypeID=z.InvType 
							and convert(varchar(10),a.IdPedido)=rtrim(z.PrescNo)
							and convert(varchar(20),a.NumeroPedido)=rtrim(z.AuthCode)
							and z.RegType=1 
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0 and z.DesID is null

			--PEDIDO-------------------------------------------------------------------------------------------
			Insert Into [ERPRosfar].[Sales].[Orders] 
				(invtypeid,invtype,stockid,custinvid,custpayid,doctype,
					restype,priority,salespersonid,paytypeid,daysexp,remcop,invcop,
					desid,customerid,logagentid,shipaddress,shipcityid,
					scarrierid,dcarrierid,shiprouid,filename,eventid,
					appuser,upduser,creuser,appdate,upddate,credate,state)
				Select c.InvType,c.InvType,c.StockID,e.CustomerID,c.CustPayID,c.DocType,
					c.ResType,c.priority,c.SalesPersonID,c.PayTypeID,c.DaysExp,c.RemCop,c.InvCop,
					f.DesID,e.CustomerID,e.CustomerID,
					ShipAddress=e.Address,ShipCityID=e.CityID,
					SCarrierID=case when g.cityid is null then 0 else g.scarrierid end,
					DCarrierID=case when g.cityid is null then 0 else g.dcarrierid end,					
					ShipRouID=case when g.cityid is null then 0 else g.shiprouid end,
					FileName='',EventID=39,
					AppUser=@CreUser,UpdUser=@CreUser,CreUser=@CreUser,
					AppDate=@CreDate,UpdDate=@CreDate,CreDate=@CreDate,@State
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
					Left Outer Join [ERPRosfar].[Sales].[InvTypes] c On b.InvTypeID=c.InvTypeID
					Left Outer Join [igm].[Clientes] d On a.CodigoCliente=d.CodigoCliente
					Left Outer Join [ERPRosfar].[Sales].[Customers] e On d.CustomerID=e.CustomerID
					Left Outer Join [ERPRosfar].[MedInsurances].[Prescriptions] f On f.InvType=c.InvType
						and convert(varchar(10),a.IdPedido)=rtrim(f.PrescNo)
						and convert(varchar(20),a.NumeroPedido)=rtrim(f.AuthCode)
						and f.RegType=1 
					Left Outer Join [ERPRosfar].[Logistics].[vShipRoutes] g On e.cityid=g.cityid 
						and g.main=1 and g.EntityID=0
					Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
						and e.CustomerID is not null
						and f.DesID is not null 

			--PRODUCTOS-------------------------------------------------------------------------------------------
			Insert Into [ERPRosfar].[Sales].[OrderDetails] 
				(docid,linno,productid,qtyord)
				Select g.DocID,x.NumeroRenglon,x.CodigoAlfabeta,
					x.CantidadPedida-x.CantidadEnFalta-x.CantidadEnConflicto
					From [igm].[Pedidos] a
					Left Outer Join [igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
					Left Outer Join [ERPRosfar].[Sales].[InvTypes] c On b.InvTypeID=c.InvTypeID
					Left Outer Join [ERPRosfar].[MedInsurances].[Prescriptions] f On f.InvType=c.InvType
						and convert(varchar(10),a.IdPedido)=rtrim(f.PrescNo)
						and convert(varchar(20),a.NumeroPedido)=rtrim(f.AuthCode)
						and f.RegType=1
					Left Outer Join [ERPRosfar].[Sales].[Orders] g On g.desid=f.desid
					Left Outer Join [igm].[PedidosRenglones] x On a.IdPedido=x.IdPedido
					Where a.IdEstadoPedido=@IdEstadoPedidoOk  and a.DocID=0
						and x.CantidadPedida-x.CantidadEnFalta-x.CantidadEnConflicto>0
						and g.DocID is not null

			--PEDIDO WEB-------------------------------------------------------------------------------------------
			Update [igm].[Pedidos]
				Set DocID=z.DocID
				From [igm].[Pedidos] y,
				(Select IdPedido=a.IdPedido,DocID=g.DocID
					From [igm].[Pedidos] a
						Left Outer Join [igm].[Convenios] b On a.CodigoConvenio=b.CodigoConvenio
						Left Outer Join [ERPRosfar].[Sales].[InvTypes] c On b.InvTypeID=c.InvTypeID
						Left Outer Join [ERPRosfar].[MedInsurances].[Prescriptions] f On f.InvType=c.InvType
							and convert(varchar(20),a.NumeroPedido)=f.AuthCode
							and convert(varchar(10),a.IdPedido)=f.PrescNo
							and f.RegType=1 
						Left Outer Join [ERPRosfar].[Sales].[Orders] g On g.desid=f.desid
						Where a.IdEstadoPedido=@IdEstadoPedidoOk and a.DocID=0
							and g.DocID is not null) z
				Where y.IdPedido=z.IdPedido

			--RESERVAR PEDIDOS---------------------------------------------------------------------------------------
			Exec [erp].[uspUpdReservaPedidos]

			--ACTUALIZAR STOCK---------------------------------------------------------------------------------------
			Exec [erp].[uspUpdProductosDisponibilidad]

			Insert Into [dbo].[Jobs] (JobName) 
				Values('[WebRosfar].[erp].[uspUpdSolicitudPedidos]')
		Commit Transaction
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@ErrorMessage Nvarchar(100),
			@ErrorSeverity Int,@ErrorState Int
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Insert Into [dbo].[Jobs] (JobName,ErrorLogID) 
			Values('[WebRosfar].[erp].[uspUpdSolicitudPedidos]',@ErrorID)
		Select @ErrorMessage='Error Nº: '+Right('00000000'+Convert(varchar(8),@ErrorID),8)+
			' No se pudo grabar este proceso',
			@ErrorSeverity=Error_Severity(),@ErrorState=Error_State();
		Raiserror (@ErrorMessage,@ErrorSeverity,@ErrorState)
	End Catch
End
GO

