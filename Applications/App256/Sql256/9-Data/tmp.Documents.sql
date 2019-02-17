CREATE TABLE [tmp].[Documents](
	FileID int IDENTITY(1,1) NOT NULL ,
	FileName varchar(255) NOT NULL,
	Document varbinary(max) NULL
CONSTRAINT PK_Documentos PRIMARY KEY (FileID)
)
GO

Create Procedure [tmp].[uspUpdDocuments]
(
	@FileName varchar(255),
	@Document varbinary(max),
	@RetVal int output
)
AS
	Insert Into [tmp].[Documents]	
		(FileName,Document) Values (@FileName,@Document)
	Set @RetVal=(Select Scope_Identity())
GO

Create Procedure [tmp].[uspGetDocuments]
(
	@FileID int
)
AS
	Select FileID,FileName,Document
		From [tmp].[Documents]	
		Where FileID=@FileID
GO

Select * From [tmp].[Documents]
