@"CREATE TABLE agendador.establishments (
    id              CHAR(36)    NOT NULL,
    name            VARCHAR(45) NOT NULL,
    state           VARCHAR(2)  NULL,
    city            VARCHAR(45) NULL,
    street          VARCHAR(45) NULL,
    complement      VARCHAR(45) NULL,
    phone_number    VARCHAR(11) NULL,
    PRIMARY KEY (`id`),
    UNIQUE INDEX `id_unique` (`id` ASC) VISIBLE
) ENGINE = InnoDB;";