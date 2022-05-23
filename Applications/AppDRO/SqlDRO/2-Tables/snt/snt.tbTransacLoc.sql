IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'TransacLoc' AND TABLE_SCHEMA = 'snt')
    DROP TABLE  [snt].[TransacLoc]
GO

CREATE TABLE [snt].[TransacLoc](
	[Doc] [gen].[Doc] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[SerialID] [pro].[SerialID] NOT NULL,
	[CreDate] [datetime] NOT NULL,
	[CreUser] [varchar](20) NOT NULL,
 CONSTRAINT [PK_snt.TransacLoc] PRIMARY KEY CLUSTERED 
	([Doc] ASC, [DocID] ASC, [SerialID] ASC, [CreDate] ASC)
		WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
		ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
