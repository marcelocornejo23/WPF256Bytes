Create Or Alter Procedure [snt].[uspGetRegsAdmDocTypes] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[snt].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,atypeid,atypename,isrequired'
		Set @Sql='Select '+@Columns+' From '+@Source
		Exec(@Sql)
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

Create or Alter Procedure [snt].[uspUpdRegsAdmDocTypes]
(
	@XmlPath varchar(100),@XmlCollection nvarchar(max),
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
			Delete From [snt].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),ATypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),ATypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,ATypeID int))
			Update [snt].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,ATypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.ATypeID=x.ATypeID
			Insert Into [snt].[AdmDocTypes]
				(AdmDocID,ATypeID,IsRequired)
				Select x.AdmDocID,x.ATypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,ATypeID int,IsRequired bit) x
					Left Outer Join [snt].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.ATypeID=y.ATypeID
					Where y.AdmDocID Is Null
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
