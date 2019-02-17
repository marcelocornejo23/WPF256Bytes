IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetAccountsManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsAccountsManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsAccountsManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsAccountsManagers]
GO

Create Procedure [sal].[uspGetAccountsManagers]
As
Begin
	Select a.UserID,b.UserName,a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
End	
GO

Create Procedure [sal].[uspGetRegsAccountsManagers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
	Select a.UserID,b.UserName,a.Active
		From [sal].[AccountsManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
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

Create Procedure [sal].[uspUpdRegsAccountsManagers]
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
			Update [sal].[AccountsManagers]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[AccountsManagers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
				Where a.UserID=x.UserID
			Insert Into [sal].[AccountsManagers]
				(UserID,Active,UpdUser)
				Select x.UserID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
					Left Outer Join [sal].[AccountsManagers] y On x.UserID=y.UserID
					Where y.UserID Is Null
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

Create Procedure [sal].[uspGetBusinessAgentCust] 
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

Create Procedure [sal].[uspGetCrudBusinessAgentCust] 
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

Create Procedure [sal].[uspUpdCrudBusinessAgentCust]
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
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetBusinessAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudBusinessAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudBusinessAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudBusinessAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudBusinessAgents]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudBusinessAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudBusinessAgents]
GO

Create Procedure [sal].[uspGetBusinessAgents]
As
Begin
	Select a.BAgentID,a.Name,a.active,
		a.BAgentTypeID,BAgentTypeName=isnull(c.Name,'')
		From [sal].[BusinessAgents] a
		Left Outer Join [sal].[BusinessAgentTypes] c On a.BAgentTypeID=c.BAgentTypeID
		Where a.Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudBusinessAgents]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[BusinessAgents]
				(Name,Active,BAgentTypeID,Note,CreUser)
				Select Name,Active,BAgentTypeID,Note,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(40),Active bit,BAgentTypeID int,Note varchar(250))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudBusinessAgents]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[BusinessAgents]
				Set Name=x.Name,Active=x.Active,
					BAgentTypeID=x.BAgentTypeID,
					Note=x.Note,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[BusinessAgents] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BAgentID int,Name char(40),
						Active bit,BAgentTypeID int,
						Note varchar(250)) x
				Where a.BAgentID=x.BAgentID	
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

Create Procedure [sal].[uspDelCrudBusinessAgents] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[BusinessAgents]
			Where BAgentID In (Select BAgentID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BAgentID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudBusinessAgents] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[BusinessAgents] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[BusinessAgent]
			Where BAgentID In (Select BAgentID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BAgentID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudBusinessAgents] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vBusinessAgents]'
		Set @Columns='BAgentID,name,active,enabled,bagenttypeid,bagenttypename,
			note,upduser,upddate,creuser,credate' 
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetBusinessAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudBusinessAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudBusinessAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudBusinessAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudBusinessAgentTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudBusinessAgentTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudBusinessAgentTypes]
GO

Create Procedure [sal].[uspGetBusinessAgentTypes]
As
Begin
	Select BAgentTypeID,Name
		From [sal].[BusinessAgentTypes]
End	
GO

