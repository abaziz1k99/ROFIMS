-- ============================================================================
-- Refresh the "SELECT b.*" dynamic-report views so they pick up the
-- Awards / AwardsBN / RABUnitHierarchy / RABUnitHierarchyBN columns that were
-- added to vw_DynamicReportEmployeeBase.
--
-- These views do `SELECT b.* FROM vw_DynamicReportEmployeeBase b`, and SQL
-- Server caches the column list of a `*` expansion at view-creation time. After
-- the base view gains columns, each dependent must be re-bound with
-- sp_refreshview or it will silently NOT expose the new columns (the EF model +
-- field registry reference them, so the report would return NULLs).
--
-- PREREQUISITE: vw_DynamicReportEmployeeBase must already include the
-- Awards/AwardsBN/RABUnitHierarchy/RABUnitHierarchyBN columns
-- (see vw_DynamicReportEmployeeBase.sql). Run that first if needed.
--
-- Idempotent: safe to run repeatedly.
-- ============================================================================
SET NOCOUNT ON;

EXEC sp_refreshview N'dbo.vw_DynamicReportPresentStatus';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportJoiningLeave';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportLeave';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportMovement';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportPunishment';
GO
-- vw_DynamicReportNearHome backs BOTH the Near-Home and Rank-Wise reports.
EXEC sp_refreshview N'dbo.vw_DynamicReportNearHome';
GO
-- NOTE: the RFTS report queries vw_DynamicReportEmployeeBase directly (no b.*
-- wrapper view), so it needs no refresh — only the base view + RftsReportFieldRegistry.
--
EXEC sp_refreshview N'dbo.vw_DynamicReportUnitDuration';
GO
-- vw_DynamicReportLongStay backs BOTH the Stay-over-N-Years and Stay-After-Reliever-Joined reports.
EXEC sp_refreshview N'dbo.vw_DynamicReportLongStay';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportDeceased';
GO
-- Additional views appended as each remaining report is migrated:
-- vw_DynamicReportFamilyMember is NOT a b.* view (it reads vw_DynamicSearchEmployee
-- with per-family-member rows) — it needs its own column additions, not a refresh.
PRINT 'Refreshed dynamic-report views (PresentStatus, JoiningLeave, Leave, Movement, Punishment, NearHome, UnitDuration, LongStay, Deceased).';
GO
