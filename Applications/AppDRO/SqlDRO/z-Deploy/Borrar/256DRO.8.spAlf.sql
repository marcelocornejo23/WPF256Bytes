IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetProductDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetProductDrugs]
GO

Create Procedure [alf].[uspGetProductDrugs]
	(
		@DrugID int,@UserLog varchar(20)
	)
As
Begin
	Begin Try
		Select a.DrugID,DrugName=isnull(b.Name,''),a.Power,
			a.MUnitID,MUnitName=ISNULL(c.Name,''),
			a.DosageID,DosageName=ISNULL(d.Name,''),
			a.AMethID,AMethName=isnull(e.Name,''),f.PDrugID
			From [pro].[Products] a
			Left Outer Join [alf].[Drugs] b On a.DrugID=b.DrugID
			Left Outer Join [alf].[UnitsOfMeasurement] c On a.MUnitID=c.MUnitID
			Left Outer Join [alf].[DosageForms] d On a.DosageID=d.DosageID
			Left Outer Join [alf].[AdministrationMethods] e On a.AMethID=e.AMethID
			Left Outer Join [alf].[ProductDrugs] f On a.DrugID=f.DrugID
				and a.Power=f.Power and a.MUnitID=f.MUnitID
				and a.DosageID=f.DosageID and a.AMethID=f.AMethID
			Where a.DrugID=@DrugID 
				and a.MUnitID>1 and a.DosageID<>0 and a.Enabled=1 
			Group By a.DrugID,a.Power,a.MUnitID,b.Name,a.DosageID,
				a.AMethID,c.Name,d.Name,e.Name,f.PDrugID
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [alf].[uspGetAdministrationMethods]
As
Begin
	Select AMethID,Name
		From [alf].[AdministrationMethods]
End	
GO

Create Procedure [alf].[uspAddCrudAdministrationMethods]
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
			Insert Into [alf].[AdministrationMethods]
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

Create Procedure [alf].[uspUpdCrudAdministrationMethods]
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
			Update [alf].[AdministrationMethods]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[AdministrationMethods] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AMethID int,Name varchar(50)) x
				Where a.AMethID=x.AMethID	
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

Create Procedure [alf].[uspDelCrudAdministrationMethods] 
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
		Delete From [alf].[AdministrationMethods]
			Where AMethID In (Select AMethID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (AMethID int))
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

Create Procedure [alf].[uspGetCrudAdministrationMethods] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[AdministrationMethods]'
		Set @Columns='AMethID,name,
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

Create Procedure [alf].[uspGetControlTypes]
As
Begin
	Select CTypeID,Name
		From [alf].[ControlTypes]
End	
GO

Create Procedure [alf].[uspAddCrudControlTypes]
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
			Insert Into [alf].[ControlTypes]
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

Create Procedure [alf].[uspUpdCrudControlTypes]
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
			Update [alf].[ControlTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[ControlTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (CTypeID int,Name varchar(50)) x
				Where a.CTypeID=x.CTypeID	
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

Create Procedure [alf].[uspDelCrudControlTypes] 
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
		Delete From [alf].[ControlTypes]
			Where CTypeID In (Select CTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (CTypeID int))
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

Create Procedure [alf].[uspGetCrudControlTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[ControlTypes]'
		Set @Columns='CTypeID,name,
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
Create Procedure [alf].[uspGetDosageForms]
As
Begin
	Select DosageID,Name,Singular,Active
		From [alf].[DosageForms]
		Where Enabled=1
End	
GO

Create Procedure [alf].[uspAddCrudDosageForms]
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
			Insert Into [alf].[DosageForms]
				(Name,Singular,Active,CreUser)
				Select Name,Singular,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Singular varchar(30),Active bit)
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

Create Procedure [alf].[uspUpdCrudDosageForms]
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
			Update [alf].[DosageForms]
				Set Name=x.Name,Singular=x.Singular,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[DosageForms] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DosageID int,Name varchar(50),
						Singular varchar(30),Active bit) x
				Where a.DosageID=x.DosageID	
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

Create Procedure [alf].[uspActCrudDosageForms] 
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
		Update [alf].[DosageForms] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [alf].[DosageForms]
			Where DosageID In (Select DosageID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DosageID int))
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

Create Procedure [alf].[uspDelCrudDosageForms] 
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
		Delete From [alf].[DosageForms]
			Where DosageID In (Select DosageID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DosageID int))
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

