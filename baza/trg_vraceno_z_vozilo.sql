USE Auto_Servis
GO

DROP TRIGGER IF EXISTS trg_vraceno_z_vozilo;
GO

CREATE TRIGGER trg_vraceno_z_vozilo 
ON IznajmljivanjeZamjenskogVozila
AFTER UPDATE  
AS
BEGIN

    DECLARE @id_z_vozila INT;
    DECLARE @datum_vracanja DATE;
    DECLARE @id_klijenta1 INT;

    DECLARE kursor CURSOR FOR   
        SELECT id_zamjensko_vozilo, datum_vracanja, id_klijent
        FROM inserted;

    OPEN kursor;

    FETCH NEXT FROM kursor INTO @id_z_vozila, @datum_vracanja, @id_klijenta1;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        DECLARE @postoji_v INT = 0;
        DECLARE @id_vozila INT;

        DECLARE k_vozilo CURSOR FOR 
            SELECT id_zamjensko_vozilo
        FROM ZamjenskoVozilo
        WHERE id_zamjensko_vozilo = @id_z_vozila;

        OPEN k_vozilo;

        FETCH NEXT FROM k_vozilo INTO @id_vozila;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @postoji_v = 1;

            FETCH NEXT FROM k_vozilo INTO @id_vozila;
        END

        CLOSE k_vozilo;
        DEALLOCATE k_vozilo;


        DECLARE @postoji_k INT = 0;
        DECLARE @id_klijenta INT;

        DECLARE k_klijent CURSOR FOR 
            SELECT id_klijent
        FROM Klijent
        WHERE id_klijent = @id_klijenta1;

        OPEN k_klijent;

        FETCH NEXT FROM k_klijent INTO @id_klijenta;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            SET @postoji_k = 1;

            FETCH NEXT FROM k_klijent INTO @id_klijenta;
        END

        CLOSE k_klijent;
        DEALLOCATE k_klijent;


        IF @datum_vracanja IS NULL OR @postoji_k = 0 OR @postoji_v = 0 
        BEGIN
            CLOSE kursor;
            DEALLOCATE kursor;

            ROLLBACK;
            RAISERROR('Pogresno uneseni podaci....', 16, 1);
            RETURN;
        END


        UPDATE ZamjenskoVozilo
        SET status = 0
        WHERE id_zamjensko_vozilo = @id_z_vozila;


        FETCH NEXT FROM kursor INTO @id_z_vozila, @datum_vracanja, @id_klijenta1;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

END  
GO