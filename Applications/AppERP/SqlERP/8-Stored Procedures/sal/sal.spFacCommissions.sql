IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacCommissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacCommissions]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacCommissions]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacCommissions]
GO

Create Procedure [sal].[uspGetCrudFacCommissions]
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(1000),@Sql varchar(4000)
		Set @Source='[sal].[FacCommissions]'
		Set @Columns='FacSalID,name,SPersonID,persale,perpaid,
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

Create Procedure [sal].[uspUpdCrudFacCommissions]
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
			Declare @EntityID int=(Select FacSalID
				From OpenXml (@iDoc,@XmlPath,2) With (FacSalID int))
			Select Top 1 @RetVal=y.FacSalID
				From OpenXml (@iDoc,@XmlPath,2) 
				With (SPersonID int,PerSale smallmoney,PerPaid smallmoney) x
				Left Outer Join [sal].[FacCommissions] y On x.SPersonID=y.SPersonID
					and x.PerSale=y.PerSale and x.PerPaid=y.PerPaid
			If @RetVal is null
				Begin
					If @EntityID>0 and (Select count(FacTypeID) From [sal].[FacTypes] Where FacSalID=@EntityID)=1
						Begin
							Update [sal].[FacCommissions]
								Set SPersonID=x.SPersonID,PerSale=x.PerSale,PerPaid=x.PerPaid,
									UpdUser=@UserLog,UpdDate=getdate()
								From [sal].[FacCommissions] y,
								(Select SPersonID,PerSale,PerPaid
									From OpenXml (@iDoc,@XmlPath,2) 
									With (SPersonID int,PerSale smallmoney,PerPaid smallmoney)) x
								Where y.FacSalID=@EntityID
							Set @RetVal=@EntityID
						End
					Else
						Begin
							Insert Into [sal].[FacCommissions]
								(SPersonID,PerSale,PerPaid,CreUser)
								Select SPersonID,PerSale,PerPaid,@UserLog
									From OpenXml (@iDoc,@XmlPath,2) 
									With (SPersonID int,PerSale smallmoney,PerPaid smallmoney)	
							Set @RetVal=(Select Scope_Identity())
						End
				End
			Else
				Begin
					If @RetVal<>@EntityID and (Select count(FacTypeID) From [sal].[FacTypes] Where FacSalID=@EntityID)=1
						Delete [sal].[FacCommissions] Where FacSalID=@EntityID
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
