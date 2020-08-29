IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspUpdTransacInf]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspUpdTransacInf]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfIC]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfIC]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfRV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfRV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfFV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfFV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDC]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDC]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDV]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDV]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfDE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfDE]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[snt].[uspGetPendInfPE]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [snt].[uspGetPendInfPE]
GO

Create Procedure [snt].[uspGetPendInfIC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'IC') a
			Left Outer Join [snt].[vReceivings] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfRV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'RV') a
			Left Outer Join [snt].[vDispatchNotes] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfFV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'FV') a
			Left Outer Join [snt].[vInvoices] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDC]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DC') a
			Left Outer Join [snt].[vPDevolutions] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDV]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DV') a
			Left Outer Join [snt].[vSDevolutions] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfDE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'DE') a
			Left Outer Join [snt].[vDestructions] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspGetPendInfPE]
(
	@DateIni char(8),@DateEnd char(8),
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.DocTyp,b.DocID,a.ProductID,a.BatchID,a.SerialID,a.UpdDate,
			a.TraceCode,a.ProductName,a.Detail,a.Batch,a.VtoDate,a.Gtin,
			a.SerialNum,b.DocDate,b.RemLet,b.RemPto,b.RemNum,
			b.InvLet,b.InvPto,b.InvNum,
			b.EntityID,b.EntityName,b.LogAgentID,b.LogAgentName,
			b.Gln,b.Cuit,b.EventID,b.EventType,b.EventName
			From [snt].[ufnGetSNTInf](@DateIni,@DateEnd,'PE') a
			Left Outer Join [snt].[vLosses] b On a.DocTypID=b.DocID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Procedure [snt].[uspUpdTransacInf]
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

