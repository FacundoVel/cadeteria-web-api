# 📦 Cadetería Web API

**Sistema de gestión logística y distribución de pedidos desarrollado con ASP.NET Core.**

Este proyecto es una **RESTful API** diseñada para administrar el flujo operativo de una empresa de cadetería (delivery). Permite la gestión completa del ciclo de vida de los pedidos, desde su recepción hasta la entrega, incluyendo la asignación dinámica de cadetes y el seguimiento de estados.

---

##  Características Principales

* **Gestión de Pedidos:** Alta, modificación y seguimiento de estados (Pendiente, En Camino, Entregado).
* **Asignación de Recursos:** Vinculación de pedidos a cadetes específicos.
* **Persistencia de Datos:** Implementación de un sistema de almacenamiento basado en **JSON**, asegurando la permanencia de los datos entre sesiones.
* **Reportes Operativos:** Generación de informes de rendimiento y liquidación de pagos por cadete.
* **Documentación Interactiva:** Integración con **Swagger UI** para pruebas y exploración de endpoints.

##  Stack Tecnológico

* **Lenguaje:** C# (.NET 8.0)
* **Framework:** ASP.NET Core Web API
* **Arquitectura:** Capas (Separación de Responsabilidades)
* **Datos:** System.Text.Json (Persistencia en archivos)
* **Herramientas:** Postman, Swagger.

##  Arquitectura del Proyecto

El sistema sigue el principio de **Separación de Responsabilidades (SoC)** para garantizar un código mantenible y escalable:

1.  **Controllers:** Manejan las solicitudes HTTP y la validación de entrada.
2.  **Models (Dominio):** Definen la lógica de negocio y las entidades principales (`Cadete`, `Pedido`, `Cadeteria`).
3.  **Data Access Layer (DAL):** Abstrae la lógica de almacenamiento. Las clases `AccesoADatos` gestionan la lectura y escritura en los archivos JSON, desacoplando la persistencia de la lógica de negocio.

##  Instalación y Despliegue

### Requisitos previos
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)

### Pasos
1.  **Clonar el repositorio:**
    ```bash
    git clone [https://github.com/FacundoVel/cadeteria-web-api.git](https://github.com/FacundoVel/cadeteria-web-api.git)
    cd cadeteria-web-api
    ```

2.  **Restaurar dependencias:**
    ```bash
    dotnet restore
    ```

3.  **Configuración de Datos:**
    El sistema inicializa automáticamente la conexión con los archivos locales:
    * `cadeteria.json` (Configuración de la empresa)
    * `cadetes.json` (Staff disponible)
    * `pedidos.json` (Historial de transacciones)

4.  **Ejecutar la aplicación:**
    ```bash
    dotnet run
    ```
    La API estará disponible en `http://localhost:5xxx`. Accede a `/swagger` para ver la interfaz gráfica.

##  Endpoints (API Reference)

| Verbo | Endpoint | Descripción |
| :--- | :--- | :--- |
| `GET` | `/Cadeteria` | Información general de la empresa. |
| `GET` | `/Cadeteria/GetPedidos` | Listado completo de pedidos. |
| `POST` | `/Cadeteria/AgregarPedido` | Crear una nueva orden de servicio. |
| `PUT` | `/Cadeteria/AsignarPedido` | Asignar un pedido a un cadete. |
| `PUT` | `/Cadeteria/CambiarEstado` | Actualizar estado (ej: de Pendiente a Entregado). |

---

### 👤 Autor

**Facundo Nahuel Velázquez**
* [LinkedIn](https://www.linkedin.com/in/facundo-nahuel-velazquez/)
* [GitHub](https://github.com/FacundoVel)

---
*Proyecto realizado con fines académicos y de portafolio profesional.*