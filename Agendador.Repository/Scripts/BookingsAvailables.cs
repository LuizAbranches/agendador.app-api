@"CREATE TABLE agendador.bookings_availables (
    id                CHAR(36)    NOT NULL,
    establishment     CHAR(36)    NOT NULL,
    date_begin        DATE        NOT NULL,
    date_end          DATE        NOT NULL,
    UNIQUE INDEX id_unique (id ASC) VISIBLE,
    INDEX fk_bookings_availables_establishments_ix (establishment ASC) VISIBLE,
    PRIMARY KEY (id),
    CONSTRAINT fk_bookings_availables_establishments_id
        FOREIGN KEY (establishment)
        REFERENCES agendador.establishments (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION)
ENGINE = InnoDB"