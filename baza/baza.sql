USE Auto_Servis;
GO

CREATE TABLE Uloga (
    id_uloga INT IDENTITY(1,1) PRIMARY KEY,
    naziv VARCHAR(20) NOT NULL,
    opis VARCHAR(255)
);

CREATE TABLE Korisnik (
    id_korisnik INT IDENTITY(1,1) PRIMARY KEY,
    korisnicko_ime VARCHAR(50) NOT NULL,
    lozinka VARCHAR(50) NOT NULL,
    email VARCHAR(50) NOT NULL,
    datum_registracije DATETIME NOT NULL DEFAULT GETDATE(),
    id_uloga INT NOT NULL,

    CONSTRAINT FK_Korisnik_Uloga FOREIGN KEY (id_uloga)
    REFERENCES Uloga(id_uloga)
);



CREATE TABLE Klijent (
    id_klijent INT IDENTITY(1,1) PRIMARY KEY,
    ime VARCHAR(20) NOT NULL,
    prezime VARCHAR(30) NOT NULL,
    telefon VARCHAR(15),
    adresa VARCHAR(150),
    id_korisnik INT NOT NULL,

    CONSTRAINT FK_Klijent_Korisnik FOREIGN KEY (id_korisnik)
    REFERENCES Korisnik(id_korisnik)



);




CREATE TABLE Vozilo (
    id_vozilo INT IDENTITY(1,1) PRIMARY KEY,
    marka VARCHAR(20) NOT NULL,
    model VARCHAR(50) NOT NULL,
    godiste INT,
    tablice VARCHAR(15) NOT NULL,
    broj_sasije VARCHAR(50),
    kilometraza INT,
    id_klijent INT NOT NULL,

    CONSTRAINT FK_Vozilo_Klijent FOREIGN KEY (id_klijent)
    REFERENCES Klijent(id_klijent)




);






CREATE TABLE Zaposleni (
    id_zaposleni INT IDENTITY(1,1) PRIMARY KEY,
    ime VARCHAR(20) NOT NULL,
    prezime VARCHAR(30) NOT NULL,
    telefon VARCHAR(15),
    email VARCHAR(100),
    datum_zaposlenja DATE,
    plata DECIMAL(10,2),
    tip_zaposlenog VARCHAR(30) NOT NULL



);




CREATE TABLE Termin (
    id_termin INT IDENTITY(1,1) PRIMARY KEY,
    datum DATE NOT NULL,
    vrijeme TIME NOT NULL,
    status_t BIT NOT NULL,
    id_vozilo INT NOT NULL,

    CONSTRAINT FK_Termin_Vozilo FOREIGN KEY (id_vozilo)
    REFERENCES Vozilo(id_vozilo)

);


CREATE TABLE Usluga (
    id_usluga INT IDENTITY(1,1) PRIMARY KEY,
    naziv VARCHAR(100) NOT NULL,
    opis VARCHAR(500),
    cijena DECIMAL(10,2) NOT NULL,
    trajanje INT
);



CREATE TABLE Dobavljac (
    id_dobavljac INT IDENTITY(1,1) PRIMARY KEY,
    naziv VARCHAR(100) NOT NULL,
    telefon VARCHAR(15),
    email VARCHAR(100)
);

CREATE TABLE Dio (
    id_dio INT IDENTITY(1,1) PRIMARY KEY,
    naziv VARCHAR(100) NOT NULL,
    proizvodjac VARCHAR(100),
    cijena DECIMAL(10,2) NOT NULL,
    kolicina_na_stanju INT NOT NULL,
    id_dobavljac INT NOT NULL,

    CONSTRAINT FK_Dio_Dobavljac FOREIGN KEY (id_dobavljac)
    REFERENCES Dobavljac(id_dobavljac)



);



CREATE TABLE ZamjenskoVozilo (
    id_zamjensko_vozilo INT IDENTITY(1,1) PRIMARY KEY,
    marka VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    registracija VARCHAR(30) NOT NULL,
    status BIT NOT NULL DEFAULT 0
);

