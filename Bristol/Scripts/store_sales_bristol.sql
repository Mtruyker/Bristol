CREATE TABLE IF NOT EXISTS categories
(
    id SERIAL PRIMARY KEY,
    name VARCHAR(150) NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS suppliers
(
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL UNIQUE,
    contact_phone VARCHAR(50) NOT NULL
);

CREATE TABLE IF NOT EXISTS employees
(
    id SERIAL PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    position VARCHAR(120) NOT NULL
);

CREATE TABLE IF NOT EXISTS products
(
    id SERIAL PRIMARY KEY,
    name VARCHAR(200) NOT NULL,
    sku VARCHAR(50) NOT NULL UNIQUE,
    unit_price NUMERIC(12, 2) NOT NULL CHECK (unit_price >= 0),
    stock_quantity INTEGER NOT NULL DEFAULT 0 CHECK (stock_quantity >= 0),
    reorder_level INTEGER NOT NULL DEFAULT 0 CHECK (reorder_level >= 0),
    category_id INTEGER NOT NULL REFERENCES categories(id)
);

CREATE TABLE IF NOT EXISTS purchase_invoices
(
    id SERIAL PRIMARY KEY,
    invoice_number VARCHAR(50) NOT NULL UNIQUE,
    invoice_date DATE NOT NULL,
    supplier_id INTEGER NOT NULL REFERENCES suppliers(id)
);

CREATE TABLE IF NOT EXISTS purchase_invoice_items
(
    id SERIAL PRIMARY KEY,
    quantity INTEGER NOT NULL CHECK (quantity > 0),
    unit_cost NUMERIC(12, 2) NOT NULL CHECK (unit_cost >= 0),
    purchase_invoice_id INTEGER NOT NULL REFERENCES purchase_invoices(id) ON DELETE CASCADE,
    product_id INTEGER NOT NULL REFERENCES products(id)
);

CREATE TABLE IF NOT EXISTS sales
(
    id SERIAL PRIMARY KEY,
    sale_date TIMESTAMP NOT NULL,
    total_amount NUMERIC(12, 2) NOT NULL CHECK (total_amount >= 0),
    employee_id INTEGER NOT NULL REFERENCES employees(id)
);

CREATE TABLE IF NOT EXISTS sale_items
(
    id SERIAL PRIMARY KEY,
    quantity INTEGER NOT NULL CHECK (quantity > 0),
    unit_price NUMERIC(12, 2) NOT NULL CHECK (unit_price >= 0),
    line_total NUMERIC(12, 2) NOT NULL CHECK (line_total >= 0),
    sale_id INTEGER NOT NULL REFERENCES sales(id) ON DELETE CASCADE,
    product_id INTEGER NOT NULL REFERENCES products(id)
);

CREATE INDEX IF NOT EXISTS ix_products_category_id ON products(category_id);
CREATE INDEX IF NOT EXISTS ix_purchase_invoices_supplier_id ON purchase_invoices(supplier_id);
CREATE INDEX IF NOT EXISTS ix_purchase_invoice_items_invoice_id ON purchase_invoice_items(purchase_invoice_id);
CREATE INDEX IF NOT EXISTS ix_purchase_invoice_items_product_id ON purchase_invoice_items(product_id);
CREATE INDEX IF NOT EXISTS ix_sales_employee_id ON sales(employee_id);
CREATE INDEX IF NOT EXISTS ix_sale_items_sale_id ON sale_items(sale_id);
CREATE INDEX IF NOT EXISTS ix_sale_items_product_id ON sale_items(product_id);
CREATE INDEX IF NOT EXISTS ix_employees_full_name ON employees(full_name);

INSERT INTO categories (name)
SELECT 'Крепкий алкоголь'
WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = 'Крепкий алкоголь');

INSERT INTO categories (name)
SELECT 'Вино и игристое'
WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = 'Вино и игристое');

INSERT INTO categories (name)
SELECT 'Пиво и слабоалкогольные напитки'
WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = 'Пиво и слабоалкогольные напитки');

INSERT INTO categories (name)
SELECT 'Закуски и снеки'
WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = 'Закуски и снеки');

INSERT INTO categories (name)
SELECT 'Товары повседневного спроса'
WHERE NOT EXISTS (SELECT 1 FROM categories WHERE name = 'Товары повседневного спроса');

