IF EXISTS (SELECT * FROM sys.indexes  WHERE name='IN_log.Packages_State' 
    AND object_id = OBJECT_ID('[log].[Packages]'))
	DROP INDEX [IN_log.Packages_State] ON [log].[Packages]
CREATE NONCLUSTERED INDEX [IN_log.Packages_State]
ON [log].[Packages] ([State])
INCLUDE ([CarrierID])
GO

