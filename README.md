\# PerpustakaanAPI



REST API untuk manajemen perpustakaan yang dibangun menggunakan ASP.NET Core Web API dengan database PostgreSQL.



\## Teknologi yang Digunakan



| Komponen | Teknologi |

|---|---|

| Bahasa | C# |

| Framework | ASP.NET Core Web API (.NET 8) |

| Database | PostgreSQL |

| ORM | Entity Framework Core 8 |

| Dokumentasi API | Swagger / OpenAPI |



\## Struktur Folder



PerpustakaanAPI/

├── Controllers/

│   ├── AuthorsController.cs

│   ├── BooksController.cs

│   └── LoansController.cs

├── Data/

│   └── AppDbContext.cs

├── Models/

│   ├── Author.cs

│   ├── Book.cs

│   └── Loan.cs

├── appsettings.json

├── Program.cs

└── database.sql







\## Langkah Instalasi









\### 1. Clone Repository

```bash

git clone https://github.com/USERNAME/PerpustakaanAPI.git

cd PerpustakaanAPI

```



\### 2. Install Dependencies

```bash

dotnet restore

```



\### 3. Import Database

\- Buka pgAdmin

\- Buat database baru bernama `perpustakaan\_db`

\- Buka Query Tool lalu jalankan file `database.sql`



\### 4. Konfigurasi Connection String

Buka file `appsettings.json` dan sesuaikan connection string:

```json

{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Host=localhost;Port=5432;Database=perpustakaan\_db;Username=postgres;Password=PASSWORD\_KAMU"

&#x20; }

}

```



\### 5. Jalankan Project

```bash

dotnet run

```

Atau tekan F5 di Visual Studio.



Swagger dapat diakses di: `https://localhost:PORT/swagger`



\## Daftar Endpoint



\### Authors

| Method | URL | Keterangan |

|---|---|---|

| GET | /api/Authors | Ambil semua data author |

| GET | /api/Authors/{id} | Ambil detail author by ID |

| POST | /api/Authors | Tambah author baru |

| PUT | /api/Authors/{id} | Update data author |

| DELETE | /api/Authors/{id} | Hapus author |



\### Books

| Method | URL | Keterangan |

|---|---|---|

| GET | /api/Books | Ambil semua data buku |

| GET | /api/Books/{id} | Ambil detail buku by ID |

| POST | /api/Books | Tambah buku baru |

| PUT | /api/Books/{id} | Update data buku |

| DELETE | /api/Books/{id} | Hapus buku |



\### Loans

| Method | URL | Keterangan |

|---|---|---|

| GET | /api/Loans | Ambil semua data peminjaman |

| GET | /api/Loans/{id} | Ambil detail peminjaman by ID |

| POST | /api/Loans | Tambah data peminjaman baru |

| PUT | /api/Loans/{id} | Kembalikan buku (update status) |

| DELETE | /api/Loans/{id} | Hapus data peminjaman |



\## Contoh Request \& Response



\### POST /api/Authors

Request:

```json

{

&#x20; "name": "Budi Darma",

&#x20; "nationality": "Indonesia"

}

```

Response:

```json

{

&#x20; "status": "success",

&#x20; "data": {

&#x20;   "id": 6,

&#x20;   "name": "Budi Darma",

&#x20;   "nationality": "Indonesia"

&#x20; }

}

```



\### POST /api/Loans

Request:

```json

{

&#x20; "bookId": 1,

&#x20; "borrowerName": "Andi",

&#x20; "loanDate": "2026-04-18"

}

```

Response:

```json

{

&#x20; "status": "success",

&#x20; "data": {

&#x20;   "id": 1,

&#x20;   "bookId": 1,

&#x20;   "borrowerName": "Andi",

&#x20;   "status": "borrowed"

&#x20; }

}

```



\## Video Presentasi

\[Link video presentasi]([https://youtu.be/wmpXgiKvK78](https://youtu.be/wmpXgiKvK78))

