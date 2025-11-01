# EcoChallenge

## Descripción del Proyecto
EcoChallenge es una aplicación de juego ecológico desarrollada en C# con Windows Forms que propone misiones diarias para reducir la huella ambiental del usuario. Utiliza gamificación para motivar acciones sostenibles, otorgando recompensas por completar misiones.

## Tecnologías y Patrones de Diseño
- **Lenguaje:** C#
- **Framework:** .NET Windows Forms
- **Base de Datos:** SQL Server
- **Patrones de Diseño:**
  - Factory: Creación de misiones de diferentes tipos
  - Singleton: Conexión única a base de datos
  - Repository: Abstracción de acceso a datos
- **Control de Versiones:** Git

## Arquitectura del Sistema
### Capas de la Aplicación
1. **Presentación (UI):** Formularios Windows Forms con validaciones
2. **Lógica de Negocio:** Modelos POO, fábricas y gestores
3. **Acceso a Datos:** Patrón Repository con conexiones SQL Server
4. **Base de Datos:** SQL Server con esquema normalizado 3FN

### Controles Principales
- **LoginForm:** Autenticación de usuarios
- **RegisterForm:** Registro de nuevos usuarios
- **MainForm:** Gestión de misiones y puntos

## Instrucciones de Instalación y Ejecución
1. Clona el repositorio: `git clone [URL del repositorio]`
2. Abre el proyecto en Visual Studio.
3. Ejecuta el script SQL `Database/Script.sql` para crear la base de datos y datos semilla.
4. Compila y ejecuta la aplicación.

## Base de Datos
- **Script SQL:** `Database/Script.sql`
- **DER Conceptual:** `Database/DER.txt`
- **Tablas:** Users, Missions, UserMissions, Rewards (3FN)

## Casos de Prueba
Documentados en `Tests/CasosPrueba.md`:
- Escenario mínimo (usuario nuevo)
- Escenario típico (usuario activo)
- Escenario máximo (validaciones y límites)

## Autores y Roles
- **Desarrollador Principal:** [Tu Nombre]
  - Diseño e implementación de arquitectura POO
  - Implementación de patrones de diseño
  - Desarrollo de interfaz de usuario
  - Integración con base de datos
  - Documentación y pruebas

## Documentación Técnica
- **Análisis:** `Documents/Analisis.md`
- **Casos de Prueba:** `Tests/CasosPrueba.md`
- **Script BD:** `Database/Script.sql`
- **DER:** `Database/DER.txt`