Create Procedure [alf].[uspGetCrudDosageForms] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[DosageForms]'
		Set @Columns='DosageID,name,singular,active,enabled,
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

Create Procedure [alf].[uspGetDrugs]
	(
		@SearchText varchar(100),@SearchByID bit,
		@UserLog varchar(20)
	)
As
--exec [alf].[uspGetDrugs] '8',1,'marcelo'
--exec [alf].[uspGetDrugs] 'CI',0,'marcelo'
Begin
	Begin Try
		Set @SearchByID=IsNumeric(@SearchText)
		If @SearchByID=0
			Select DrugID,Name,Active
				From [alf].[Drugs]
				Where (@SearchText='' 
					OR Substring(Name,1,len(@SearchText))=@SearchText)
					and Enabled=1
		Else
			Select DrugID,Name,Active
				From [alf].[Drugs]
				Where Convert(int,@SearchText)=DrugID
					and Enabled=1
	End Try
	Begin Catch
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
GO

Create Procedure [alf].[uspAddCrudDrugs]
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
			Insert Into [alf].[Drugs]
				(Name,Active,ITypeID,AnexoID,CreUser)
				Select Name,Active,ITypeID,AnexoID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,
					ITypeID tinyint,AnexoID tinyint)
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

Create Procedure [alf].[uspUpdCrudDrugs]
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
			Update [alf].[Drugs]
				Set Name=x.Name,Active=x.Active,
					ITypeID=x.ITypeID,AnexoID=x.AnexoID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[Drugs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (DrugID int,Active bit,Name varchar(50),
					ITypeID tinyint,AnexoID tinyint) x
				Where a.DrugID=x.DrugID	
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

Create Procedure [alf].[uspDelCrudDrugs] 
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
		Delete From [alf].[Drugs]
			Where DrugID In (Select DrugID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DrugID int))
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

Create Procedure [alf].[uspActCrudDrugs] 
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
		Update [alf].[Drugs] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [alf].[Drugs]
			Where DrugID In (Select DrugID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (DrugID int))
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

Create Procedure [alf].[uspGetCrudDrugs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[Drugs]'
		Set @Columns='DrugID,name,active,enabled,itypeid,anexoid,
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
	OBJECT_ID(N'[alf].[uspUpdCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudPriceList]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudPriceList]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspDelCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspDelCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspActCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspActCrudLaboratories]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudLaboratories]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudLaboratories]
GO

Create Procedure [alf].[uspGetCrudPriceList] 
	(
		@EntityID int
	)
As
Begin
	Select a.PListID,a.Name,a.Active,a.ProcFile,
		a.LaboratoryID,LTypeName=isnull(b.Name,'')
		From [pur].[PriceList] a
		Left Outer Join [pur].[ListTypes] b On a.LTypeID=b.LTypeID
		Where a.LaboratoryID=@EntityID
End
GO

Create Procedure [alf].[uspUpdCrudPriceList]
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
			Update [pur].[PriceList]
				Set Active=x.Active
				From [pur].[PriceList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListID int,Active bit) x
				Where a.LaboratoryID=@EntityID and a.PListID=x.PListID
			Set @Flag=@@Rowcount
			Exec sp_xml_removedocument @iDoc
		Commit Transaction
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


Create Procedure [alf].[uspGetLaboratories]
As
Begin
	Select LaboratoryID,Name,Active
		From [alf].[Laboratories]
		Where Enabled=1
End	
GO

Create Procedure [alf].[uspAddCrudLaboratories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),@XmlPathPriceList varchar(50),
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
			Insert Into [alf].[Laboratories]
				(Name,Active,SupplierID,SuppInvID,CreUser)
				Select Name,Active,SupplierID,SuppInvID,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit,
					SupplierID int,SuppInvID int)
			Declare @EntityID int=(Select Scope_Identity())
			Set @RetVal=Convert(varchar(100),@EntityID)
			Exec sp_xml_removedocument @iDoc
			Exec [alf].[uspUpdCrudPriceList] @XmlPathPriceList,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [alf].[uspUpdCrudLaboratories]
(
	@XmlPath varchar(50),@XmlEntity nvarchar(max),@XmlPathPriceList varchar(50),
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
			Update [alf].[Laboratories]
				Set Name=x.Name,Active=x.Active,
					SupplierID=x.SupplierID,SuppInvID=x.SuppInvID,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[Laboratories] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,Active bit,Name varchar(50),
					SupplierID int,SuppInvID int) x
				Where a.LaboratoryID=x.LaboratoryID	
			Set @Flag=@@Rowcount
			Declare @EntityID int=(Select LaboratoryID 
				From OpenXml (@iDoc,@XmlPath,2) With (LaboratoryID int))
			Exec sp_xml_removedocument @iDoc
			Exec [alf].[uspUpdCrudPriceList] @XmlPathPriceList,@XmlEntity,@EntityID,@UserLog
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

Create Procedure [alf].[uspDelCrudLaboratories] 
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
		Delete From [alf].[Laboratories]
			Where LaboratoryID In (Select LaboratoryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LaboratoryID int))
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

