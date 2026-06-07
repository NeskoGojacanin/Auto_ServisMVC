USE Auto_Servis
GO

DROP PROCEDURE IF EXISTS sp_dodijeli_z_vozilo;
GO     


CREATE PROCEDURE sp_dodijeli_z_vozilo
(
    @id_klijent INT,
    @id_nalog INT,
    @id_zamjensko_vozilo INT
)
AS
BEGIN

    DECLARE @status NVARCHAR(20);

    SELECT @status = status
        FROM ZamjenskoVozilo
        WHERE id_zamjensko_vozilo = @id_zamjensko_vozilo

    IF @status <> 'Slobodno'
    BEGIN

        RAISERROR('Vozilo nije slobodno.',16,1);
        RETURN;

    END

    INSERT INTO IznajmljivanjeZamjenskogVozila(
        id_klijent,
        id_nalog,
        id_zamjensko_vozilo
        )
        VALUES
        (
            @id_klijent,
            @id_nalog,
            @id_zamjensko_vozilo
        )

    UPDATE ZamjenskoVozilo
    SET status = 'Zauzeto'
    WHERE id_zamjensko_vozilo = @id_zamjensko_vozilo

END;
GO


EXEC sp_dodijeli_z_vozilo 1,2,1;
GO  