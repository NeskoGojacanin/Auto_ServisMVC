USE Auto_Servis
GO   

DROP PROCEDURE IF EXISTS sp_zakazivanje_termina;
GO   

CREATE PROCEDURE sp_zakazivanje_termina
(
    @datum DATE,
    @vrijeme TIME,
    @status_termina BIT,
    @id_vozilo INT

)
AS
BEGIN

    DECLARE @t_datum DATE;
    DECLARE @t_vrijeme TIME;
    DECLARE @zauzet INT =0;

    DECLARE kursor CURSOR FOR
    SELECT datum, vrijeme
    FROM Termin;

    OPEN kursor;
    FETCH NEXT FROM kursor INTO @t_datum, @t_vrijeme;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        IF @t_datum = @datum AND @t_vrijeme = @vrijeme
        BEGIN
            SET @zauzet = 1;
        END

        FETCH NEXT FROM kursor INTO @t_datum, @t_vrijeme;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

    IF @zauzet = 1
    BEGIN
        PRINT 'Termin je zauzet!';
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Vozilo WHERE id_vozilo = @id_vozilo)
    BEGIN
        PRINT 'Vozilo ne postoji!';
        RETURN;
    END




    INSERT INTO Termin
        (
        datum,
        vrijeme,
        status_termina,
        id_vozilo
        )
        VALUES
        (
        @datum,
        @vrijeme,
        0,
        @id_vozilo
        );

        PRINT 'Termin uspjesno zakazan.';


END
GO

EXEC dbo.sp_zakazivanje_termina '2026-06-15', '10:00', 1, 2;
GO     








