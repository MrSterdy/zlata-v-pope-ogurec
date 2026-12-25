CREATE TABLE categories (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL
);

CREATE TABLE products (
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    category_id INT NOT NULL REFERENCES categories(id),
    unit VARCHAR(30) NOT NULL,
    min_stock INT NOT NULL DEFAULT 0,
    current_stock INT NOT NULL DEFAULT 0
);

CREATE TABLE warehouses (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    address VARCHAR(250) NOT NULL
);

CREATE TABLE storage_zones (
    id SERIAL PRIMARY KEY,
    warehouse_id INT NOT NULL REFERENCES warehouses(id),
    name VARCHAR(100) NOT NULL,
    description VARCHAR(250)
);

CREATE TABLE suppliers (
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    phone VARCHAR(50) NOT NULL,
    email VARCHAR(150) NOT NULL
);

CREATE TABLE employees (
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(150) NOT NULL,
    position VARCHAR(100)
);

CREATE TABLE supplies (
    id SERIAL PRIMARY KEY,
    supply_date DATE NOT NULL,
    supplier_id INT NOT NULL REFERENCES suppliers(id),
    employee_id INT NOT NULL REFERENCES employees(id)
);

CREATE TABLE supply_items (
    id SERIAL PRIMARY KEY,
    supply_id INT NOT NULL REFERENCES supplies(id),
    product_id INT NOT NULL REFERENCES products(id),
    quantity INT NOT NULL,
    price NUMERIC(12, 2) NOT NULL
);
