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