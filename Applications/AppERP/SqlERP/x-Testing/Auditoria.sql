 ALTER TABLE pur.Suppliers
   ADD   
    [ValidFrom] datetime2 (2) GENERATED ALWAYS AS ROW START default('19000101')
   ,[ValidTo] datetime2 (2) GENERATED ALWAYS AS ROW END default('99991231 23:59:59.9999999')
   ,PERIOD FOR SYSTEM_TIME (ValidFrom, ValidTo)    
GO   
ALTER TABLE pur.Suppliers
   SET (SYSTEM_VERSIONING = ON (HISTORY_TABLE = his.Suppliers))   
GO
