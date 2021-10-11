IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DetourDocs' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[DetourDocs]
GO

CREATE TABLE [qms].[DetourDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[DetourID] [qms].[DetourID],
 CONSTRAINT [PK_qms.DetourDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [DetourID] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) 
) ON [PRIMARY]
GO