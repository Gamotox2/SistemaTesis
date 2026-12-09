# UNIVERSIDAD NACIONAL DE TRUJILLO

## FACULTAD DE CIENCIAS FÍSICAS Y MATEMÁTICAS

### ESCUELA PROFESIONAL DE INGENIERÍA INFORMÁTICA

---

# Manual de Usuario del SistemaTesis

## Sistema de Gestión de Resoluciones, Tesis, Tesistas y Jurados

---

| Campo | Detalle |
|---|---|
| **Denominación del sistema** | SistemaTesis |
| **Ámbito de uso** | Escuela Profesional de Ingeniería Informática — Facultad de Ciencias Físicas y Matemáticas |
| **Tipo de documento** | Manual de usuario |
| **Versión** | 1.0 |
| **Estado** | Aprobado para operación |
| **Elaborado por** | Autor del Proyecto, practicante preprofesional |
| **Supervisado por** | Supervisor Académico |
| **Fecha de emisión** | Trujillo, 25 de noviembre de 2026 |

---

## Control de versiones

| Versión | Fecha | Descripción del cambio | Responsable |
|---|---|---|---|
| 1.0 | 25/11/2026 | Emisión inicial del manual de usuario para el cierre de Prácticas Preprofesionales. | Autor del Proyecto |

---

## Índice

