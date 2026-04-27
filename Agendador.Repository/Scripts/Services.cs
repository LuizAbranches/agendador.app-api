@"CREATE TABLE agendador.services (
    id              CHAR(36)        NOT NULL,
    establishment   CHAR(36)        NOT NULL,
    name            VARCHAR(45)     NOT NULL,
    description     VARCHAR(255)    NULL,
    duration        INT             NOT NULL,
    enabled         BIT             NOT NULL,
    PRIMARY KEY (id),
    UNIQUE INDEX id_unique (id ASC) VISIBLE,
    INDEX fk_services_establishments_ix (establishment ASC) INVISIBLE,
    CONSTRAINT fk_services_establishments_id
        FOREIGN KEY (establishment)
        REFERENCES agendador.establishments (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION
) ENGINE = InnoDB;"