IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'ComplaintDocs' AND TABLE_SCHEMA = 'qms')
    DROP TABLE  [qms].[ComplaintDocs]
GO

CREATE TABLE [qms].[ComplaintDocs](
	[DocTyp] [gen].[DocTyp] NOT NULL,
	[DocID] [gen].[DocID] NOT NULL,
	[ComplaintID] [qms].[ComplaintID],
	[rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL,
 CONSTRAINT [PK_qms.ComplaintDocs] PRIMARY KEY CLUSTERED 
	([DocTyp] ASC, [DocID] ASC, [ComplaintID] ASC)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY],
CONSTRAINT [UQ_qms.ComplaintDocs] UNIQUE NONCLUSTERED 
	([rowguid] ASC)	
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [qms].[ComplaintDocs] ADD  CONSTRAINT [DF_ComplaintDocs_rowguid]  DEFAULT (newid()) FOR [rowguid]
GO