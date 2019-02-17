Select * From tmp.Prods 
Select * From tmp.Docs
Select * From tmp.DocsDetail
-- 1 NARANJAS 8
-- 2 MANZANAS 2

Insert Into tmp.Docs
	(docdate,docnum,state) values (GETDATE(),23,'')
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (2,1,3)
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (2,2,1)
-- 1 NARANJAS 5
-- 2 MANZANAS 1

Delete From tmp.DocsDetail Where docid=2 and prodid=1
-- 1 NARANJAS 8
-- 2 MANZANAS 1
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (2,1,2)
-- 1 NARANJAS 6
-- 2 MANZANAS 1
Delete From tmp.Docs Where docid=2
-- 1 NARANJAS 8
-- 2 MANZANAS 2
Insert Into tmp.Docs
	(docdate,docnum,state) values (GETDATE(),33,'')
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (3,1,3)
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (3,2,1)
-- 1 NARANJAS 5
-- 2 MANZANAS 1
Update tmp.Docs Set State='A'
	From tmp.Docs Where DocID=3
-- 1 NARANJAS 8
-- 2 MANZANAS 2
Delete From tmp.Docs Where docid=3
-- SIGUE IGUAL
-- 1 NARANJAS 8
-- 2 MANZANAS 2
Insert Into tmp.Docs
	(docdate,docnum,state) values (GETDATE(),44,'')
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (4,1,1)
Insert Into tmp.DocsDetail
	(docid,prodid,quantity) values (4,2,1)
-- 1 NARANJAS 7
-- 2 MANZANAS 1
Delete From tmp.DocsDetail Where docid=4
-- 1 NARANJAS 8
-- 2 MANZANAS 2
