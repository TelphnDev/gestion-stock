USE master;
GO
-- 1. Couper la connexion qui bloque gestionstock et la remettre en multi-utilisateur
DECLARE @kill NVARCHAR(MAX) = N'';
SELECT @kill += N'KILL ' + CAST(session_id AS NVARCHAR(10)) + N';'
FROM sys.dm_exec_sessions
WHERE database_id = DB_ID('gestionstock') AND session_id <> @@SPID;
EXEC (@kill);
ALTER DATABASE gestionstock SET MULTI_USER WITH ROLLBACK IMMEDIATE;
GO

-- 2. Supprimer de master les objets créés par erreur
IF OBJECT_ID('V_STOCK_PAR_PAYS','V')  IS NOT NULL DROP VIEW V_STOCK_PAR_PAYS;
IF OBJECT_ID('V_STOCK_PAR_VILLE','V') IS NOT NULL DROP VIEW V_STOCK_PAR_VILLE;
IF OBJECT_ID('V_ARTICLE_DEPOT','V')   IS NOT NULL DROP VIEW V_ARTICLE_DEPOT;
IF OBJECT_ID('V_ARTICLE_DETAIL','V')  IS NOT NULL DROP VIEW V_ARTICLE_DETAIL;
IF OBJECT_ID('V_STOCK_ACTUEL','V')    IS NOT NULL DROP VIEW V_STOCK_ACTUEL;
IF OBJECT_ID('dbo.fn_NiveauStockDetail') IS NOT NULL DROP FUNCTION dbo.fn_NiveauStockDetail;
IF OBJECT_ID('dbo.fn_NiveauStock')       IS NOT NULL DROP FUNCTION dbo.fn_NiveauStock;
IF OBJECT_ID('MOUVEMENT','U')   IS NOT NULL DROP TABLE MOUVEMENT;
IF OBJECT_ID('ARTICLE','U')     IS NOT NULL DROP TABLE ARTICLE;
IF OBJECT_ID('DEPOT','U')       IS NOT NULL DROP TABLE DEPOT;
IF OBJECT_ID('CATEGORIE','U')   IS NOT NULL DROP TABLE CATEGORIE;
IF OBJECT_ID('FABRICANT','U')   IS NOT NULL DROP TABLE FABRICANT;
IF OBJECT_ID('UNITE','U')       IS NOT NULL DROP TABLE UNITE;
IF OBJECT_ID('UTILISATEUR','U') IS NOT NULL DROP TABLE UTILISATEUR;
IF OBJECT_ID('SEQ_DEPOT','SO')  IS NOT NULL DROP SEQUENCE SEQ_DEPOT;
IF EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'app_stock') DROP USER app_stock;
GO

/* =====================================================================
   1. TABLES
   ===================================================================== */

-- Catégories d'article
CREATE TABLE CATEGORIE (
    code_categorie  VARCHAR(5)   NOT NULL,
    libelle         VARCHAR(50)  NOT NULL,
    CONSTRAINT PK_CATEGORIE PRIMARY KEY (code_categorie)
);

-- Fabricants (une marque = un fabricant)
CREATE TABLE FABRICANT (
    ref_fabricant   VARCHAR(10)  NOT NULL,
    nom_entreprise  VARCHAR(50)  NOT NULL,
    marque          VARCHAR(50)  NOT NULL,
    CONSTRAINT PK_FABRICANT PRIMARY KEY (ref_fabricant)
);

-- Unités de mesure (3 caractères alphabétiques)
CREATE TABLE UNITE (
    code_unite      CHAR(3)      NOT NULL,
    libelle         VARCHAR(30)  NOT NULL,
    CONSTRAINT PK_UNITE PRIMARY KEY (code_unite),
    CONSTRAINT CK_UNITE_ALPHA CHECK (code_unite NOT LIKE '%[^A-Za-z]%')
);

-- Articles
CREATE TABLE ARTICLE (
    ref_article     VARCHAR(20)  NOT NULL,
    libelle         VARCHAR(120) NOT NULL,
    ref_fabricant   VARCHAR(10)  NOT NULL,
    code_categorie  VARCHAR(5)   NOT NULL,
    code_unite      CHAR(3)      NOT NULL,
    CONSTRAINT PK_ARTICLE PRIMARY KEY (ref_article),
    -- Suppression interdite si référencé, modification du code répercutée
    CONSTRAINT FK_ARTICLE_FABRICANT FOREIGN KEY (ref_fabricant)
        REFERENCES FABRICANT(ref_fabricant)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    CONSTRAINT FK_ARTICLE_CATEGORIE FOREIGN KEY (code_categorie)
        REFERENCES CATEGORIE(code_categorie)
        ON UPDATE CASCADE ON DELETE NO ACTION,
    -- Suppression interdite si référencée
    CONSTRAINT FK_ARTICLE_UNITE FOREIGN KEY (code_unite)
        REFERENCES UNITE(code_unite)
        ON UPDATE CASCADE ON DELETE NO ACTION
);

-- Séquence pour le numéro de dépôt
CREATE SEQUENCE SEQ_DEPOT AS INT START WITH 100 INCREMENT BY 1;
GO

-- Dépôts
CREATE TABLE DEPOT (
    num_depot   INT           NOT NULL CONSTRAINT DF_DEPOT_NUM DEFAULT (NEXT VALUE FOR SEQ_DEPOT),
    nom         VARCHAR(50)   NOT NULL,
    ville       VARCHAR(50)   NOT NULL,
    pays        VARCHAR(50)   NOT NULL,
    latitude    DECIMAL(9,6)  NULL,
    longitude   DECIMAL(9,6)  NULL,
    CONSTRAINT PK_DEPOT PRIMARY KEY (num_depot),
    CONSTRAINT CK_DEPOT_LAT  CHECK (latitude  BETWEEN -90  AND 90),
    CONSTRAINT CK_DEPOT_LONG CHECK (longitude BETWEEN -180 AND 180)
);

-- Mouvements de stock
CREATE TABLE MOUVEMENT (
    ref_article VARCHAR(20)  NOT NULL,
    num_depot   INT          NOT NULL,
    date_mvt    DATETIME2(0) NOT NULL,
    type_mvt    CHAR(3)      NOT NULL,
    qte         FLOAT        NOT NULL,
    CONSTRAINT PK_MOUVEMENT PRIMARY KEY (ref_article, num_depot, date_mvt),
    CONSTRAINT CK_MOUVEMENT_TYPE CHECK (type_mvt IN ('INV', 'MVT')),
    -- Un inventaire ne peut pas être négatif
    CONSTRAINT CK_MOUVEMENT_INV CHECK (type_mvt = 'MVT' OR qte >= 0),
    CONSTRAINT FK_MOUVEMENT_ARTICLE FOREIGN KEY (ref_article)
        REFERENCES ARTICLE(ref_article)
        ON UPDATE CASCADE ON DELETE NO ACTION,   -- suppression forcée gérée par l'appli
    CONSTRAINT FK_MOUVEMENT_DEPOT FOREIGN KEY (num_depot)
        REFERENCES DEPOT(num_depot)
        ON UPDATE NO ACTION ON DELETE NO ACTION  -- dépôt non supprimable s'il a des articles
);

-- Utilisateurs de l'application (aucun mot de passe en clair)
CREATE TABLE UTILISATEUR (
    login       VARCHAR(30)    NOT NULL,
    nom         VARCHAR(50)    NULL,
    sel         VARBINARY(16)  NOT NULL,   -- sel aléatoire propre au compte
    empreinte   VARBINARY(32)  NOT NULL,   -- SHA-256(sel + mot de passe)
    CONSTRAINT PK_UTILISATEUR PRIMARY KEY (login)
);

-- Index utiles pour les recherches multicritères
CREATE INDEX IX_ARTICLE_LIBELLE   ON ARTICLE(libelle);
CREATE INDEX IX_ARTICLE_FAB       ON ARTICLE(ref_fabricant);
CREATE INDEX IX_ARTICLE_CAT       ON ARTICLE(code_categorie);
CREATE INDEX IX_MOUVEMENT_DEPOT   ON MOUVEMENT(num_depot, ref_article, date_mvt);
CREATE INDEX IX_DEPOT_VILLE_PAYS  ON DEPOT(pays, ville);
GO

/* =====================================================================
   2. NIVEAU DE STOCK À UNE DATE DONNÉE
   Niveau = somme des quantités depuis le dernier INV (inclus) jusqu'à @date.
   Sans inventaire, on cumule tous les mouvements.
   Usage : SELECT * FROM dbo.fn_NiveauStock('2024-12-24 23:00:00');
   ===================================================================== */
CREATE FUNCTION dbo.fn_NiveauStock (@date DATETIME2(0))
RETURNS TABLE
AS
RETURN
    WITH DERNIER_INV AS (
        SELECT ref_article, num_depot, MAX(date_mvt) AS date_inv
        FROM MOUVEMENT
        WHERE type_mvt = 'INV' AND date_mvt <= @date
        GROUP BY ref_article, num_depot
    )
    SELECT m.ref_article,
           m.num_depot,
           SUM(m.qte) AS niveau
    FROM MOUVEMENT m
    LEFT JOIN DERNIER_INV i
           ON i.ref_article = m.ref_article AND i.num_depot = m.num_depot
    WHERE m.date_mvt <= @date
      AND (i.date_inv IS NULL OR m.date_mvt >= i.date_inv)
    GROUP BY m.ref_article, m.num_depot;
