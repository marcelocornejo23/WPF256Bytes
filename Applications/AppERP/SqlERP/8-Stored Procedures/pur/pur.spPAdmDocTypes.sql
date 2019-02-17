IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetRegsAdmDocTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdRegsAdmDocTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdRegsAdmDocTypes]
GO

Create Procedure [pur].[uspGetRegsAdmDocTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[pur].[vAdmDocTypes]'
		Set @Columns='admdocid,admdocname,supptypeid,supptypename,isrequired'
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

Create Procedure [pur].[uspUpdRegsAdmDocTypes]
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
			Delete From [pur].[AdmDocTypes]	
				Where Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2) Not In 
					(Select Right('00'+Convert(varchar(2),AdmDocID),2)+Right('00'+Convert(varchar(2),SuppTypeID),2)
						From OpenXml (@iDoc,@XmlPath,2) 
						With (AdmDocID tinyint,SuppTypeID int))
			Update [pur].[AdmDocTypes]
				Set IsRequired=x.IsRequired,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [pur].[AdmDocTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID tinyint,
						IsRequired bit) x
				Where a.AdmDocID=x.AdmDocID	and a.SuppTypeID=x.SuppTypeID
			Insert Into [pur].[AdmDocTypes]
				(AdmDocID,SuppTypeID,IsRequired)
				Select x.AdmDocID,x.SuppTypeID,x.IsRequired
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AdmDocID tinyint,SuppTypeID int,IsRequired bit) x
					Left Outer Join [pur].[AdmDocTypes] y On x.AdmDocID=y.AdmDocID
						and x.SuppTypeID=y.SuppTypeID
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

