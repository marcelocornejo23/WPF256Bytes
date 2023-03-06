Create or Alter Trigger [sal].[fuCustomersExt] On [sal].[Customers] For Update As
Begin
	Set Xact_Abort, NoCount On
	Begin Try
		Declare @CustomerID int,@InvTypeID int,@UpdUser varchar(20),
			@PayTypeID int,@DaysDue int,@FDiscount bit,@SPersonID int
		Declare @FacTypeID int,@FacItemID int,
			@FacAccID int,@FacComID int,@FacDocID int,@FacSalID int,
			@PayMethID int,@DaysVal int,@PListID int,@DaysVto int
		Declare C_CUSTOMERS Cursor Static For
			Select a.CustomerID,a.InvTypeID,
				case when a.UpdUser='' then a.CreUser else a.UpdUser end,
				a.PayTypeID,a.DaysDue,a.FDiscount,a.SPersonID,
				FacTypeID=isnull(b.FacTypeID,0),FacItemID=isnull(b.FacItemID,0),
				FacComID=isnull(b.FacComID,0),FacSalID=isnull(b.FacSalID,0),
				FacAccID=isnull(b.FacAccID,0),FacDocID=isnull(b.FacDocID,0),
				PayMethID=isnull(b.PayMethID,1),DaysVal=isnull(b.DaysVal,0),
				PListID=isnull(b.PListID,0),DaysVto=isnull(b.DaysDue,0)
				From Inserted a
				Left Outer Join [sal].[vCustomersBase] b On a.CustomerID=b.Customerid
		Open C_CUSTOMERS
		Fetch Next From C_CUSTOMERS Into @CustomerID,@InvTypeID,@UpdUser,
			@PayTypeID,@DaysDue,@FDiscount,@SPersonID,
			@FacTypeID,@FacItemID,
			@FacComID,@FacSalID,@FacAccID,@FacDocID,
			@PayMethID,@DaysVal,@PListID,@DaysVto
		While @@FETCH_STATUS<>-1
			Begin
				Declare @FaxSalID int
				Declare @OldFacSal int=@FacSalID
				Select Top 1 @FaxSalID=FacSalID,@FacSalID=FacSalID
					From [sal].[FacCommissions]	Where SPersonID=@SPersonID
				If @FaxSalID is null
					Begin
						--Set @FacSalID=@OldFacSal
						Insert Into [sal].[FacCommissions]
							(SPersonID,PerSale,PerPaid,CreUser)
							values (@SPersonID,0,0,'CLIPPER')
						Select Top 1 @FacSalID=FacSalID
							From [sal].[FacCommissions]	Where SPersonID=@SPersonID
					End
				Declare @NewComID int
				Select Top 1 @NewComID=FacComID
					From [sal].[FacCommercials]
					Where PayTypeID=@PayTypeID and PayMethID=@PayMethID
						and DaysDue=@DaysDue and FDiscount=@FDiscount
						and DaysVal=@DaysVal and PListID=@PListID
				If @NewComID is null
					Begin
						Insert Into [sal].[FacCommercials]
							(PayTypeID,DaysDue,PayMethID,DaysVal,FDiscount,PListID)
							values (@PayTypeID,@DaysDue,@PayMethID,@DaysVal,@FDiscount,@PListID)
						Set @FacComID=(Select Scope_Identity())
					End
				Else
					Set @FacComID=@NewComID
				If @FacItemID=0
					Begin
						If @InvTypeID=0 Set @InvTypeID=1
						Select Top 1 @FacTypeID=a.FacTypeID,
							@FacAccID=a.FacAccID,@FacDocID=a.FacDocID,
							@PayMethID=b.PayMethID
							From [sal].[FacTypes] a
							Left Outer Join [sal].[FacCommercials] b On a.FacComID=b.FacComID
							Where a.InvTypeID=@InvTypeID
						Insert Into [sal].[FacTypesEnt]
							(EntityID,FacTypeID,FacComID,FacAccID,FacDocID,FacSalID,
								FacItemID,Active,IsDefault) Values
							(@CustomerID,@FacTypeID,@FacComID,@FacAccID,@FacDocID,@FacSalID,
								1,1,1)
					End
				Else
					Begin
						If @DaysDue=@DaysVto
							Begin
								Update [sal].[FacTypesEnt]
									Set FacComID=@FacComID,FacSalID=@FacSalID,
										UpdUser=@UpdUser,UpdDate=getdate()
									Where EntityID=@CustomerID
										and FacTypeID=@FacTypeID and FacItemID=@FacItemID
										and (FacComID<>@FacComID or FacSalID<>@FacSalID)
							End
						Else
							Begin
								Update [sal].[FacTypesEnt]
									Set Active=0,IsDefault=0,
										UpdUser=@UpdUser,UpdDate=getdate()
									Where EntityID=@CustomerID
										and FacTypeID=@FacTypeID and FacItemID=@FacItemID
								Declare @NewItemID int
								Set @NewItemID=(Select FacItemID
									From [sal].[FacTypesEnt]
									Where EntityID=@CustomerID and FacTypeID=@FacTypeID 
										and FacTypeID=@FacTypeID 
										and FacAccID=@FacAccID and FacDocID=@FacDocID
										and FacComID=@FacComID and FacSalID=@FacSalID)
								If @NewItemID is not null
									Begin
										Update [sal].[FacTypesEnt]
											Set Active=1,IsDefault=1,
												UpdUser=@UpdUser,UpdDate=getdate()
											Where EntityID=@CustomerID
												and FacTypeID=@FacTypeID and FacItemID=@NewItemID
									End
								Else
									Begin
										Set @NewItemID=(Select Top 1 FacItemID+1
											From [sal].[FacTypesEnt]
											Where EntityID=@CustomerID and FacTypeID=@FacTypeID 
											Order By FacItemID Desc)
										Insert Into [sal].[FacTypesEnt]
											(EntityID,FacTypeID,FacComID,FacAccID,FacDocID,FacSalID,
												FacItemID,Active,IsDefault) Values
											(@CustomerID,@FacTypeID,@FacComID,@FacAccID,@FacDocID,@FacSalID,
												@NewItemID,1,1)
									End
							End
					End
				Fetch Next From C_CUSTOMERS Into @CustomerID,@InvTypeID,@UpdUser,
					@PayTypeID,@DaysDue,@FDiscount,@SPersonID,
					@FacTypeID,@FacItemID,
					@FacComID,@FacSalID,@FacAccID,@FacDocID,
					@PayMethID,@DaysVal,@PListID,@DaysVto
					End
		Close C_CUSTOMERS
		Deallocate C_CUSTOMERS

		If Update(SPersonID)
			Begin
				Update [sal].[Invoices] 
					Set SPersonID=z.SPersonID
					From [sal].[Invoices] y,
					(Select a.DocID,i.SPersonID
						From [sal].[Invoices] a
						Left Outer Join Inserted i On a.CustomerID=i.CustomerID
						Where a.CustomerID In (Select i.CustomerID 
							From Inserted i
							Left Outer Join Deleted d On i.CustomerID=d.CustomerID
							Where i.SPersonID<>d.SPersonID)) z
					Where y.DocID=z.DocID
			End
	End Try
	Begin Catch
		If @@Trancount>0 Rollback Transaction
		Declare @ErrorID int,@RaisError bit=0
		Exec [dbo].[uspErrorLog] @ErrorID Output
		Exec [dbo].[uspErrorPrint] @ErrorID,@RaisError	
	End Catch
End
GO


