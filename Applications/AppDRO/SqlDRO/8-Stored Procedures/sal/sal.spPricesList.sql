Create Or Alter Procedure [sal].[uspGetPricesListCust]
(
	@Filter int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID=isnull(a.PListID,100),Name=isnull(a.Name,'SIN CLASIFICAR'),
			Items=count(z.CustomerID)
			From [sal].[vCustomersBase] z 
			Left Outer Join [sal].[PricesList] a On a.PListID=z.PListID
			Where case
					when @Filter=0 and z.Active=1 then 1
					when @Filter=1 and z.Active=0 then 1
					when @Filter=2 then 1 else 0 end=1
			Group By a.PListID,a.Name
			Having count(z.CustomerID)>0
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspDelCrudPricesList] 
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
		Delete From [sal].[PricesList]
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

Create Or Alter Procedure [sal].[uspActCrudPricesList] 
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
		Update [sal].[PricesList] 
			Set Active=case when @Active is null then Active else @Active end,
				Enabled=case when @Enabled is null then Enabled else @Enabled end,
			UpdUser=@UserLog,UpdDate=getdate() 
			From [sal].[PricesList]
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

Create Or Alter Procedure [sal].[uspGetPricesList]
(
	@EntityID int,@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID,Name,Active,PListTypeID,PListTypeName,DaysDue,
			PerUtiMis,PerUtiMin,PerUtiSug,PerUtiAdj,DesctoTro,LOferID,
			PerHosMis,PerHosMin,PerHosSug,PerHosAdj,DesctoHos,Codigo
			From [sal].[vPricesList]
			Where (@EntityID=0 or @EntityID=PListTypeID)
				and Active=1
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspGetPricesOfers]
(
	@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Select PListID,Name,Active,PListTypeID,PListTypeName,DaysDue,
			PerUtiMis,PerUtiMin,PerUtiSug,PerUtiAdj,DesctoTro,LOferID,
			PerHosMis,PerHosMin,PerHosSug,PerHosAdj,DesctoHos,Codigo
			From [sal].[vPricesList]
			Where Active=1 and PListTypeID=3
	End Try
	Begin Catch
		Set @Flag=-1
		Declare @ErrorID int,@RaisError bit=1
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End	
GO

Create Or Alter Procedure [sal].[uspAddCrudPricesList]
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
			Insert Into [sal].[PricesList]
				(Name,Active,PListTypeID,BasListID,DaysDue,
					PerUtiMis,PerUtiMin,PerUtiSug,PerUtiAdj,DesctoTro,LOferID,
					PerHosMis,PerHosMin,PerHosSug,PerHosAdj,DesctoHos,Codigo,CreUser)
				Select Name,Active,PListTypeID,BasListID,DaysDue,
					PerUtiMis,PerUtiMin,PerUtiSug,PerUtiAdj,DesctoTro,LOferID,
					PerHosMis,PerHosMin,PerHosSug,PerHosAdj,DesctoHos,Codigo,@UserLog
					From OpenXml (@iDoc,@XmlPath,2) 
					With (Name char(30),Active bit,PListTypeID int,
						BasListID int,DaysDue int,
						PerUtiMis smallmoney,PerUtiMin smallmoney,
						PerUtiSug smallmoney,PerUtiAdj smallmoney,
						DesctoTro smallmoney,
						LOferID int,Codigo int,
						PerHosMis smallmoney,PerHosMin smallmoney,
						PerHosSug smallmoney,PerHosAdj smallmoney,
						DesctoHos smallmoney)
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

Create Or Alter Procedure [sal].[uspUpdCrudPricesList]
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
			Update [sal].[PricesList]
				Set Name=x.Name,Active=x.Active,
					PListTypeID=x.PListTypeID,BasListID=x.BasListID,
					DaysDue=x.DaysDue,
					PerUtiMis=x.PerUtiMis,PerUtiMin=x.PerUtiMin,
					PerUtiSug=x.PerUtiSug,PerUtiAdj=x.PerUtiAdj,
					DesctoTro=x.DesctoTro,DesctoHos=x.DesctoHos,
					PerHosMis=x.PerHosMis,PerHosMin=x.PerHosMin,
					PerHosSug=x.PerHosSug,PerHosAdj=x.PerHosAdj,
					LOferID=x.LOferID,Codigo=x.Codigo,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [sal].[PricesList] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (PListID int,Name char(30),Active bit,PListTypeID int,
						BasListID int,DaysDue int,
						PerUtiMis smallmoney,PerUtiMin smallmoney,
						PerUtiSug smallmoney,PerUtiAdj smallmoney,
						DesctoTro smallmoney,DesctoHos smallmoney,
						LOferID int,Codigo int,
						PerHosMis smallmoney,PerHosMin smallmoney,
						PerHosSug smallmoney,PerHosAdj smallmoney) x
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

Create Or Alter Procedure [sal].[uspGetCrudPricesList] 
(
	@Condition varchar(200),@UserLog varchar(20)
)
As
Begin
	Set Xact_Abort, NoCount On
	Declare @Flag int
	Begin Try
		Declare @Source varchar(100),@Columns varchar(900),@Sql varchar(1000)
		Set @Source='[sal].[vPricesList]'
		Set @Columns='PListID,name,active,enabled,
			PListTypeID,PListTypeName,BasListID,DaysDue,
			PerUtiMis,PerUtiMin,PerUtiSug,PerUtiAdj,DesctoTro,LOferID,
			PerHosMis,PerHosMin,PerHosSug,PerHosAdj,DesctoHos,Codigo,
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
