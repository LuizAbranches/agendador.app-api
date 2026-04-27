@"CREATE TABLE agendador.professionals (
    id              CHAR(36)    NOT NULL,
    establishment   CHAR(36)    NOT NULL,
    name            VARCHAR(45) NOT NULL,
    lastname        VARCHAR(45) NOT NULL,
    administrator   BIT         NOT NULL,
    enabled         BIT         NOT NULL,
    PRIMARY KEY (id),
    UNIQUE INDEX id_unique (id ASC) VISIBLE,
    INDEX fk_professionals_establishments_ix (establishment ASC) VISIBLE,
    CONSTRAINT fk_professionals_establishments
        FOREIGN KEY (establishment)
        REFERENCES agendador.establishments (id) 
        ON DELETE NO ACTION    
        ON UPDATE NO ACTION
) ENGINE = InnoDB"
