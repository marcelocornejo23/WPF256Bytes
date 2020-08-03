IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAccountManagement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAccountManagement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAccountManagement]
GO

Create Procedure [pur].[uspGetRegsAccountManagement] 
	(
		@SupplierID int,@State char(1),
		@DateIni char(8),@DateEnd char(8)
	)
As
Begin
	Select a.DocID,a.Doc,a.DocDate,a.DueDate,
		DueDays=datediff(day,a.DueDate,GetDate()),
		AmountDoc=case when substring(a.Doc,1,2) In ('FC','ND') then a.AmountDoc else a.AmountDoc*-1 end,
		AmountPay=case when substring(a.Doc,1,2) In ('FC','ND') then a.AmountPay else a.AmountPay*-1 end,
		AmountPan=case when substring(a.Doc,1,2) In ('FC','ND') then a.AmountPan else a.AmountPan*-1 end,
		State=case when c.State is null then a.State else c.State end,
		Note=isnull(c.Note,''),CreUser=isnull(c.CreUser,''),c.CreDate
		From [pur].[Accounts] a
		Left Outer Join [pur].[AccountManagementDocs] b On a.DocID=b.DocID
		Left Outer Join [pur].[AccountManagement] c On b.ManageID=c.ManageID
		Where a.SupplierID=@SupplierID 
			and (a.State=@State Or @State='')
			and a.DocDate>=@DateIni and a.DocDate<dateadd(dd,1,@DateEnd)
			and a.AmountDoc>a.AmountPay+a.AmountPan
		Order By a.DocDate,a.Doc,c.CreDate Desc
End
GO

Create Procedure [pur].[uspUpdRegsAccountManagement]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
		@XmlPathDocs varchar(100),@UserLog varchar(20)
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
			Insert Into [pur].[AccountManagement]
				(SupplierID,State,Note,CreUser)
				Select SupplierID,State,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2)
					With (SupplierID int,State char(1),Note varchar(250))
			Declare @ManageID int=(Select Scope_Identity())
			Insert Into [pur].[AccountManagementDocs]
				(ManageID,DocID)
				Select @ManageID,DocID
					From OpenXml (@iDoc,@XmlPathDocs,2) With (DocID int,Selected bit)
					Where Selected=1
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
