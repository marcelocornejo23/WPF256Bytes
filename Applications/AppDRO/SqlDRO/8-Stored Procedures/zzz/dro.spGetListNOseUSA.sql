IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDevolutions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDevolutions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetDevOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetDevOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetQuoteRequests]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetQuoteRequests]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetReceivings]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetReceivings]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetAdjustmentsNeg]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetAdjustmentsNeg]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetAdjustmentsPos]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetAdjustmentsPos]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDesOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDesOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetDestructions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetDestructions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetInventories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetInventories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetLosses]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetLosses]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetSerOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetSerOrders]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sto].[uspGetTransfers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sto].[uspGetTransfers]
GO

Create Procedure [pur].[uspGetDevolutions]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [pur].[vDocDevolutions]
End	
GO

Create Procedure [pur].[uspGetDevOrders]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [pur].[vDocDevOrders]
End	
GO

Create Procedure [pur].[uspGetOrders]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocOrders] a
End	
GO

Create Procedure [pur].[uspGetQuoteRequests]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,stdid,
		detour,complaint,ticket
		From [pur].[vDocQuoteRequests] a
End	
GO

Create Procedure [pur].[uspGetReceivings]
As
Begin
	Select docid,docdate,SupplierID,Suppliername,
		laboratoryname,provinceid,cityname,
		stdid,detour,complaint,ticket
		From [pur].[vDocReceivings] a
End	
GO

Create Procedure [sto].[uspGetAdjustmentsNeg]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocAdjustmentsNeg]
End	
GO

Create Procedure [sto].[uspGetAdjustmentsPos]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocAdjustmentsPos]
End	
GO

Create Procedure [sto].[uspGetDesOrders]
As
Begin
	Select docid,stockid,stockname,warehid,eventtypeid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocDesOrders]
End	
GO

Create Procedure [sto].[uspGetDestructions]
As
Begin
	Select docid,docdate,
		supplierid,suppliername,cityname,provinceid,
		stdid,detour,complaint,ticket
		From [sto].[vDocDestructions]
End	
GO

Create Procedure [sto].[uspGetInventories]
As
Begin
	Select docid,docdate,stockid,stockname,
		laboratoryid,laboratoryname,
		stdid,detour,complaint,ticket
		From [sto].[vDocInventories]
End	
GO

Create Procedure [sto].[uspGetLosses]
As
Begin
	Select docid,stockid,stockname,eventtypeid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocLosses]
End	
GO

Create Procedure [sto].[uspGetLosses]
As
Begin
	Select docid,stockid,stockname,eventtypeid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocLosses]
End	
GO

Create Procedure [sto].[uspGetSerOrders]
As
Begin
	Select docid,docdate,ing,ingid,
		productname,detail,batchname,vtodate,stdid
		From [sto].[vSerOrders]
End	
GO

Create Procedure [sto].[uspGetTransfers]
As
Begin
	Select docid,stockid,stockname,warehid,docdate,
		stdid,detour,complaint,ticket
		From [sto].[vDocTransfers]
End	
GO
