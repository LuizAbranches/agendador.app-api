@"CREATE TABLE agendador.users (
    id            CHAR(36)        NOT NULL,
    name          VARCHAR(45)     NOT NULL,
    last_name     VARCHAR(45)     NULL,
    phone_number  VARCHAR(11)     NULL,
    email         VARCHAR(100)    NULL,
    birth_date    DATE            NULL,
    keyword       VARCHAR(20)     NULL,
    PRIMARY KEY (id),
    UNIQUE INDEX id_unique (id ASC) VISIBLE)
ENGINE = InnoDB"