IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'Descriptors' AND TABLE_SCHEMA = 'dbo')
    DROP TABLE  [dbo].[Descriptors]
GO

CREATE TABLE [dbo].[Descriptors](
	[DescriptorID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Image] [varbynary](max) NULL,
 CONSTRAINT [PK_dbo_Descriptors] PRIMARY KEY CLUSTERED 
([DescriptorID] ASC)
	WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO