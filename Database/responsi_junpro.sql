-- =====================================================
-- Responsi Junior Project - Developer Team Performance Tracker
-- Database: PostgreSQL
--
-- STEP 1: Create the database first (run this alone, in the "postgres" db):
--     CREATE DATABASE responsi_junpro;
--
-- STEP 2: Connect to responsi_junpro, then run everything below.
-- =====================================================

DROP TABLE IF EXISTS developer;
DROP TABLE IF EXISTS project;

-- -----------------------------------------------------
-- Table: project  (the "one" side of the relationship)
-- -----------------------------------------------------
CREATE TABLE project (
    id_project    SERIAL PRIMARY KEY,
    project_name  VARCHAR(100) NOT NULL,
    client        VARCHAR(100) NOT NULL,
    budget        NUMERIC(15, 2) NOT NULL CHECK (budget >= 0)
);

-- -----------------------------------------------------
-- Table: developer  (the "many" side - many developers can work on one project)
-- -----------------------------------------------------
CREATE TABLE developer (
    id_dev              SERIAL PRIMARY KEY,
    id_project          INT NOT NULL,
    dev_name            VARCHAR(100) NOT NULL,
    contract_status     VARCHAR(20) NOT NULL
                        CHECK (contract_status IN ('Fulltime', 'Freelance')),
    features_completed  INT NOT NULL DEFAULT 0 CHECK (features_completed >= 0),
    bug_count           INT NOT NULL DEFAULT 0 CHECK (bug_count >= 0),
    CONSTRAINT fk_developer_project
        FOREIGN KEY (id_project) REFERENCES project (id_project)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

-- -----------------------------------------------------
-- Fixed project data (from Figure 2)
-- -----------------------------------------------------
INSERT INTO project (project_name, client, budget) VALUES
('Web Company Profile',  'CV Sejahtera',          8000000),
('QR Parking System',    'Transportation Agency', 15000000),
('IoT Agriculture App',  'Tani Maju Indonesia',   25000000),
('E-Commerce Startup',   'PT Maju Mundur',        100000000),
('AI Fraud Detection',   'Unicorn Fintech',       150000000);

-- -----------------------------------------------------
-- At least 5 developers (requirement no. 5)
-- -----------------------------------------------------
INSERT INTO developer (id_project, dev_name, contract_status, features_completed, bug_count) VALUES
(1, 'Andi Pratama',    'Fulltime',  12, 2),
(2, 'Siti Rahmawati',  'Freelance',  8, 1),
(3, 'Budi Santoso',    'Fulltime',  15, 4),
(4, 'Dewi Lestari',    'Freelance', 20, 3),
(5, 'Rizky Hidayat',   'Fulltime',  10, 0),
(4, 'Nadia Putri',     'Fulltime',   7, 5);

-- Check the result
SELECT d.dev_name, d.contract_status, p.project_name, d.features_completed, d.bug_count
FROM developer d
JOIN project p ON d.id_project = p.id_project
ORDER BY d.id_dev;
