<div align="center">

<img src="https://capsule-render.vercel.app/api?type=waving&color=0:0F172A,50:0369A1,100:14B8A6&height=200&section=header&text=Recetas%20M%C3%A9dicas%20Distribuidas&fontSize=40&fontColor=F8FAFC&desc=4%20Protocolos%20%28REST%2C%20GraphQL%2C%20Sockets%20TCP%2C%20SOAP%29%20%C2%B7%204%20Lenguajes&descSize=16&descColor=CCFBF1" width="100%" />

# 🏥 Sistema Distribuido de Recetas Médicas en Línea

[![Laravel](https://img.shields.io/badge/REST-Laravel%2012%20%28PHP%29-FF2D20?logo=laravel&logoColor=white&style=for-the-badge)](central-rest/) [![GraphQL](https://img.shields.io/badge/GraphQL-Node.js%20%2B%20Express-E10098?logo=graphql&logoColor=white&style=for-the-badge)](central-graphql/) [![Java](https://img.shields.io/badge/TCP%20Sockets-Java%2017%20Maven-ED8B00?logo=openjdk&logoColor=white&style=for-the-badge)](ServidorSocketsRecetas/) [![CSharp](https://img.shields.io/badge/SOAP%20%26%20Desktop-C%23%20WinForms%20%2B%20ASMX-512BD4?logo=dotnet&logoColor=white&style=for-the-badge)](ServicioSEGIP/) [![MySQL](https://img.shields.io/badge/Database-MySQL%20%28db__recetas%29-4479A1?logo=mysql&logoColor=white&style=for-the-badge)](db_recetas.sql)

</div>

---

### 🌟 Resumen Ejecutivo & Interoperabilidad Multi-Lenguaje

**Recetas Médicas Distribuidas** demuestra la interoperabilidad real de sistemas heterogéneos integrando **cuatro protocolos de comunicación distintos (`REST`, `GraphQL`, `Sockets TCP`, `SOAP ASMX`)** escritos en **cuatro lenguajes (`PHP`, `JavaScript`, `Java`, `C#`)** sobre una fuente única de verdad en **MySQL (`db_recetas`)** para cubrir el ciclo completo de prescripción médica, verificación de identidad ciudadana, consulta del paciente y despacho farmacéutico sin doble dispensación.

---

## 🏛️ Arquitectura de 4 Protocolos y 4 Lenguajes

```mermaid
flowchart TD
    subgraph Clientes["APLICACIONES CLIENTE"]
        M["ModuloMedico (C# WinForms)"]
        F["ModuloFarmacia (C# WinForms)"]
        W["cliente.html (Portal Web Paciente XSS-Safe)"]
    end

    subgraph Servicios["SERVICIOS DISTRIBUIDOS POR PROTOCOLO"]
        S1["ServicioSEGIP (:56117) C# SOAP ASMX"]
        S2["central-rest (:8000) Laravel 12 REST"]
        S3["central-graphql (:4000) Node.js GraphQL"]
        S4["ServidorSocketsRecetas (:5000) Java TCP"]
    end

    DB[("MySQL db_recetas (:3306)")]

    M -->|1. SOAP verificarCI| S1
    M -->|2. REST POST /api/receta| S2
    W -->|REST GET /api/receta/ci| S2
    F -->|1. GraphQL consultarReceta| S3
    F -->|2. Socket TCP VENDER:CODIGO| S4

    S2 --> DB
    S3 --> DB
    S4 --> DB

    classDef cli fill:#1E293B,stroke:#38BDF8,stroke-width:2px,color:#F1F5F9;
    classDef svc fill:#311042,stroke:#EC4899,stroke-width:2px,color:#F1F5F9;
    classDef db fill:#064E3B,stroke:#10B981,stroke-width:2px,color:#F1F5F9;

    class M,F,W cli;
    class S1,S2,S3,S4 svc;
    class DB db;
```

---

## 🔀 Flujo End-to-End: Emisión Médica ➔ Consulta Paciente ➔ Venta Farmacia

```mermaid
sequenceDiagram
    autonumber
    actor Med as Médico (ModuloMedico C#)
    participant SOAP as ServicioSEGIP (SOAP :56117)
    participant REST as central-rest (Laravel :8000)
    participant GQL as central-graphql (Node :4000)
    participant TCP as ServidorSocketsRecetas (Java :5000)
    participant DB as MySQL (db_recetas)

    Med->>SOAP: verificarCI(ci_paciente)
    SOAP-->>Med: Identidad válida (bool)
    Med->>REST: POST /api/receta (código, CI, diagnóstico, fármacos)
    REST->>DB: Inserta receta en estado 'emitida'
    Note over GQL,DB: Farmacia verifica receta antes de vender
    GQL->>DB: query consultarReceta (try/finally connection.end)
    DB-->>GQL: Estado actual == 'emitida'
    GQL-->>TCP: Autoriza envío TCP VENDER:REC-001
    TCP->>DB: Valida estado y actualiza 'emitida' -> 'vendida'
```

---

## ⚙️ Matriz de Servicios & Correcciones Aplicadas

| Componente | Tecnología y Responsabilidad | Puerto / Endpoint |
| :--- | :--- | :---: |
| **`central-rest/`** | **Laravel 12 REST API:** Emisión/consulta (`POST /api/receta`, `GET /api/receta/{ci}`), modelo, migración, factory y seeder incluidos. | `http://127.0.0.1:8000/api/receta` |
| **`central-graphql/`** | **Node.js + Express + GraphQL:** Consultas `consultarReceta`, `recetasPorCI` y `listarRecetas` con `try/finally connection.end()` y env vars DB. | `http://localhost:4000/graphql` |
| **`ServidorSocketsRecetas/`** | **Java 17 Sockets TCP:** Escucha `VENDER:<CODIGO>` desde Farmacia y cambia estado `"emitida"` → `"vendida"`. | `localhost:5000` (TCP) |
| **`ServicioSEGIP/`** | **C# SOAP ASMX:** Expone `[WebMethod] public bool verificarCI(string ci)`. | `http://localhost:56117/SegipService.asmx` |
| **`ModuloMedico/` · `ModuloFarmacia/`** | Aplicaciones **Windows Forms C#** conectadas al ecosistema heterogéneo. | Desktop Clients |
| **`cliente.html`** | Portal web del paciente con `escapeHtml()` contra XSS al renderizar diagnósticos/recetas. | Browser |

---

## 🚀 Puesta en Marcha Paso a Paso

```bash
# 1. Crear base de datos en MySQL (:3306)
mysql -u root -e "CREATE DATABASE IF NOT EXISTS db_recetas;"

# 2. Central REST (Laravel 12)
cd central-rest
cp .env.example .env
composer install
php artisan key:generate
php artisan migrate:fresh --seed
php artisan serve

# 3. Central GraphQL (Node.js)
cd ../central-graphql
npm install
node index.js
```

4. Compila y ejecuta `ServidorSocketsRecetas` (`ServidorTCP.java` en puerto `5000`).
5. Abre `ServicioSEGIP`, `ModuloMedico` y `ModuloFarmacia` en Visual Studio y abre `cliente.html` en el navegador.
