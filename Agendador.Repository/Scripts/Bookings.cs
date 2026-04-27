@"CREATE TABLE agendador.bookings (
    id                  CHAR(36)    NOT NULL,
    establishment       CHAR(36)    NOT NULL,
    time_begin          TIME        NOT NULL,
    time_end            TIME        NOT NULL,
    user_id             INT         NULL,
    user_name           VARCHAR(45) NULL,
    user_phone_number   VARCHAR(10) NULL,
    service             INT         NOT NULL,
    type                INT         NOT NULL,
    PRIMARY KEY (id),
    UNIQUE INDEX id_unique (id ASC) VISIBLE,
    INDEX fk_bookings_establishments_ix (establishment ASC) VISIBLE,
    CONSTRAINT fk_bookings_establishments_id
        FOREIGN KEY (establishment)
        REFERENCES agendador.establishments (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION)
ENGINE = InnoDB"