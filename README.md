# 📋 RegisPostu

**RegisPostu** es una aplicación de escritorio desarrollada en **C# (.NET 10)** con **Windows Forms** diseñada para gestionar y hacer seguimiento a tus postulaciones laborales de manera centralizada y ordenada.

## ✨ Funcionalidades principales

* **Gestión de Postulaciones:** Registro, consulta y seguimiento de cada postulación realizada.
* **Administración de Empresas:** Control de las compañías a las que te has postulado.
* **Portales / Sitios Web:** Registro de las plataformas de empleo donde encontraste cada oferta (LinkedIn, Computrabajo, Get on Board, etc.).
* **Estados de Postulación:** Seguimiento del progreso de cada proceso (*Postulado, CV Visto, Llamado, Agenda entrevista, Seleccionado, No considerado, Proceso finalizado*).
* **Registro de Errores:** Generación de logs locales (`errores_sistema.txt`) para facilitar el diagnóstico de fallos.

## 🏗️ Arquitectura del proyecto

El proyecto está organizado siguiendo una **arquitectura en capas** para separar responsabilidades y facilitar el mantenimiento:

```
RegisPostu/
├── RegisPostu/          # Capa de Presentación (Windows Forms, interfaz gráfica y App.config)
├── CapaNegocio/         # Lógica de negocio y validaciones (PostuNegocio, CompanyNegocio, etc.)
├── CapaDatos/           # Acceso a datos y contexto de EF Core (RegisPostuContext, repositorios)
├── CapaEntidades/       # Modelos y entidades del dominio (postulacion, company, WebSite, EstadoPostu)
├── CapaSoporte/         # Utilidades y soporte transversal
├── script_bd.sql        # Script de creación de la base de datos y estados iniciales
└── RegisPostu.slnx      # Archivo de solución
```

## 🛠️ Tecnologías utilizadas

* **Lenguaje:** C#
* **Framework:** .NET 10 (`net10.0-windows` / `net10.0`)
* **Interfaz gráfica:** Windows Forms (WinForms)
* **ORM / Acceso a datos:** Entity Framework Core & `Microsoft.Data.SqlClient`
* **Base de datos:** Microsoft SQL Server

## 📋 Requisitos previos

Antes de ejecutar el proyecto en tu máquina local, asegúrate de contar con:

1. [**.NET 10 SDK**](https://dotnet.microsoft.com/download) instalado.
2. **Visual Studio 2022 / 2026** (con la carga de trabajo *Desarrollo de escritorio de .NET*).
3. **SQL Server** (Express, Developer o LocalDB) y **SQL Server Management Studio (SSMS)**.

## 🚀 Instalación y configuración

1. **Clona el repositorio:**

   ```bash
   git clone https://github.com/terba1/RegisPostu.git
   cd RegisPostu
   ```

2. **Crea la base de datos:**
   * Abre **SQL Server Management Studio (SSMS)** y conéctate a tu instancia local.
   * Abre y ejecuta el archivo `script_bd.sql` incluido en la raíz del repositorio. Esto creará la base de datos `REGIS_POSTU_DB`, todas las tablas con sus relaciones y los estados de postulación por defecto.

3. **Configura la cadena de conexión:**
   Abre el archivo `RegisPostu/App.config` y reemplaza `TU_SERVIDOR` por el nombre de tu instancia local de SQL Server:

   ```xml
   <?xml version="1.0" encoding="utf-8" ?>
   <configuration>
       <connectionStrings>
           <add name="CadenaDeConexionRegisPostu"
                connectionString="Server=TU_SERVIDOR;Database=REGIS_POSTU_DB;Trusted_Connection=True;TrustServerCertificate=True;"
                providerName="System.Data.SqlClient"/>
       </connectionStrings>
   </configuration>
   ```

4. **Ejecuta la aplicación:**
   * Abre `RegisPostu.slnx` en Visual Studio.
   * Restaura los paquetes NuGet si no se descargan automáticamente.
   * Establece `RegisPostu` como proyecto de inicio y presiona **F5** para compilar y ejecutar.

## 📄 Licencia

Este proyecto es de uso personal y portafolio. Siéntete libre de explorarlo o adaptarlo a tus necesidades.