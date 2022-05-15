Create Table [erp].[Series]
(
	ItemID int not null,
	Active bit not null,
	Constraint [PK_erp.Series] Primary Key Clustered 
	(ItemID ASC)
)
GO

Create Table [erp].[Products]
(
	ERPProductID int not null,
	ProductID int not null
)
GO

Create Table [erp].[Facturas]
(
	DocTyp char(2) default('RV'),
	DocPto int not null,
	DocNum int not null,
	DocID int not null,
	DocDate datetime not null,
	Doc char(2) not null,
	SucNo int not null,
	DocNo int not null,
	CustomerID int not null,
	LogAgentID int not null,
	Constraint [PK_erp.Facturas] Primary Key Clustered 
	(DocPto ASC, DocNum ASC)
)
GO

Create Table [sal].[GLN]
(
	ERPLogAgentID int not null,
	LogAgentID int not null
)
GO
Create Table [pur].[GLN]
(
	ERPLogAgentID int not null,
	LogAgentID int not null
)
GO

Create Table [erp].[StdCauses]
(
	DocCauseID int not null,
	StdCauseID int not null,
	Constraint [PK_erp.StdCauses] Primary Key Clustered 
	(DocCauseID ASC, StdCauseID ASC)
)
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'FoxProducts' AND TABLE_SCHEMA = 'pro')
    DROP TABLE  [pro].[FoxProducts]
GO

CREATE TABLE [pro].[FoxProducts](
	[ProductID] [int] IDENTITY(1,1) NOT NULL,
	[FoxProductID] [int] NOT NULL,
 CONSTRAINT [PK_pro.FoxProducts] PRIMARY KEY CLUSTERED 
([ProductID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

DBCC CHECKIDENT ('[pro].[FoxProducts]', RESEED, 90001)
GO
