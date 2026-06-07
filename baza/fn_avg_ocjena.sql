USE Auto_Servis
GO  

DROP FUNCTION IF EXISTS fn_Prosjecna_ocjenas_servisa;
GO  

CREATE FUNCTION fn_Prosjecna_ocjena_servisa(@id_nalog INT)
RETURNS DECIMAL(5,2)
AS
BEGIN

    DECLARE @ocjena INT
    DECLARE @suma INT = 0
    DECLARE @broj INT = 0
    DECLARE @prosjek DECIMAL(5,2)

    DECLARE kursor CURSOR FOR
        SELECT ocjena
        FROM OcjenaKomentar
        WHERE id_nalog = @id_nalog

    OPEN kursor;
    FETCH NEXT FROM kursor INTO @ocjena

    WHILE @@FETCH_STATUS = 0
    BEGIN

        SET @suma = @suma + @ocjena
        SET @broj = @broj + 1

        FETCH NEXT FROM kursor INTO @ocjena

    END

    CLOSE kursor;
    DEALLOCATE kursor;

    IF @broj = 0
        SET @prosjek = 0
    ELSE
        SET @prosjek = CAST(@suma AS DECIMAL(5,2)) / @broj

    RETURN @prosjek

END
GO

DECLARE @rez DECIMAL(5,2);
SET @rez = dbo.fn_Prosjecna_ocjena_servisa(3);
PRINT @rez;
GO   