GO

-- Version détaillée (libellés, fabricant, catégorie, ville, pays) pour les listes
CREATE FUNCTION dbo.fn_NiveauStockDetail (@date DATETIME2(0))
RETURNS TABLE
AS
RETURN
    SELECT d.num_depot, d.nom AS nom_depot, d.ville, d.pays,
           a.ref_article, a.libelle AS libelle_article,
           f.ref_fabricant, f.nom_entreprise, f.marque,
           c.code_categorie, c.libelle AS libelle_categorie,
           a.code_unite,
           n.niveau
    FROM dbo.fn_NiveauStock(@date) n
    JOIN ARTICLE   a ON a.ref_article    = n.ref_article
    JOIN DEPOT     d ON d.num_depot      = n.num_depot
    JOIN FABRICANT f ON f.ref_fabricant  = a.ref_fabricant
    JOIN CATEGORIE c ON c.code_categorie = a.code_categorie;
GO

/* =====================================================================
   3. VUES
   ===================================================================== */

-- Niveau de stock à l'instant présent (liste de droite de FrArticle)
CREATE VIEW V_STOCK_ACTUEL AS
    SELECT * FROM dbo.fn_NiveauStockDetail(CAST(SYSDATETIME() AS DATETIME2(0)));
GO

-- Liste multicritère des articles
CREATE VIEW V_ARTICLE_DETAIL AS
    SELECT a.ref_article, a.libelle,
           a.ref_fabricant, f.nom_entreprise, f.marque,
           a.code_categorie, c.libelle AS libelle_categorie,
           a.code_unite, u.libelle AS libelle_unite
    FROM ARTICLE a
    JOIN FABRICANT f ON f.ref_fabricant  = a.ref_fabricant
    JOIN CATEGORIE c ON c.code_categorie = a.code_categorie
    JOIN UNITE     u ON u.code_unite     = a.code_unite;
GO

-- Lien article / dépôt (filtre « dépôt » de la liste des articles et inversement)
CREATE VIEW V_ARTICLE_DEPOT AS
    SELECT DISTINCT m.ref_article, m.num_depot
    FROM MOUVEMENT m;
GO

-- Cumul de stock actuel par article et par pays / ville
CREATE VIEW V_STOCK_PAR_VILLE AS
    SELECT pays, ville, ref_article, libelle_article, code_unite,
           SUM(niveau) AS niveau_total
    FROM V_STOCK_ACTUEL
    GROUP BY pays, ville, ref_article, libelle_article, code_unite;
GO

CREATE VIEW V_STOCK_PAR_PAYS AS
    SELECT pays, ref_article, libelle_article, code_unite,
           SUM(niveau) AS niveau_total
    FROM V_STOCK_ACTUEL
    GROUP BY pays, ref_article, libelle_article, code_unite;
GO

/* =====================================================================
   4. SÉCURITÉ : compte applicatif aux droits minimums
   (à adapter : changer le mot de passe avant usage)
   ===================================================================== */
USE master;
GO
IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'app_stock')
    CREATE LOGIN app_stock WITH PASSWORD = 'ChangeMoi!2025', CHECK_POLICY = ON,
        DEFAULT_DATABASE = gestionstock;
GO
USE gestionstock;
GO
CREATE USER app_stock FOR LOGIN app_stock;
GO
GRANT SELECT, INSERT, UPDATE, DELETE ON CATEGORIE TO app_stock;
GRANT SELECT, INSERT, UPDATE, DELETE ON FABRICANT TO app_stock;
GRANT SELECT, INSERT, UPDATE, DELETE ON UNITE     TO app_stock;
GRANT SELECT, INSERT, UPDATE, DELETE ON ARTICLE   TO app_stock;
GRANT SELECT, INSERT, UPDATE, DELETE ON DEPOT     TO app_stock;
GRANT SELECT, INSERT, UPDATE, DELETE ON MOUVEMENT TO app_stock;
GRANT SELECT, UPDATE                 ON UTILISATEUR TO app_stock;  -- changement de mot de passe
GRANT SELECT ON V_STOCK_ACTUEL     TO app_stock;
GRANT SELECT ON V_ARTICLE_DETAIL   TO app_stock;
GRANT SELECT ON V_ARTICLE_DEPOT    TO app_stock;
GRANT SELECT ON V_STOCK_PAR_VILLE  TO app_stock;
GRANT SELECT ON V_STOCK_PAR_PAYS   TO app_stock;
GRANT SELECT ON dbo.fn_NiveauStock       TO app_stock;
GRANT SELECT ON dbo.fn_NiveauStockDetail TO app_stock;
GRANT UPDATE ON OBJECT::dbo.SEQ_DEPOT TO app_stock;
GO

