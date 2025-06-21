ALTER Function [igm].[ufnGetEstadoCliente]
(
	@CodigoCliente int,@CodigoConvenio varchar(20)
)
Returns int
As
Begin
	--0 NO IDENTIFICADO, no existe como cliente
	--1 HABILITADO, esta activo en el tipo de venta
	--3 SUSPENDIDO, esta inactivo en el tipo de venta
	--4 PENDIENTE DE HABILITACION, no  esta registrado en el tipo de venta
	Declare @RetVal int
	Declare @CustomerID int,@Active bit,@Pendiente bit
	Select @CustomerID=a.CustomerID,
		@Pendiente=case when b.CodigoCliente is null then 1 else 1 end,
		@Active=case when a.Active=0 then 0 else isnull(b.Active,1) end
		--@Pendiente=case when b.CodigoCliente is null then 1 else 1 end,
		--@Active=case when a.Active=0 then 0 else isnull(b.Active,0) end
		From [igm].[Clientes] a
		Left Outer Join [igm].[ClientesConvenios] b On a.CodigoCliente=b.CodigoCliente
			and b.CodigoConvenio=@CodigoConvenio
		Where a.CodigoCliente=@CodigoCliente
	If @CustomerID is null 
		Begin
		    Set @RetVal=0
			--Declare @IdCliente int
			--Select @IdCliente=convert(int,IdCliente)
			--	From [igm].[Farmacias]
			--	Where convert(int,IdCliente)=@CodigoCliente
			--If @IdCliente>0 Set @RetVal=1
		End
	Else
		Begin
			If isnull(@Pendiente,0)=0 Set @RetVal=4
			Else
				Begin If @Active=1 Set @RetVal=1 else Set @RetVal=3 End
		End
	Return @RetVal
End
GO

