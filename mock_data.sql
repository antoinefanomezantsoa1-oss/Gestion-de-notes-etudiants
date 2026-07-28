-- Active: 1783016226059@@127.0.0.1@3306@gestion_notes
INSERT INTO ETUDIANT VALUES
('E0001','Rakoto','Jean','Lot II A 45 Antananarivo'),
('E0002','Randria','Sofia','Rue Ravelojaona Fianarantsoa'),
('E0003','Andrianina','Lucas','Quartier Ambalavao'),
('E0004','Rasoanaivo','Miora','Lot III B 12 Toamasina'),
('E0005','Raharinirina','Kevin','Rue Pasteur Antsirabe'),
('E0006','Ravelo','Aina','Lot IV C 33 Mahajanga'),
('E0007','Rabe','Clara','Rue des Orchidées Toliara'),
('E0008','Rakotondrazaka','Samuel','Lot V D 21 Antananarivo');
INSERT INTO NIVEAU VALUES
('L1','Licence 1'),
('L2','Licence 2'),
('L3','Licence 3'),
('M1','Master 1'),
('M2','Master 2');
INSERT INTO SEMESTRE VALUES
('S1','L1'),
('S2','L1'),
('S3','L2'),
('S4','L2'),
('S5','L3'),
('S6','L3'),
('S7','M1'),
('S8','M1'),
('S9','M2'),
('S10','M2');

INSERT INTO MATIERE VALUES
('MAT101','Algorithmique',3,'S1'),
('MAT102','Bases de données',4,'S2'),
('MAT201','Programmation orientée objet',3,'S3'),
('MAT202','Systèmes d’exploitation',2,'S4'),
('MAT301','Intelligence artificielle',4,'S5'),
('MAT302','Réseaux informatiques',3,'S6'),
('MAT401','Big Data',4,'S7'),
('MAT402','Machine Learning avancé',5,'S8');
INSERT INTO appartenir VALUES
('E0001',2026,'L1'),
('E0002',2026,'L2'),
('E0003',2026,'L2'),
('E0004',2026,'L3'),
('E0005',2026,'L3'),
('E0006',2026,'M1'),
('E0007',2026,'M2'),
('E0008',2026,'L1');
INSERT INTO evaluer VALUES
('E0001','MAT101',2025,08.00), -- 2025 grade (Failed)
('E0001','MAT101',2026,12.50), -- 2026 grade (Retake)
('E0001','MAT102',2026,15.00),
('E0002','MAT201',2026,14.25),
('E0002','MAT202',2026,11.75),
('E0003','MAT201',2026,16.00),
('E0003','MAT202',2026,13.50),
('E0004','MAT301',2026,17.00),
('E0004','MAT302',2026,14.00),
('E0005','MAT301',2026,12.00),
('E0005','MAT302',2026,15.50),
('E0006','MAT401',2026,18.00),
('E0007','MAT402',2026,16.75),
('E0008','MAT101',2026,10.00),
('E0008','MAT102',2026,13.25);