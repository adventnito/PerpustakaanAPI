-- =====================
-- TABLE: authors
-- =====================
CREATE TABLE authors (
    id SERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    nationality VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- =====================
-- TABLE: books
-- =====================
CREATE TABLE books (
    id SERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    author_id INT NOT NULL,
    genre VARCHAR(50),
    stock INT NOT NULL DEFAULT 0,
    published_year INT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_author FOREIGN KEY (author_id) REFERENCES authors(id)
);

-- =====================
-- TABLE: loans
-- =====================
CREATE TABLE loans (
    id SERIAL PRIMARY KEY,
    book_id INT NOT NULL,
    borrower_name VARCHAR(100) NOT NULL,
    loan_date DATE NOT NULL DEFAULT CURRENT_DATE,
    return_date DATE,
    status VARCHAR(20) NOT NULL DEFAULT 'borrowed',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_book FOREIGN KEY (book_id) REFERENCES books(id)
);

-- =====================
-- INDEX
-- =====================
CREATE INDEX idx_books_author_id ON books(author_id);
CREATE INDEX idx_loans_book_id ON loans(book_id);
CREATE INDEX idx_loans_status ON loans(status);

-- =====================
-- SAMPLE DATA: authors
-- =====================
INSERT INTO authors (name, nationality) VALUES
('Andrea Hirata', 'Indonesia'),
('Pramoedya Ananta Toer', 'Indonesia'),
('J.K. Rowling', 'Inggris'),
('Tere Liye', 'Indonesia'),
('George Orwell', 'Inggris');

-- =====================
-- SAMPLE DATA: books
-- =====================
INSERT INTO books (title, author_id, genre, stock, published_year) VALUES
('Laskar Pelangi', 1, 'Novel', 5, 2005),
('Bumi Manusia', 2, 'Novel Sejarah', 3, 1980),
('Harry Potter and the Sorcerers Stone', 3, 'Fantasy', 4, 1997),
('Hujan', 4, 'Novel', 6, 2016),
('1984', 5, 'Dystopia', 2, 1949);

-- =====================
-- SAMPLE DATA: loans
-- =====================
INSERT INTO loans (book_id, borrower_name, loan_date, return_date, status) VALUES
(1, 'Budi Santoso', '2025-01-10', '2025-01-20', 'returned'),
(2, 'Siti Rahayu', '2025-02-01', NULL, 'borrowed'),
(3, 'Andi Pratama', '2025-02-15', '2025-02-25', 'returned'),
(4, 'Dewi Lestari', '2025-03-01', NULL, 'borrowed'),
(5, 'Reza Firmansyah', '2025-03-10', NULL, 'borrowed');