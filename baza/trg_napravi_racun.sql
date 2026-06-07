USE Auto_Servis
GO  


DROP TRIGGER IF EXISTS trg_AutomatskiRacun;
GO 


CREATE TRIGGER trg_AutomatskiRacun ON ServisniNalog
AFTER UPDATE
AS
BEGIN

    DECLARE @id_nalog INT
    DECLARE @status BIT
    DECLARE @cijena DECIMAL(10,2)

    DECLARE kursor CURSOR FOR
        SELECT id_nalog, status, cijena
        FROM inserted

    OPEN kursor;

    FETCH NEXT FROM kursor INTO @id_nalog,@status,@cijena;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        IF @status = 1
        BEGIN

            IF NOT EXISTS(
                SELECT id_nalog
                FROM Racun
                WHERE id_nalog = @id_nalog
            )
            BEGIN

                INSERT INTO Racun
                    (
                    datum_izdavanja,
                    ukupan_iznos,
                    nacin_placanja,
                    placen,
                    id_nalog
                    )
                    VALUES
                    (
                        GETDATE(),
                        @cijena,
                        'Gotovina',
                        0,
                        @id_nalog
                    )

            END

        END

        FETCH NEXT FROM kursor INTO @id_nalog,@status,@cijena;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

END
GO