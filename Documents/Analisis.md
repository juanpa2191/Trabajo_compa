# Documento de Análisis - EcoChallenge

## Descripción del Proyecto

EcoChallenge es una aplicación de gamificación ecológica desarrollada en C# con Windows Forms que busca motivar a los usuarios a reducir su huella ambiental mediante misiones diarias y semanales. Los usuarios acumulan puntos al completar misiones y pueden canjearlos por recompensas. La aplicación utiliza Programación Orientada a Objetos (POO), bases de datos SQL Server y patrones de diseño como Factory, Singleton y Repository.

## Reglas de Negocio

1. Los usuarios deben registrarse con un nombre de usuario único y una dirección de email válida.
2. Cada misión tiene un tipo (diaria o semanal) y otorga puntos específicos al completarse.
3. Las misiones diarias se resetean cada día a medianoche.
4. Las misiones semanales se resetean cada lunes a medianoche.
5. Los usuarios solo pueden completar una misión una vez por período (día/semana).
6. Los puntos totales del usuario se actualizan automáticamente al completar misiones.
7. Las recompensas requieren un mínimo de puntos para ser canjeadas.
8. Una recompensa canjeada no puede ser utilizada nuevamente.
9. Los administradores pueden crear, editar y desactivar misiones.
10. El sistema debe validar que no existan misiones duplicadas activas.

## Funcionalidades Principales

### 1. Gestión de Usuarios
- Registro de nuevos usuarios con validación de datos.
- Inicio de sesión seguro.
- Visualización de perfil con puntos totales y progreso.

### 2. Sistema de Misiones
- Visualización de misiones disponibles (diarias y semanales).
- Asignación automática de misiones al usuario.
- Marcado de misiones como completadas.
- Actualización automática de puntos.

### 3. Sistema de Recompensas
- Visualización de recompensas disponibles.
- Canje de recompensas cuando se tienen puntos suficientes.
- Historial de recompensas canjeadas.