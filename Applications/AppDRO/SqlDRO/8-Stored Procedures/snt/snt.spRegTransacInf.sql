Create Or Alter Procedure [snt].[uspUpdTransacInf]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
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
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)					
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Insert Into [snt].[TransacInf]
				(TransNum,Doc,DocID,SerialID,gtin,numero_serial,
					f_evento,h_evento,gln_origen,cuit_origen,
					gln_destino,cuit_destino,n_remito,n_factura,
					vencimiento,lote,id_evento,ErrMsg,CreDate,CreUser)
				Select InfTransNum,Doc,DocID,SerialID,gtin,numero_serial,
					f_evento,h_evento,gln_origen,cuit_origen,
					gln_destino,cuit_destino,n_remito,n_factura,
					vencimiento,lote,id_evento,InfErrMsg,getdate(),@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (InfTransNum bigint,Doc char(2),DocID int,
						SerialID int,gtin char(14),
						numero_serial char(20),f_evento char(10),
						h_evento char(5),gln_origen char(13),
						cuit_origen char(11),gln_destino char(13),
						cuit_destino char(11),n_remito char(20),
						n_factura char(20),vencimiento char(10),
						lote char(20),id_evento char(4),
						InfErrMsg varchar(8000))
			Exec sp_xml_removedocument @iDoc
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

Create Or Alter Procedure [snt].[uspUpdTransacLoc]
(
	@LocDate datetime,@LocUser varchar(20),
	@Doc char(2),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Set @Flag=1
		Begin Transaction
			Delete [snt].[TransacLoc] Where Doc=@Doc
				and CreDate=@LocDate and CreUser=@LocUser
			Update [dbo].[Parameters] 
				Set SNTUnLock=0,SNTShipments=0
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
Return @Flag
GO

Create Or Alter Procedure [snt].[uspGetPendInfIC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='IC'
		Declare @SNTUnlock bit
		Select Top 1 @SNTUnlock=SNTUnLock
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vReceivings] b On a.DocTypID=b.DocID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vReceivings] b On a.DocTypID=b.DocID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetPendInfRV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='RV'
		Declare @SNTUnlock bit,@SNTShipments bit
		Select Top 1 @SNTUnlock=SNTUnLock,@SNTShipments=SNTShipments
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vDispatchNotes] b On a.DocTypID=b.DocID
			Left Outer Join [sal].[WorkOrders] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vDispatchNotes] b On a.DocTypID=b.DocID
			Left Outer Join [sal].[WorkOrders] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Or Alter Procedure [snt].[uspGetPendInfFV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='FV'
		Declare @SNTUnlock bit,@SNTShipments bit
		Select Top 1 @SNTUnlock=SNTUnLock,@SNTShipments=SNTShipments
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vInvoices] b On a.DocTypID=b.DocID
			Left Outer Join [sal].[WorkOrders] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vInvoices] b On a.DocTypID=b.DocID
			Left Outer Join [sal].[WorkOrders] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetPendInfDC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='DC'
		Declare @SNTUnlock bit,@SNTShipments bit
		Select Top 1 @SNTUnlock=SNTUnLock,@SNTShipments=SNTShipments
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vPDevolutions] b On a.DocTypID=b.DocID
			Left Outer Join [pur].[WorkOrdersDev] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vPDevolutions] b On a.DocTypID=b.DocID
			Left Outer Join [pur].[WorkOrdersDev] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetPendInfDE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='DE'
		Declare @SNTUnlock bit,@SNTShipments bit
		Select Top 1 @SNTUnlock=SNTUnLock,@SNTShipments=SNTShipments
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vDestructions] b On a.DocTypID=b.DocID
			Left Outer Join [sto].[WorkOrdersDes] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vDestructions] b On a.DocTypID=b.DocID
			Left Outer Join [sto].[WorkOrdersDes] c On b.WorkID=c.WorkID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where (c.ShipID>0 or @SNTShipments=1)
				and z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetPendInfID]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='ID'
		Declare @SNTUnlock bit
		Select Top 1 @SNTUnlock=SNTUnLock
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vSDevolutions] b On a.DocTypID=b.DocID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where z.SerialID is null and b.DocID is not null
			Group By a.DocTyp,a.DocTypID,a.SerialID

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vSDevolutions] b On a.DocTypID=b.DocID
				and a.SerialID=b.SerialID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where z.SerialID is not null and b.DocID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [snt].[uspGetPendInfPE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Declare @CreDate datetime=getdate(),@Doc char(2)='PE'
		Declare @SNTUnlock bit
		Select Top 1 @SNTUnlock=SNTUnLock
			From [dbo].[Parameters]
		If @SNTUnlock=1
			Delete [snt].[TransacLoc] Where Doc=@Doc
		Insert Into [snt].[TransacLoc]
			(Doc,DocID,SerialID,CreDate,CreUser)
			Select a.DocTyp,a.DocTypID,a.SerialID,@CreDate,@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vLosses] b On a.DocTypID=b.DocID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
			Where z.SerialID is null

		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.AgentID,b.AgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName,
			LocDate=@CreDate,LocUser=@UserLog
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,@Doc) a
			Left Outer Join [snt].[vLosses] b On a.DocTypID=b.DocID
			Left Outer Join [snt].[TransacLoc] z On a.DocTyp=z.Doc
				and b.DocID=z.DocID and a.SerialID=z.SerialID
				and z.CreDate=@CreDate and z.CreUser=@UserLog
			Where z.SerialID is not null
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO


