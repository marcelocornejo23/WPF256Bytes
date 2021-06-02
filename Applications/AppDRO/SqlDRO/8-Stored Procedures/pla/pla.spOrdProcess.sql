Create Or Alter Procedure [pla].[uspGetOrdersInvTypes]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.InvTypeID,InvTypeName=isnull(b.Name,''),
			QtyCol=sum(case when a.ColdType<>1 then 1 else 0 end),
			QtyNat=sum(case when a.ColdType=1 then 1 else 0 end)
		From [sal].[Orders] a
		Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Where a.StdID=''
			and a.InvDate>=@DateIni and a.InvDate<dateadd(dd,1,@DateEnd) 
		Group By a.InvTypeID,b.Name
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [pla].[uspGetOrdersCarriers]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CarrierID,CarrierName=isnull(b.Name,''),
			QtyCol=sum(case when a.ColdType<>1 then 1 else 0 end),
			QtyNat=sum(case when a.ColdType=1 then 1 else 0 end)
		From [sal].[Orders] a
		Left Outer Join [log].[Carriers] b On a.CarrierID=b.CarrierID
		Where a.StdID=''
			and a.InvDate>=@DateIni and a.InvDate<dateadd(dd,1,@DateEnd)  
		Group By a.CarrierID,b.Name
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create or Alter Procedure [pla].[uspOrdersProcess]
(
	@ProcType int,@DatePro date,
	@DateIni char(8),@DateEnd char(8),
	@XmlEntity nvarchar(max),
	@XmlPathInv varchar(50),@XmlPathCar varchar(50),
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)
	Begin Try
		Set @Flag=1
		Begin Transaction
			--CORRECION DE ERRORES
			Exec [sal].[uspOrdersEvalChk] @UserLog

			Declare @Global bit=1,@SisCauseID int=0,@DocID int
			--SELECCIONAR PEDIDOS
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @Keys KeyTable
			Insert @Keys 
				Select a.DocID
					From [sal].[Orders] a
					Left Outer Join OpenXml (@iDoc,@XmlPathInv,2) 
						With (InvTypeID int,ProCold bit,Process bit) b 
						On a.InvTypeID=b.InvTypeID
							and b.Process=1
							and case when b.ProCold=0 and a.ColdType>1 then 0 else 1 end=1
					Left Outer Join OpenXml (@iDoc,@XmlPathCar,2) 
						With (CarrierID int,ProCold bit,Process bit) c
						On a.CarrierID=c.CarrierID
							and c.Process=1
							and case when c.ProCold=0 and a.ColdType>1 then 0 else 1 end=1
					Where a.StdID=''
						and a.InvDate>=@DateIni and a.InvDate<dateadd(dd,1,@DateEnd) 
						and b.InvTypeID is not null
						and c.CarrierID is not null
						and case 
							when @ProcType=1 and a.Priority=1 then 1
							when @ProcType=1 and a.Priority<>1 then 0
							when @ProcType=4 and a.Priority=1 then 0
							when @ProcType=4 and a.Priority<>1 then 1
							when @ProcType=6 and a.Priority=1 then 0
							when @ProcType=6 and a.Priority<>1 then 1
							else 1 end=1
			Exec sp_xml_removedocument @iDoc

			--BLANQUEAR SISCAUSEID
			Update [sal].[Orders] Set SisCauseID=0
				Where DocID In (Select [Key] From @Keys)
					and SisCauseID>1

			--PROCESAR RESERVAS
			If @ProcType=0 or @ProcType=1 or @ProcType=2
				Begin
					Declare @ResNum int,@ResDate datetime=getdate(),@Reservado bit
					Select Top 1 @ResNum=200000000+ResNum From [dbo].[Parameters]
					Update [dbo].[Parameters] Set ResNum=ResNum+1
					Exec [sal].[uspOrdersEvalRes] @Keys,@Global,@UserLog,@SisCauseID output
					Declare C_ORDERS Cursor Static For
						Select a.DocID
							From [sal].[Orders] a
							Where a.DocID In (Select [Key] From @Keys)
								and a.SisCauseID=0
							Order By a.Priority,a.InvDate
					Open C_ORDERS
					Fetch Next From C_ORDERS Into @DocID
					While @@Fetch_Status<>-1
						Begin
							Exec [sal].[uspUpdOrdersRes] @DocID,@ResNum,@ResDate,@Global,
								@UserLog,@Reservado output,@SisCauseID output
							Fetch Next From C_ORDERS Into @DocID
						End
					Close C_ORDERS
					Deallocate C_ORDERS
				End

			--PROCESAR FACTURACION
			If @ProcType=0 or @ProcType=1 or @ProcType=3
				Begin
					Declare @ProDate datetime=getdate(),@ShipDate date=@DatePro,@WorkID int
					Exec [sal].[uspOrdersEvalPro] @Keys,@Global,@ShipDate,@UserLog,@SisCauseID output
					Declare C_ORDERS Cursor Static For
						Select a.DocID
							From [sal].[Orders] a
							Where a.DocID In (Select [Key] From @Keys)
								and a.SisCauseID=0
							Order By a.Priority,a.InvDate
					Open C_ORDERS
					Fetch Next From C_ORDERS Into @DocID
					While @@Fetch_Status<>-1
						Begin
							Exec [sal].[uspUpdOrdersPro] @DocID,@ProDate,@Global,
								@UserLog,@WorkID output,@SisCauseID output
							Fetch Next From C_ORDERS Into @DocID
						End
					Close C_ORDERS
					Deallocate C_ORDERS
				End

			--CANCELAR FACTURACION
			If @ProcType=4 or @ProcType=5
				Delete From [sal].[OrdersProcess]
					Where DocID In (Select [Key] From @Keys)

			--CANCELAR RESERVAS
			If @ProcType=6 or @ProcType=7
				Delete From [sal].[OrdersReserve]
					Where DocID In (Select [Key] From @Keys)


		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO


