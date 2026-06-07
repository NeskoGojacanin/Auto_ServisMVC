USE Auto_Servis
GO  

DROP FUNCTION IF EXISTS fn_broj_vozila_klijenta;
GO   


CREATE FUNCTION fn_broj_vozila_klijenta(@id_klijent INT)
RETURNS INT
AS
BEGIN

    DECLARE @id_vozilo INT
    DECLARE @broj INT = 0

    IF NOT EXISTS(
        
        SELECT id_klijent
        FROM Klijent
        WHERE id_klijent = @id_klijent
        )
    BEGIN
        PRINT 'Ne postoji klijent sa timid-jem.'
        RETURN -1;
    END

    DECLARE kursor CURSOR FOR
        SELECT id_vozilo
        FROM Vozilo
        WHERE id_klijent = @id_klijent

    OPEN kursor;
    FETCH NEXT FROM kursor INTO @id_vozilo;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        SET @broj = @broj + 1

        FETCH NEXT FROM kursor INTO @id_vozilo;

    END

    CLOSE kursor;
    DEALLOCATE kursor;



    RETURN @broj;

END;
GO

DECLARE @rez INT;
SET @rez = dbo.fn_broj_vozila_klijenta(2);
PRINT @rez;
GO   



