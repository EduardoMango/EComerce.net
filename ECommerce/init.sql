CREATE TABLE ecommerce.products (
                                    id SERIAL PRIMARY KEY,
                                    name VARCHAR(150) NOT NULL,
                                    price NUMERIC(12, 2) NOT NULL DEFAULT 0.00,
                                    stock INT NOT NULL DEFAULT 0,
                                    is_available BOOLEAN NOT NULL DEFAULT TRUE,
                                    description TEXT,
                                    category_id INT REFERENCES categories(id)
);

CREATE TABLE ecommerce.categories (
                                      id SERIAL PRIMARY KEY,
                                      name VARCHAR(150) NOT NULL,
                                      description TEXT
);

CREATE TABLE ecommerce.users (
                                 id SERIAL PRIMARY KEY,
                                 username VARCHAR(30) NOT NULL UNIQUE,
                                 password VARCHAR(256) NOT NULL,
                                 creation_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                                 is_active BOOLEAN NOT NULL DEFAULT TRUE,
                                 role varchar(15) NOT NULL DEFAULT 'user'
);

