# Sistema de Libreria
Este repositorio contiene un sistema de gestión de librería desarrollado como un ejercicio intensivo para dominar el ecosistema .NET Framework 4.8 y la arquitectura de servicios. El proyecto demuestra la transición de una lógica monolítica hacia una arquitectura desacoplada.

---
🛠️ Tech Stack
Backend: C# (.NET Framework 4.8) & WCF (Windows Communication Foundation).
Frontend: ASP.NET Web Forms, Bootstrap 5 & jQuery.
Base de Datos: SQL Server & ADO.NET.
Arquitectura: SOA (Service Oriented Architecture) con capas de Domain y Shared.

---
## Funcionalidades y Conceptos Aplicados
Comunicación SOA: Implementación de servicios WCF consumidos por un cliente Web Forms.
Consultas SQL: Manejo de procedimientos almacenados, Inner Joins complejos y lógica de negocio en BD.
POO Avanzada: Uso de LINQ para manipulación de colecciones, validaciones de datos y miembros de expresión (=>).
Manejo de XML: Uso de StringBuilder para la generación dinámica de archivos XML (integración SOAP).
Interfaz Responsiva: Diseño con Bootstrap 5 y llamadas asíncronas vía AJAX.

---

## Estructura del Proyecto
- /Domain: Entidades de negocio.
- /Shared: Utilidades y constantes comunes.
- /Services: Lógica de negocio expuesta vía WCF.
- /Web: Interfaz de usuario (UI).
