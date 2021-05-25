IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sal.WorkOrders' 
    AND object_id = OBJECT_ID('[sal].[WorkOrders]'))
	DROP INDEX [IN_sal.WorkOrders] ON [sal].[WorkOrders]
CREATE NONCLUSTERED INDEX [IN_sal.WorkOrders]
ON [sal].[WorkOrders] ([UpdUser])
INCLUDE ([InvTypeID],[CustomerID],[AgentID],[CarrierID],[Priority],[CreDate])
GO

IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_sal.OrdersWork' 
    AND object_id = OBJECT_ID('[sal].[Orders]'))
	DROP INDEX [IN_sal.OrdesrWork] ON [sal].[Orders]
	CREATE NONCLUSTERED INDEX [IN_sal.OrdersWork]
	ON [sal].[Orders] ([StdID])
	INCLUDE ([StockID],[Fragile],[NotDispatch],[LargeVolumes],[WorkID])
GO

