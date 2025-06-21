IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Pedidos' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[Pedidos]
GO

CREATE TABLE [igm].[Pedidos](
	[IdPedido] [int] IDENTITY(1,1) NOT NULL,
	[NumeroPedido] [int] NOT NULL,
	[CodigoCliente] [int] NOT NULL,
	[CodigoFacturacion] [int] NOT NULL,
	[CodigoConvenio] [varchar](20) NOT NULL,
	[CriterioReposicion] [varchar](20) NOT NULL,
	[TipoPedido] [char](1) NOT NULL,
	[TipoEnvio] int NOT NULL,
	[IdEstadoPedido] int NOT NULL default(1),
	[IdMotivoRechazo] int NOT NULL default(0),
	[DescripcionMotivoRechazo] varchar(200) NULL,
	[IdEstadoCliente] int NULL,
	[NumeroReferencia] As (IdPedido) Persisted,
	[NumeroComprobanteRemito] varchar(14) NULL,
	[FechaEntrega] date NULL,
	[YaSolicitado] tinyint NOT NULL default(0),
	[NumeroComprobanteFactura] varchar(14) NULL,
	[FechaFactura] date NULL,
	[EstadoPed] int NOT NULL default(0),
	[DocID] [int] NOT NULL default(0),
	[ResUser] [varchar](20) NOT NULL default(''),
	[ResDate] [datetime] NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [varchar](20) NOT NULL default('WS'),
	[CreDate] [dbo].[CreDate],
	[StdID] [char](1) NOT NULL default('W'),
 CONSTRAINT [PK_igm.Pedidos] PRIMARY KEY CLUSTERED 
([IdPedido] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'PedidosRenglones' AND TABLE_SCHEMA = 'igm')
    DROP TABLE  [igm].[PedidosRenglones]
GO

CREATE TABLE [igm].[PedidosRenglones](
	[IdPedido] [int] NOT NULL,
	[NumeroPedido] [int] NOT NULL,
	[NumeroRenglon] [int] NOT NULL,
	[CodigoAlfabeta] int NOT NULL,
	[CodigoBarras] char(13) NOT NULL,
	[Troquel] varchar(8) NOT NULL,
	[PrecioPublico] money NOT NULL,
	[PrecioReferencia] money NOT NULL,
	[CantidadPedida] [int] NOT NULL,
	[AutorizacionNumero] varchar(30) NOT NULL,
	[AutorizacionNumeroRenglon] [int] NOT NULL,
	[OfertaNumero] varchar(20) NULL,
	[OfertaNumeroCombo] varchar(20) NULL,
	[OfertaCodigoLaboratorio] varchar(5) NULL,
	[OfertaCodigo] varchar(20) NULL,
	[OfertaCantidadFacturar] int NULL,
	[NumeroReferenciaRenglon] int NULL,
	[PrecioFacturado] money NULL,
	[CantidadFacturada] int NULL,
	[CantidadEnFalta] int NULL,
	[CantidadEnConflicto] int NULL,
	[NumeroReferencia] As (IdPedido) Persisted,
	[FechaEntrega] date NULL,
	[CantidadEntregada] int NULL,
	[MotivoConflicto] int NOT NULL default(0),
	[ImporteTotalRenglon] money NOT NULL default(0),
	[ImporteNetoRenglon] money NOT NULL default(0),
	CONSTRAINT [PK_igm.PedidosRemglones] PRIMARY KEY CLUSTERED 
([IdPedido] ASC, [NumeroRenglon] ASC, [CodigoAlfabeta] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

Create Trigger [igm].[dPedidos] On [igm].[Pedidos] Instead Of Delete
As
Begin
	Set NoCount On
	Begin Try
		Delete [igm].[PedidosRenglones]
			Where IdPedido in
			(Select d.IdPedido From Deleted d
				Left Outer Join [igm].[Pedidos] b On d.IdPedido=b.IdPedido
				Left Outer Join [ERPRosfar].[Sales].[Orders] c On b.DocID=c.DocID
				Where b.DocID=0 or c.DocID is null)
		Delete [igm].[Pedidos]
			Where IdPedido in
			(Select d.IdPedido From Deleted d
				Left Outer Join [igm].[Pedidos] b On d.IdPedido=b.IdPedido
				Left Outer Join [ERPRosfar].[Sales].[Orders] c On b.DocID=c.DocID
				Where b.DocID=0 or c.DocID is null)
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO

Create Trigger [igm].[uPedidos] On [igm].[Pedidos] For Update
As
--si se reserva el pedido ya en ERP se quita la reserva temporal
Begin
	Set NoCount On
	Begin Try
		Update [igm].[Productos] Set Reservado=y.Reservado-z.Reservado
			From [igm].[Productos] y,
			(Select p.CodigoAlfabeta,Reservado=sum(p.CantidadPedida-p.CantidadEnFalta)
				From Inserted i
				Left Outer Join Deleted d On i.IdPedido=d.IdPedido
				Left Outer Join [igm].[PedidosRenglones] p On i.IdPedido=p.IdPedido
			    Where i.ResUser<>'' and d.ResUser=''
				Group By p.CodigoAlfabeta) z
			Where y.CodigoAlfabeta=z.CodigoAlfabeta
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO

Create Trigger [igm].[dPedidosRenglones] On [igm].[PedidosRenglones] After Delete
As
--si se borrar el renglon se quita la reserva temporal
Begin
	Set NoCount On
	Begin Try
		Update [igm].[Productos] Set Reservado=y.Reservado-z.Reservado
			From [igm].[Productos] y,
			(Select d.CodigoAlfabeta,Reservado=sum(d.CantidadPedida-d.CantidadEnFalta)
				From Deleted d
				Left Outer Join [igm].[Pedidos] a On d.IdPedido=a.IdPedido
			    Where a.IdEstadoPedido=0 and a.DocID=0
				Group By d.CodigoAlfabeta) z
			Where y.CodigoAlfabeta=z.CodigoAlfabeta
	End Try
	Begin Catch
		Execute [dbo].[uspErrorPrint]
		If @@Trancount>0 Rollback Transaction
		Execute [dbo].[uspErrorLog]
	End Catch
End
GO
