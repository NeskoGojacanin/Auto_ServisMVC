USE Auto_Servis
GO  

DROP TRIGGER IF EXISTS trg_auto_status_z_vozila;
GO  

CREATE TRIGGER trg_auto_status_z_vozila ON IznajmljivanjeZamjenskogVozila
AFTER INSERT
AS
BEGIN

    DECLARE @id_zamjensko_vozilo INT

    DECLARE kursor CURSOR FOR
        SELECT id_zamjensko_vozilo
        FROM inserted

    OPEN kursor;
    FETCH NEXT FROM kursor INTO @id_zamjensko_vozilo;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        IF EXISTS
        (
            SELECT id_zamjensko_vozilo
            FROM ZamjenskoVozilo
            WHERE id_zamjensko_vozilo = @id_zamjensko_vozilo
        )
        BEGIN

            UPDATE ZamjenskoVozilo
            SET status = 1
            WHERE id_zamjensko_vozilo = @id_zamjensko_vozilo
        END

        FETCH NEXT FROM kursor INTO @id_zamjensko_vozilo;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

END;
GO