INSERT INTO suppliers (name, contact_phone)
SELECT 'ООО АлкоТрейд Поволжье', '+7 (8452) 11-22-33'
WHERE NOT EXISTS (SELECT 1 FROM suppliers WHERE name = 'ООО АлкоТрейд Поволжье');

INSERT INTO suppliers (name, contact_phone)
SELECT 'ТД Винный Дом', '+7 (8452) 44-55-66'
WHERE NOT EXISTS (SELECT 1 FROM suppliers WHERE name = 'ТД Винный Дом');

INSERT INTO suppliers (name, contact_phone)
SELECT 'ООО СнекЛайн', '+7 (8452) 77-88-99'
WHERE NOT EXISTS (SELECT 1 FROM suppliers WHERE name = 'ООО СнекЛайн');

INSERT INTO employees (full_name, position)
SELECT 'Иванова Анна Сергеевна', 'Кассир-продавец'
WHERE NOT EXISTS (
    SELECT 1
    FROM employees
    WHERE full_name = 'Иванова Анна Сергеевна'
      AND position = 'Кассир-продавец'
);

INSERT INTO employees (full_name, position)
SELECT 'Петров Максим Игоревич', 'Администратор смены'
WHERE NOT EXISTS (
    SELECT 1
    FROM employees
    WHERE full_name = 'Петров Максим Игоревич'
      AND position = 'Администратор смены'
);

INSERT INTO employees (full_name, position)
SELECT 'Соколова Мария Дмитриевна', 'Старший продавец'
WHERE NOT EXISTS (
    SELECT 1
    FROM employees
    WHERE full_name = 'Соколова Мария Дмитриевна'
      AND position = 'Старший продавец'
);

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Водка Белая Березка 0.5л',
    'ALC-001',
    649.00,
    24,
    8,
    (SELECT id FROM categories WHERE name = 'Крепкий алкоголь')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'ALC-001');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Виски William Lawson''s 0.7л',
    'ALC-002',
    1399.00,
    15,
    6,
    (SELECT id FROM categories WHERE name = 'Крепкий алкоголь')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'ALC-002');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Коньяк Старейшина 5 лет 0.5л',
    'ALC-003',
    1190.00,
    11,
    5,
    (SELECT id FROM categories WHERE name = 'Крепкий алкоголь')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'ALC-003');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Вино Абхазское Лыхны 0.75л',
    'WIN-001',
    699.00,
    17,
    7,
    (SELECT id FROM categories WHERE name = 'Вино и игристое')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'WIN-001');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Игристое Santo Stefano Bianco 0.75л',
    'WIN-002',
    459.00,
    20,
    8,
    (SELECT id FROM categories WHERE name = 'Вино и игристое')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'WIN-002');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Пиво Bud 0.45л',
    'BER-001',
    89.00,
    46,
    16,
    (SELECT id FROM categories WHERE name = 'Пиво и слабоалкогольные напитки')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'BER-001');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Пиво Hoegaarden 0.45л',
    'BER-002',
    129.00,
    28,
    10,
    (SELECT id FROM categories WHERE name = 'Пиво и слабоалкогольные напитки')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'BER-002');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Чипсы Lay''s Сметана и зелень 140г',
    'SNK-001',
    139.00,
    30,
    12,
    (SELECT id FROM categories WHERE name = 'Закуски и снеки')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'SNK-001');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Арахис соленый 150г',
    'SNK-002',
    79.00,
    16,
    8,
    (SELECT id FROM categories WHERE name = 'Закуски и снеки')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'SNK-002');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Шоколад Alpen Gold темный 85г',
    'SNK-003',
    94.00,
    12,
    6,
    (SELECT id FROM categories WHERE name = 'Закуски и снеки')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'SNK-003');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Минеральная вода Borjomi 0.5л',
    'DAY-001',
    119.00,
    21,
    10,
    (SELECT id FROM categories WHERE name = 'Товары повседневного спроса')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'DAY-001');

INSERT INTO products (name, sku, unit_price, stock_quantity, reorder_level, category_id)
SELECT
    'Кофе Jacobs Monarch 95г',
    'DAY-002',
    269.00,
    9,
    6,
    (SELECT id FROM categories WHERE name = 'Товары повседневного спроса')
WHERE NOT EXISTS (SELECT 1 FROM products WHERE sku = 'DAY-002');

INSERT INTO purchase_invoices (invoice_number, invoice_date, supplier_id)
SELECT
    'ПН-1001',
    CURRENT_DATE - 5,
    s.id
