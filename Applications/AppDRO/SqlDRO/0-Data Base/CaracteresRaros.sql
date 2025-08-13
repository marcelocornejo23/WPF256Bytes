SELECT
    ProductID,
    Detail,
    (SELECT STRING_AGG(Caracter, ', ')
     FROM (
         SELECT DISTINCT Caracter
         FROM (
             SELECT SUBSTRING(Detail, number, 1) AS Caracter
             FROM master..spt_values
             WHERE type = 'P'
               AND number BETWEEN 1 AND LEN(Detail)
         ) AS chars
         WHERE UNICODE(Caracter) NOT BETWEEN 32 AND 126
           AND UNICODE(Caracter) NOT IN (
               193,201,205,211,218,  -- Á É Í Ó Ú
               225,233,237,243,250,  -- á é í ó ú
               209,241,               -- Ñ ñ
               220,252                -- Ü ü
           )
     ) AS distinct_chars
    ) AS CaracteresRaros
FROM pro.Products
WHERE EXISTS (
    SELECT 1
    FROM (
        SELECT SUBSTRING(Detail, number, 1) AS Caracter
        FROM master..spt_values
        WHERE type = 'P'
          AND number BETWEEN 1 AND LEN(Detail)
    ) AS chars
    WHERE UNICODE(Caracter) NOT BETWEEN 32 AND 126
      AND UNICODE(Caracter) NOT IN (
          193,201,205,211,218,
          225,233,237,243,250,
          209,241,
          220,252
      )
      AND pro.Products.Detail LIKE '%' + Caracter + '%'
)
ORDER BY ProductID;