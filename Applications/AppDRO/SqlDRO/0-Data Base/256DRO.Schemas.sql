Create Schema alf
GO
Create Schema log
GO
Create Schema pro
GO
Create Schema sto
GO
Create Schema snt
GO
Create Schema pla
GO
Create Schema med
GO

Create Schema tmp
GO

Create Or Alter Function tmp.ufnNumbers (
  @fromNumber int,
  @toNumber int,
  @byStep int
)
RETURNS @Numbers TABLE (i int)
AS
BEGIN

  WITH CTE_NumbersTable AS (

    SELECT @fromNumber AS i

    UNION ALL

    SELECT i + @byStep
    FROM CTE_NumbersTable
    WHERE
      (i + @byStep) <= @toNumber
  )
  INSERT INTO @Numbers
  SELECT i FROM CTE_NumbersTable OPTION (MAXRECURSION 0)

  RETURN;
END
GO

--select i from tmp.Numbers(1,999,1)

--CREATE TABLE tmp.RepeatRows (
-- Id int identity(1,1),
-- RepeatText varchar(100),
-- RepeatCount int
--)
--INSERT INTO tmp.RepeatRows SELECT 'Repeat 3 Times', 3
--INSERT INTO tmp.RepeatRows SELECT 'Repeat 2 Times', 2
--INSERT INTO tmp.RepeatRows SELECT 'Repeat 4 Times', 4
--INSERT INTO tmp.RepeatRows SELECT 'Only once', 1

--SELECT * FROM tmp.RepeatRows

--SELECT Id, RepeatText, RepeatCount,
--	Number=row_number() over(partition by r.id order by r.id)
--FROM tmp.RepeatRows r
--CROSS APPLY tmp.ufnNumbers(1,r.RepeatCount,1)
--ORDER BY Id

