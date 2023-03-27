IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocTypForms' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DocTypForms]
GO

CREATE TABLE [sal].[DocTypForms](
	[DocFormID] [tinyint] NOT NULL,
	[DocTyp] [gen].[DocTyp] NOT NULL ,
	[Name] [varchar](30) NOT NULL,
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.DocTypForms] PRIMARY KEY CLUSTERED 
([DocFormID] ASC, [DocTyp] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

IF EXISTS (select * from INFORMATION_SCHEMA.TABLES 
	WHERE TABLE_NAME = 'DocForms' AND TABLE_SCHEMA = 'sal')
    DROP TABLE  [sal].[DocForms]
GO

CREATE TABLE [sal].[DocForms](
	[DocFormID] [tinyint] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[Active] [dbo].[Active],
	[Enabled] [bit] NOT NULL default (1),
	[UpdUser] [dbo].[UpdUser],
	[UpdDate] [dbo].[UpdDate],
	[CreUser] [dbo].[CreUser],
	[CreDate] [dbo].[CreDate],
 CONSTRAINT [PK_pur.DocForms] PRIMARY KEY CLUSTERED 
([DocFormID] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, 
	ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO


--DECLARE @MAX INT
--SELECT @MAX=ISNULL(MAX(FacDocID),0) From [sal].[FacDocuments]
--DBCC CHECKIDENT ('[sal].[FacDocuments]', RESEED,@MAX)
--GO

--Update [sal].[FacDocuments] Set DocFormID=1 Where FacDocID=2
--Insert Into [sal].[FacDocuments]
--	(DocTypeID,NoteDoc,InvCopies,InvCopDif,RemCopies,RemCopDif,FinPrice,DocFormID)
--	Select DocTypeID,NoteDoc,InvCopies,InvCopDif,RemCopies,RemCopDif,FinPrice,DocFormID=2
--		From [sal].[FacDocuments] Where FacDocID=2
--	Union
--	Select DocTypeID,NoteDoc,InvCopies,InvCopDif,RemCopies,RemCopDif,FinPrice,DocFormID=3
--		From [sal].[FacDocuments] Where FacDocID=2
--	Union
--	Select DocTypeID,NoteDoc,InvCopies,InvCopDif,RemCopies,RemCopDif,FinPrice,DocFormID=4
--		From [sal].[FacDocuments] Where FacDocID=1
--GO
--Update [sal].[FacTypes] Set FacDocID=3 Where FacTypeID=6
--Update [sal].[FacTypes] Set FacDocID=4 Where FacTypeID=5
--Update [sal].[FacTypes] Set FacDocID=5 Where FacTypeID=4
--GO

--Select a.FacTypeID,a.Name,b.DocFormID,c.Name
--From [sal].[FacTypes] a
--Left Outer Join [sal].[FacDocuments] b On a.FacDocID=b.FacDocID
--Left Outer Join [sal].[DocForms] c On b.DocFormID=c.DocFormID
--GO

--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (1,'PR','rpDocPresupGen')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (2,'PR','rpDocPresupLic')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (3,'PR','rpDocPresupPub')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (4,'PR','rpDocPresupGen')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (1,'RV','rpDocRemitoGen')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (2,'RV','rpDocRemitoLic')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (3,'RV','rpDocRemitoPub')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (4,'RV','rpDocRemitoRec')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (1,'FV','rpDocFacturaGen')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (2,'FV','rpDocFacturaLic')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (3,'FV','rpDocFacturaPub')
--Insert Into [sal].[DocTypForms]
--	(DocFormID,DocTyp,Name) Values (4,'FV','rpDocFacturaRec')
--Select * From [sal].[DocTypForms]
--GO