Create Procedure [alf].[uspActCrudLaboratories] 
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
		Update [alf].[Laboratories]
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [alf].[Laboratories]
			Where LaboratoryID In (Select LaboratoryID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (LaboratoryID int))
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

Create Procedure [alf].[uspGetCrudLaboratories] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[Laboratories]'
		Set @Columns='LaboratoryID,name,active,enabled,supplierid,suppinvid,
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
	OBJECT_ID(N'[alf].[uspGetMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddCrudMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddCrudMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdCrudMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspDelCrudMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspDelCrudMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspActCrudMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspActCrudMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudMultiDrugs]
GO

Create Procedure [alf].[uspGetMultiDrugs]
As
Begin
	Select MDrugID,Name,Active
		From [alf].[MultiDrugs]
		Where Enabled=1
End	
GO

Create Procedure [alf].[uspAddCrudMultiDrugs]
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
			Insert Into [alf].[MultiDrugs]
				(Name,Active,CreUser)
				Select Name,Active,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(50),Active bit)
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

Create Procedure [alf].[uspUpdCrudMultiDrugs]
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
			Update [alf].[MultiDrugs]
				Set Name=x.Name,Active=x.Active,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[MultiDrugs] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MDrugID int,Active bit,Name varchar(50)) x
				Where a.MDrugID=x.MDrugID	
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

Create Procedure [alf].[uspDelCrudMultiDrugs] 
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
		Delete From [alf].[MultiDrugs]
			Where MDrugID In (Select MDrugID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (MDrugID int))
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

Create Procedure [alf].[uspActCrudMultiDrugs] 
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
		Update [alf].[MultiDrugs] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [alf].[MultiDrugs]
			Where MDrugID In (Select MDrugID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (MDrugID int))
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

Create Procedure [alf].[uspGetCrudMultiDrugs] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[MultiDrugs]'
		Set @Columns='MDrugID,name,active,enabled,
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

Create Procedure [alf].[uspGetSaleTypes]
As
Begin
	Select STypeID,Name
		From [alf].[SaleTypes]
End	
GO

Create Procedure [alf].[uspAddCrudSaleTypes]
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
			Insert Into [alf].[SaleTypes]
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

