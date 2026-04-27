@"CREATE TABLE agendador.bookings_availables_times (
    id                      CHAR(36)    NOT NULL,
    booking_available       CHAR(36)    NOT NULL,
    time_begin              TIME        NOT NULL,
    time_end                TIME        NOT NULL,
    day_of_week             INT         NOT NULL,
    PRIMARY KEY (id),
    UNIQUE INDEX id_unique (id ASC) VISIBLE,
    INDEX fk_bookings_availables_times_bookings_availables_ix (bookings_availables ASC) VISIBLE,
    CONSTRAINT fk_bookings_availables_times_bookings_availables_id
        FOREIGN KEY (bookings_availables)
        REFERENCES agendador.bookings_availables (id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION)
ENGINE = InnoDB"