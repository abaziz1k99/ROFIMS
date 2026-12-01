-- ============================================================================
-- Refresh the dynamic-report views so they pick up the RabRankId column added
-- to vw_DynamicSearchEmployee / vw_DynamicReportEmployeeBase.
--
-- WHY: Nominal Roll "Rank Seniority" now orders by the RAB (equivalent) rank
-- ladder instead of the mother-org rank ladder. Each mother org curates its own
-- MotherOrgRank SortOrder, so those scales are only comparable within one org —
-- a mixed roll led by them interleaves an Army Sergeant with a Navy one at
-- random. The RAB ladder (CommonCode.SortOrder of the EquivalentName row, set on
-- basic-setup/equivalent-name and reached through the RankEquivalent map from
-- basic-setup/rank-equivalent) is the one scale that spans orgs. Ordering on it
-- needs the EquivalentName id, which the views previously did not expose — only
-- its resolved name (RabRank / RabRankBN).
--
-- The dependent views do `SELECT b.* FROM vw_DynamicReportEmployeeBase b`, and
-- SQL Server caches the column list of a `*` expansion at view-creation time.
-- After the base view gains a column, each dependent must be re-bound with
-- sp_refreshview or it will silently NOT expose it — and the EF models
-- (DynamicReportLongStayView, DynamicReportUnitDurationView) reference RabRankId,
-- so those reports would fail to materialise.
--
-- PREREQUISITE — run these two first, in this order:
--   1. vw_DynamicSearchEmployee.sql      (adds RabRankId = RankEquivalent.EquivalentNameID)
--   2. vw_DynamicReportEmployeeBase.sql  (passes RabRankId through)
--
-- Idempotent: safe to run repeatedly.
-- ============================================================================
SET NOCOUNT ON;

-- Fail loudly rather than silently refreshing views to the old shape.
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE [object_id] = OBJECT_ID(N'dbo.vw_DynamicReportEmployeeBase')
      AND [name] = N'RabRankId'
)
BEGIN
    THROW 50000, N'vw_DynamicReportEmployeeBase has no RabRankId column. Run vw_DynamicSearchEmployee.sql then vw_DynamicReportEmployeeBase.sql first.', 1;
END
GO

-- vw_DynamicReportLongStay backs BOTH the Stay-over-N-Years and the
-- Stay-After-Reliever-Joined reports; both expose Nominal Roll Seniority.
EXEC sp_refreshview N'dbo.vw_DynamicReportLongStay';
GO
EXEC sp_refreshview N'dbo.vw_DynamicReportUnitDuration';
GO
-- The remaining b.* views don't order by seniority, but they must stay in sync
-- with the base view's column list or a later `*` expansion drifts.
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
EXEC sp_refreshview N'dbo.vw_DynamicReportDeceased';
GO
-- NOTE: the Member Type (Nominal Roll) report queries vw_DynamicReportEmployeeBase
-- directly (no b.* wrapper view), so it needs no refresh — re-creating the base
-- view is enough.
PRINT 'Refreshed dynamic-report views for RabRankId (LongStay, UnitDuration, PresentStatus, JoiningLeave, Leave, Movement, Punishment, NearHome, Deceased).';
GO
