# UNIVERSIDAD NACIONAL DE TRUJILLO

## FACULTAD DE CIENCIAS FÍSICAS Y MATEMÁTICAS

### ESCUELA PROFESIONAL DE INGENIERÍA INFORMÁTICA

---

# Informe de Pruebas del SistemaTesis

## Validación Funcional del Sistema de Gestión de Resoluciones, Tesis, Tesistas y Jurados

---

| Campo | Detalle |
|---|---|
| **Denominación del sistema** | SistemaTesis |
| **Tipo de documento** | Informe técnico de pruebas |
| **Versión** | 1.0 |
| **Estado** | Conforme — Aprobado |
| **Elaborado por** | Autor del Proyecto, practicante preprofesional |
| **Supervisado por** | Supervisor Académico |
| **Fecha de ejecución** | 25 de noviembre de 2026 |
| **Lugar** | Trujillo — Perú |

---

## Control de versiones

| Versión | Fecha | Descripción del cambio | Responsable |
|---|---|---|---|
| 1.0 | 25/11/2026 | Emisión del informe de validación funcional para el cierre de Prácticas Preprofesionales. | Autor del Proyecto |

---

## Índice

1. [Objetivo y Alcance de las Pruebas](#1-objetivo-y-alcance-de-las-pruebas)
2. [Ambiente de Pruebas](#2-ambiente-de-pruebas)
3. [Matriz de Casos de Prueba Ejecutados](#3-matriz-de-casos-de-prueba-ejecutados)
4. [Conclusiones de Calidad y Conformidad Operativa](#4-conclusiones-de-calidad-y-conformidad-operativa)

---

# 1. Objetivo y Alcance de las Pruebas

## 1.1. Objetivo general

Validar el funcionamiento integral del **SistemaTesis** en un entorno controlado, verificando que las funcionalidades implementadas satisfagan los requisitos académicos y administrativos de la Escuela Profesional de Ingeniería Informática, con especial énfasis en la autenticación, el control de acceso por roles, la integridad de las resoluciones, la trazabilidad de tesis y tesistas, y la confiabilidad de los reportes institucionales.

## 1.2. Objetivos específicos

- Verificar el proceso de autenticación válida e inválida, el almacenamiento seguro de contraseñas y la gestión de sesiones mediante cookies.
- Comprobar la restricción efectiva de las rutas administrativas para el perfil **Consulta**.
- Validar la carga de indicadores reales en el panel ejecutivo.
- Verificar la búsqueda insensible a tildes y mayúsculas en resoluciones, docentes y estudiantes.
- Validar el autocompletado de tesis existentes y la vinculación bidireccional entre asesor y jurado.
- Comprobar la aplicación de la regla de negocio **Vocal = Asesor** en resoluciones anteriores a 2024.
- Evaluar las validaciones de cliente y servidor, incluyendo la coherencia de fechas y la prevención de duplicados.
- Verificar la vista rápida en modal y la actualización sincronizada de tesistas y cargos.
- Validar los reportes por docente y la exportación limpia a CSV con codificación UTF-8 BOM.
- Comprobar la trazabilidad histórica completa en la consulta por alumno.

## 1.3. Alcance

Las pruebas comprenden la **validación funcional** de los módulos de autenticación, panel ejecutivo, gestión de resoluciones, registro y edición de documentos, reportes académicos y consulta histórica por alumno, sobre una base de datos PostgreSQL con información representativa del repositorio académico.

| Incluido en el alcance | Excluido del alcance |
|---|---|
| Pruebas funcionales de caja negra sobre la interfaz web. | Pruebas de carga, estrés y rendimiento masivo. |
| Validación de reglas de negocio y restricciones de acceso. | Pruebas de penetración y análisis de vulnerabilidades. |
| Verificación de integridad transaccional en el registro y la edición. | Auditoría de infraestructura de red y servidores. |
| Verificación de exportaciones CSV y reportes. | Pruebas de aplicaciones móviles nativas. |
| Revisión de mensajes de validación y usabilidad básica. | Pruebas de accesibilidad con lectores de pantalla. |

## 1.4. Metodología

Se aplicó una estrategia de **pruebas funcionales de caja negra**, basada en casos de prueba derivados de los requisitos del sistema y ejecutados de forma secuencial sobre el entorno de pruebas. Para cada caso se registraron los datos de entrada, el resultado esperado, el resultado obtenido y la evidencia gráfica correspondiente.

La ejecución siguió el siguiente procedimiento:

1. Preparación del entorno y verificación de la base de datos `repositorio_db`.
2. Autenticación con las cuentas de prueba asignadas a cada rol.
3. Ejecución del caso de prueba conforme a los datos de entrada definidos.
4. Observación del resultado en la interfaz y, cuando correspondió, verificación en la base de datos.
5. Registro del resultado y captura de evidencia.
6. Clasificación del caso como **Aprobado** o **Rechazado**.

---

# 2. Ambiente de Pruebas

## 2.1. Stack tecnológico

| Componente | Especificación |
|---|---|
| **Aplicación** | SistemaTesis — aplicación web ASP.NET Core MVC |
| **Framework de desarrollo** | .NET 10 (`net10.0`) |
| **Lenguaje** | C# |
| **Arquitectura** | Modelo-Vista-Controlador (MVC) con capa de servicios |
| **Acceso a datos** | Entity Framework Core 10.0.12 |
| **Proveedor de base de datos** | Npgsql.EntityFrameworkCore.PostgreSQL 10.0.3 |
| **Convención de nombres** | EFCore.NamingConventions 10.0.1 (snake_case) |
| **Base de datos** | PostgreSQL — base de datos `repositorio_db` |
| **Extensión requerida** | `unaccent` (búsqueda insensible a tildes) |
| **Autenticación** | Cookie Authentication de ASP.NET Core |
| **Hash de contraseñas** | PBKDF2 mediante `PasswordHasher` de ASP.NET Core Identity |
| **Vigencia de sesión** | 8 horas con renovación deslizante |
| **Capa de presentación** | Razor Views, HTML5, CSS3 y JavaScript |
| **Servidor de aplicaciones** | Kestrel, con redirección HTTPS |
| **Sistema operativo de pruebas** | Windows 11 |
| **Navegador** | Microsoft Edge y Google Chrome (motor Chromium), versiones actualizadas |

## 2.2. Base de datos de pruebas

| Elemento | Detalle |
|---|---|
| **Nombre de la base de datos** | `repositorio_db` |
| **Motor** | PostgreSQL |
| **Esquema** | `public` |
| **Convención de tablas y columnas** | snake_case |
| **Extensión habilitada** | `unaccent` |
| **Tablas principales** | `resolucion`, `tesis`, `tesis_estudiante`, `estudiante`, `docente`, `resolucion_docente_cargo`, `usuario` |
| **Volumen de datos** | 200 resoluciones, 96 tesis sustentadas, 79 tesis con estado N/D, 27 docentes |
| **Cadena de conexión** | Parámetro `PostgresConnection`; credenciales omitidas por política de seguridad |

La extensión `unaccent` se encuentra instalada y operativa en `repositorio_db`. Su uso es determinante para la búsqueda de apellidos con eñes y títulos con tildes, como se verificó en el caso **CP-04**.

## 2.3. Cuentas de prueba

| Rol | Correo institucional | Denominación | Uso en las pruebas |
|---|---|---|---|
| **Admin** | `admin@ejemplo.edu` | Secretaría Escuela Informática | Casos de registro, edición, eliminación y exportación. |
| **Consulta** | `consulta@ejemplo.edu` | Dirección Escuela Informática | Casos de restricción de acceso y consulta de solo lectura. |

> **Nota:** Por política de seguridad de la información, las contraseñas de las cuentas de prueba no se consignan en este documento. Fueron suministradas por la Secretaría Académica y se encuentran almacenadas en la base de datos únicamente como hash PBKDF2.

## 2.4. Condiciones de ejecución

- Fecha de ejecución: **25 de noviembre de 2026**.
- Ejecución sobre el entorno de pruebas con datos reales del repositorio académico.
- Navegador en modo estándar, sin extensiones que alteren el comportamiento de la aplicación.
- Sesión iniciada con la cuenta correspondiente al rol evaluado.
- Verificación complementaria de resultados en la base de datos PostgreSQL cuando el caso lo requirió.
- Evidencias almacenadas en el directorio `docs/capturas/`.

---

# 3. Matriz de Casos de Prueba Ejecutados

## 3.1. Resumen de la matriz

| Elemento | Valor |
|---|---|
| Casos planificados | 10 |
| Casos ejecutados | 10 |
| Casos aprobados | 10 |
| Casos rechazados | 0 |
| Porcentaje de conformidad | 100 % |

## 3.2. Matriz detallada

| ID | Módulo | Descripción del caso | Datos de entrada | Resultado esperado | Resultado obtenido | Evidencia asociada |
|---|---|---|---|---|---|---|
| **CP-01** | Autenticación | Verificar el inicio de sesión válido e inválido, la emisión de la cookie de autenticación y el almacenamiento de la contraseña como hash PBKDF2. | **Válido:** `admin@ejemplo.edu` con contraseña correcta.<br>**Inválido:** mismo correo con contraseña incorrecta. | El acceso válido redirige al panel ejecutivo y emite una cookie `HttpOnly`; el acceso inválido permanece en la pantalla de login con mensaje genérico, sin cookie y sin revelar la existencia del usuario. La base de datos almacena un hash PBKDF2, no la contraseña en texto plano. | **Aprobado.** Se verificó la redirección al panel, la cookie de sesión y el mensaje genérico ante credenciales inválidas. La columna `password_hash` contiene un valor PBKDF2. | [01_login.png](./capturas/01_login.png) |
| **CP-02** | Control de acceso | Verificar que el usuario con rol **Consulta** no pueda acceder a las rutas administrativas protegidas con `[Authorize(Roles = "Admin")]`. | Sesión iniciada como `consulta@ejemplo.edu`; intento de acceso a `/Documentos/Nuevo`, edición y eliminación. | La interfaz oculta las acciones de escritura; todo intento de acceso directo a una ruta administrativa redirige a `/Cuenta/AccesoDenegado` o al login, sin ejecutar la operación. | **Aprobado.** El menú y los botones de registro, edición y eliminación no se muestran. Los intentos de acceso directo fueron rechazados por el servidor. | Omitida por privacidad |
| **CP-03** | Panel ejecutivo | Comprobar la carga de métricas reales en el Dashboard y su correspondencia con la base de datos. | Acceso al panel con el rol **Admin**; consulta de los indicadores y de la actividad reciente. | Los KPI deben reflejar los datos reales: 200 resoluciones, 96 tesis sustentadas, 0 pendientes, 79 N/D, 10 resoluciones emitidas en 2026 y 27 docentes; la tabla debe mostrar las resoluciones más recientes. | **Aprobado.** Los valores visualizados coinciden con los conteos de `repositorio_db`. La actividad reciente y la fecha del sistema se muestran correctamente. | [02_dashboard_admin.png](./capturas/02_dashboard_admin.png) |
| **CP-04** | Búsqueda y filtros | Verificar la búsqueda insensible a tildes y mayúsculas mediante `unaccent` en resoluciones, docentes y estudiantes. | Términos `nunez`, `diseno` y `ramirez` en el buscador de resoluciones; búsqueda de docentes y estudiantes con y sin tildes. | El sistema debe encontrar coincidencias con `NÚÑEZ`, `DISEÑO` y `RAMÍREZ` sin exigir la escritura exacta de tildes ni mayúsculas, en cualquiera de los campos cubiertos. | **Aprobado.** Las búsquedas devolvieron los registros esperados. La búsqueda parcial y la combinación de varias palabras operaron correctamente. | [03_resoluciones_lista.png](./capturas/preview_busqueda.png) |
| **CP-05** | Registro de tesis | Validar el autocompletado de una tesis existente y la vinculación bidireccional Asesor ↔ Jurado. | Búsqueda de un título existente; selección de la sugerencia; registro de una resolución de asesor y luego de una de jurado para la misma tesis. | Al seleccionar la tesis se completan modalidad, sede, estado, fecha, estudiantes, asesor y resoluciones previas. La resolución de jurado reutiliza la tesis y el asesor registrado, manteniendo la vinculación entre ambas resoluciones. | **Aprobado.** El autocompletado completó los campos previstos y la tesis se reutilizó en la resolución de jurado, conservando la relación bidireccional. | [05_nueva_resolucion_asesor.png](./capturas/05_nueva_resolucion_asesor.png)<br>[06_nueva_resolucion_jurado.png](./capturas/06_nueva_resolucion_jurado.png) |
| **CP-06** | Regla de negocio | Verificar la regla **Vocal = Asesor** en resoluciones de jurado anteriores a 2024. | Resolución de jurado con fecha de emisión `10/05/2023`; selección del docente vocal y activación del interruptor **Vocal = Asesor**. | El docente seleccionado como Vocal debe replicarse automáticamente como Asesor. La regla debe reflejarse en la vista rápida mediante la etiqueta **Vocal = Asesor** y no debe aplicarse a resoluciones desde 2024. | **Aprobado.** El Asesor se completó con el Vocal y la etiqueta se mostró en el modal. En resoluciones de 2024 en adelante, ambos cargos permanecieron independientes. | [06_nueva_resolucion_jurado.png](./capturas/06_nueva_resolucion_jurado.png) |
| **CP-07** | Validaciones | Validar la integridad en cliente y servidor: campos obligatorios, coherencia de fechas y prevención de docentes y alumnos duplicados. | Envío con campos vacíos; fecha de emisión `10/05/2023` y fecha de sustentación `09/05/2023`; estudiante y docente repetidos. | Los campos vacíos se resaltan en rojo y se muestra el número de observaciones; el servidor rechaza fechas incoherentes con el mensaje correspondiente; no se insertan registros duplicados y la transacción se revierte. | **Aprobado.** Se visualizaron 3 observaciones y los campos en rojo. La fecha incoherente fue rechazada con el mensaje `La fecha de sustentación no puede ser anterior a la fecha de emisión de la resolución.` Los duplicados fueron bloqueados. | [07_validacion_visual.png](./capturas/07_validacion_visual.png) |
| **CP-08** | Vista rápida y edición | Verificar la vista rápida en modal y la edición con actualización sincronizada de tesistas y cargos. | Resolución `032-2015-EPInf`; apertura del modal; edición de estudiantes y cargos; guardado. | El modal debe mostrar la información completa; la edición debe actualizar el listado, el modal y las resoluciones hermanas del mismo título, manteniendo la consistencia de tesistas y cargos. | **Aprobado.** El modal mostró tesis, estudiantes y docentes por cargo. Tras la edición, los cambios se reflejaron en el listado y en las resoluciones vinculadas. | Omitida por privacidad |
| **CP-09** | Reportes y exportación | Validar el reporte por docente y la exportación limpia a CSV con codificación UTF-8 BOM. | Docente `DOCENTE EJEMPLO, Carlos Alberto`; cargo **Todos los cargos**; años 2020–2026; todos los trámites y todas las resoluciones. Exportación del resultado. | El reporte debe listar las resoluciones con sus cargos y totalizar 47 registros. El CSV debe iniciar con BOM UTF-8, usar `;` como delimitador, contener 14 columnas y preservar tildes y eñes. | **Aprobado.** Se obtuvieron 47 resoluciones. El archivo CSV presentó los bytes `EF BB BF`, delimitador `;`, 14 columnas y caracteres acentuados correctos. | Omitida por privacidad |
| **CP-10** | Consulta por alumno | Comprobar la trazabilidad histórica completa de un estudiante. | Estudiante `ESTUDIANTE EJEMPLO, MARÍA DEL CARMEN`; consulta sin filtro de docente ni cargo. | El sistema debe mostrar la ficha del tesista y la línea de tiempo con todas las resoluciones asociadas, incluyendo tipo, fecha, título, modalidad, sede, sustentación, compañeros y docentes con sus cargos. | **Aprobado.** Se mostró 1 resolución: `020-2023/FCFYM-Dec`, del 10/01/2023, con el título, modalidad, sede, estado N/D, compañera de tesis y docentes asignados. | Omitida por privacidad |

## 3.3. Detalle de ejecución por caso

### CP-01. Autenticación y seguridad de credenciales

Se verificó el flujo completo de autenticación. Con credenciales válidas, el sistema emite la cookie de autenticación y redirige al panel ejecutivo. Con credenciales inválidas, la aplicación mantiene al usuario en la pantalla de inicio de sesión y muestra un mensaje genérico, sin diferenciar entre correo inexistente y contraseña incorrecta. Se confirmó que la tabla `usuario` almacena el valor PBKDF2 en la columna `password_hash` y que la cookie presenta la marca `HttpOnly`.

### CP-02. Restricción de rutas administrativas

Se inició sesión con la cuenta de Dirección (rol Consulta) y se comprobó que la interfaz no ofrece acciones de escritura. Posteriormente se intentó acceder de forma directa a las rutas de registro, edición y eliminación. El servidor rechazó cada intento y redirigió a la pantalla de acceso denegado, confirmando la eficacia de `[Authorize(Roles = "Admin")]`.

### CP-03. Métricas del panel ejecutivo

Se contrastaron los indicadores del panel con consultas directas a `repositorio_db`. Los valores de resoluciones, tesis sustentadas, pendientes, N/D, emisiones del año y docentes coincidieron con los registros almacenados. La actividad reciente mostró las resoluciones más recientes con su estado de sustentación.

### CP-04. Búsqueda insensible a tildes

Se ejecutaron búsquedas con términos sin tildes y en minúsculas. La extensión `unaccent` permitió recuperar apellidos como `NÚÑEZ` y títulos como `DISEÑO`. La búsqueda cubrió número de resolución, título de tesis, estudiantes y docentes, y admitió múltiples palabras con lógica conjuntiva.

### CP-05. Autocompletado y vinculación de tesis

Se verificó que el autocompletado recupera tesis existentes a partir de palabras del título y completa los datos asociados. Al registrar una resolución de jurado sobre la misma tesis, el sistema reutilizó el registro y mantuvo la relación con la resolución de asesor, evitando la duplicación del título.

### CP-06. Regla Vocal = Asesor

Se registró una resolución de jurado con fecha anterior a 2024 y se activó el interruptor correspondiente. El sistema replicó el Vocal en el campo Asesor y mostró la etiqueta **Vocal = Asesor** en la vista rápida. Se comprobó que la regla no se aplica a resoluciones de 2024 en adelante.

### CP-07. Validaciones integrales

Se envió el formulario sin completar campos obligatorios y se observaron los bordes rojos, los mensajes por campo y el resumen de observaciones. Se probó una fecha de sustentación anterior a la de emisión, que fue rechazada tanto en el cliente como en el servidor. Se intentó registrar estudiantes y docentes duplicados, operación que fue bloqueada sin afectar la integridad de la base de datos.

### CP-08. Vista rápida y edición sincronizada

Se abrió el modal de la resolución `032-2015-EPInf` y se verificó la visualización de tesis, estudiantes y cargos. Tras editar los estudiantes y los cargos, los cambios se reflejaron en el listado, en el modal y en las resoluciones hermanas del mismo título, confirmando la sincronización transaccional.

### CP-09. Reporte por docente y exportación CSV

Se generó el reporte del docente `DOCENTE EJEMPLO, Carlos Alberto` con los filtros indicados, obteniéndose 47 resoluciones. La exportación conservó los filtros, generó un archivo delimitado por punto y coma con 14 columnas y añadió la marca BOM UTF-8, permitiendo la correcta visualización de tildes y eñes en Excel.

### CP-10. Trazabilidad por alumno

Se consultó la trayectoria de la estudiante `ESTUDIANTE EJEMPLO, MARÍA DEL CARMEN`. El sistema presentó la ficha del tesista y la línea de tiempo con la resolución `020-2023/FCFYM-Dec`, su título, modalidad, sede, estado de sustentación, compañera de tesis y docentes asignados con sus respectivos cargos.

## 3.4. Distribución de resultados por módulo

| Módulo | Casos | Aprobados | Rechazados |
|---|:---:|:---:|:---:|
| Autenticación y control de acceso | CP-01, CP-02 | 2 | 0 |
| Panel ejecutivo | CP-03 | 1 | 0 |
| Búsqueda y gestión de resoluciones | CP-04, CP-08 | 2 | 0 |
| Registro y reglas de negocio | CP-05, CP-06, CP-07 | 3 | 0 |
| Reportes y consulta histórica | CP-09, CP-10 | 2 | 0 |
| **Total** | **10** | **10** | **0** |

## 3.5. Observaciones y oportunidades de mejora

Las pruebas no identificaron defectos bloqueantes ni incumplimientos de los requisitos evaluados. Se registran las siguientes observaciones no bloqueantes, orientadas a la mejora continua:

| N.° | Observación | Impacto | Acción sugerida |
|---|---|---|---|
| 1 | Existen 79 tesis con estado de sustentación **N/D** en el repositorio histórico. | Medio | Programar una depuración progresiva de los registros históricos para consolidar el estado de sustentación. |
| 2 | La paginación del listado de resoluciones es de 10 registros por página. | Bajo | Evaluar la incorporación de un selector de tamaño de página para mejorar la productividad en consultas masivas. |
| 3 | Las pruebas se ejecutaron en navegadores de escritorio con motor Chromium. | Bajo | Ampliar la matriz de compatibilidad a Mozilla Firefox y a dispositivos móviles en una siguiente iteración. |
| 4 | La validación funcional fue manual y documentada con evidencias gráficas. | Bajo | Incorporar pruebas automatizadas de regresión para los flujos críticos de registro y edición. |
| 5 | El reporte CSV utiliza punto y coma como delimitador por compatibilidad regional. | Informativo | Documentar esta configuración en la guía de usuario para evitar interpretaciones erróneas al importar en otras herramientas. |

---

# 4. Conclusiones de Calidad y Conformidad Operativa

## 4.1. Conformidad funcional

Los **10 casos de prueba** planificados fueron ejecutados en su totalidad y resultaron **Aprobados**, lo que representa un **100 % de conformidad** respecto de los criterios de aceptación definidos. Las funcionalidades evaluadas responden satisfactoriamente a los requerimientos académicos y administrativos de la Escuela Profesional de Ingeniería Informática.

## 4.2. Calidad de la solución

| Criterio de calidad | Evaluación | Sustento |
|---|---|---|
| **Funcionalidad** | Conforme | Todos los flujos críticos operan según lo especificado. |
| **Integridad de datos** | Conforme | Las transacciones revierten ante errores; se bloquean duplicados y fechas incoherentes. |
| **Seguridad** | Conforme | Autenticación por cookies `HttpOnly`, hash PBKDF2 y autorización por roles en el servidor. |
| **Consistencia** | Conforme | La edición sincroniza tesistas, cargos y resoluciones hermanas. |
| **Usabilidad** | Conforme | Validaciones visuales claras, atajos de teclado, vista rápida y mensajes comprensibles. |
| **Interoperabilidad** | Conforme | Exportación CSV con UTF-8 BOM y delimitador compatible con Excel y LibreOffice. |
| **Trazabilidad** | Conforme | Consulta histórica completa por estudiante y reporte por docente con cargos. |
| **Mantenibilidad** | Conforme | Separación por capas (Controladores, Servicios, Datos) y convenciones consistentes. |

## 4.3. Conformidad operativa

El SistemaTesis se encuentra en condiciones de **operar en el entorno institucional** para la gestión de resoluciones directorales y de decanato, tesis, tesistas y jurados. La aplicación demuestra estabilidad en los flujos evaluados, coherencia entre la interfaz y la base de datos, y un adecuado resguardo de la información académica.

La incorporación de la extensión `unaccent` mejora significativamente la experiencia de búsqueda, mientras que la regla **Vocal = Asesor** preserva la fidelidad histórica de las resoluciones anteriores a 2024. La exportación CSV con UTF-8 BOM garantiza la interoperabilidad con las herramientas ofimáticas utilizadas por la Escuela y la Facultad.

## 4.4. Recomendaciones

1. Mantener la extensión `unaccent` instalada y verificada en cada migración o restauración de `repositorio_db`.
2. Realizar copias de seguridad periódicas de la base de datos antes de procesos masivos de edición o depuración.
3. Programar la consolidación de los registros históricos con estado **N/D** para mejorar la calidad de los indicadores.
4. Documentar y difundir el Manual de Usuario entre el personal de la Secretaría y la Dirección de la Escuela.
5. Incorporar pruebas automatizadas de regresión para los flujos de autenticación, registro, edición y exportación.
6. Revisar periódicamente la política de contraseñas y la vigencia de las sesiones conforme a los lineamientos institucionales de seguridad de la información.

## 4.5. Declaración de conformidad

Con base en los resultados obtenidos, se declara que el **SistemaTesis** ha superado satisfactoriamente la validación funcional ejecutada sobre el entorno ASP.NET Core (.NET 10) y PostgreSQL, quedando **apto para su puesta en operación** en la Escuela Profesional de Ingeniería Informática de la Universidad Nacional de Trujillo.

---

## Anexo A. Índice de evidencias

| Código | Archivo | Caso asociado | Contenido |
|---|---|---|---|
| E-01 | [01_login.png](./capturas/01_login.png) | CP-01 | Pantalla de inicio de sesión institucional. |
| E-02 | [02_dashboard_admin.png](./capturas/02_dashboard_admin.png) | CP-03 | Panel ejecutivo con indicadores KPI y actividad reciente. |
| E-03 | [03_resoluciones_lista.png](./capturas/preview_busqueda.png) | CP-04 | Listado de resoluciones con filtros combinados. |
| E-04 | Omitida por privacidad | CP-06, CP-08 | Vista rápida en modal con cargos y etiqueta Vocal = Asesor. |
| E-05 | [05_nueva_resolucion_asesor.png](./capturas/05_nueva_resolucion_asesor.png) | CP-05 | Registro de resolución de nombramiento de asesor. |
| E-06 | [06_nueva_resolucion_jurado.png](./capturas/06_nueva_resolucion_jurado.png) | CP-05, CP-06 | Registro de resolución de nombramiento de jurado. |
| E-07 | [07_validacion_visual.png](./capturas/07_validacion_visual.png) | CP-07 | Validación visual de campos obligatorios. |
| E-08 | Omitida por privacidad | CP-09 | Reporte ejecutivo por docente y cargo. |
| E-09 | Omitida por privacidad | CP-10 | Trazabilidad histórica por estudiante. |
| E-10 | Omitida por privacidad | CP-02 | Vista restringida del rol Consulta. |

## Anexo B. Glosario técnico

| Término | Definición |
|---|---|
| **ASP.NET Core** | Framework de desarrollo web de Microsoft utilizado para construir la aplicación. |
| **Cookie HttpOnly** | Cookie de sesión no accesible desde JavaScript, que reduce el riesgo de robo mediante scripts. |
| **PBKDF2** | Función de derivación de claves utilizada para almacenar contraseñas de forma segura. |
| **Entity Framework Core** | ORM utilizado para el acceso y la persistencia de datos. |
| **Npgsql** | Proveedor de Entity Framework Core para PostgreSQL. |
| **`unaccent`** | Extensión de PostgreSQL que elimina diacríticos para comparaciones textuales. |
| **UTF-8 BOM** | Marca de orden de bytes que identifica la codificación UTF-8 en archivos de texto. |
| **KPI** | Indicador clave de desempeño. |
| **Transacción** | Unidad de trabajo atómica que se confirma o se revierte en su totalidad. |

---

**Elaborado por:**

_________________________________________
**Autor del Proyecto**
Practicante Preprofesional
Escuela Profesional de Ingeniería Informática

**Revisado y aprobado por:**

_________________________________________
**Supervisor Académico**
Supervisor de Prácticas Preprofesionales
Escuela Profesional de Ingeniería Informática

Trujillo, 25 de noviembre de 2026
