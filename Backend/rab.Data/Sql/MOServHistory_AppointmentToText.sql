-- Convert MOServHistory.Appointment from a CommonCode id (INT) to free text.
-- The service-history Appointment is now typed manually, not picked from a dropdown.
--   Appointment : INT -> NVARCHAR(200)
-- Existing numeric ids remain as their string form; re-run vw_MOServHistoryByEmployee
-- afterwards so the view stops joining CommonCode for the label.

-- Drop any FK constraint(s) on MOServHistory.Appointment (it referenced CommonCode).
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE [dbo].[MOServHistory] DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(10)
FROM sys.foreign_keys fk
INNER JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
INNER JOIN sys.columns c ON c.object_id = fkc.parent_object_id AND c.column_id = fkc.parent_column_id
WHERE fk.parent_object_id = OBJECT_ID('dbo.MOServHistory')
  AND c.name = 'Appointment';
IF @sql <> N'' EXEC sp_executesql @sql;
GO

ALTER TABLE [dbo].[MOServHistory]
ALTER COLUMN [Appointment] NVARCHAR(200) NULL;
GO
