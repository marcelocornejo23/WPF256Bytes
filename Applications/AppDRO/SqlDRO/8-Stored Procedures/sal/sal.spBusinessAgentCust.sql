IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudBusinessAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudBusinessAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudBusinessAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudBusinessAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetBusinessAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetBusinessAgentCust]
GO

Create Or Alter Procedure [sal].[uspGetBusinessAgentCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.BAgentID,a.Name,
				a.Active,BAgentTypeName=isnull(b.Name,''),
				PerSale=0,PerPaid=0,MinSale=0,
				FacTypeID=0,FacTypeName=''
				From [sal].[BusinessAgents] a
				Left Outer Join [sal].[BusinessAgentTypes] b On a.BAgentTypeID=b.BAgentTypeID
		Else
			Select a.CustomerID,a.BAgentID,Name=isnull(b.Name,''),
				a.Active,BAgentTypeName=isnull(c.Name,''),
				a.PerSale,a.PerPaid,a.MinSale,
				a.FacTypeID,FacTypeName=isnull(d.Name,'')
				From [sal].[BusinessAgentCust] a
				Left Outer Join [sal].[BusinessAgents] b On a.BAgentID=b.BAgentID
				Left Outer Join [sal].[BusinessAgentTypes] c On b.BAgentTypeID=c.BAgentTypeID
				Left Outer Join [sal].[FacTypes] d On a.FacTypeID=d.FacTypeID
				Where a.CustomerID=@EntityID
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

Create Or Alter Procedure [sal].[uspGetCrudBusinessAgentCust] 
(
		@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.BAgentID,BAgentName=isnull(b.Name,''),a.Active,
			BAgentTypeName=isnull(c.Name,''),a.PerSale,a.PerPaid,a.MinSale,
			a.FacTypeID,FacTypeName=isnull(d.Name,'')
			From [sal].[BusinessAgentCust] a
			Left Outer Join [sal].[BusinessAgents] b On a.BAgentID=b.BAgentID
			Left Outer Join [sal].[BusinessAgentTypes] c On b.BAgentTypeID=c.BAgentTypeID
			Left Outer Join [sal].[FacTypes] d On a.FacTypeID=d.FacTypeID
			Where a.CustomerID=@EntityID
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

Create Or Alter Procedure [sal].[uspUpdCrudBusinessAgentCust]
(
	@XmlPath varchar(50),@XmlCollection nvarchar(max),
	@EntityID int,@UserLog varchar(20)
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
			Delete From [sal].[BusinessAgentCust]
				Where CustomerID=@EntityID and BAgentID Not in
					(Select BAgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (BAgentID int)) 
			Update [sal].[BusinessAgentCust]
				Set Active=x.Active,PerSale=x.PerSale,
					PerPaid=x.PerPaid,MinSale=x.MinSale,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[BusinessAgentCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BAgentID int,Active bit,persale smallmoney,
						perpaid smallmoney,minsale money,FacTypeID int) x
				Where a.CustomerID=@EntityID and a.BAgentID=x.BAgentID
					and a.FacTypeID=x.FacTypeID
			Insert Into [sal].[BusinessAgentCust]
				(CustomerID,BAgentID,Active,PerSale,PerPaid,MinSale,FacTypeID,UpdUser)
				Select @EntityID,x.BAgentID,x.Active,
					x.PerSale,x.PerPaid,x.MinSale,x.FacTypeID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,BAgentID int,Active bit,FacTypeID int,
						persale smallmoney,perpaid smallmoney,minsale money) x
					Left Outer Join [sal].[BusinessAgentCust] y On 
						@EntityID=y.CustomerID and x.BAgentID=y.BAgentID
						and x.FacTypeID=y.FacTypeID
					Where y.CustomerID Is Null
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		If @idoc is not null Exec sp_xml_removedocument @idoc
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

