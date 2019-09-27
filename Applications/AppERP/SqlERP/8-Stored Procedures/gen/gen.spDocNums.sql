IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspUpdRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspUpdRegsDocNums]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[gen].[uspGetRegsDocNums]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [gen].[uspGetRegsDocNums]
GO

Create Procedure [gen].[uspGetDocNums]
(
	@DocTyp char(2)
)
As
Begin
	Select a.DocTyp,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.Cai,a.CaiExp
		From [gen].[DocNums] a
		Where a.DocTyp=@DocTyp and a.Active=1
End	
GO

Create Procedure [gen].[uspGetRegsDocNums] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.DocTyp,a.DocLet,a.Doc,a.DocPto,a.DocNum,a.Cai,a.CaiExp,a.Active,
			Descrip=(Select Top 1 Name
				From [gen].[AppDocs] Where DocTyp=a.DocTyp)
			From [gen].[DocNums] a
		Set @Flag=@@Rowcount
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

Create Procedure [gen].[uspUpdRegsDocNums]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
		@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlCollection,2,len(@XmlCollection)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Delete From [gen].[DocNums]	
				Where DocTyp+DocLet+Doc+Right('00000'+Convert(varchar(5),DocPto),5) Not In 
				(Select DocTyp+DocLet+Doc+Right('00000'+Convert(varchar(5),DocPto),5)
				From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),Doc char(2),DocPto int))
			Update [gen].[DocNums]
				Set DocNum=x.DocNum,Active=x.Active,
					Cai=x.Cai,CaiExp=x.CaiExp,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [gen].[DocNums] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),Doc char(2),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
				Where a.DocTyp=x.DocTyp and a.DocLet=x.DocLet and a.Doc=x.Doc
					and a.DocPto=x.DocPto	
			Insert Into [gen].[DocNums]
				(DocTyp,DocLet,Doc,DocPto,DocNum,Active,Cai,CaiExp)
				Select x.DocTyp,x.DocLet,x.Doc,x.DocPto,x.DocNum,x.Active,x.Cai,x.CaiExp
					From OpenXml (@iDoc,@XmlPath,2) 
					With (DocTyp char(2),DocLet char(1),Doc char(2),DocPto int,DocNum int,
						Active bit,Cai char(14),CaiExp date) x
					Left Outer Join [gen].[DocNums] y On x.DocTyp=y.DocTyp
						and x.DocLet=y.DocLet and x.DocPto=y.DocPto
					Where y.DocNum Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
