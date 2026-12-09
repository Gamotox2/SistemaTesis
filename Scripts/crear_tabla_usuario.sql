-- ============================================================================
-- Script SQL Idempotente: Creación de la tabla 'usuario' e índice único en PostgreSQL
-- Base de Datos: repositorio_db
-- ============================================================================

-- 1. Crear la tabla usuario si no existe
CREATE TABLE IF NOT EXISTS usuario (
    id_usuario SERIAL PRIMARY KEY,
    nombre_completo VARCHAR(150) NOT NULL,
    correo VARCHAR(150) NOT NULL,
    password_hash TEXT NOT NULL,
    rol VARCHAR(30) NOT NULL,
    activo BOOLEAN NOT NULL DEFAULT TRUE,
    fecha_creacion TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Crear índice único para correo en minúsculas (búsquedas case-insensitive rápidas y unicidad)
CREATE UNIQUE INDEX IF NOT EXISTS ix_usuario_correo_lower ON usuario (LOWER(correo));

-- Comentario informativo sobre los roles permitidos y usuarios iniciales:
-- Roles válidos: 'Admin', 'Consulta'
-- Usuarios iniciales de demostración creados por el seeder de la aplicación en Program.cs si la tabla está vacía:
--   1. Admin: admin@ejemplo.edu (configurable mediante SeedUsers:AdminEmail / SeedUsers:AdminPassword)
--   2. Consulta: consulta@ejemplo.edu (configurable mediante SeedUsers:ConsultaEmail / SeedUsers:ConsultaPassword)
