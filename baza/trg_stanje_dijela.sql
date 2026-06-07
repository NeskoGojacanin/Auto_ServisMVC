USE Auto_Servis
GO  

DROP TRIGGER IF EXISTS trg_smanji_br_na_stanju;
GO   


CREATE TRIGGER trg_smanji_br_na_stanju ON UgradjeniDio
AFTER INSERT 
AS
BEGIN  

    DECLARE @kolicina INT;
    DECLARE @id_dio INT;


    DECLARE kursor CURSOR FOR
        SELECT kolicina, id_DIO  
        FROM inserted

    OPEN kursor;

    FETCH NEXT FROM kursor INTO @kolicina, @id_dio;

    WHILE @@FETCH_STATUS =0
    BEGIN  

        UPDATE Dio 
        SET kolicina_na_stanju = kolicina_na_stanju - @kolicina
        WHERE id_dio = @id_dio;

       FETCH NEXT FROM kursor INTO @kolicina, @id_dio;

    END

    CLOSE kursor;
    DEALLOCATE kursor;

END 
GO   








