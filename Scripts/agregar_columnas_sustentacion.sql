-- Ejecutar UNA vez en la base de datos (PostgreSQL) antes de usar la nueva versión.
-- Si las columnas ya existen, no hace nada.
ALTER TABLE tesis ADD COLUMN IF NOT EXISTS estado_sustentacion VARCHAR(50) DEFAULT 'N/D';
ALTER TABLE tesis ADD COLUMN IF NOT EXISTS fecha_sustentacion DATE;

-- Las tesis que no tengan estado quedan como N/D
UPDATE tesis SET estado_sustentacion = 'N/D'
WHERE estado_sustentacion IS NULL OR TRIM(estado_sustentacion) = '';