Create Procedure [sal].[uspAddCrudBusinessAgentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[BusinessAgentTypes]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50))
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudBusinessAgentTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[BusinessAgentTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[BusinessAgentTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (BAgentTypeID int,Name varchar(50)) x
				Where a.BAgentTypeID=x.BAgentTypeID	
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

Create Procedure [sal].[uspDelCrudBusinessAgentTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[BusinessAgentTypes]
			Where BAgentTypeID In (Select BAgentTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (BAgentTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudBusinessAgentTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[BusinessAgentTypes]'
		Set @Columns='BAgentTypeID,name,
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudCustomers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudCustomers]
GO

Create Procedure [sal].[uspGetCustomers]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetCustomers '',0,'marcelo'
--Exec sal.uspGetCustomers 'L',0,'marcelo'
--Exec sal.uspGetCustomers '111',0,'marcelo'
--Exec sal.uspGetCustomers '30999003156',0,'marcelo'
--Exec sal.uspGetCustomers '9992134100002',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select a.CustomerID,a.Name,b.provinceid,
				cityname=b.name,a.active,a.phone,a.cuit,a.gln
				From [sal].[Customers] a
				Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
				Where (@SearchText='' 
					OR Substring(a.Name,1,len(@SearchText))=@SearchText)
					and a.Enabled=1
		Else
			Begin
				If Len(@SearchText)<6
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit,a.gln
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where Convert(int,@SearchText)=a.CustomerID
							and a.Enabled=1
				Else
					Select a.CustomerID,a.Name,b.provinceid,
						cityname=b.name,a.active,a.phone,a.cuit,a.gln
						From [sal].[Customers] a
						Left Outer Join [gen].[Cities] b On a.CityID=b.CityID
						Where (((Len(@SearchText)=11 and a.Cuit=@SearchText))
							or ((Len(@SearchText)=13 and a.Gln=@SearchText)))
							and a.Enabled=1
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO


Create Procedure [sal].[uspAddCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathBusinessAgents varchar(100),
	@UserLog varchar(20),@RetVal Varchar(100) output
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
			Insert Into [sal].[Customers]
				(Name,Active,AdmDoc,CustTypeID,
					PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,InvProd,
					NoteInv,NoteDoc,NoteDel,ATypeID,Gln,GlnActive,InvTypeID,
					SPersonID,SManagerID,AManagerID,PListID,PanelGroupID,
					FinPrice,DocTypeID,RemCopies,InvCopies,CreUser)
				Select Name,Active,AdmDoc,CustTypeID,
					PayTypeID,DaysExp,DaysFin,
					TaxName,Cuit,IvaID,GciaTypeID,GciaInsc,
					IngBTypeID,IngBInsc,AccDeuID,AccAcrID,AddressStreet,
					AddressNumber,AddressFloor,AddressNote,CityID,
					PostalCode,Email,Phone,Fax,Contact,Schedule,Note,
					Discount1,Discount2,DiscFinc,
					VacationsDateIni,VacationsDateEnd,
					LimCredCtr,LimCredInv,LimCredVal,LimCredDay,InvProd,
					NoteInv,NoteDoc,NoteDel,ATypeID,Gln,GlnActive,InvTypeID,
					SPersonID,SManagerID,AManagerID,PListID,PanelGroupID,
					FinPrice,DocTypeID,RemCopies,InvCopies,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),
						AddressNumber varchar(10),DaysExp int,DaysFin int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),PanelGroupID int,
						Phone varchar(200),Fax varchar(200),InvProd bit,
						Contact varchar(200),Schedule varchar(200),
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						NoteInv varchar(250),NoteDoc varchar(250),NoteDel varchar(250),
						ATypeID int,Gln char(13),GlnActive bit,InvTypeID tinyint,
						SPersonID int,SManagerID int,AManagerID int,PListID tinyint,
						FinPrice bit,DocTypeID tinyint,RemCopies tinyint,InvCopies tinyint)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudLogAgentCust] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudBusinessAgentCust] @XmlPathBusinessAgents,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspUpdCrudCustomers]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
	@XmlPathAdmDocs varchar(100),@XmlPathFacTypes varchar(100),
	@XmlPathPercepcionesIB varchar(100),@XmlPathTaxes varchar(100),
	@XmlPathLogAgents varchar(100),@XmlPathBusinessAgents varchar(100),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[Customers]
				Set Name=x.Name,Active=x.Active,AdmDoc=x.AdmDoc,
					CustTypeID=x.CustTypeID,PayTypeID=x.PayTypeID,
					TaxName=x.TaxName,Cuit=x.Cuit,DaysExp=x.DaysExp,
					IvaID=x.IvaID,GciaTypeID=x.GciaTypeID,
					GciaInsc=x.GciaInsc,IngBTypeID=x.IngBTypeID,
					IngBInsc=x.IngBInsc,AccDeuID=x.AccDeuID,
					AccAcrID=x.AccAcrID,DiscFinc=x.DiscFinc,
					AddressStreet=x.AddressStreet,DaysFin=x.DaysFin,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,InvProd=x.InvProd,
					CityID=x.CityID,PostalCode=x.PostalCode,
					Phone=x.Phone,Fax=x.Fax,Contact=x.Contact,
					Schedule=x.Schedule,Note=x.Note,
					Discount1=x.Discount1,Discount2=x.Discount2,
					VacationsDateIni=x.VacationsDateIni,
					VacationsDateEnd=x.VacationsDateEnd,
					LimCredCtr=x.LimCredInv,LimCredInv=x.LimCredInv,
					LimCredVal=x.LimCredVal,LimCredDay=x.LimCredDay,
					NoteInv=x.NoteInv,NoteDoc=x.NoteDoc,NoteDel=x.NoteDel,
					ATypeID=x.ATypeID,Gln=x.Gln,GlnActive=x.GlnActive,
					InvTypeID=x.InvTypeID,SPersonID=x.SPersonID,
					SManagerID=x.SManagerID,AManagerID=x.AManagerID,
					PListID=x.PListID,FinPrice=x.FinPrice,
					PanelGroupID=x.PanelGroupID,
					DocTypeID=x.DocTypeID,RemCopies=x.RemCopies,
					InvCopies=x.InvCopies,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Customers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CustomerID int,Name varchar(50),Active bit,AdmDoc bit,
						CustTypeID tinyint,PayTypeID tinyint,
						TaxName varchar(50),Cuit char(11),IvaID tinyint,
						GciaTypeID tinyint,GciaInsc char(10),
						IngBTypeID tinyint,IngBInsc char(10),
						AccDeuID char(7),AccAcrID char(7),
						AddressStreet varchar(80),DaysFin int,
						AddressNumber varchar(10),DaysExp int,
						AddressFloor tinyint,Note varchar(250),
						AddressNote varchar(200),CityID int,
						PostalCode char(8),Email varchar(200),
						Phone varchar(200),Fax varchar(200),PanelGroupID int,
						Contact varchar(200),Schedule varchar(200),InvProd bit,
						Discount1 decimal,Discount2 decimal,DiscFinc decimal,
						VacationsDateIni date,VacationsDateEnd date,
						LimCredCtr bit,LimCredInv money,LimCredVal money,LimCredDay int,
						NoteInv varchar(250),NoteDoc varchar(250),NoteDel varchar(250),
						ATypeID int,Gln char(13),GlnActive bit,InvTypeID tinyint,
						SPersonID int,SManagerID int,AManagerID int,PListID tinyint,
						FinPrice bit,DocTypeID tinyint,RemCopies tinyint,InvCopies tinyint) x
				Where a.CustomerID=x.CustomerID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select CustomerID 
				From OpenXml (@iDoc,@XmlPath,2) With (CustomerID int))
			Exec sp_xml_removedocument @iDoc
			Exec [sal].[uspUpdCrudAdmDocCust] @XmlPathAdmDocs,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudFacTypeCust] @XmlPathFacTypes,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudPercepcionesIBCust] @XmlPathPercepcionesIB,@XmlEntity,@EntityID,@UserLog
			Exec [acc].[uspUpdCrudTaxesCust] @XmlPathTaxes,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudLogAgentCust] @XmlPathLogAgents,@XmlEntity,@EntityID,@UserLog
			Exec [sal].[uspUpdCrudBusinessAgentCust] @XmlPathBusinessAgents,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [sal].[uspDelCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudCustomers] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Customers] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Customers]
			Where CustomerID In (Select CustomerID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CustomerID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudCustomers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(700),@Sql varchar(1000)
		Set @Source='[sal].[vCustomers]'
		Set @Columns='CustomerID,name,active,enabled,admdoc,CustTypeID,paytypeid,daysexp,
			daysfin,taxname,cuit,ivaid,gciatypeid,gciainsc,ingbtypeid,ingbinsc,
			accdeuid,accacrid,addressstreet,addressnumber,addressfloor,addressnote,
			postalcode,cityid,cityname,citypostalcode,provinceid,provincename,email,
			phone,fax,contact,schedule,note,upduser,upddate,creuser,credate,
			accdeuname,accacrname,discount1,discount2,discfinc,
			vacations,vacationsdateini,vacationsdateend,
			limcredctr,limcredinv,limcredval,limcredday,invprod,panelgroupid,
			noteinv,notedoc,notedel,atypeid,gln,glnactive,InvTypeID,spersonid,
			smanagerid,amanagerid,PListID,FinPrice,doctypeid,remcopies,invcopies' 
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspRepCustomers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspRepCustomers]
GO
Create Procedure [sal].[uspRepCustomers]
(
	@Filter int,
	@InvTypeID tinyint,@CustGroupID tinyint,
	@SPersonID int,@SManagerID int,
	@AManagerID int,@PListID int,
	@CustTypeID tinyint,@ATypeID tinyint,
	@PayTypeID tinyint,
	@ProvinceID char(2),@CityID int,
	@IvaID int,@IngBTypeID tinyint,
	@GciaTypeID tinyint,
	@UserLog varchar(20)
)
As
Begin
	Begin Try
		Select a.CustomerID,a.Name,a.Active,a.AdmDoc,a.TaxName,
			a.AddressStreet,a.AddressNumber,a.AddressNumber,a.AddressFloor,a.AddressNote,
			a.Email,a.Phone,a.Fax,a.Contact,a.Schedule,a.Note,a.PostalCode,
			a.Discount1,a.Discount2,a.DiscFinc,
			a.VacationsDateIni,a.VacationsDateEnd,
			a.LimCredCtr,a.LimCredInv,a.LimCredVal,a.LimCredDay,a.NoteInv,
			a.CustTypeID,CustTypeName=isnull(b.Name,'SIN ASIGNAR'),a.PostalCode,
			a.PayTypeID,PayTypeName=isnull(c.Name,'SIN ASIGNAR'),a.DaysExp,a.DaysFin,a.CityID,
			CityName=isnull(d.Name,'SIN ASIGNAR'),CityPostalCode=isnull(d.PostalCode,''),
			ProvinceID=isnull(d.ProvinceID,''),ProvinceName=isnull(d.ProvinceName,'SIN ASIGNAR'),
			a.IvaID,IvaName=isnull(e.Name,'SIN ASIGNAR'),a.Cuit,
			a.IngBInsc,a.IngBTypeID,IngBTypeName=isnull(f.Name,'SIN ASIGNAR'),
			a.GciaInsc,a.GciaTypeID,GciaTypeName=isnull(g.Name,'SIN ASIGNAR'),
			a.FinPrice,a.PListID,PListName=isnull(v.Name,'SIN ASIGNAR'),
			a.SPersonID,SPersonName=isnull(w.Name,'SIN ASIGNAR'),
			a.SManagerID,SManagerName=isnull(x.Name,'SIN ASIGNAR'),
			a.AManagerID,AManagerName=isnull(y.Name,'SIN ASIGNAR'),
			a.Gln,a.GlnActive,a.ATypeID,ATypeName=isnull(z.Name,'SIN ASIGNAR')
			From [sal].[Customers] a
			Left Outer Join [sal].[CustomerTypes] b On a.CustTypeID=b.CustTypeID
			Left Outer Join [acc].[PaymentTypes] c On a.PayTypeID=c.PayTypeID
			Left Outer Join [gen].[vCities] d On a.CityID=d.CityID
			Left Outer Join [acc].[Iva] e On a.IvaID=e.IvaID
			Left Outer Join [acc].[IngBrutosTypes] f On a.IngBTypeID=f.IngBTypeID
			Left Outer Join [acc].[InscGciasTypes] g On a.GciaTypeID=g.GciaTypeID
			Left Outer Join [sal].[PriceList] v On a.PListID=v.PListID
			Left Outer Join [sal].[vSalesPersons] w On a.SPersonID=w.SPersonID
			Left Outer Join [sal].[vSalesManagers] x On a.SManagerID=x.SManagerID
			Left Outer Join [sal].[vAccountsManagers] y On a.AManagerID=y.AManagerID
			Left Outer Join [snt].[AgentTypes] z On a.ATypeID=z.ATypeID
			Where case when @Filter=0 and a.Active=1 then 1
				when @Filter=1 and a.Active=0 then 1
				when @Filter=2 then 1 else 0 end=1
				and (@InvTypeID=0 or a.CustomerID In 
					(Select CustomerID From [sal].[vInvTypeCust] Where InvTypeID=@InvTypeID))
				and (@SPersonID=0 or @SPersonID=a.SPersonID or (@SPersonID=100 and f.Name Is Null))
				and (@SManagerID=0 or @SManagerID=a.SManagerID or (@SManagerID=100 and f.Name Is Null))
				and (@AManagerID=0 or @AManagerID=a.AManagerID or (@AManagerID=100 and f.Name Is Null))
				and (@CustTypeID=0 or @CustTypeID=a.CustTypeID or (@CustTypeID=100 and b.Name Is Null))
				and (@ATypeID=0 or @ATypeID=a.ATypeID or (@ATypeID=100 and z.Name Is Null))
				and (@PayTypeID=0 or @PayTypeID=a.PayTypeID or (@PayTypeID=100 and c.Name Is Null))
				and (@CityID=0 or @CityID=a.CityID or (@CityID=100000 and d.Name Is Null))
				and (@ProvinceID='' or @ProvinceID=d.ProvinceID or (@ProvinceID='ZZ' and d.Name Is Null))
				and (@IvaID=0 or @IvaID=a.IvaID or (@IvaID=100 and f.Name Is Null))
				and (@IngBTypeID=0 or @IngBTypeID=a.IngBTypeID or (@IngBTypeID=100 and f.Name Is Null))
				and (@GciaTypeID=0 or @GciaTypeID=a.GciaTypeID or (@GciaTypeID=100 and g.Name Is Null))
				and a.Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudDevOrderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudDevOrderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudDevOrderTypes]
