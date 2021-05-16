Create or Alter Procedure [sal].[uspGetWorkOrdersPrn]
(
	@CarrierID int,@InvTypeID int,@ScheduleID int,
	@PrnNum int,@PrnQty int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @PrepType int,@Printed int,@Prepared int
		If @ScheduleID=0
			Set @ScheduleID=[pla].[ufnGetScheduleID](getdate())
		If @PrnNum=0	-- PROXIMAS ORDENES A PREPARAR
			Begin
				Set @PrepType=1	-- ordenes manuales o mixtas
				Set @Printed=2	-- ordenes sin imprimir
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where CustomerID In (Select CustomerID From [pla].[ufnGetWorkOrdersPri](@CarrierID,@InvTypeID,@ScheduleID,@PrepType,@PrnQty))
						and ScheduleID<>99	-- no muestra las retenidas
			End
		If @PrnNum=1	-- ORDENES IMPRESAS DEMORADAS
			Begin
				Set @PrepType=1	-- ordenes manuales o mixtas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where (PrnNum<>0 and PrnNum<>(Select Top 1 PrnNum-1 From [dbo].[Parameters]))
						or (PrnNum<>0 and PrnDate<convert(date,getdate()))
			End
		If @PrnNum=2	-- ORDENES IMPRESAS DEMORADAS PREPARADAS
			Begin
				Set @PrepType=1	-- ordenes manuales o mixtas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=1	-- preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where (PrnNum<>0 and PrnNum<>(Select Top 1 PrnNum-1 From [dbo].[Parameters]))
						or (PrnNum<>0 and PrnDate<convert(date,getdate()))
			End
		If @PrnNum=3	-- ORDENES IMPRESAS DEMORADAS SIN PREPARAR
			Begin
				Set @PrepType=1	-- ordenes manuales o mixtas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=2	-- no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where (PrnNum<>0 and PrnNum<>(Select Top 1 PrnNum-1 From [dbo].[Parameters]))
						or (PrnNum<>0 and PrnDate<convert(date,getdate()))
			End
		If @PrnNum=4	-- TODAS LAS ORDENES IMPRESAS
			Begin
				Set @PrepType=1	-- ordenes manuales o mixtas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
			End
		If @PrnNum=5	-- TODAS LAS ORDENES EN FACTURACION
			Begin
				Set @PrepType=0	-- ordenes manuales, automaticas o mixtas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
			End
		If @PrnNum=6	-- PROXIMAS ORDENES AUTOMATICAS
			Begin
				Set @PrepType=2	-- ordenes automaticas
				Set @Printed=2	-- ordenes sin imprimir
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where CustomerID In (Select CustomerID From [pla].[ufnGetWorkOrdersPri](@CarrierID,@InvTypeID,@ScheduleID,@PrepType,@PrnQty))
						and ScheduleID<>99	-- no muestra las retenidas
			End
		If @PrnNum=7	-- ORDENES AUTOMATICAS PENDIENTES
			Begin
				Set @PrepType=2	-- ordenes automaticas
				Set @Printed=1	-- ordenes impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
			End
		If @PrnNum=8	-- ORDENES RETENIDAS
			Begin
				Set @PrepType=0	-- ordenes manuales, automaticas o mixtas
				Set @Printed=0	-- ordenes impresas o no impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where ScheduleID=99 and PrnNum=0
			End
		If @PrnNum=9	-- TODAS LAS ORDENES SIN FACTURAR
			Begin
				Set @PrepType=0	-- ordenes manuales, automaticas o mixtas
				Set @Printed=0	-- ordenes impresas o no impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where ScheduleID<>99
			End
		If @PrnNum>9	-- ORDENES POR NUMERO DE IMPRESION
			Begin
				Set @PrepType=0	-- ordenes manuales, automaticas o mixtas
				Set @Printed=0	-- ordenes impresas o no impresas
				Set @Prepared=0	-- preparadas o no preparadas
				Select * From [pla].[ufnGetWorkOrdersQue](@CarrierID,@InvTypeID,@ScheduleID,@PrnQty,@PrepType,@Printed,@Prepared)
					Where PrnNum=@PrnNum
			End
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

