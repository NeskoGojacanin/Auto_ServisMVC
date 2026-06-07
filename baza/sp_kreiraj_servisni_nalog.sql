USE Auto_Servis
GO  

DROP PROCEDURE IF EXISTS sp_Kreiraj_servisni_nalog;
GO 

CREATE PROCEDURE sp_Kreiraj_servisni_nalog
(
    @datum_zatvaranja DATETIME,
    @opis_kvara VARCHAR(500),
    @cijena DECIMAL(10,2),
    @prioritet VARCHAR(30),
    @status BIT,
    @id_vozilo INT,
    @id_zaposleni INT,
    @id_termin INT
)
AS
BEGIN

    DECLARE @t_id_vozilo INT;
    DECLARE @t_id_zaposleni INT;

    DECLARE @vozilo_postoji INT = 0;
    DECLARE @zaposleni_postoji INT = 0;

    DECLARE kursor_vozilo CURSOR FOR
    SELECT id_vozilo
    FROM Vozilo;

    OPEN kursor_vozilo;

    FETCH NEXT FROM kursor_vozilo INTO @t_id_vozilo;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        IF @t_id_vozilo = @id_vozilo
        BEGIN
            SET @vozilo_postoji = 1;
        END

        FETCH NEXT FROM kursor_vozilo INTO @t_id_vozilo;
    END

    CLOSE kursor_vozilo;
    DEALLOCATE kursor_vozilo;

    IF @vozilo_postoji = 0
    BEGIN
        PRINT 'Vozilo ne postoji!';
        RETURN;
    END

    DECLARE kursor_zaposleni CURSOR FOR
    SELECT id_zaposleni
    FROM Zaposleni;

    OPEN kursor_zaposleni;

    FETCH NEXT FROM kursor_zaposleni INTO @t_id_zaposleni;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        IF @t_id_zaposleni = @id_zaposleni
        BEGIN
            SET @zaposleni_postoji = 1;
        END

        FETCH NEXT FROM kursor_zaposleni INTO @t_id_zaposleni;

    END

    CLOSE kursor_zaposleni;
    DEALLOCATE kursor_zaposleni;

    IF @zaposleni_postoji = 0
    BEGIN
        PRINT 'Zaposleni ne postoji!';
        RETURN;
    END

    INSERT INTO ServisniNalog
    (
        datum_otvaranja,
        datum_zatvaranja,
        opis_kvara,
        cijena,
        prioritet,
        status,
        id_vozilo,
        id_zaposleni,
        id_termin
    )
    VALUES
    (
        GETDATE(),
        @datum_zatvaranja,
        @opis_kvara,
        @cijena,
        @prioritet,
        @status,
        @id_vozilo,
        @id_zaposleni,
        @id_termin
    );


    PRINT 'Servisni nalog uspjesno kreiran.';

END
GO

EXEC dbo.sp_Kreiraj_servisni_nalog '10-11-2026', 'sve polomljeno', 1500.50,'Hitno', 0, 4, 2, 4;
GO   



