IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspUpdCrudFacAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspUpdCrudFacAccounting]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[pur].[uspGetCrudFacAccounting]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [pur].[uspGetCrudFacAccounting]
GO

Create Procedure [pur].[uspGetCrudFacAccounting]
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Set @Source='[pur].[vFacAccounting]'
		Set @Columns='facaccid,name,gciatypeid,gciatypename,
			accdeuid,accdeuname,accacrid,accacrname,
			upduser,upddate,creuser,credate' 
		Set @Sql='Select '+@Columns+' From '+@Source+' Where '+@Condition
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
GO

Create Procedure [pur].[uspUpdCrudFacAccounting]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal int output
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @Flag=1
		Begin Transaction
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Declare @EntityID int=(Select FacAccID
				From OpenXml (@iDoc,@XmlPath,2) With (FacAccID int))
			Select Top 1 @RetVal=y.FacAccID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (GciaTypeID int,AccDeuID char(7),AccAcrID char(7)) x
				Left Outer Join [pur].[FacAccounting] y On x.GciaTypeID=y.GciaTypeID
					and x.AccDeuID=y.AccDeuID and x.AccAcrID=y.AccAcrID
			If @RetVal is null
				Begin
					If @EntityID>0 
						and (Select count(FacTypeID) From [pur].[FacTypes] Where FacAccID=@EntityID)<2
						and (Select count(FacTypeID) From [pur].[FacTypesEnt] Where FacAccID=@EntityID)<2
						Begin
							Update [pur].[FacAccounting]
								Set GciaTypeID=x.GciaTypeID,
									AccDeuID=x.AccDeuID,AccAcrID=x.AccAcrID,
									UpdUser=@UserLog,UpdDate=getdate()
								From [pur].[FacAccounting] y,
								(Select GciaTypeID,AccDeuID,AccAcrID
									From OpenXml (@iDoc,@XmlPath,2) 
									With (GciaTypeID int,AccDeuID char(7),AccAcrID char(7))) x
								Where y.FacAccID=@EntityID
							Set @RetVal=@EntityID
						End
					Else
						Begin
							Insert Into [pur].[FacAccounting]
								(GciaTypeID,AccDeuID,AccAcrID,CreUser)
								Select GciaTypeID,AccDeuID,AccAcrID,@UserLog
									From OpenXml (@iDoc,@XmlPath,2) 
									With (GciaTypeID int,AccDeuID char(7),AccAcrID char(7))	
							Set @RetVal=(Select Scope_Identity())
						End
				End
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
