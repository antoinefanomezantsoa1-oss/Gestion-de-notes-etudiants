-- Active: 1783016226059@@127.0.0.1@3306@gestion_notes
DROP DATABASE IF EXISTS gestion_notes;
CREATE DATABASE IF NOT EXISTS gestion_notes;
USE gestion_notes;
CREATE TABLE ETUDIANT(
   matricule VARCHAR(50),
   nom VARCHAR(50) NOT NULL,
   prenom VARCHAR(50) NOT NULL,
   adresse VARCHAR(50) NOT NULL,
   PRIMARY KEY(matricule)
);

CREATE TABLE NIVEAU(
   code_niveau VARCHAR(50),
   libelle VARCHAR(50) NOT NULL,
   PRIMARY KEY(code_niveau)
);

CREATE TABLE SEMESTRE(
   id_semestre VARCHAR(50),
   code_niveau VARCHAR(50) NOT NULL,
   PRIMARY KEY(id_semestre),
   FOREIGN KEY(code_niveau) REFERENCES NIVEAU(code_niveau)
);

CREATE TABLE MATIERE(
   code_matiere VARCHAR(50),
   libelle VARCHAR(50) NOT NULL,
   coeff INT NOT NULL,
   id_semestre VARCHAR(50),
   PRIMARY KEY(code_matiere),
   FOREIGN KEY(id_semestre) REFERENCES SEMESTRE(id_semestre)
);

DROP TABLE evaluer;

CREATE TABLE evaluer (
    matricule VARCHAR(50),
    code_matiere VARCHAR(50),
    annee INT,
    note DECIMAL(15,2),
    PRIMARY KEY (matricule, code_matiere, annee),
    FOREIGN KEY (matricule) REFERENCES etudiant(matricule),
    FOREIGN KEY (code_matiere) REFERENCES matiere(code_matiere)
);

CREATE TABLE appartenir(
   matricule VARCHAR(50),
   annee INT,
   code_niveau VARCHAR(50) NOT NULL,
   PRIMARY KEY(matricule, annee),
   FOREIGN KEY(matricule) REFERENCES ETUDIANT(matricule),
   FOREIGN KEY(code_niveau) REFERENCES NIVEAU(code_niveau)
);
