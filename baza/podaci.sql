USE Auto_Servis
GO  



INSERT INTO Uloga (naziv, opis) VALUES
('Admin', 'Administrator sistema'),
('Klijent', 'Registrovani klijent auto servisa');

INSERT INTO Korisnik (korisnicko_ime, lozinka, email, datum_registracije, id_uloga) VALUES
('admin', 'admin123', 'admin@autoservis.com', GETDATE(), 1),
('marko123', 'marko123', 'marko@gmail.com', GETDATE(), 2),
('ivan88', 'ivan123', 'ivan@gmail.com', GETDATE(), 2),
('ana95', 'ana123', 'ana@gmail.com', GETDATE(), 2);

INSERT INTO Klijent (ime, prezime, telefon, adresa, id_korisnik) VALUES
('Marko', 'Markovic', '067111222', 'Podgorica, Blok 5', 2),
('Ivan', 'Ivanovic', '068333444', 'Niksic, Centar', 3),
('Ana', 'Petrovic', '069555666', 'Bar, Topolica', 4);

INSERT INTO Vozilo (marka, model, godiste, tablice, broj_sasije, kilometraza, id_klijent) VALUES
('Volkswagen', 'Golf 7', 2016, 'PG-AA111', 'WVWZZZ1KZ6W000001', 185000, 1),
('Audi', 'A4', 2018, 'NK-BB222', 'WAUZZZ8K9DA000002', 142000, 2),
('Toyota', 'Yaris', 2020, 'BR-CC333', 'JTDBT923001000003', 78000, 3),
('Renault', 'Clio', 2015, 'PG-DD444', 'VF1R9800H00000004', 210000, 1);

INSERT INTO Zaposleni (ime, prezime, telefon, email, datum_zaposlenja, plata, tip_zaposlenog) VALUES
('Petar', 'Jovanovic', '067700100', 'petar@autoservis.com', '2020-03-15', 950.00, 'Majstor'),
('Nikola', 'Popovic', '067700200', 'nikola@autoservis.com', '2021-06-01', 850.00, 'Majstor'),
('Luka', 'Radovic', '067700300', 'luka@autoservis.com', '2023-01-10', 600.00, 'PomocniRadnik');

INSERT INTO Termin (datum, vrijeme, status_t, id_vozilo) VALUES
('2026-06-10', '09:00',  0, 1),
('2026-06-10', '11:00',  1, 2),
('2026-06-11', '10:30', 0, 3),
('2026-06-12', '13:00', 1, 4);

INSERT INTO Usluga (naziv, opis, cijena, trajanje) VALUES
('Mali servis', 'Zamjena ulja i filtera', 80.00, 60),
('Veliki servis', 'Zamjena zupcastog seta i osnovni pregled', 350.00, 240),
('Dijagnostika', 'Racunarska dijagnostika vozila', 30.00, 30),
('Zamjena kocnica', 'Zamjena disk plocica i provjera sistema', 120.00, 90),
('Zamjena akumulatora', 'Ugradnja novog akumulatora', 25.00, 30);

INSERT INTO Dobavljac (naziv, telefon, email) VALUES
('Inter Cars Montenegro', '020111222', 'prodaja@intercars.me'),
('Auto Parts CG', '020333444', 'info@autopartscg.me'),
('Bosch Distribucija', '020555666', 'kontakt@boschcg.me');

INSERT INTO Dio (naziv, proizvodjac, cijena, kolicina_na_stanju, id_dobavljac) VALUES
('Filter ulja', 'Bosch', 12.00, 20,  3),
('Motorno ulje 5W-30', 'Castrol', 45.00, 15, 1),
('Disk plocice', 'Brembo', 65.00, 10, 2),
('Akumulator 70Ah', 'Varta', 110.00, 6, 2),
('Zupcasti set', 'Contitech', 180.00, 5, 1);

INSERT INTO ZamjenskoVozilo (marka, model, registracija, status) VALUES
('Fiat', 'Punto', 'PG-ZA001', 0),
('Skoda', 'Fabia', 'PG-ZA002', 0),
('Dacia', 'Sandero', 'PG-ZA003', 1);




INSERT INTO ServisniNalog 
(datum_otvaranja, datum_zatvaranja, opis_kvara,cijena, prioritet, status, id_vozilo, id_zaposleni, id_termin) 
VALUES
('2026-06-10 09:15', NULL, 'Redovan mali servis i provjera vozila', 120.00, 'Srednji', 0, 1, 1, 1),
('2026-06-10 11:10', NULL, 'Problem sa kocnicama, cuje se skripanje', 180.00, 'Visok', 0, 2, 2, 2),
('2026-06-11 10:45', '2026-06-11 13:00', 'Dijagnostika motora zbog lampice check engine', 50.00, 'Nizak', 1, 3, 1, 3);

INSERT INTO NalogUsluga (id_nalog, id_usluga, kolicina) VALUES
(1, 1, 1),
(1, 3, 1),
(2, 4, 1),
(3, 3, 1);

INSERT INTO UgradjeniDio (id_nalog, id_dio, kolicina) VALUES
(1, 1, 1),
(1, 2, 1),
(2, 3, 1),
(3, 1, 1);

INSERT INTO IznajmljivanjeZamjenskogVozila 
(datum_preuzimanja, datum_vracanja, id_zamjensko_vozilo, id_klijent, id_nalog) 
VALUES
('2026-06-10', NULL, 3, 2, 2);

INSERT INTO Racun (datum_izdavanja, ukupan_iznos, nacin_placanja, placen, id_nalog) VALUES
('2026-06-11 13:10', 45.00, 'Gotovina', 1, 3),
('2026-06-10 09:30', 137.00, 'Kartica', 0, 1);

INSERT INTO OcjenaKomentar (ocjena, komentar, datum, id_klijent, id_nalog) VALUES
(5, 'Brza i profesionalna usluga.', '2026-06-11 14:00', 3, 3),
(4, 'Sve je bilo korektno, cekam jos zavrsetak servisa.', '2026-06-10 15:00', 1, 1);




