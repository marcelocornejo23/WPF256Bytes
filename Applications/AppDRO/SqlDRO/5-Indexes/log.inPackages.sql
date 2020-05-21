IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_log.Packages_StdID' 
    AND object_id = OBJECT_ID('[log].[Packages]'))
	DROP INDEX [IN_log.Packages_StdID] ON [log].[Packages]
CREATE NONCLUSTERED INDEX [IN_log.Packages_StdID]
ON [log].[Packages] ([StdID])
INCLUDE ([CarrierID])
GO

