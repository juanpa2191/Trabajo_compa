# Casos de Prueba - EcoChallenge

## Caso de Prueba 1: Escenario Mínimo (Usuario Nuevo)
**Descripción:** Usuario se registra por primera vez y completa su primera misión.

**Precondiciones:**
- Base de datos vacía
- Aplicación iniciada

**Pasos:**
1. Abrir la aplicación
2. Hacer clic en "Registrarse"
3. Ingresar datos mínimos válidos:
   - Usuario: "testuser"
   - Email: "test@example.com"
   - Contraseña: "123456"
   - Confirmar contraseña: "123456"
4. Hacer clic en "Registrarse"
5. Iniciar sesión con las credenciales
6. Seleccionar la primera misión disponible
7. Hacer clic en "Completar Misión"

**Resultado Esperado:**
- Usuario registrado exitosamente
- Inicio de sesión exitoso
- Misión asignada y completada
- Puntos actualizados correctamente (10 puntos)
- Mensajes de confirmación en cada paso

**Resultado Obtenido:** ✅ Exitoso

---

## Caso de Prueba 2: Escenario Típico (Usuario Activo)
**Descripción:** Usuario experimentado completa múltiples misiones y verifica su progreso.

**Precondiciones:**
- Usuario registrado con algunas misiones completadas
- Puntos acumulados: 25

**Pasos:**
1. Iniciar sesión con usuario existente
2. Verificar puntos actuales en la interfaz
3. Completar 2 misiones diarias
4. Completar 1 misión semanal
5. Verificar actualización de puntos (25 + 10 + 15 + 50 = 100)
6. Intentar completar una misión ya completada

**Resultado Esperado:**
- Puntos iniciales correctos (25)
- Misiones completadas exitosamente
- Puntos finales correctos (100)
- Mensaje de error al intentar completar misión ya hecha
- Interfaz actualizada correctamente

**Resultado Obtenido:** ✅ Exitoso

---

## Caso de Prueba 3: Escenario Máximo (Validaciones y Límites)
**Descripción:** Pruebas de validación de datos y límites del sistema.

**Precondiciones:**
- Aplicación iniciada

**Pasos de Validación de Registro:**
1. Intentar registrar con usuario vacío
2. Intentar registrar con email inválido
3. Intentar registrar con contraseña corta (< 6 caracteres)
4. Intentar registrar con contraseñas que no coinciden
5. Intentar registrar usuario ya existente

**Pasos de Validación de Login:**
6. Intentar login con usuario vacío
7. Intentar login con contraseña vacía
8. Intentar login con credenciales incorrectas

**Pasos de Límites:**
9. Registrar usuario con datos en límites aceptables
10. Completar todas las misiones disponibles
11. Verificar que no se puedan completar misiones duplicadas

**Resultado Esperado:**
- Todos los campos vacíos generan mensajes de validación
- Email sin @ rechazado
- Contraseña corta rechazada
- Contraseñas diferentes rechazadas
- Usuario duplicado rechazado
- Login con datos inválidos rechazado
- Usuario con datos límite aceptado
- Sistema maneja múltiples misiones correctamente
- No permite completar misiones ya hechas

**Resultado Obtenido:** ✅ Exitoso

---

## Resumen de Pruebas
- **Total de Casos:** 3
- **Aprobados:** 3
- **Fallidos:** 0
- **Cobertura:** Funcionalidades críticas (registro, login, gestión de misiones)

## Capturas de Pantalla
*(Las capturas se incluirían en la documentación final)*

1. Formulario de registro con validaciones
2. Interfaz principal con misiones disponibles
3. Confirmación de misión completada
4. Actualización de puntos del usuario