GO

Create Procedure [sal].[uspGetDevOrderTypes]
As
Begin
	Select DOrdTypeID,Name,Active
		From [sal].[DevOrderTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudDevOrderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[DevOrderTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudDevOrderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[DevOrderTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[DevOrderTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DOrdTypeID int,Name char(30),
					Active bit,InvTypeID tinyint) x
				Where a.DOrdTypeID=x.DOrdTypeID	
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

Create Procedure [sal].[uspDelCrudDevOrderTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[DevOrderTypes]
			Where DOrdTypeID In (Select DOrdTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DOrdTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudDevOrderTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[DevOrderTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[DevOrderTypes]
			Where DOrdTypeID In (Select DOrdTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DOrdTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudDevOrderTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[DevOrderTypes]'
		Set @Columns='DOrdTypeID,name,active,enabled,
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudFacTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudFacTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetFacTypeCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetFacTypeCust]
GO

Create Procedure [sal].[uspGetFacTypes]
As
Begin
	Select FacTypeID,Name,InvTypeID,Active,AccAcrID
		From [sal].[FacTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspGetFacTypeCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.FacTypeID,a.Name,
			    a.InvTypeID,InvTypeName=isnull(b.Name,''),
				AccAcrID='',AccAcrName='',a.Active,IsDefault=0,OrdNum=0,
				DatDefault=0,DocTypeID=0,StockID=1,CustInvID=0,CustPayID=0,
				NoteInv='',NoteDoc='',RemCopies=2,InvCopies=2,RemCopDif=0,
				InvCopDif=0,TemplateID=0,PayTypeID=1,Discount1=0,Discount2=0,
				DaysExp=0,DaysFin=0,DiscFinc=0,FinPrice=0,PListID=0,
				LimCredCtr=1,SignDispatchNotes=0,a.PurTypeID,
				FixPrice=0,DecPrice=2,DruPrice=0,UtiPrice=0,UniPrice=0,
				EnabledPBase=0,EnabledDisc1=0,EnabledDisc2=1,EnabledPrice=0,
				EnabledPCost=0,EnabledPUtil=1
				From [sal].[FacTypes] a
				Left Outer Join [sal].[InvTypes] b On a.InvTypeID=b.InvTypeID
		Else
			Select a.CustomerID,a.FacTypeID,Name=isnull(b.Name,''),
				b.InvTypeID,InvTypeName=isnull(c.Name,''),
				AccAcrID=case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end,
				AccAcrName=isnull(d.Name,''),
				Active=case when a.Active=0 or b.Active=0 then 0 else 1 end,
				a.IsDefault,a.OrdNum,
				b.DatDefault,b.DocTypeID,b.StockID,b.CustInvID,b.CustPayID,
				b.NoteInv,b.NoteDoc,b.RemCopies,b.InvCopies,b.RemCopDif,
				b.InvCopDif,b.TemplateID,b.PayTypeID,b.Discount1,b.Discount2,
				b.DaysExp,b.DaysFin,b.DaysFin,b.DiscFinc,b.FinPrice,b.PListID,
				b.LimCredCtr,b.SignDispatchNotes,b.PurTypeID,
				b.FixPrice,b.DecPrice,b.DruPrice,b.UtiPrice,b.UniPrice,
				b.EnabledPBase,b.EnabledDisc1,b.EnabledDisc2,b.EnabledPrice,
				b.EnabledPCost,b.EnabledPUtil
				From [sal].[FacTypeCust] a
				Left Outer Join [sal].[FacTypes] b On a.FacTypeID=b.FacTypeID
				Left Outer Join [sal].[InvTypes] c On b.InvTypeID=c.InvTypeID
				Left Outer Join [acc].[Accounts] d 
					On case when a.AccAcrID='' then b.AccAcrID else a.AccAcrID end=d.AccountID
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

Create Procedure [sal].[uspAddCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[FacTypes]
				(Name,Active,InvTypeID,AccAcrID,DatDefault,CustInvID,CustPayID,DocTypeID,
					StockID,NoteInv,NoteDoc,RemCopies,InvCopies,RemCopDif,InvCopDif,
					TemplateID,PayTypeID,DaysExp,Discount1,Discount2,DaysFin,DiscFinc,
					FinPrice,PListID,LimCredCtr,SignDispatchNotes,PurTypeID,
					FixPrice,DecPrice,DruPrice,UtiPrice,UniPrice,EnabledPBase,
					EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,
					EnabledPUtil,CreUser)
				Select Name,Active,InvTypeID,AccAcrID,DatDefault,CustInvID,CustPayID,DocTypeID,
					StockID,NoteInv,NoteDoc,RemCopies,InvCopies,RemCopDif,InvCopDif,
					TemplateID,PayTypeID,DaysExp,Discount1,Discount2,DaysFin,DiscFinc,
					FinPrice,PListID,LimCredCtr,SignDispatchNotes,PurTypeID,
					FixPrice,DecPrice,DruPrice,UtiPrice,UniPrice,EnabledPBase,
					EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,
					EnabledPUtil,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,InvTypeID tinyint,AccAcrID char(7),DatDefault bit,
						CustInvID int,CustPayID int,DocTypeID tinyint,StockID tinyint,
						NoteInv varchar(250),NoteDoc varchar(250),RemCopies tinyint,
						InvCopies tinyint,RemCopDif tinyint,InvCopDif tinyint,
						TemplateID tinyint,PayTypeID tinyint,DaysExp int,
						Discount1 smallmoney,Discount2 smallmoney,DaysFin int,
						DiscFinc smallmoney,FinPrice bit,PListID tinyint,
						LimCredCtr bit,SignDispatchNotes bit,PurTypeID int,
						FixPrice tinyint,DecPrice tinyint,DruPrice bit,UtiPrice bit,
						UniPrice bit,EnabledPBase bit,EnabledDisc1 bit,
						EnabledDisc2 bit,EnabledPrice bit,EnabledPCost bit,
						EnabledPUtil bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudFacTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[FacTypes]
				Set Name=x.Name,Active=x.Active,InvTypeID=x.InvTypeID,AccAcrID=x.AccAcrID,
					DatDefault=x.DatDefault,CustInvID=x.CustInvID,CustPayID=x.CustPayID,
					DocTypeID=x.DocTypeID,StockID=x.StockID,NoteInv=x.NoteInv,
					NoteDoc=x.NoteDoc,RemCopies=x.RemCopies,InvCopies=x.InvCopies,
					RemCopDif=x.RemCopDif,InvCopDif=x.InvCopDif,TemplateID=x.TemplateID,
					PayTypeID=x.PayTypeID,DaysExp=x.DaysExp,Discount1=x.Discount1,
					DaysFin=x.DaysFin,DiscFinc=x.DiscFinc,FinPrice=x.FinPrice,
					PListID=x.PListID,LimCredCtr=x.LimCredCtr,
					SignDispatchNotes=x.SignDispatchNotes,PurTypeID=x.PurTypeID,
					FixPrice=x.FixPrice,DecPrice=x.DecPrice,DruPrice=x.DruPrice,
					UniPrice=x.UniPrice,UtiPrice=x.UtiPrice,EnabledPBase=x.EnabledPBase,
					EnabledDisc1=x.EnabledDisc1,EnabledDisc2=x.EnabledDisc2,
					EnabledPrice=x.EnabledPrice,EnabledPCost=x.EnabledPCost,
					EnabledPUtil=x.EnabledPUtil,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[FacTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (FacTypeID int,Name char(30),
					Active bit,InvTypeID tinyint,AccAcrID char(7),DatDefault bit,
					CustInvID int,CustPayID int,DocTypeID tinyint,StockID tinyint,
					NoteInv varchar(250),NoteDoc varchar(250),RemCopies tinyint,
					InvCopies tinyint,RemCopDif tinyint,InvCopDif tinyint,
					TemplateID tinyint,PayTypeID tinyint,DaysExp int,
					Discount1 smallmoney,Discount2 smallmoney,DaysFin int,
					DiscFinc smallmoney,FinPrice bit,PListID tinyint,
					LimCredCtr bit,SignDispatchNotes bit,PurTypeID int,
					FixPrice tinyint,DecPrice tinyint,DruPrice bit,UtiPrice bit,
					UniPrice bit,EnabledPBase bit,EnabledDisc1 bit,
					EnabledDisc2 bit,EnabledPrice bit,EnabledPCost bit,
					EnabledPUtil bit) x
				Where a.FacTypeID=x.FacTypeID	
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

Create Procedure [sal].[uspDelCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudFacTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[FacTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[FacTypes]
			Where FacTypeID In (Select FacTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (FacTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudFacTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[FacTypes]'
		Set @Columns='FacTypeID,name,active,enabled,InvTypeID,accacrid,DatDefault,DocTypeID,
			StockID,CustInvID,CustPayID,NoteInv,NoteDoc,RemCopies,InvCopies,
			RemCopDif,InvCopDif,TemplateID,PayTypeID,DaysExp,Discount1,
			Discount2,DaysFin,DiscFinc,FinPrice,PListID,LimCredCtr,SignDispatchNotes,
			FixPrice,DecPrice,PurTypeID,DruPrice,UniPrice,UtiPrice,EnabledPBase,
			EnabledDisc1,EnabledDisc2,EnabledPrice,EnabledPCost,EnabledPUtil,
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
Return @Flag
GO


IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetLogAgentCust]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetLogAgentCust]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetLogAgents]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetLogAgents]
GO

Create Procedure [sal].[uspGetLogAgents]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--Exec sal.uspGetLogAgents '',0,'marcelo'
--Exec sal.uspGetLogAgents 'L',0,'marcelo'
--Exec sal.uspGetLogAgents '111',0,'marcelo'
--Exec sal.uspGetLogAgents '30999058392',0,'marcelo'
--Exec sal.uspGetLogAgents '9991078300011',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
				Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
				Address,AddressNote,
				PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
				From [sal].[vLogAgents]
				Where @SearchText='' 
					OR Substring(LogAgentName,1,len(@SearchText))=@SearchText
		Else
			Begin
				If Len(@SearchText)<6
					Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [sal].[vLogAgents]
						Where Convert(int,@SearchText)=LogAgentID
				Else
					Select LogAgentID,LogAgentName,CityID,CityName,ProvinceID,
						Gln,GlnActive,Cuit,ATypeID,ATypeName,Active,
						Address,AddressNote,
						PostalCode=case when PostalCode='' then CityPostalCode else PostalCode end
						From [sal].[vLogAgents]
						Where ((Len(@SearchText)=11 and Cuit=@SearchText))
							or ((Len(@SearchText)=13 and Gln=@SearchText))
			End
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch

End	
GO

Create Procedure [sal].[uspGetLogAgentCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		If @EntityID=0
			Select CustomerID=0,a.LogAgentID,a.LogAgentName,a.Gln,
				a.ATypeID,a.ATypeName,a.GlnActive,
				a.Active,OrdNum=0,a.Address,
				CityID=isnull(a.CityID,0),
				PostalCode=isnull(a.PostalCode,''),
				CityName=isnull(a.CityName,''),
				ProvinceID=isnull(a.ProvinceID,''),
				ProvinceName=isnull(a.ProvinceName,''),
				CityPostalCode=isnull(a.CityPostalCode,''),a.Vacations
				From [sal].[vLogAgents] a
		Else
			Select a.CustomerID,a.LogAgentID,
				LogAgentName=isnull(b.LogAgentName,''),
				b.Gln,b.ATypeID,b.ATypeName,b.GlnActive,
				a.Active,a.OrdNum,
				Address=isnull(b.Address,''),
				CityID=isnull(b.CityID,0),
				PostalCode=isnull(b.PostalCode,''),
				CityName=isnull(b.CityName,''),
				ProvinceID=isnull(b.ProvinceID,''),
				ProvinceName=isnull(b.ProvinceName,''),
				CityPostalCode=isnull(b.CityPostalCode,''),b.Vacations
				From [sal].[LogAgentCust] a
				Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Procedure [sal].[uspGetCrudLogAgentCust] 
	(
		@EntityID int,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select a.CustomerID,a.LogAgentID,LogAgentName=isnull(b.LogAgentName,''),
			City=case when b.cityname is null then '' 
				else b.ProvinceID+' '+rtrim(b.CityName) end,
			Gln=isnull(b.Gln,''),a.Active,a.OrdNum
			From [sal].[LogAgentCust] a
			Left Outer Join [sal].[vLogAgents] b On a.LogAgentID=b.LogAgentID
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

Create Procedure [sal].[uspUpdCrudLogAgentCust]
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
			Delete From [sal].[LogAgentCust]
				Where CustomerID=@EntityID and LogAgentID Not in
					(Select LogAgentID
						From OpenXml (@iDoc,@XmlPath,2) 
						With (LogAgentID int)) 
			Update [sal].[LogAgentCust]
				Set Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=getdate()
				From [sal].[LogAgentCust] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LogAgentID int,Active bit,OrdNum tinyint) x
				Where a.CustomerID=@EntityID and a.LogAgentID=x.LogAgentID
			Insert Into [sal].[LogAgentCust]
				(CustomerID,LogAgentID,Active,OrdNum,UpdUser)
				Select @EntityID,x.LogAgentID,x.Active,x.OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (EntityID int,LogAgentID int,Active bit,
						OrdNum tinyint) x
					Left Outer Join [sal].[LogAgentCust] y On 
						@EntityID=y.CustomerID and x.LogAgentID=y.LogAgentID
					Where y.CustomerID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudPanelGroups]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudPanelGroups]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudPanelGroups]
GO

Create Procedure [sal].[uspGetPanelGroups]
As
Begin
	Select PanelGroupID,Name,Active
		From [sal].[PanelGroups]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudPanelGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[PanelGroups]
				(Name,Active,OrdNum,CreUser)
				Select Name,Active,OrdNum,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,OrdNum tinyint)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudPanelGroups]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[PanelGroups]
				Set Name=x.Name,Active=x.Active,OrdNum=x.OrdNum,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[PanelGroups] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PanelGroupID int,Name varchar(50),
						Active bit,OrdNum tinyint) x
				Where a.PanelGroupID=x.PanelGroupID	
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

Create Procedure [sal].[uspDelCrudPanelGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudPanelGroups] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[PanelGroups] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[PanelGroups]
			Where PanelGroupID In (Select PanelGroupID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PanelGroupID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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


Create Procedure [sal].[uspGetCrudPanelGroups] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[PanelGroups]'
		Set @Columns='PanelGroupID,name,active,enabled,ordnum,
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudPriceList]
GO

Create Procedure [sal].[uspGetPriceList]
As
Begin
	Select PListID,Name,Active
		From [sal].[PriceList]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[PriceList]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudPriceList]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[PriceList]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[PriceList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListID int,Name char(30),Active bit) x
				Where a.PListID=x.PListID	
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

Create Procedure [sal].[uspDelCrudPriceList] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[PriceList]
			Where PListID In (Select PListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudPriceList] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[PriceList] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[PriceList]
			Where PListID In (Select PListID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (PListID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudPriceList] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[PriceList]'
		Set @Columns='PListID,name,active,enabled,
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetSalesManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetSalesManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsSalesManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsSalesManagers]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsSalesManagers]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsSalesManagers]
GO

Create Procedure [sal].[uspGetSalesManagers]
As
Begin
	Select a.UserID,b.UserName,a.Active
		From [sal].[SalesManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
End	
GO

Create Procedure [sal].[uspGetRegsSalesManagers] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
	Select a.UserID,b.UserName,a.Active
		From [sal].[SalesManagers] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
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

Create Procedure [sal].[uspUpdRegsSalesManagers]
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
			Update [sal].[SalesManagers]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[SalesManagers] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
				Where a.UserID=x.UserID
			Insert Into [sal].[SalesManagers]
				(UserID,Active,UpdUser)
				Select x.UserID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
					Left Outer Join [sal].[SalesManagers] y On x.UserID=y.UserID
					Where y.UserID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetSalesPersons]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetSalesPersons]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetRegsSalesPersons]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetRegsSalesPersons]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdRegsSalesPersons]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdRegsSalesPersons]