/* =====================================================================
   5. DONNÉES D'EXEMPLE
   ===================================================================== */

INSERT INTO UNITE (code_unite, libelle) VALUES
('UNI', 'Unité'),
('LIT', 'Litre'),
('MLT', 'Millilitre'),
('KGR', 'Kilogramme'),
('GRM', 'Gramme'),
('MET', 'Mètre');

INSERT INTO CATEGORIE (code_categorie, libelle) VALUES
('SMART', 'Smartphone'),
('TV',    'Téléviseur'),
('LEGUM', 'Légumes'),
('HYGIE', 'Hygiène'),
('ENTRE', 'Produits d''entretien'),
('QUINC', 'Quincaillerie'),
('BOISS', 'Boissons');

INSERT INTO FABRICANT (ref_fabricant, nom_entreprise, marque) VALUES
('APPLE',    'Apple Inc.',            'Apple'),
('SAMSUNG',  'Samsung Electronics',   'Samsung'),
('LG',       'LG Electronics',        'LG'),
('ULDOVE',   'Unilever',              'Dove'),
('ULREXONA', 'Unilever',              'Rexona'),
('ULCIF',    'Unilever',              'Cif'),
('BONDUEL',  'Bonduelle',             'Bonduelle'),
('DEKO',     'Deko Maison',           'Deko'),
('EVIAN',    'Danone',                'Evian');

INSERT INTO ARTICLE (ref_article, libelle, ref_fabricant, code_categorie, code_unite) VALUES
-- Déclinaisons iPhone 15 Pro (couleur x capacité, extrait)
('IP15P-OR-128',  'Téléphone iPhone 15 Pro Or 128 Go',    'APPLE',   'SMART', 'UNI'),
('IP15P-OR-256',  'Téléphone iPhone 15 Pro Or 256 Go',    'APPLE',   'SMART', 'UNI'),
('IP15P-NR-256',  'Téléphone iPhone 15 Pro Noir 256 Go',  'APPLE',   'SMART', 'UNI'),
('IP15P-BL-512',  'Téléphone iPhone 15 Pro Blanc 512 Go', 'APPLE',   'SMART', 'UNI'),
('GS24-NR-256',   'Téléphone Galaxy S24 Noir 256 Go',     'SAMSUNG', 'SMART', 'UNI'),
('TV-LG-OLED55',  'Téléviseur OLED 55 pouces',            'LG',      'TV',    'UNI'),
('TV-SS-QLED55',  'Téléviseur QLED 55 pouces',            'SAMSUNG', 'TV',    'UNI'),
('DOVE-GEL-250',  'Gel douche Dove 250 ml',               'ULDOVE',  'HYGIE', 'UNI'),
('REX-DEO-150',   'Déodorant Rexona 150 ml',              'ULREXONA','HYGIE', 'UNI'),
('CIF-CREME-VRAC','Crème à récurer Cif (vrac)',           'ULCIF',   'ENTRE', 'LIT'),
('BOND-PETPOIS',  'Petits pois extra-fins (vrac)',        'BONDUEL', 'LEGUM', 'KGR'),
('X079077',       'Tringle à rideau',                     'DEKO',    'QUINC', 'UNI'),
('EVIAN-150',     'Eau minérale Evian 1,5 L',             'EVIAN',   'BOISS', 'UNI');

-- Dépôt 818 de l'exemple du cahier des charges (numéro imposé)
INSERT INTO DEPOT (num_depot, nom, ville, pays, latitude, longitude) VALUES
(818, 'Dépôt Lyon Nord', 'Lyon', 'France', 45.790000, 4.850000);

-- Autres dépôts : numéro généré par la séquence
INSERT INTO DEPOT (nom, ville, pays, latitude, longitude) VALUES
('Entrepôt Paris Gennevilliers', 'Gennevilliers', 'France',   48.933000,  2.293000),
('Plateforme Lyon Sud',          'Lyon',          'France',   45.720000,  4.830000),
('Dépôt Marseille Port',         'Marseille',     'France',   43.330000,  5.350000),
('Lager Köln',                   'Köln',          'Allemagne',50.937500,  6.960300),
('Almacén Madrid',               'Madrid',        'Espagne',  40.416800, -3.703800);
-- => numéros 100 à 104