Create Procedure [alf].[uspUpdCrudSaleTypes]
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
			Update [alf].[SaleTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[SaleTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (STypeID int,Name varchar(50)) x
				Where a.STypeID=x.STypeID	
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

Create Procedure [alf].[uspDelCrudSaleTypes] 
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
		Delete From [alf].[SaleTypes]
			Where STypeID In (Select STypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (STypeID int))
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

Create Procedure [alf].[uspGetCrudSaleTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[SaleTypes]'
		Set @Columns='STypeID,name,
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

Create Procedure [alf].[uspGetSizeTypes]
As
Begin
	Select ZTypeID,Name
		From [alf].[SizeTypes]
End	
GO

Create Procedure [alf].[uspAddCrudSizeTypes]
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
			Insert Into [alf].[SizeTypes]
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

Create Procedure [alf].[uspUpdCrudSizeTypes]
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
			Update [alf].[SizeTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[SizeTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (ZTypeID int,Name varchar(50)) x
				Where a.ZTypeID=x.ZTypeID	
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

Create Procedure [alf].[uspDelCrudSizeTypes] 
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
		Delete From [alf].[SizeTypes]
			Where ZTypeID In (Select ZTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (ZTypeID int))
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

Create Procedure [alf].[uspGetCrudSizeTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[SizeTypes]'
		Set @Columns='ZTypeID,name,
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

Create Procedure [alf].[uspGetTherapeuticClass]
As
Begin
	Select TClassID,Name
		From [alf].[TherapeuticClass]
End	
GO

Create Procedure [alf].[uspAddCrudTherapeuticClass]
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
			Insert Into [alf].[TherapeuticClass]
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

Create Procedure [alf].[uspUpdCrudTherapeuticClass]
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
			Update [alf].[TherapeuticClass]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[TherapeuticClass] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (TClassID int,Name varchar(50)) x
				Where a.TClassID=x.TClassID	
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

Create Procedure [alf].[uspDelCrudTherapeuticClass] 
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
		Delete From [alf].[TherapeuticClass]
			Where TClassID In (Select TClassID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (TClassID int))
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

Create Procedure [alf].[uspGetCrudTherapeuticClass] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[TherapeuticClass]'
		Set @Columns='TClassID,name,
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
	OBJECT_ID(N'[alf].[uspGetUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddCrudUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddCrudUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdCrudUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdCrudUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspDelCrudUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspDelCrudUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspActCrudUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspActCrudUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspGetCrudUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspGetCrudUnitsOfMeasurement]
GO

Create Procedure [alf].[uspGetUnitsOfMeasurement]
As
Begin
	Select MunitID,Name
		From [alf].[UnitsOfMeasurement]
End	
GO

Create Procedure [alf].[uspAddCrudUnitsOfMeasurement]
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
			Insert Into [alf].[UnitsOfMeasurement]
				(Name,CreUser)
				Select Name,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name varchar(30))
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

Create Procedure [alf].[uspUpdCrudUnitsOfMeasurement]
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
			Update [alf].[UnitsOfMeasurement]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[UnitsOfMeasurement] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (MunitID int,Name varchar(30)) x
				Where a.MunitID=x.MunitID	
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

Create Procedure [alf].[uspDelCrudUnitsOfMeasurement] 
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
		Delete From [alf].[UnitsOfMeasurement]
			Where MunitID In (Select MunitID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (MunitID int))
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

Create Procedure [alf].[uspGetCrudUnitsOfMeasurement] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[UnitsOfMeasurement]'
		Set @Columns='MunitID,name,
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

Create Procedure [alf].[uspGetUnitTypes]
As
Begin
	Select UTypeID,Name
		From [alf].[UnitTypes]
End	
GO

Create Procedure [alf].[uspAddCrudUnitTypes]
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
			Insert Into [alf].[UnitTypes]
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

Create Procedure [alf].[uspUpdCrudUnitTypes]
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
			Update [alf].[UnitTypes]
				Set Name=x.Name,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [alf].[UnitTypes] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (UTypeID int,Name varchar(50)) x
				Where a.UTypeID=x.UTypeID	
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

Create Procedure [alf].[uspDelCrudUnitTypes] 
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
		Delete From [alf].[UnitTypes]
			Where UTypeID In (Select UTypeID From 
				OpenXml (@iDoc,@XmlPath,2) 
				With (UTypeID int))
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

Create Procedure [alf].[uspGetCrudUnitTypes] 
	(
		@Condition varchar(200),@UserLog varchar(20)
	)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[alf].[UnitTypes]'
		Set @Columns='UTypeID,name,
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
	OBJECT_ID(N'[alf].[uspAddProcTherapeuticClass]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcTherapeuticClass]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcDosageForms]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcDosageForms]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcMultiDrugs]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcSizeTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcSizeTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcUnitTypes]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcUnitTypes]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcUnitsOfMeasurement]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcUnitsOfMeasurement]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcAdministrationMethods]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcAdministrationMethods]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdProcBarCode]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdProcBarCode]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdProcGtin]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdProcGtin]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspUpdProcManextra]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspUpdProcManextra]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcManualDat]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcManualDat]
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = 
	OBJECT_ID(N'[alf].[uspAddProcProdMultiDrugs]') AND type in (N'P', N'PC'))
	DROP PROCEDURE [alf].[uspAddProcProdMultiDrugs]
GO

Create Procedure [alf].[uspAddProcTherapeuticClass]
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
			Set Identity_Insert [alf].[TherapeuticClass] On
			Insert Into [alf].[TherapeuticClass]
				(TClassID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[TherapeuticClass] b On a.Code=b.TClassID
					Where b.TClassID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[TherapeuticClass] Off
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

Create Procedure [alf].[uspAddProcDosageForms]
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
			Set Identity_Insert [alf].[DosageForms] On
			Insert Into [alf].[DosageForms]
				(DosageID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[DosageForms] b On a.Code=b.DosageID
					Where b.DosageID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[DosageForms] Off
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

Create Procedure [alf].[uspAddProcDrugs]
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
			Set Identity_Insert [alf].[Drugs] On
			Insert Into [alf].[Drugs]
				(DrugID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[Drugs] b On a.Code=b.DrugID
					Where b.DrugID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[Drugs] Off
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

Create Procedure [alf].[uspAddProcMultiDrugs]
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
			Set Identity_Insert [alf].[MultiDrugs] On
			Insert Into [alf].[MultiDrugs]
				(MDrugID,Name,Active,CreUser)
				Select Code,Description,1,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[MultiDrugs] b On a.Code=b.MDrugID
					Where b.MDrugID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[MultiDrugs] Off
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

Create Procedure [alf].[uspAddProcSizeTypes]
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
			Set Identity_Insert [alf].[SizeTypes] On
			Insert Into [alf].[SizeTypes]
				(ZTypeID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[SizeTypes] b On a.Code=b.ZTypeID
					Where b.ZTypeID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[SizeTypes] Off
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

Create Procedure [alf].[uspAddProcUnitTypes]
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
			Set Identity_Insert [alf].[UnitTypes] On
			Insert Into [alf].[UnitTypes]
				(UTypeID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[UnitTypes] b On a.Code=b.UTypeID
					Where b.UTypeID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[UnitTypes] Off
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

Create Procedure [alf].[uspAddProcUnitsOfMeasurement]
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
			Set Identity_Insert [alf].[UnitsOfMeasurement] On
			Insert Into [alf].[UnitsOfMeasurement]
				(MUnitID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[UnitsOfMeasurement] b On a.Code=b.MUnitID
					Where b.MUnitID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[UnitsOfMeasurement] Off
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

Create Procedure [alf].[uspAddProcAdministrationMethods]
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
			Set Identity_Insert [alf].[AdministrationMethods] On
			Insert Into [alf].[AdministrationMethods]
				(AMethID,Name,CreUser)
				Select Code,Description,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Code int,Description varchar(50))	a
					Left Outer Join [alf].[AdministrationMethods] b On a.Code=b.AMethID
					Where b.AMethID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [alf].[AdministrationMethods] Off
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

Create Procedure [alf].[uspUpdProcBarCode]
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
			Update [pro].[Products]
				Set BarCode=b.BarCode,AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select AlfaBetaID,BarCode
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,BarCode char(13))) b
				Where a.AlfaBetaID=b.AlfaBetaID
					and rtrim(a.BarCode)=''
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

Create Procedure [alf].[uspUpdProcGtin]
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
			Update [pro].[Products]
				Set Gtin=b.Gtin,AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select AlfaBetaID,Gtin
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Gtin char(14))) b
				Where a.AlfaBetaID=b.AlfaBetaID
					and rtrim(a.Gtin)=''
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

Create Procedure [alf].[uspUpdProcManextra]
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
			Update [pro].[Products]
				Set ZTypeID=case when a.ZTypeID=0 then b.ZTypeID else a.ZTypeID end,
					TClassID=case when a.TClassID=0 then b.TClassID else a.TClassID end,
					DrugID=case when a.DrugID=0 then b.DrugID else a.DrugID end,
					DosageID=case when a.DosageID=0 then b.DosageID else a.DosageID end,
					Power=case when rtrim(a.Power)='' then b.Power else a.Power end,
					MUnitID=case when a.MUnitID=0 then b.MUnitID else a.MUnitID end,
					UTypeID=case when a.UTypeID=0 then b.UTypeID else a.UTypeID end,
					AMethID=case when a.AMethID=0 then b.AMethID else a.AMethID end,
					AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select AlfaBetaID,ZTypeID,TClassID,DrugID,
					DosageID,Power,MUnitID,UTypeID,AMethID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,ZTypeID int,TClassID int,
						DrugID int,DosageID int,Power char(16),
						MUnitID int,UTypeID int,AMethID int)) b
				Where a.AlfaBetaID=b.AlfaBetaID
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

Create Procedure [alf].[uspAddProcProdMultiDrugs]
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
			Insert Into [alf].[ProdMultiDrugs]
				(AlfaBetaID,MDrugID,Power,MUnitID)
				Select a.AlfaBetaID,a.MDrugID,a.Power,a.MUnitID
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,MDrugID int,Power char(16),MUnitID int) a
					Left Outer Join [alf].[ProdMultiDrugs] b 
						On a.AlfaBetaID=b.AlfaBetaID and a.MDrugID=b.MDrugID
					Where b.MDrugID is null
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

Create Procedure [alf].[uspAddProcManualDat]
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
			Update [pro].[Products]
				Set Troquel=case when RTRIM(a.Troquel)='' then b.Troquel else b.Troquel end,
					BarCode=case when RTRIM(a.BarCode)='' then b.BarCode else a.BarCode end,
					CTypeID=case when a.CTypeID=0 then b.CTypeID else a.CTypeID end,
					STypeID=case when a.STypeID=0 then b.STypeID else a.STypeID end,
					ZTypeID=case when a.ZTypeID=0 then b.ZTypeID else a.ZTypeID end,
					PPrice=case when a.PPriceDate<b.PPriceDate then b.PPrice else a.PPrice end,
					PPriceDate=case when a.PPriceDate<b.PPriceDate then b.PPriceDate else a.PPriceDate end,
					Imported=b.Imported,AlfUser=@UserLog,AlfDate=GETDATE()
				From [pro].[Products] a,
				(Select AlfaBetaID,Troquel,Name,Detail,
					PPrice,PPriceDate,CTypeID,
					Imported,STypeID,
					IvaTasaID=case when IvaFcia=0 then 1 
						when Imported=1 then 3 else 2 end,
					LaboratoryID,Discontinued,BarCode,
					Units,ZTypeID,
					CTempID=case when Cold=0 then 1 else 2 end
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Troquel char(7),
						Name char(44),Detail char(24),
						PPrice money,PPriceDate datetime,
						CTypeID int,Imported bit,STypeID int,
						IvaFcia bit,LaboratoryID int,Discontinued bit,
						BarCode char(13),Units int,ZTypeID int,Cold bit)) b
				Where a.AlfaBetaID=b.AlfaBetaID			
				
			Set Identity_Insert [alf].[Laboratories] On
			Insert Into [alf].[Laboratories]
				(LaboratoryID,Name,Active)
				Select a.LaboratoryID,a.LaboratoryName,1
					From OpenXml (@iDoc,@XmlPath,2) 
					With (LaboratoryID int,LaboratoryName char(16)) a
					Left Outer Join [alf].[Laboratories] b
						On a.LaboratoryID=b.LaboratoryID
					Where b.LaboratoryID is null
					Group By a.LaboratoryID,a.LaboratoryName
			Set Identity_Insert [alf].[Laboratories] Off				
			
			Set Identity_Insert [pro].[Products] On						
			Insert Into [pro].[Products]
				(ProductID,AlfaBetaID,Troquel,Name,Detail,
					PPrice,PPriceDate,CTypeID,Imported,STypeID,
					IvaTasaID,LaboratoryID,Discontinued,
					BarCode,Units,ZTypeID,CTempID)
				Select ProductID=a.AlfaBetaID,
					a.AlfaBetaID,a.Troquel,a.Name,a.Detail,
					a.PPrice,a.PPriceDate,a.CTypeID,
					a.Imported,a.STypeID,
					IvaTasaID=case when a.IvaFcia=0 then 1 
						when a.Imported=1 then 3 else 2 end,
					a.LaboratoryID,a.Discontinued,a.BarCode,
					a.Units,a.ZTypeID,
					CTempID=case when a.Cold=0 then 1 else 2 end	
					From OpenXml (@iDoc,@XmlPath,2) 
					With (AlfaBetaID int,Troquel char(7),
						Name char(44),Detail char(24),
						PPrice money,PPriceDate datetime,
						CTypeID int,Imported bit,STypeID int,
						IvaFcia bit,LaboratoryID int,Discontinued bit,
						BarCode char(13),Units int,ZTypeID int,Cold bit) a
					Left Outer Join [pro].[Products] b 
						On a.AlfaBetaID=b.AlfaBetaID 
					Where b.AlfaBetaID is null
			Set @Flag=@@Rowcount
			Set Identity_Insert [pro].[Products] On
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