GO


Create Procedure [sal].[uspGetSalesPersons]
As
Begin
	Select a.UserID,b.UserName,a.Active
		From [sal].[SalesPersons] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
End	
GO

Create Procedure [sal].[uspGetRegsSalesPersons] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
	Select a.UserID,b.UserName,a.Active
		From [sal].[SalesPersons] a
		Left Outer Join [dbo].[Users] b On a.UserID=b.UserID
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

Create Procedure [sal].[uspUpdRegsSalesPersons]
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
			Update [sal].[SalesPersons]
				Set Active=x.Active,UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[SalesPersons] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
				Where a.UserID=x.UserID
			Insert Into [sal].[SalesPersons]
				(UserID,Active,UpdUser)
				Select x.UserID,x.Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (UserID int,Active bit) x
					Left Outer Join [sal].[SalesPersons] y On x.UserID=y.UserID
					Where y.UserID Is Null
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

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudTemplates]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudTemplates]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudTemplates]
GO

Create Procedure [sal].[uspGetTemplates]
As
Begin
	Select TemplateID,Name,Active
		From [sal].[Templates]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[Templates]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudTemplates]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[Templates]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[Templates] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TemplateID int,Name char(30),Active bit) x
				Where a.TemplateID=x.TemplateID	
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

Create Procedure [sal].[uspDelCrudTemplates] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudTemplates] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[Templates] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[Templates]
			Where TemplateID In (Select TemplateID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TemplateID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudTemplates] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[Templates]'
		Set @Columns='TemplateID,name,active,enabled,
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
Return @Flag
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetTenderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspAddCrudTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspAddCrudTenderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspUpdCrudTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspUpdCrudTenderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspDelCrudTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspDelCrudTenderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspActCrudTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspActCrudTenderTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetCrudTenderTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetCrudTenderTypes]
GO

