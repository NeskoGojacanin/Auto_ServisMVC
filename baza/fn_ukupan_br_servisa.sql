USE Auto_Servis
GO  

DROP FUNCTION IF EXISTS fn_ukupan_br_servisa;
GO  

CREATE FUNCTION fn_ukupan_br_servisa(@id_vozilo INT)
RETURNS INT
AS
BEGIN

    DECLARE @broj INT =0;
    DECLARE @tmp INT;

    DECLARE kursor CURSOR FOR
    SELECT id_nalog
    FROM ServisniNalog
    WHERE id_vozilo = @id_vozilo;

    OPEN kursor;
    FETCH NEXT FROM kursor INTO @tmp;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        SET @broj = @broj + 1;

        FETCH NEXT FROM kursor INTO @tmp;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

    RETURN @broj;

END
GO

DECLARE @rez INT;
SET @rez = dbo.fn_ukupan_br_servisa(2);
PRINT 'Broj servisa koje je vozilo odradilo u nasem objaktu: ' + CAST(@rez AS NVARCHAR(5));
GO    