1. [Introducción y Propósito del Sistema](#1-introducción-y-propósito-del-sistema)
2. [Perfiles y Control de Acceso](#2-perfiles-y-control-de-acceso)
3. [Panel Ejecutivo (Dashboard)](#3-panel-ejecutivo-dashboard)
4. [Gestión y Consulta de Resoluciones](#4-gestión-y-consulta-de-resoluciones)
5. [Registro y Edición de Documentos/Tesis](#5-registro-y-edición-de-documentostesis)
6. [Reportes Académicos y Consulta Histórica por Alumno](#6-reportes-académicos-y-consulta-histórica-por-alumno)
7. [Gestión de Contraseña y Cierre de Sesión](#7-gestión-de-contraseña-y-cierre-de-sesión)

---

# 1. Introducción y Propósito del Sistema

## 1.1. Presentación institucional

El **SistemaTesis** es una aplicación web institucional desarrollada para la **Escuela Profesional de Ingeniería Informática** de la **Universidad Nacional de Trujillo**, orientada a la gestión centralizada de la documentación académica vinculada a los procesos de nombramiento de asesores y jurados de tesis.

La aplicación integra, en una sola plataforma, el registro de **resoluciones directorales** emitidas por la Escuela Profesional de Ingeniería Informática, identificadas con la terminación `-EPInf`, y las **resoluciones de decanato** emitidas por la Facultad de Ciencias Físicas y Matemáticas, identificadas con la terminación `/FCFYM-Dec`. Asimismo, administra la información de **tesis**, **tesistas**, **docentes** y **cargos académicos** asociados a cada resolución.

## 1.2. Objetivo del manual

El presente documento tiene por finalidad orientar al personal autorizado en el uso correcto y eficiente del SistemaTesis, describiendo de manera secuencial las funcionalidades disponibles, los perfiles de acceso, los procedimientos de registro y consulta, así como las validaciones y buenas prácticas que garantizan la integridad de la información académica.

## 1.3. Alcance funcional

El sistema comprende las siguientes funcionalidades principales:

| Funcionalidad | Descripción |
|---|---|
| Autenticación institucional | Acceso mediante correo institucional y contraseña, con gestión de sesión por cookies seguras. |
| Control de acceso por roles | Diferenciación entre el perfil **Admin** y el perfil **Consulta**. |
| Panel ejecutivo | Visualización de indicadores clave de gestión (KPI), actividad reciente y accesos directos. |
| Gestión de resoluciones | Registro, consulta, filtrado, edición, eliminación y exportación de resoluciones. |
| Gestión de tesis y tesistas | Registro de títulos de tesis, modalidad, sede, estado de sustentación y estudiantes participantes. |
| Gestión de jurados y asesores | Asignación de docentes a los cargos de Asesor, Presidente, Secretario y Vocal. |
| Reportes académicos | Consulta de participación docente por cargo y exportación de resultados. |
| Consulta histórica por alumno | Trazabilidad cronológica de las resoluciones asociadas a un estudiante. |
| Seguridad de la cuenta | Cambio de contraseña y cierre seguro de sesión. |

## 1.4. Usuarios destinatarios

El manual está dirigido al personal administrativo y directivo de la Escuela Profesional de Ingeniería Informática que utiliza el sistema en calidad de:

- **Secretaría Académica de la Escuela Profesional de Ingeniería Informática** (perfil Admin).
- **Dirección de la Escuela Profesional de Ingeniería Informática** (perfil Consulta).

## 1.5. Convenciones del documento

A lo largo del manual se emplean las siguientes convenciones:

| Convención | Significado |
|---|---|
| **Negrita** | Nombre de un menú, botón, campo, columna o elemento de la interfaz. |
| `Texto monoespaciado` | Valores, rutas, correos electrónicos o cadenas de ejemplo. |
| Nota | Información complementaria o aclaratoria. |
| Importante | Advertencia sobre una acción que afecta la integridad de los datos. |
| Precaución | Recomendación de seguridad o de uso compartido del equipo. |

## 1.6. Requisitos de acceso

Para utilizar el sistema se requiere:

- Navegador web actualizado con motor Chromium (Microsoft Edge o Google Chrome) o Mozilla Firefox.
- Conexión a la red institucional o al servidor donde se encuentre desplegada la aplicación.
- Correo electrónico institucional activo (`@ejemplo.edu`).
- Credenciales de acceso asignadas por la Secretaría Académica.
- Resolución de pantalla recomendada de 1366 × 768 píxeles o superior.

## 1.7. Nomenclatura de las resoluciones

El sistema compone automáticamente el número de resolución a partir del número correlativo, el tipo de resolución y el año de emisión:

| Tipo de resolución | Formato generado | Ejemplo |
|---|---|---|
| Resolución Directoral (Escuela Profesional de Ingeniería Informática) | `NNN-AAAA-EPInf` | `101-2019-EPInf` |
| Resolución de Decanato (Facultad de Ciencias Físicas y Matemáticas) | `NNN-AAAA/FCFYM-Dec` | `009-2023/FCFYM-Dec` |

El número correlativo se completa con tres dígitos. Si el usuario ingresa únicamente el número, el sistema genera el formato completo; si ingresa el número ya compuesto, este se respeta tal como fue escrito.

---

# 2. Perfiles y Control de Acceso

## 2.1. Esquema de autenticación

El acceso al SistemaTesis se realiza mediante autenticación por **cookies nativas de ASP.NET Core**. Las contraseñas no se almacenan en texto plano: se resguardan mediante un **hash PBKDF2** generado por el componente `PasswordHasher` de ASP.NET Core Identity.

La sesión presenta las siguientes características técnicas:

| Característica | Configuración |
|---|---|
| Vigencia de la sesión | 8 horas |
| Renovación deslizante | Habilitada (la sesión se extiende con la actividad del usuario) |
| Cookie | `HttpOnly`, con `SameSite=Lax` |
| Ruta de inicio de sesión | `/Cuenta/Login` |
| Ruta de cierre de sesión | `/Cuenta/Logout` |
| Ruta de acceso denegado | `/Cuenta/AccesoDenegado` |

## 2.2. Roles del sistema

El sistema define dos perfiles con privilegios claramente diferenciados:

| Rol | Cuenta institucional | Denominación mostrada | Alcance |
|---|---|---|---|
| **Admin** | `admin@ejemplo.edu` | Secretaría Escuela Informática | Registro, consulta, edición y eliminación de resoluciones, tesis, tesistas y jurados; exportación de reportes. |
| **Consulta** | `consulta@ejemplo.edu` | Dirección Escuela Informática | Visualización de resoluciones, consulta de reportes, consulta histórica por alumno y exportación de información. |

### 2.2.1. Matriz de permisos

| Funcionalidad | Admin | Consulta |
|---|:---:|:---:|
| Iniciar y cerrar sesión | Sí | Sí |
| Visualizar el panel ejecutivo | Sí | Sí |
| Consultar el listado de resoluciones | Sí | Sí |
| Utilizar filtros y búsqueda insensible a tildes | Sí | Sí |
| Abrir la vista rápida en modal | Sí | Sí |
| Exportar el listado a CSV | Sí | Sí |
| Registrar una nueva resolución | Sí | No |
| Editar una resolución existente | Sí | No |
| Eliminar una resolución | Sí | No |
| Generar reportes por docente | Sí | Sí |
| Consultar la trayectoria por alumno | Sí | Sí |
| Cambiar la contraseña propia | Sí | Sí |

## 2.3. Inicio de sesión

**Procedimiento:**

1. Abra el navegador e ingrese a la dirección institucional del SistemaTesis.
2. En la pantalla **Iniciar Sesión**, escriba su **Correo Electrónico Institucional** en el campo correspondiente.
3. Ingrese su **Contraseña**.
4. Si utiliza un equipo personal y de confianza, puede marcar la opción **Mantener sesión iniciada**.
5. Pulse el botón **Ingresar al Sistema**.

![Pantalla de inicio de sesión del SistemaTesis](./capturas/01_login.png)

**Validaciones de acceso:**

- Si las credenciales son correctas y la cuenta se encuentra activa, el sistema redirige al **Panel de Resumen Administrativo**.
- Si las credenciales son incorrectas, el sistema muestra un mensaje genérico de error, sin revelar si el correo existe o no, como medida de protección contra la enumeración de usuarios.
- Si la cuenta ha sido deshabilitada, el acceso es rechazado aunque la contraseña sea correcta.
- Tras varios intentos fallidos, se recomienda comunicarse con la Secretaría Académica para la verificación de la cuenta.

> **Precaución:** No comparta sus credenciales institucionales. Toda actividad registrada en el sistema queda asociada a la cuenta autenticada.

## 2.4. Vista del rol Consulta

El perfil **Consulta** accede a la misma estructura de navegación, pero con restricciones de escritura. En la barra superior se visualiza el nombre **Dirección Escuela Informática** y la etiqueta **Consulta**.

> *(Captura omitida por privacidad de datos)*

**Diferencias observables respecto del perfil Admin:**

- No se muestra el botón **Nueva Resolución** en la barra de navegación ni en la cabecera del módulo.
- En la columna **Acciones** del listado únicamente se habilita el botón **Detalle**; no se muestran las opciones de edición ni de eliminación.
- Los botones **Exportar CSV** e **Imprimir** permanecen disponibles, por tratarse de operaciones de solo lectura.
- El acceso directo a rutas administrativas se encuentra protegido en el servidor mediante el atributo `[Authorize(Roles = "Admin")]`; un intento de acceso manual a dichas rutas redirige a la pantalla de acceso denegado.

## 2.5. Recomendaciones de seguridad

- Cierre la sesión al finalizar la jornada laboral.
- No utilice la opción **Mantener sesión iniciada** en equipos compartidos.
- Verifique que la barra de direcciones corresponda al dominio institucional antes de ingresar credenciales.
- Ante la sospecha de uso indebido de una cuenta, solicite el cambio inmediato de contraseña.

---

# 3. Panel Ejecutivo (Dashboard)

## 3.1. Acceso al panel

Después de iniciar sesión, el sistema presenta el **Panel de Resumen Administrativo**, que constituye la vista principal de monitoreo. También puede accederse a él desde la opción **Inicio** de la barra de navegación superior.

El panel se encuentra organizado en tres bloques: indicadores clave de gestión, últimas resoluciones registradas y accesos directos.

![Panel ejecutivo del SistemaTesis con indicadores KPI y actividad reciente](./capturas/02_dashboard_admin.png)

## 3.2. Interpretación de los indicadores KPI

Los indicadores se calculan en tiempo real a partir de la información almacenada en la base de datos PostgreSQL `repositorio_db`.

| Indicador | Descripción | Ejemplo de lectura |
|---|---|---|
| **Resoluciones** | Total histórico de resoluciones registradas en el sistema, tanto directorales como de decanato. | `200` resoluciones registradas. |
| **Tesis Sustentadas** | Número de tesis cuyo estado de sustentación es **Sustentada**. Debajo se muestra el desglose de tesis **pendientes** y con estado **N/D** (no definido). | `96` tesis sustentadas, `0` pendientes y `79` con estado N/D. |
| **Emitidas en {año}** | Cantidad de resoluciones cuya fecha de emisión corresponde al año lectivo en curso. | `10` resoluciones emitidas en 2026. |
| **Docentes** | Número de docentes registrados en la plana docente del sistema. | `27` docentes registrados. |

**Criterios de interpretación:**

- El indicador **Resoluciones** refleja la cobertura histórica del repositorio y permite dimensionar el volumen documental administrado.
- La relación entre **Tesis Sustentadas**, **pendientes** y **N/D** permite identificar el grado de avance de los procesos de sustentación. Un valor elevado de **N/D** indica registros históricos que aún no cuentan con información de sustentación consolidada.
- El indicador **Emitidas en {año}** facilita el seguimiento de la producción documental del año lectivo vigente.
- El indicador **Docentes** permite verificar que la plana docente se encuentre registrada antes de asignar jurados y asesores.

> **Nota:** Los indicadores se actualizan automáticamente al recargar el panel. No requieren procesos manuales de consolidación.

## 3.3. Actividad reciente

El bloque **Últimas Resoluciones Registradas** presenta las resoluciones más recientes emitidas por la Escuela o el Decanato. La tabla contiene las siguientes columnas:

| Columna | Contenido |
|---|---|
| **N° Resolución** | Número completo de la resolución y etiqueta del tipo de trámite (**Asesor** o **Jurado**). |
| **Tesis** | Título de la tesis asociada, truncado para efectos de visualización. |
| **Emisión** | Fecha de emisión de la resolución en formato `dd/mm/aaaa`. |
| **Estado** | Estado de sustentación: **Sustentada** o **N/D**. |

El enlace **Ver todas** conduce al módulo **Gestión de Resoluciones y Tesis**, donde es posible aplicar filtros y consultar el historial completo.

## 3.4. Accesos directos

El panel incorpora cuatro accesos directos para las operaciones de mayor frecuencia:

| Acceso directo | Función |
|---|---|
| **Nueva Resolución** | Abre el formulario de registro de una resolución de asesor o de jurado. |
| **Gestor de Resoluciones** | Abre el listado con búsqueda avanzada, filtros y exportación. |
| **Buscar por Alumno** | Abre la consulta histórica y trayectoria de un tesista. |
| **Reportes por Docente** | Abre el reporte de carga académica en jurados y asesorías. |

> **Importante:** El acceso directo **Nueva Resolución** solo se muestra al perfil Admin. El perfil Consulta visualiza únicamente las opciones de consulta y reporte.

---

# 4. Gestión y Consulta de Resoluciones

## 4.1. Acceso al módulo

Ingrese a la opción **Resoluciones** de la barra de navegación superior. El sistema presenta el módulo **Gestión de Resoluciones y Tesis**, que permite consultar, filtrar y administrar las resoluciones de nombramiento de asesor y jurado emitidas por la Escuela y el Decanato.

![Listado de resoluciones con filtros combinados y acciones por registro](./capturas/preview_busqueda.png)

## 4.2. Filtros combinados

El módulo dispone de cuatro criterios de filtrado que pueden utilizarse de manera simultánea:

| Filtro | Descripción | Valores |
|---|---|---|
| **Buscar** | Búsqueda textual por número de resolución, título de tesis, estudiante o docente. | Texto libre. |
| **Año de Emisión** | Restringe los resultados al año de emisión seleccionado. | Años disponibles o **Todos los años**. |
| **Tipo de Trámite** | Restringe según la naturaleza de la resolución. | **Todos los trámites**, **Nombramiento de Asesor**, **Nombramiento de Jurado**. |
| **Sustentación** | Restringe según el estado de sustentación de la tesis. | **Todos los estados**, **Sustentada**, **Pendiente**, **N/D**. |

**Procedimiento de filtrado:**

1. Complete uno o varios criterios. Los criterios se combinan con lógica **Y** (todos deben cumplirse).
2. Pulse el botón **Filtrar**.
3. El sistema actualiza el contador de registros encontrados y reinicia la paginación en la primera página.
4. Para regresar a la vista completa, borre los criterios y pulse nuevamente **Filtrar**.

> **Nota:** El buscador textual aplica lógica **O** entre sus campos de cobertura: una misma palabra puede coincidir con el número de resolución, el título de la tesis, el nombre de un estudiante o el nombre de un docente. Cuando se ingresan varias palabras, todas deben encontrarse presentes en alguno de los campos evaluados.

## 4.3. Búsqueda insensible a tildes y mayúsculas

La búsqueda utiliza la extensión **`unaccent`** de PostgreSQL junto con comparaciones `ILIKE`, lo que permite localizar registros sin exigir la escritura exacta de tildes, diéresis, mayúsculas o minúsculas.

**Ejemplos de búsqueda:**

| Término ingresado | Coincidencias posibles |
|---|---|
| `nunez` | `NÚÑEZ CHAMACHE, CARLOS ANDRÉ` |
| `ramirez` | `RAMÍREZ RUIZ, Ricardo Manuel` |
| `diseno` | Títulos que contienen `DISEÑO` |
| `RAMÍREZ ruiz` | Combinación de apellidos en cualquier orden de mayúsculas. |
| `032-2015` | Resolución `032-2015-EPInf` |

La búsqueda opera también sobre nombres parciales y sobre los apellidos y nombres de los estudiantes y docentes vinculados a cada resolución.

## 4.4. Listado y paginación

El bloque **Listado de Resoluciones** muestra los resultados en tarjetas fila con la siguiente información:

- Número de resolución y tipo de trámite.
- Fecha de emisión.
- Título de la tesis.
- Estudiantes tesistas vinculados.
- Modalidad y sede.
- Estado y fecha de sustentación.
- Acciones disponibles según el perfil.

La paginación presenta **10 registros por página** y muestra el texto **Mostrando página X de Y**, además del total de registros encontrados.

## 4.5. Vista rápida en modal

El botón **Detalle** abre una ventana modal con la información consolidada de la resolución, sin abandonar el listado.

> *(Captura omitida por privacidad de datos)*

La vista rápida presenta:

- Número de resolución, tipo de trámite y tipo de resolución.
- Título de la tesis.
- Fecha de emisión, modalidad y sede.
- Estado y fecha de sustentación.
- Estudiantes tesistas.
- Docentes asignados, organizados por cargo: **Asesor**, **Presidente del Jurado**, **Secretario del Jurado** y **Vocal del Jurado**.
- Etiqueta **Vocal = Asesor** cuando se aplica la regla de negocio correspondiente.

Desde la ventana modal, el perfil Admin puede pulsar **Editar Documento** para acceder al formulario de edición. El botón **Cerrar** o la tecla `Esc` cierran la ventana sin modificar información.

## 4.6. Exportación a CSV

El botón **Exportar CSV** genera un archivo con **los resultados que cumplen los filtros activos**, no necesariamente todo el repositorio.

**Procedimiento:**

1. Aplique los filtros deseados.
2. Pulse **Exportar CSV**.
3. El navegador descargará un archivo con codificación **UTF-8 con BOM**, delimitado por punto y coma (`;`), compatible con Microsoft Excel y LibreOffice Calc.
4. Abra el archivo y verifique que los caracteres especiales (tildes, eñes) se visualicen correctamente.

**Columnas exportadas:**

`N° Resolución`, `Tipo Resolución`, `Tipo Trámite`, `Fecha Emisión`, `Título de Tesis`, `Modalidad`, `Sede`, `Estudiantes`, `Asesor`, `Presidente`, `Secretario`, `Vocal`, `Estado Sustentación` y `Fecha Sustentación`.

> **Nota:** La codificación UTF-8 con BOM evita la deformación de caracteres acentuados al abrir el archivo directamente en Excel. El delimitador punto y coma se emplea para preservar la compatibilidad con la configuración regional en español.

## 4.7. Acciones según el perfil

| Acción | Admin | Consulta | Observación |
|---|:---:|:---:|---|
| **Detalle** | Sí | Sí | Vista rápida en modal. |
| **Editar** | Sí | No | Abre el formulario con los datos precargados. |
| **Eliminar** | Sí | No | Solicita confirmación y elimina la resolución. |
| **Exportar CSV** | Sí | Sí | Respeta los filtros activos. |
| **Imprimir** | Sí | Sí | Utiliza la vista de impresión del navegador. |

> **Importante:** La eliminación de una resolución es una operación irreversible. Antes de confirmarla, verifique el número de resolución y el título de la tesis asociada.

---

# 5. Registro y Edición de Documentos/Tesis

## 5.1. Acceso y disponibilidad

El módulo **Registro de Documento / Tesis** se encuentra disponible exclusivamente para el perfil **Admin**. Se accede mediante el botón **Nueva Resolución** de la barra superior o desde el acceso directo del panel ejecutivo.

![Formulario de registro de una resolución de nombramiento de asesor](./capturas/05_nueva_resolucion_asesor.png)

## 5.2. Lista de verificación previa

Antes de iniciar el registro, confirme que dispone de:

- Número y fecha de emisión de la resolución.
- Tipo de resolución: Directoral (`-EPInf`) o de Decanato (`/FCFYM-Dec`).
- Tipo de trámite: Nombramiento de Asesor o Nombramiento de Jurado.
- Título completo de la tesis.
- Apellidos y nombres de los estudiantes tesistas.
- Apellidos y nombres de los docentes que asumirán los cargos.
- Estado y fecha de sustentación, si corresponde.

## 5.3. Estructura del formulario

El formulario se organiza en cuatro secciones numeradas:

| Sección | Denominación | Contenido principal |
|---|---|---|
| **1** | **Datos de la Resolución y Modalidad** | Tipo de resolución, tipo de trámite, número, fecha de emisión, modalidad y sede. |
| **2** | **Información de la Tesis y Sustentación** | Título de la tesis, estado de sustentación y fecha de sustentación. |
| **3** | **Estudiantes Tesistas** | Apellidos y nombres de uno o más estudiantes. |
| **4** | **Jurado y Asesor (Docentes y Cargos)** | Asesor y, cuando corresponde, Presidente, Secretario y Vocal del jurado. |

Todos los campos marcados con asterisco (`*`) son obligatorios. El sistema muestra el texto **Formato generado** con una previsualización del número de resolución que se construirá.

## 5.4. Procedimiento paso a paso

### Paso 1. Datos de la Resolución y Modalidad

1. Seleccione el **Tipo Resolución**:
   - `Resolución Directoral (EPInf)`.
   - `Resolución de Decanato (FCFYM-Dec)`.
2. Seleccione el **Tipo Trámite**:
   - `Nombramiento de Asesor`.
   - `Nombramiento de Jurado`.
3. Ingrese el **N° Resolución**. Puede escribir solo el correlativo (por ejemplo, `101`) o el número completo (por ejemplo, `101-2019-EPInf`).
4. Seleccione la **Fecha Emisión**. El año de esta fecha determina el año que se incorpora al número de resolución.
5. Seleccione la **Modalidad** (por ejemplo, `Tesis`).
6. Seleccione la **Sede** (por ejemplo, `Trujillo`).

> **Nota:** Si ingresa únicamente dígitos, el sistema compone el número con tres dígitos correlativos, el año de emisión y la terminación institucional correspondiente. La previsualización **Formato generado** permite verificar el resultado antes de guardar.

### Paso 2. Información de la Tesis y Sustentación

1. En el campo **Título de la Tesis**, escriba el título completo o utilice el **autocompletado de tesis existentes**.
2. Para el autocompletado, escriba al menos una palabra significativa del título y espere la lista de sugerencias. Al seleccionar una tesis existente, el sistema completa automáticamente:
   - Modalidad y sede.
   - Estado y fecha de sustentación, si se encuentran registrados.
   - Estudiantes tesistas vinculados.
   - Asesor registrado en resoluciones anteriores.
   - Referencias de resoluciones previas asociadas al mismo título.
3. Seleccione **¿Está Sustentado?**:
   - `Sí` / `Sustentada`.
   - `Pendiente`.
   - `N/D (No definido)`.
4. Si corresponde, registre la **Fecha de Sustentación**.

> **Importante:** La fecha de sustentación no puede ser anterior a la fecha de emisión de la resolución. El sistema valida esta coherencia tanto en el navegador como en el servidor.

El título se normaliza automáticamente: se eliminan espacios repetidos, se convierte a mayúsculas y se corrige la denominación `2 JEQUETEPEQUE` por `VALLE JEQUETEPEQUE`.

### Paso 3. Estudiantes Tesistas

1. Pulse **Agregar Alumno** para incorporar un estudiante.
2. Complete **Apellidos** y **Nombres**.
3. Repita el procedimiento para cada tesista adicional.
4. Utilice **Quitar** para eliminar una fila incorrecta.

**Comportamiento del sistema:**

- Si el estudiante ya existe en la base de datos, se reutiliza su registro y se vincula a la nueva tesis, evitando duplicados.
- Si el estudiante no existe, se crea un nuevo registro.
- La comparación de nombres se realiza sin distinción de tildes ni mayúsculas, gracias a la extensión `unaccent`.
- No se permite registrar dos veces al mismo estudiante en una misma tesis.

### Paso 4. Jurado y Asesor (Docentes y Cargos)

1. Registre el **Asesor** mediante el buscador de docentes. Escriba apellidos o nombres y seleccione el docente de la lista.
2. Si el tipo de trámite es **Nombramiento de Jurado**, complete además:
   - **Presidente del Jurado**.
   - **Secretario del Jurado**.
   - **Vocal del Jurado**.
3. Si el docente no se encuentra registrado, utilice el botón **Nuevo Docente** para incorporarlo a la plana docente antes de asignarlo.
4. Verifique que un mismo docente no haya sido asignado a cargos incompatibles dentro de la misma resolución.

![Formulario de registro de una resolución de nombramiento de jurado](./capturas/06_nueva_resolucion_jurado.png)

## 5.5. Regla automática «Vocal = Asesor» para resoluciones anteriores a 2024

Históricamente, en las resoluciones de jurado anteriores al año 2024, el docente designado como **Vocal** asumía simultáneamente la función de **Asesor**. Para preservar la fidelidad de esta información, el formulario incorpora el interruptor **Vocal = Asesor**.

**Funcionamiento:**

1. Al registrar o editar una resolución de **Nombramiento de Jurado** cuya fecha de emisión sea anterior al 1 de enero de 2024, el sistema habilita el comportamiento de la regla.
2. Si el interruptor **Vocal = Asesor** se encuentra activo, el docente seleccionado como **Vocal** se replica automáticamente en el campo **Asesor**.
3. Si únicamente se ha seleccionado el **Asesor**, el sistema completa el **Vocal** con el mismo docente.
4. La regla se aplica tanto en el registro como en la edición y se refleja en la vista rápida mediante la etiqueta **Vocal = Asesor**.
5. Para resoluciones emitidas a partir de 2024, el Asesor y el Vocal se registran de manera independiente.

> **Importante:** La regla no altera la información histórica ya almacenada. Su aplicación es controlada y visible en la interfaz para evitar interpretaciones erróneas de los cargos.

## 5.6. Validaciones visuales y de integridad

El formulario aplica una doble capa de validación: **en el cliente** (navegador) y **en el servidor** (ASP.NET Core y PostgreSQL).

**Validaciones en el cliente:**

- Los campos obligatorios vacíos se resaltan con borde y mensaje en **rojo**.
- Se muestra un aviso emergente con el número de observaciones detectadas.
- Se impide el envío del formulario mientras existan observaciones.
- Se verifica la coherencia de fechas antes de enviar.

![Validación visual de campos obligatorios en el formulario](./capturas/07_validacion_visual.png)

**Validaciones en el servidor:**

- Revalidación de todos los campos obligatorios.
- Verificación de que la **Fecha de Sustentación** sea igual o posterior a la **Fecha de Emisión**.
- Verificación de unicidad del número de resolución.
- Prevención de estudiantes duplicados en la misma tesis.
- Prevención de asignaciones duplicadas o incompatibles de docentes.
- Ejecución del registro dentro de una **transacción de base de datos**: si alguna operación falla, se revierte la totalidad de los cambios.

**Mensajes frecuentes:**

| Mensaje | Causa | Acción recomendada |
|---|---|---|
| `Se encontraron N observaciones: Complete todos los campos obligatorios marcados en rojo.` | Campos obligatorios vacíos. | Complete los campos señalados. |
| `La fecha de sustentación no puede ser anterior a la fecha de emisión de la resolución.` | Inconsistencia cronológica. | Corrija una de las dos fechas. |
| `Ya existe otra resolución registrada con el número '...'.` | Número de resolución duplicado. | Verifique el correlativo y el año. |
| `El documento a editar no existe.` | Registro eliminado o identificador inválido. | Recargue el listado y vuelva a intentarlo. |

## 5.7. Atajos de teclado

| Atajo | Acción |
|---|---|
| `F1` | Abre el panel de **Atajos** con la referencia rápida de las teclas disponibles. |
| `Ctrl + Enter` | Guarda el documento desde cualquier sección del formulario. |
| `Esc` | Cierra la ventana modal o el panel de atajos activo. |
| `Tab` | Avanza al siguiente campo del formulario. |

> **Nota:** El atajo `Ctrl + Enter` ejecuta las mismas validaciones que el botón de guardado; no omite ninguna comprobación.

## 5.8. Guardado y confirmación

1. Revise la información de las cuatro secciones.
2. Pulse **Guardar Documento** o utilice `Ctrl + Enter`.
3. Si existen observaciones, corríjalas y vuelva a intentarlo.
4. Si el registro es exitoso, el sistema confirma la operación y redirige al listado de resoluciones, donde la nueva resolución aparece en la parte superior.
5. Verifique el registro mediante el botón **Detalle**.

## 5.9. Edición de un documento existente

1. Localice la resolución en el listado.
2. Pulse el botón **Editar** (perfil Admin) o **Editar Documento** desde la vista rápida.
3. El formulario se carga con los datos de la resolución, la tesis, los estudiantes y los cargos docentes.
4. Realice las modificaciones necesarias.
5. Guarde los cambios.

**Comportamiento de la edición:**

- Los cambios en el título de la tesis se propagan a las tesis hermanas que comparten el mismo título.
- La actualización de estudiantes y cargos se sincroniza en las resoluciones vinculadas al mismo título.
- El estado y la fecha de sustentación se alinean automáticamente: si se registra una fecha de sustentación, el estado se establece como **Sustentada**.
- La edición se ejecuta dentro de una transacción, garantizando la consistencia de los datos.

---

# 6. Reportes Académicos y Consulta Histórica por Alumno

## 6.1. Reporte ejecutivo de resoluciones por docente

El módulo **Reportes** permite analizar la participación de un docente en la carga académica de jurados y asesorías, así como generar la nómina oficial para impresión o exportación.

> *(Captura omitida por privacidad de datos)*

### 6.1.1. Filtros disponibles

| Filtro | Descripción |
|---|---|
| **Docente** | Búsqueda por apellidos o nombres, con autocompletado. |
| **Cargo** | Filtra por **Asesor**, **Presidente**, **Secretario** o **Vocal**. |
| **Año Desde** | Año inicial del rango de emisión. |
| **Año Hasta** | Año final del rango de emisión. |
| **Tipo de Trámite** | **Nombramiento de Asesor**, **Nombramiento de Jurado** o **Todos**. |
| **Tipo de Resolución** | **Directoral (EPInf)**, **Decanato (FCFYM-Dec)** o **Todas**. |

### 6.1.2. Procedimiento

1. Ingrese a **Reportes** desde la barra de navegación.
2. Escriba el apellido o nombre del docente y seleccione el registro correcto.
3. Seleccione el **Cargo**, el rango de años, el **Tipo de Trámite** y el **Tipo de Resolución**.
4. Pulse **Generar Reporte**.
5. Revise el bloque **Resultados del Reporte**, que muestra el número de resoluciones encontradas y la tabla con estudiantes, título de tesis, número de resolución, fecha y docentes con sus cargos.
6. Utilice **Limpiar Filtros** para reiniciar la consulta.
7. Pulse **Exportar CSV** para descargar los resultados o **Imprimir** para generar la versión impresa.

**Ejemplo de lectura:** para el docente `DOCENTE EJEMPLO, Carlos Alberto`, con cargo **Todos los cargos**, rango **2020–2026** y todos los trámites, el sistema reporta 47 resoluciones encontradas. En cada fila se identifican los cargos asumidos: Presidente, Secretario, Vocal o Asesor.

> **Nota:** La exportación respeta los filtros aplicados y conserva la codificación UTF-8 con BOM, garantizando la correcta visualización de apellidos con tildes y eñes.

## 6.2. Consulta histórica y trayectoria por alumno

El módulo **Consulta por Alumno** permite reconstruir la línea de tiempo académica de un tesista, identificando las resoluciones en las que participó, los docentes evaluadores, el estado de sustentación y los compañeros de tesis.

> *(Captura omitida por privacidad de datos)*

### 6.2.1. Filtros disponibles

| Filtro | Descripción |
|---|---|
| **Estudiante / Alumno Tesista** | Búsqueda por apellidos o nombres. Requiere al menos dos letras. |
| **Docente (opcional)** | Permite acotar la trayectoria a las resoluciones en las que participó un docente específico. |
| **Cargo** | Permite acotar por el cargo asumido por el docente: Asesor, Presidente, Secretario o Vocal. |

### 6.2.2. Procedimiento

1. Ingrese a **Consulta por Alumno** desde la barra de navegación.
2. Escriba al menos dos letras del apellido o nombre del estudiante y seleccione el registro.
3. Opcionalmente, seleccione un docente y un cargo para filtrar su participación.
4. Pulse **Consultar Trayectoria**.
5. Revise la **Ficha del Tesista**, que muestra el nombre completo y el número de resoluciones registradas.
6. Analice la línea de tiempo cronológica. Cada tarjeta presenta:
   - Número y tipo de resolución.
   - Fecha de emisión.
   - Título de la tesis.
   - Modalidad, sede y estado de sustentación.
   - Compañeros de tesis, en caso de trabajo en pareja o grupo.
   - Docentes asignados en esa resolución, con su cargo.
7. Pulse **Imprimir Trayectoria** para generar la versión imprimible.
8. Utilice **Limpiar** para iniciar una nueva consulta.

**Ejemplo de lectura:** para la estudiante `ESTUDIANTE EJEMPLO, MARÍA DEL CARMEN`, el sistema reporta 1 resolución en su trayectoria: `020-2023/FCFYM-Dec`, de tipo **Nombramiento de Jurado**, emitida el 10/01/2023, asociada a la tesis **DISEÑO DE UNA ARQUITECTURA DE SOFTWARE BASADA EN COMPONENTES**, con modalidad **Tesis**, sede **Trujillo - Sede Central** y estado de sustentación **N/D**. La ficha identifica además a su compañera de tesis y a los docentes asignados.

> **Nota:** La consulta histórica constituye un instrumento de verificación académica y de apoyo a los procesos de acreditación, dado que permite reconstruir la participación de estudiantes y docentes a lo largo del tiempo.

## 6.3. Usos recomendados

- Verificación de la carga académica docente para la distribución de jurados.
- Sustento documental ante procesos de acreditación y auditoría académica.
- Atención de solicitudes de constancias de participación en jurados o asesorías.
- Seguimiento del avance de sustentaciones por promoción o grupo de tesistas.

---

# 7. Gestión de Contraseña y Cierre de Sesión

## 7.1. Cambio de contraseña

El sistema permite que cada usuario autenticado modifique su propia contraseña sin intervención del administrador.

**Procedimiento:**

1. En la barra superior, pulse el nombre del usuario para desplegar el menú de cuenta.
2. Seleccione la opción **Cambiar contraseña**.
3. Ingrese la **Contraseña actual**.
4. Ingrese la **Nueva contraseña**.
5. Confirme la nueva contraseña en el campo **Confirmar contraseña**.
6. Pulse **Guardar cambios**.

**Recomendaciones para la nueva contraseña:**

- Longitud mínima de ocho caracteres.
- Combinación de letras mayúsculas, minúsculas, números y símbolos.
- Evitar nombres personales, fechas de nacimiento o secuencias predecibles.
- No reutilizar contraseñas de otros servicios institucionales.
- No compartir la contraseña ni almacenarla en medios inseguros.

> **Importante:** Si la contraseña actual no coincide, el sistema rechaza el cambio. Si la nueva contraseña no cumple la política de seguridad, se muestra el mensaje correspondiente y no se actualiza el registro.

## 7.2. Cierre de sesión

**Procedimiento:**

1. Pulse el nombre del usuario en la barra superior.
2. Seleccione **Cerrar sesión**.
3. El sistema elimina la cookie de autenticación y redirige a la pantalla de inicio de sesión.

**Consideraciones:**

- La sesión expira automáticamente tras **8 horas** de inactividad, según la configuración del servidor.
- La renovación deslizante extiende la vigencia mientras el usuario permanezca activo.
- Al cerrar el navegador sin pulsar **Cerrar sesión**, la cookie puede permanecer vigente hasta su expiración, especialmente si se marcó **Mantener sesión iniciada**.
- En equipos compartidos, cierre siempre la sesión y cierre también el navegador.

> **Precaución:** No cierre únicamente la pestaña del navegador. Utilice siempre la opción **Cerrar sesión** para invalidar la sesión en el servidor.

## 7.3. Buenas prácticas de seguridad

| Práctica | Beneficio |
|---|---|
| Cerrar sesión al finalizar la jornada | Evita el uso indebido de la cuenta. |
| No compartir credenciales | Preserva la trazabilidad de las operaciones. |
| Cambiar la contraseña periódicamente | Reduce el riesgo de compromiso de la cuenta. |
| Verificar el dominio institucional | Previene ataques de suplantación. |
| Reportar accesos anómalos | Permite una respuesta oportuna de la Secretaría Académica. |

## 7.4. Soporte y asistencia

Para consultas relacionadas con el acceso, la asignación de roles, la recuperación de contraseña o la validación de información académica, comuníquese con la **Secretaría Académica de la Escuela Profesional de Ingeniería Informática** o con la **Dirección de la Escuela**, según corresponda.

---

## Anexo A. Glosario de términos

| Término | Definición |
|---|---|
| **Resolución directoral** | Documento emitido por la Escuela Profesional de Ingeniería Informática, identificado con la terminación `-EPInf`. |
| **Resolución de decanato** | Documento emitido por la Facultad de Ciencias Físicas y Matemáticas, identificado con la terminación `/FCFYM-Dec`. |
| **Asesor** | Docente responsable de la orientación metodológica y académica de la tesis. |
| **Jurado** | Conjunto de docentes integrado por Presidente, Secretario y Vocal, encargados de la evaluación de la tesis. |
| **Tesista** | Estudiante que desarrolla una tesis para la obtención del título profesional. |
| **Sustentación** | Acto académico de exposición y defensa de la tesis ante el jurado. |
| **KPI** | Indicador clave de desempeño utilizado para el monitoreo de la gestión. |
| **`unaccent`** | Extensión de PostgreSQL que permite comparar textos ignorando tildes y diacríticos. |
| **CSV** | Formato de archivo de valores separados por delimitadores, utilizado para la exportación de datos. |
| **BOM UTF-8** | Marca de orden de bytes que indica a las aplicaciones que el archivo utiliza codificación UTF-8. |
| **PBKDF2** | Función de derivación de claves utilizada para el almacenamiento seguro de contraseñas. |

## Anexo B. Solución de problemas frecuentes

| Situación | Posible causa | Solución |
|---|---|---|
| No puedo iniciar sesión. | Credenciales incorrectas o cuenta inactiva. | Verifique el correo y la contraseña; comuníquese con la Secretaría Académica. |
| No visualizo el botón **Nueva Resolución**. | La cuenta tiene rol **Consulta**. | Solicite la asignación del rol **Admin** si corresponde a sus funciones. |
| La búsqueda no encuentra un registro. | Filtros activos incompatibles. | Limpie los filtros y vuelva a buscar. |
| El CSV muestra caracteres extraños. | El archivo se abrió con una codificación distinta de UTF-8. | Abra el archivo con Excel o LibreOffice respetando la codificación UTF-8. |
| El sistema rechaza la fecha de sustentación. | La fecha es anterior a la fecha de emisión. | Corrija la fecha de sustentación. |
| El sistema indica que la resolución ya existe. | Número de resolución duplicado. | Verifique el correlativo y el año de emisión. |
| La sesión se cerró inesperadamente. | Expiración por inactividad. | Vuelva a iniciar sesión. |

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