Create Procedure [sal].[uspGetTenderTypes]
As
Begin
	Select TenderTypeID,Name,Active
		From [sal].[TenderTypes]
		Where Enabled=1
End	
GO

Create Procedure [sal].[uspAddCrudTenderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20),
		@RetVal Varchar(100) output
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
			Insert Into [sal].[TenderTypes]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit)
			Set @RetVal=Convert(varchar(100),(Select Scope_Identity()))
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

Create Procedure [sal].[uspUpdCrudTenderTypes]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),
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
			Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
			Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
			Update [sal].[TenderTypes]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[TenderTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TenderTypeID int,Name char(30),Active bit) x
				Where a.TenderTypeID=x.TenderTypeID	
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

Create Procedure [sal].[uspDelCrudTenderTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Delete From [sal].[TenderTypes]
			Where TenderTypeID In (Select TenderTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TenderTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspActCrudTenderTypes] 
	(
		@XmlPath varchar(50),@XmlEntity nvarchar(max),
		@Active bit,@Enabled bit,@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Declare @iDoc int,@XmlDoc varchar(max)	
	Begin Try
		Set @XmlDoc=substring(@XmlEntity,2,len(@XmlEntity)-1)
		Exec sp_xml_preparedocument @iDoc Output,@XmlDoc
		Update [sal].[TenderTypes] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[TenderTypes]
			Where TenderTypeID In (Select TenderTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TenderTypeID int))
		Set @Flag=@@Rowcount
		Exec sp_xml_removedocument @iDoc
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

Create Procedure [sal].[uspGetCrudTenderTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[TenderTypes]'
		Set @Columns='TenderTypeID,name,active,enabled,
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
Return @Flag
GO

IF EXISTS(SELECT 1 from sys.views where name='vWorkOrdersPen' and type='v')
	DROP VIEW [sal].[vWorkOrdersPen]
GO

Create View [sal].[vWorkOrdersPen]
As
	Select a.WorkID,a.FacTypeID,FacTypeName=isnull(d.Name,''),
		d.NoteDoc,d.RemCopies,d.RemCopDif,d.InvCopies,d.InvCopDif,
		a.InvTypeID,InvTypeName=ISNULL(i.Name,''),d.StockID,d.DocTypeID,
		a.CustomerID,CustomerName=e.name,CusCityName=e.CityName,CusAddress=e.addressstreet,
			CusPostalCode=e.postalcode,CusCuit=e.cuit,CusIvaName=e.ivaname,
		a.LogAgentID,LogAgentName=f.name,LogCityName=f.CityName,LogAddress=f.addressstreet,
			LogPostalCode=f.postalcode,LogCuit=e.cuit,LogGln=e.Gln,
		a.Priority,a.ColdType,a.ShipTypeID,a.CarrierID,CarrierName=ISNULL(g.Name,''),
		a.Fragile,a.SignDispatchNotes,a.DeliveryPayment,a.NotDispatch,a.LargeVolume,
		a.PrepType,a.PreDate,a.PreUser,b.DocID,
		c.ProductID,QtyOrd=c.QtyRes,c.ExpDate,c.DecPrice,
		ProductName=h.Name,Detail=h.Detail,c.UnitPrice,c.Disc1,c.Disc2,
		CTempName=ISNULL(j.Name,''),h.CTempNote
	From [sal].[WorkOrders] a
	Left Outer Join [sal].[Orders] b On a.WorkID=b.WorkID and b.StdID=''
	Left Outer Join [sal].[OrdersDetail] c On b.DocID=c.DocID
	Left Outer Join [sal].[FacTypes] d On a.FacTypeID=d.FacTypeID
	Left Outer Join [sal].[vCustomers] e On a.CustomerID=e.Customerid
	Left Outer Join [sal].[vCustomers] f On a.LogAgentID=f.Customerid
	Left Outer Join [log].[Carriers] g On a.CarrierID=g.CarrierID
	Left Outer Join [pro].[Products] h On c.ProductID=h.ProductID
	Left Outer Join [sal].[InvTypes] i On a.InvTypeID=i.InvTypeID
	Left Outer Join [pro].[ConservationTemps] j On h.CTempID=j.CTempID
	Where a.UpdUser=''
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[sal].[uspGetWorkOrders]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [sal].[uspGetWorkOrders]
GO

Create Procedure [sal].[uspGetWorkOrders] 
	(
		@WorkID int,
		@InvTypeID int,@CustomerID int,
		@LogAgentID int,@CarrierID int,
		@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select Top 1 @LogAgentID=LogAgentID From [sal].[WorkOrders] 
			Where ((@WorkID=0 OR WorkID=@WorkID)
				and (@InvTypeID=0 Or InvTypeID=@InvTypeID)
				and (@CustomerID=0 Or CustomerID=@CustomerID)
				and (@LogAgentID=0 Or LogAgentID=@LogAgentID)
				and (@CarrierID=0 Or CarrierID=@CarrierID))
			and UpdUser='' Order By Priority,CreDate
		Select * From [sal].[vWorkOrdersPen]
			Where LogAgentID=@LogAgentID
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

--exec [sal].[uspGetWorkOrders] 0,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 44574,0,0,0,0,'marcelo'
--exec [sal].[uspGetWorkOrders] 0,0,1676,0,0,'marcelo'