FROM suppliers s
WHERE s.name = 'ООО АлкоТрейд Поволжье'
  AND NOT EXISTS (
      SELECT 1
      FROM purchase_invoices pi
      WHERE pi.invoice_number = 'ПН-1001'
  );

INSERT INTO purchase_invoice_items (quantity, unit_cost, purchase_invoice_id, product_id)
SELECT 12, 510.00, pi.id, p.id
FROM purchase_invoices pi
JOIN products p ON p.sku = 'ALC-001'
WHERE pi.invoice_number = 'ПН-1001'
  AND NOT EXISTS (
      SELECT 1
      FROM purchase_invoice_items x
      WHERE x.purchase_invoice_id = pi.id
        AND x.product_id = p.id
  );

INSERT INTO purchase_invoice_items (quantity, unit_cost, purchase_invoice_id, product_id)
SELECT 24, 61.00, pi.id, p.id
FROM purchase_invoices pi
JOIN products p ON p.sku = 'BER-001'
WHERE pi.invoice_number = 'ПН-1001'
  AND NOT EXISTS (
      SELECT 1
      FROM purchase_invoice_items x
      WHERE x.purchase_invoice_id = pi.id
        AND x.product_id = p.id
  );

INSERT INTO purchase_invoice_items (quantity, unit_cost, purchase_invoice_id, product_id)
SELECT 18, 92.00, pi.id, p.id
FROM purchase_invoices pi
JOIN products p ON p.sku = 'SNK-001'
WHERE pi.invoice_number = 'ПН-1001'
  AND NOT EXISTS (
      SELECT 1
      FROM purchase_invoice_items x
      WHERE x.purchase_invoice_id = pi.id
        AND x.product_id = p.id
  );

INSERT INTO sales (sale_date, total_amount, employee_id)
SELECT
    NOW() - INTERVAL '1 day',
    897.00,
    e.id
FROM employees e
WHERE e.full_name = 'Иванова Анна Сергеевна'
  AND NOT EXISTS (
      SELECT 1
      FROM sales s
      WHERE s.employee_id = e.id
        AND s.total_amount = 897.00
  );

INSERT INTO sale_items (quantity, unit_price, line_total, sale_id, product_id)
SELECT 1, 699.00, 699.00, s.id, p.id
FROM sales s
JOIN employees e ON e.id = s.employee_id
JOIN products p ON p.sku = 'WIN-001'
WHERE e.full_name = 'Иванова Анна Сергеевна'
  AND s.total_amount = 897.00
  AND NOT EXISTS (
      SELECT 1
      FROM sale_items x
      WHERE x.sale_id = s.id
        AND x.product_id = p.id
  );

INSERT INTO sale_items (quantity, unit_price, line_total, sale_id, product_id)
SELECT 1, 79.00, 79.00, s.id, p.id
FROM sales s
JOIN employees e ON e.id = s.employee_id
JOIN products p ON p.sku = 'SNK-002'
WHERE e.full_name = 'Иванова Анна Сергеевна'
  AND s.total_amount = 897.00
  AND NOT EXISTS (
      SELECT 1
      FROM sale_items x
      WHERE x.sale_id = s.id
        AND x.product_id = p.id
  );

INSERT INTO sale_items (quantity, unit_price, line_total, sale_id, product_id)
SELECT 1, 119.00, 119.00, s.id, p.id
FROM sales s
JOIN employees e ON e.id = s.employee_id
JOIN products p ON p.sku = 'DAY-001'
WHERE e.full_name = 'Иванова Анна Сергеевна'
  AND s.total_amount = 897.00
  AND NOT EXISTS (
      SELECT 1
      FROM sale_items x
      WHERE x.sale_id = s.id
        AND x.product_id = p.id
  );

COMMENT ON TABLE categories IS 'Категории товаров магазина Бристоль';
COMMENT ON TABLE suppliers IS 'Поставщики товаров';
COMMENT ON TABLE employees IS 'Сотрудники магазина';
COMMENT ON TABLE products IS 'Товары и складские остатки';
COMMENT ON TABLE purchase_invoices IS 'Приходные накладные';
COMMENT ON TABLE purchase_invoice_items IS 'Строки приходных накладных';
COMMENT ON TABLE sales IS 'Продажи';
COMMENT ON TABLE sale_items IS 'Строки продаж';