CREATE TABLE ServisniNalog (
    id_nalog INT IDENTITY(1,1) PRIMARY KEY,
    datum_otvaranja DATETIME NOT NULL DEFAULT GETDATE(),
    datum_zatvaranja DATETIME,
    opis_kvara VARCHAR(500) NOT NULL,
    cijena DECIMAL(10,2),
    prioritet VARCHAR(30),
    status BIT NOT NULL DEFAULT 0,
    id_vozilo INT NOT NULL,
    id_zaposleni INT NOT NULL,
    id_termin INT,

    CONSTRAINT FK_ServisniNalog_Vozilo FOREIGN KEY (id_vozilo)
    REFERENCES Vozilo(id_vozilo),

    CONSTRAINT FK_ServisniNalog_Zaposleni FOREIGN KEY (id_zaposleni)
    REFERENCES Zaposleni(id_zaposleni),

    CONSTRAINT FK_ServisniNalog_Termin FOREIGN KEY (id_termin)
    REFERENCES Termin(id_termin)


);

CREATE TABLE NalogUsluga (
    id_nalog INT NOT NULL,
    id_usluga INT NOT NULL,
    kolicina INT NOT NULL,

    CONSTRAINT PK_NalogUsluga
    PRIMARY KEY (id_nalog, id_usluga),

    CONSTRAINT FK_NalogUsluga_Nalog
    FOREIGN KEY (id_nalog)
    REFERENCES ServisniNalog(id_nalog),

    CONSTRAINT FK_NalogUsluga_Usluga
    FOREIGN KEY (id_usluga)
    REFERENCES Usluga(id_usluga)



);

CREATE TABLE UgradjeniDio (
    id_nalog INT NOT NULL,
    id_dio INT NOT NULL,
    kolicina INT NOT NULL,

    CONSTRAINT PK_UgradjeniDio PRIMARY KEY (id_nalog, id_dio),

    CONSTRAINT FK_UgradjeniDio_Nalog FOREIGN KEY (id_nalog)
    REFERENCES ServisniNalog(id_nalog),

    CONSTRAINT FK_UgradjeniDio_Dio FOREIGN KEY (id_dio)
    REFERENCES Dio(id_dio)


);

CREATE TABLE IznajmljivanjeZamjenskogVozila (
    id_iznajmljivanje INT IDENTITY(1,1) PRIMARY KEY,
    datum_preuzimanja DATE NOT NULL,
    datum_vracanja DATE,
    id_zamjensko_vozilo INT NOT NULL,
    id_klijent INT NOT NULL,
    id_nalog INT NOT NULL,

    CONSTRAINT FK_Iznajmljivanje_ZamjenskoVozilo FOREIGN KEY (id_zamjensko_vozilo)
    REFERENCES ZamjenskoVozilo(id_zamjensko_vozilo),

    CONSTRAINT FK_Iznajmljivanje_Klijent FOREIGN KEY (id_klijent)
    REFERENCES Klijent(id_klijent),

    CONSTRAINT FK_Iznajmljivanje_Nalog FOREIGN KEY (id_nalog) REFERENCES ServisniNalog(id_nalog)


);





CREATE TABLE Racun (
    id_racun INT IDENTITY(1,1) PRIMARY KEY,
    datum_izdavanja DATETIME NOT NULL DEFAULT GETDATE(),
    ukupan_iznos DECIMAL(10,2) NOT NULL,
    nacin_placanja VARCHAR(50),
    placen BIT NOT NULL DEFAULT 0,
    id_nalog INT NOT NULL UNIQUE,

    CONSTRAINT FK_Racun_Nalog
    FOREIGN KEY (id_nalog)
    REFERENCES ServisniNalog(id_nalog)

);



CREATE TABLE OcjenaKomentar (
    id_ocjena INT IDENTITY(1,1) PRIMARY KEY,
    ocjena INT NOT NULL,
    komentar VARCHAR(500),
    datum DATETIME NOT NULL DEFAULT GETDATE(),
    id_klijent INT NOT NULL,
    id_nalog INT NOT NULL,

    CONSTRAINT CK_Ocjena
    CHECK (ocjena BETWEEN 1 AND 5),

    CONSTRAINT FK_OcjenaKomentar_Klijent
    FOREIGN KEY (id_klijent)
    REFERENCES Klijent(id_klijent),

    CONSTRAINT FK_OcjenaKomentar_Nalog
    FOREIGN KEY (id_nalog)
    REFERENCES ServisniNalog(id_nalog)

);










