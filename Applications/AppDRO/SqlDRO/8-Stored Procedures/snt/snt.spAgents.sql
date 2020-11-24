Create Or Alter Procedure [snt].[uspUpdDocsAgents]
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
			Update [snt].[Agents]
				Set Name=x.Name,Active=x.Active,
					Cuit=x.Cuit,IvaID=x.IvaID,
					AddressStreet=x.AddressStreet,
					AddressNumber=x.AddressNumber,
					AddressFloor=x.AddressFloor,
					CityID=x.CityID,PostalCode=x.PostalCode,
					ATypeID=x.ATypeID,
					Gln=x.Gln,GlnActive=x.GlnActive,
					UpdUser=@UserLog,UpdDate=GETDATE()
				From [snt].[Agents] a,
				OpenXml (@iDoc,@XmlPath,2) 
					With (AgentID int,Name varchar(50),
						Active bit,Cuit char(11),IvaID tinyint,
						AddressStreet varchar(80),
						AddressNumber varchar(10),
						AddressFloor tinyint,
						AddressNote varchar(200),CityID int,
						PostalCode char(8),
						ATypeID int,Gln char(13),GlnActive bit) x
				Where a.AgentID=x.AgentID	
			Set @Flag=@@Rowcount
		Commit Transaction
	End Try
	Begin Catch
		Set @Flag=-1
		Begin Try
			Exec sp_xml_removedocument @idoc
		End Try	Begin Catch	End Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=1
		Declare @ErrorProcedure nvarchar(126)=OBJECT_NAME(@@PROCID)
		Exec [dbo].[uspErrorLog] @ErrorID Output,@UserLog,@ErrorProcedure
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError
	End Catch
End
Return @Flag
GO
