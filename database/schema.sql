CREATE DATABASE IF NOT EXISTS car_manager
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE car_manager;

CREATE TABLE IF NOT EXISTS hersteller (
    id   INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS modell (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    hersteller_id INT NOT NULL,
    name          VARCHAR(100) NOT NULL,
    CONSTRAINT uq_modell_hersteller_name UNIQUE (hersteller_id, name),
    CONSTRAINT fk_modell_hersteller
        FOREIGN KEY (hersteller_id) REFERENCES hersteller (id)
);

CREATE TABLE IF NOT EXISTS halter (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    name    VARCHAR(100) NOT NULL,
    adresse VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS fahrzeug (
    id                INT AUTO_INCREMENT PRIMARY KEY,
    fahrgestellnummer CHAR(17) NOT NULL UNIQUE,
    modell_id         INT NOT NULL,
    halter_id         INT NOT NULL,
    kennzeichen       VARCHAR(15),
    erstzulassung     DATE,
    CONSTRAINT fk_fahrzeug_modell
        FOREIGN KEY (modell_id) REFERENCES modell (id),
    CONSTRAINT fk_fahrzeug_halter
        FOREIGN KEY (halter_id) REFERENCES halter (id)
);

CREATE TABLE IF NOT EXISTS kraftstoffart (
    id   INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS tankfuellung (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    fahrzeug_id      INT NOT NULL,
    kraftstoffart_id INT NOT NULL,
    datum            DATE NOT NULL,
    kilometerstand   INT NOT NULL,
    liter            DECIMAL(6,2) NOT NULL,
    preis            DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_tankfuellung_fahrzeug
        FOREIGN KEY (fahrzeug_id) REFERENCES fahrzeug (id),
    CONSTRAINT fk_tankfuellung_kraftstoffart
        FOREIGN KEY (kraftstoffart_id) REFERENCES kraftstoffart (id)
);

CREATE TABLE IF NOT EXISTS wartung (
    id             INT AUTO_INCREMENT PRIMARY KEY,
    fahrzeug_id    INT NOT NULL,
    datum          DATE NOT NULL,
    kilometerstand INT NOT NULL,
    beschreibung   VARCHAR(500) NOT NULL,
    preis          DECIMAL(10,2) NOT NULL,
    CONSTRAINT fk_wartung_fahrzeug
        FOREIGN KEY (fahrzeug_id) REFERENCES fahrzeug (id)
);
