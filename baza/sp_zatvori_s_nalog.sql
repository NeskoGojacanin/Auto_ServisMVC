USE Auto_Servis
GO  

DROP PROCEDURE IF EXISTS sp_zavrsi_s_nalog;
GO    

CREATE PROCEDURE sp_zavrsi_s_nalog(@id_nalog INT)
AS
BEGIN

    IF NOT EXISTS(
        SELECT id_nalog
        FROM ServisniNalog
        WHERE id_nalog = @id_nalog
    )
    BEGIN

        RAISERROR('Servisni nalog ne postoji.',16,1);
        RETURN;

    END

    UPDATE ServisniNalog
    SET status = 1, datum_zatvaranja = GETDATE()
    WHERE id_nalog = @id_nalog

END;
GO



EXEC sp_zavrsi_s_nalog 4;
GO  