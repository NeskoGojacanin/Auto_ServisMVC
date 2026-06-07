USE Auto_Servis
GO   

DROP FUNCTION IF EXISTS fn_UkupnaCijenaNaloga;
GO  

CREATE FUNCTION fn_UkupnaCijenaNaloga(@id_nalog INT)
RETURNS DECIMAL(10,2)
AS
BEGIN

    DECLARE @ukupno DECIMAL(10,2) = 0.0;
    DECLARE @kolicina INT =0;
    DECLARE @cijena_u DECIMAL(10,2);


    DECLARE kursor_u CURSOR FOR
    SELECT nu.kolicina, u.cijena
    FROM NalogUsluga nu
    INNER JOIN Usluga as u on u.id_usluga = nu.id_usluga
    WHERE nu.id_usluga = u.id_usluga
    AND nu.id_nalog = @id_nalog;

    OPEN kursor_u;

    FETCH NEXT FROM kursor_u INTO @cijena_u, @kolicina;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        SET @ukupno = @ukupno + (@cijena_u * @kolicina);
        FETCH NEXT FROM kursor_u INTO @cijena_u, @kolicina;
    END

    CLOSE kursor_u;
    DEALLOCATE kursor_u;

    DECLARE @cijena_d DECIMAL(10,2);
    DECLARE @kolicina_d INT =0;


    DECLARE kursor_dio CURSOR FOR
    SELECT ud.kolicina, d.cijena
    FROM UgradjeniDio ud
    INNER JOIN Dio as d on ud.id_dio = d.id_dio
    WHERE ud.id_dio = d.id_dio
    AND ud.id_nalog = @id_nalog;

    OPEN kursor_dio;
    FETCH NEXT FROM kursor_dio INTO @cijena_d, @kolicina_d;

    WHILE @@FETCH_STATUS = 0
    BEGIN

        SET @ukupno = @ukupno + (@cijena_d * @kolicina);
        FETCH NEXT FROM kursor_dio INTO @cijena, @kolicina;
    END

    CLOSE kursor_dio;
    DEALLOCATE kursor_dio;

    RETURN @ukupno;

END
GO

DECLARE @rez DECIMAL(10, 2) =0.0;
SET @rez = dbo.fn_UkupnaCijenaNaloga(3);
PRINT 'Ukupna cijena naloga je:' + CAST(@rez AS NVARCHAR(20));
GO   