-- Scénario du cahier des charges (article X079077, dépôt 818)
INSERT INTO MOUVEMENT (ref_article, num_depot, date_mvt, type_mvt, qte) VALUES
('X079077', 818, '2024-12-22T16:32:23', 'INV',  7),
('X079077', 818, '2024-12-23T09:10:27', 'MVT', -4),
('X079077', 818, '2024-12-27T10:45:53', 'MVT',  5),
('X079077', 818, '2024-12-29T15:07:37', 'MVT', -2);

-- Autres mouvements
INSERT INTO MOUVEMENT (ref_article, num_depot, date_mvt, type_mvt, qte) VALUES
('IP15P-OR-128', 100, '2025-01-02T08:00:00', 'INV',  40),
('IP15P-OR-128', 100, '2025-01-05T14:20:00', 'MVT', -12),
('IP15P-OR-128', 100, '2025-01-10T09:00:00', 'MVT',  25),
('IP15P-NR-256', 100, '2025-01-02T08:00:00', 'INV',  30),
('IP15P-NR-256', 100, '2025-01-08T16:45:00', 'MVT',  -8),
('IP15P-OR-256', 101, '2025-01-03T10:00:00', 'INV',  15),
('IP15P-BL-512', 101, '2025-01-03T10:00:00', 'INV',   6),
('GS24-NR-256',  101, '2025-01-03T10:00:00', 'INV',  22),
('GS24-NR-256',  101, '2025-01-12T11:30:00', 'MVT', -10),
('TV-LG-OLED55', 102, '2025-01-04T07:30:00', 'INV',  12),
('TV-LG-OLED55', 102, '2025-01-15T13:00:00', 'MVT',  -3),
('TV-SS-QLED55', 102, '2025-01-04T07:30:00', 'INV',   9),
('TV-SS-QLED55', 103, '2025-01-06T09:00:00', 'INV',  20),
('DOVE-GEL-250', 100, '2025-01-02T08:00:00', 'INV', 500),
('DOVE-GEL-250', 100, '2025-01-09T10:15:00', 'MVT',-120),
('DOVE-GEL-250', 104, '2025-01-07T08:00:00', 'INV', 300),
('REX-DEO-150',  104, '2025-01-07T08:00:00', 'INV', 250),
('REX-DEO-150',  104, '2025-01-14T17:00:00', 'MVT', -75),
('CIF-CREME-VRAC',102,'2025-01-04T07:30:00', 'INV', 180.5),
('CIF-CREME-VRAC',102,'2025-01-11T15:40:00', 'MVT', -42.25),
('BOND-PETPOIS', 818, '2025-01-02T06:00:00', 'INV', 1250),
('BOND-PETPOIS', 818, '2025-01-06T06:00:00', 'MVT', -320.5),
('BOND-PETPOIS', 818, '2025-01-13T06:00:00', 'MVT',  800),
('EVIAN-150',    103, '2025-01-06T09:00:00', 'INV', 1200),
('EVIAN-150',    103, '2025-01-16T10:00:00', 'MVT', -480),
-- Article sans inventaire : uniquement des entrées/sorties
('EVIAN-150',    101, '2025-01-05T09:00:00', 'MVT',  600),
('EVIAN-150',    101, '2025-01-09T09:00:00', 'MVT', -150);

-- Utilisateur de test : login « admin », mot de passe « admin »
-- (sel aléatoire généré par SQL Server ; empreinte = SHA-256(sel + mot de passe))
DECLARE @sel VARBINARY(16) = CRYPT_GEN_RANDOM(16);
INSERT INTO UTILISATEUR (login, nom, sel, empreinte)
VALUES ('admin', 'Administrateur', @sel,
        HASHBYTES('SHA2_256', @sel + CAST('admin' AS VARBINARY(100))));
GO

/* =====================================================================
   6. REQUÊTES DE VÉRIFICATION (scénario du cahier des charges)
   Attendu : 7, 3, 6
   ===================================================================== */
-- SELECT niveau FROM dbo.fn_NiveauStock('2024-12-23T08:00:00') WHERE ref_article='X079077' AND num_depot=818;
-- SELECT niveau FROM dbo.fn_NiveauStock('2024-12-24T23:00:00') WHERE ref_article='X079077' AND num_depot=818;
-- SELECT niveau FROM dbo.fn_NiveauStock('2025-01-01T00:00:01') WHERE ref_article='X079077' AND num_depot=818;
-- SELECT * FROM V_STOCK_ACTUEL ORDER BY pays, ville, nom_depot, ref_article;