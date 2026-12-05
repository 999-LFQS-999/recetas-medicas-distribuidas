# Sistema Distribuido de Recetas Médicas en Línea (4 Protocolos · 4 Lenguajes)

Ecosistema distribuido heterogéneo que integra **REST (Laravel 12 / PHP)**, **GraphQL (Node.js + Express + MySQL2)**, **Sockets TCP (Java 17 Maven)** y **SOAP ASMX + Aplicaciones Windows Forms (C# / .NET)** para la emisión médica, consulta por pacientes y despacho farmacéutico de recetas médicas.

---

## Arquitectura de Servicios

```text
  [ModuloMedico (C# WinForms)]
      ├── 1. Verificar CI ──────► [ServicioSEGIP (C# SOAP ASMX :56117)]
      └── 2. Emitir Receta ─────► [central-rest (Laravel 12 REST :8000)] ──► MySQL (db_recetas)
                                                                                 ▲     ▲
  [cliente.html (HTML + Fetch)] ──► GET /api/receta/{ci} ────────────────────────┘     │
                                                                                       │
  [ModuloFarmacia (C# WinForms)]                                                       │
      ├── 1. Consultar Receta ──► [central-graphql (Node.js GraphQL :4000)] ───────────┘
      └── 2. Vender (TCP) ──────► [ServidorSocketsRecetas (Java TCP :5000)] ───────────┘
```

| Componente | Tecnología y Rol | Endpoint / Puerto |
| :--- | :--- | :--- |
| **`central-rest/`** | **Laravel 12 (PHP 8.2+) REST API:** Emisión y consulta (`POST /api/receta`, `GET /api/receta/{ci}`), modelo `Receta`, migración, factory y seeder incluidos | `http://127.0.0.1:8000/api/receta` |
| **`central-graphql/`** | **Node.js + Express + GraphQL:** Consultas flexibles (`consultarReceta`, `recetasPorCI`, `listarRecetas`) sobre `db_recetas` | `http://localhost:4000/graphql` |
| **`ServidorSocketsRecetas/`** | **Java + Maven Sockets TCP:** Procesa `VENDER:<CODIGO>` validando estado en MySQL y actualizando `"emitida"` → `"vendida"` | `localhost:5000` (TCP) |
| **`ServicioSEGIP/`** | **C# SOAP ASMX:** Expone `[WebMethod] bool verificarCI(string ci)` | `http://localhost:56117/SegipService.asmx` |
| **`ModuloMedico/`** | **C# Windows Forms:** Valida paciente vía SOAP y emite receta vía REST | Desktop Client |
| **`ModuloFarmacia/`** | **C# Windows Forms:** Verifica receta vía GraphQL y confirma venta por Socket TCP | Desktop Client |
| **`cliente.html`** | **HTML + Fetch JS:** Portal web del paciente para consultar estado de recetas | Browser |

---

## Puesta en Marcha

### 1. Base de Datos MySQL (`db_recetas`)
```sql
CREATE DATABASE IF NOT EXISTS db_recetas;
```
*(Opcional: importa `db_recetas.sql` como estructura base).*

### 2. Backend REST (`central-rest`)
```bash
cd central-rest
cp .env.example .env
composer install
php artisan key:generate
php artisan migrate:fresh --seed
php artisan serve
```

### 3. Backend GraphQL (`central-graphql`)
```bash
cd central-graphql
npm install
node index.js
```

### 4. Servidor Sockets TCP (`ServidorSocketsRecetas`)
Compila y ejecuta `ServidorTCP.java` con Maven / NetBeans en el puerto `5000`.

### 5. Servicios y Clientes C# (Visual Studio)
1. Inicia `ServicioSEGIP/ServicioSEGIP.sln` (`:56117`).
2. Ejecuta `ModuloMedico` para emitir recetas y `ModuloFarmacia` para validar/vender.
3. Abre `cliente.html` en el navegador para consultar por CI o código único.
