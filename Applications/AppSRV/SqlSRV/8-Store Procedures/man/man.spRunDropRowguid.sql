Declare @DBName varchar(50)='256ASP'
Delete [256SRV].[man].[SqlCommands] 
Insert [256SRV].[man].[SqlCommands] (TextCommand)
Select TextCommand=''+
		'ALTER TABLE ['+@DBName+'].['+SCHEMANAME+'].['+TABLENAME+'] '+'DROP CONSTRAINT ['+INDNAME+']; '+
		'ALTER TABLE ['+@DBName+'].['+SCHEMANAME+'].['+TABLENAME+'] '+'DROP CONSTRAINT ['+CONSTRAINTNAME+']; '+
		'ALTER TABLE ['+@DBName+'].['+SCHEMANAME+'].['+TABLENAME+'] '+'DROP COLUMN rowguid;'
From 
(Select schema_name(TAB.schema_id) as SCHEMANAME,TAB.NAME AS TABLENAME,IND.NAME AS INDNAME,x.CONSTRAINTNAME
From SYS.INDEXES IND
		Inner Join SYS.TABLES TAB On TAB.OBJECT_ID = IND.OBJECT_ID 
		Inner Join SYS.INDEX_COLUMNS IC ON IND.OBJECT_ID=IC.OBJECT_ID AND IND.INDEX_ID=IC.INDEX_ID 
		Inner Join SYS.COLUMNS COL On IC.OBJECT_ID=COL.OBJECT_ID AND IC.COLUMN_ID=COL.COLUMN_ID 
		Left Outer Join (select schemaname,tablename,constraint_name as constraintname
			from (
				select schema_name(t.schema_id) as schemaname,t.[name] as tablename,
					case when t.[type] = 'U' then 'Table'
						when t.[type] = 'V' then 'View'
						end as [object_type],
					case when c.[type] = 'PK' then 'Primary key'
						when c.[type] = 'UQ' then 'Unique constraint'
						when i.[type] = 1 then 'Unique clustered index'
						when i.type = 2 then 'Unique index'
						end as constraint_type, 
					isnull(c.[name], i.[name]) as constraint_name,
					substring(column_names, 1, len(column_names)-1) as [details]
				from sys.objects t
					left outer join sys.indexes i
						on t.object_id = i.object_id
					left outer join sys.key_constraints c
						on i.object_id = c.parent_object_id 
						and i.index_id = c.unique_index_id
					cross apply (select col.[name] + ', '
									from sys.index_columns ic
										inner join sys.columns col
											on ic.object_id = col.object_id
											and ic.column_id = col.column_id
									where ic.object_id = t.object_id
										and ic.index_id = i.index_id
											order by col.column_id
											for xml path ('') ) D (column_names)
				where is_unique = 1
				and t.is_ms_shipped <> 1
				union all 
				select schema_name(fk_tab.schema_id) as schemaname, fk_tab.name as foreigntable,
					'Table',
					'Foreign key',
					fk.name as fk_constraint_name,
					schema_name(pk_tab.schema_id) + '.' + pk_tab.name
				from sys.foreign_keys fk
					inner join sys.tables fk_tab
						on fk_tab.object_id = fk.parent_object_id
					inner join sys.tables pk_tab
						on pk_tab.object_id = fk.referenced_object_id
					inner join sys.foreign_key_columns fk_cols
						on fk_cols.constraint_object_id = fk.object_id
				union all
				select schema_name(t.schema_id) as schemaname,t.[name] as tablename,
					'Table',
					'Check constraint',
					con.[name] as constraint_name,
					con.[definition]
				from sys.check_constraints con
					left outer join sys.objects t
						on con.parent_object_id = t.object_id
					left outer join sys.all_columns col
						on con.parent_column_id = col.column_id
						and con.parent_object_id = col.object_id
				union all
				select schema_name(t.schema_id) as schemaname,t.[name] as tablename,
					'Table',
					'Default constraint',
					con.[name],
					col.[name] + ' = ' + con.[definition]
				from sys.default_constraints con
					left outer join sys.objects t
						on con.parent_object_id = t.object_id
					left outer join sys.all_columns col
						on con.parent_column_id = col.column_id
						and con.parent_object_id = col.object_id) a
			Where details='rowguid = (newid())') x On schema_name(TAB.schema_id)=x.schemaname
				and tab.name=x.tablename
		Where Upper(COL.NAME)='ROWGUID'
) z
GO

Exec [256SRV].[man].[uspRunSqlCommands]
GO
