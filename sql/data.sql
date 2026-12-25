INSERT INTO categories (name) VALUES
('Электроника'),
('Инструменты'),
('Расходные материалы');

INSERT INTO products (name, category_id, unit, min_stock, current_stock) VALUES
('Кабель витая пара 100м', 1, 'бухта', 5, 18),
('Коммутатор 8 портов', 1, 'шт', 3, 10),
('Перфоратор SDS+', 2, 'шт', 2, 6),
('Саморезы 3.5x35', 3, 'уп', 20, 45);

INSERT INTO warehouses (name, address) VALUES
('Центральный склад', 'г. Москва, ул. Складская, д. 12'),
('Северный склад', 'г. Москва, Дмитровское ш., д. 88');

INSERT INTO storage_zones (warehouse_id, name, description) VALUES
(1, 'Зона A1', 'Электроника и сетевое оборудование'),
(1, 'Зона B2', 'Крупногабаритный инструмент'),
(2, 'Зона C1', 'Крепёж и расходные материалы');

INSERT INTO suppliers (name, phone, email) VALUES
('ООО ТехноСнаб', '+7 (495) 111-22-33', 'sales@tehnosnab.ru'),
('АО ПромПоставка', '+7 (495) 444-55-66', 'info@prompostavka.ru');

INSERT INTO employees (full_name, position) VALUES
('Иванов Иван Иванович', 'Кладовщик'),
('Петрова Анна Сергеевна', 'Менеджер по закупкам');

INSERT INTO supplies (supply_date, supplier_id, employee_id) VALUES
('2026-12-20', 1, 1),
('2026-12-22', 2, 2);

INSERT INTO supply_items (supply_id, product_id, quantity, price) VALUES
(1, 1, 5, 3200.00),
(1, 2, 4, 2450.00),
(2, 4, 15, 380.00);
