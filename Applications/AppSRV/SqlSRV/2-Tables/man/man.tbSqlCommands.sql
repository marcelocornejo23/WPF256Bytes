IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'SqlCommands' AND TABLE_SCHEMA = 'man')
    DROP TABLE  [man].[SqlCommands]
GO
CREATE TABLE [man].[SqlCommands]
(
	[TextCommand] [varchar](max) NOT NULL
) ON [PRIMARY]
GO