-- Apply before deploying the API. Existing approved notesheets can be backfilled
-- with Backfill_InterPostingWorkplaceSnapshots.sql after reviewing its historical-data limits.
IF COL_LENGTH('dbo.NoteSheetInfo', 'InterPostingWorkplaceSnapshotJson') IS NULL
    ALTER TABLE dbo.NoteSheetInfo ADD InterPostingWorkplaceSnapshotJson nvarchar(max) NULL;
GO
-- Run after Add_InterPostingWorkplaceSnapshot.sql, before deploying the API.
-- Freeze existing approved inter-posting documents. Later history rows and the
-- transfer created by this notesheet are excluded using service start dates and
-- SourcePostingReceiveId. A historical service may be entered after approval;
-- CreatedDate is used only when ServiceFrom is unknown. This cannot recover deleted/edited history or former
-- mother-unit/district/code names: those labels use the currently stored values.
-- Review the reconstructed values against archived documents where available.
-- Idempotent: an existing snapshot is never overwritten.
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

UPDATE n
SET InterPostingWorkplaceSnapshotJson = (
    SELECT dd.EmployeeId,
        CONCAT_WS(N'/ ', NULLIF(mother.NameEN, N''), NULLIF(history.ChainEN, N'')) AS PreviousWorkplace,
        CONCAT_WS(N'/ ', NULLIF(mother.NameBN, N''), NULLIF(history.ChainBN, N'')) AS PreviousWorkplaceBN
    FROM dbo.DraftInterPostingDetail dd
    INNER JOIN dbo.vw_EmployeeList el ON el.EmployeeID = dd.EmployeeId
    LEFT JOIN dbo.EmployeeInfo e ON e.EmployeeID = dd.EmployeeId
    LEFT JOIN dbo.MotherOrg mo ON mo.OrgId = e.LastMotherUnit
    LEFT JOIN dbo.MotherOrg root ON root.OrgId = mo.ParentOrg
    LEFT JOIN dbo.CommonCode district ON district.CodeId = COALESCE(e.LastMotherUnitDistrictId, mo.DistrictId)
    CROSS APPLY (
        SELECT CONCAT_WS(N', ', NULLIF(el.MotherUnitName, N''),
                CASE WHEN ISNULL(COALESCE(root.OrgNameEN, mo.OrgNameEN), N'') <> N'Police' THEN district.CodeValueEN END) AS NameEN,
            CONCAT_WS(N', ', COALESCE(NULLIF(el.MotherUnitNameBN, N''), NULLIF(el.MotherUnitName, N'')),
                CASE WHEN ISNULL(COALESCE(root.OrgNameEN, mo.OrgNameEN), N'') <> N'Police'
                    THEN COALESCE(NULLIF(district.CodeValueBN, N''), district.CodeValueEN) END) AS NameBN
    ) mother
    OUTER APPLY (
        SELECT STRING_AGG(CAST(h.NameEN AS nvarchar(max)), N'/ ') WITHIN GROUP (ORDER BY h.Sequence) AS ChainEN,
            STRING_AGG(CAST(h.NameBN AS nvarchar(max)), N'/ ') WITHIN GROUP (ORDER BY h.Sequence) AS ChainBN
        FROM (
                SELECT ROW_NUMBER() OVER (ORDER BY p.ServiceFrom, p.PreviousRABServiceID) AS Sequence,
                    COALESCE(ss.CodeValueEN, se.CodeValueEN, sb.CodeValueEN, br.CodeValueEN, wg.CodeValueEN, un.CodeValueEN) AS NameEN,
                    COALESCE(ss.CodeValueBN, ss.CodeValueEN, se.CodeValueBN, se.CodeValueEN,
                        sb.CodeValueBN, sb.CodeValueEN, br.CodeValueBN, br.CodeValueEN,
                        wg.CodeValueBN, wg.CodeValueEN, un.CodeValueBN, un.CodeValueEN) AS NameBN
                FROM dbo.PreviousRABServiceInfo p
                LEFT JOIN dbo.PostingReceive pr ON pr.Id = p.SourcePostingReceiveId
                LEFT JOIN dbo.CommonCode un ON un.CodeId = p.RABUnitCodeId
                LEFT JOIN dbo.CommonCode wg ON wg.CodeId = p.RABWingCodeId
                LEFT JOIN dbo.CommonCode br ON br.CodeId = p.RABBranchCodeId
                LEFT JOIN dbo.CommonCode sb ON sb.CodeId = p.RABSubBranchCodeId
                LEFT JOIN dbo.CommonCode se ON se.CodeId = p.RABSectionCodeId
                LEFT JOIN dbo.CommonCode ss ON ss.CodeId = p.RABSubSectionCodeId
                WHERE p.EmployeeID = dd.EmployeeId
                    AND (
                        p.ServiceFrom <= CONVERT(date, SWITCHOFFSET(n.FinalApprovalApprovedDate, '+06:00'))
                        OR (p.ServiceFrom IS NULL AND p.CreatedDate <= n.FinalApprovalApprovedDate)
                    )
                    AND (pr.NoteSheetId IS NULL OR pr.NoteSheetId <> n.NoteSheetId)
        ) h
    ) history
    WHERE dd.DraftInterPostingMasterId = n.DraftPostingMasterId
    ORDER BY dd.Id
    FOR JSON PATH
)
FROM dbo.NoteSheetInfo n
WHERE n.NoteSheetType = N'InterPosting'
    AND n.FinalApprovalStatus = N'approve'
    AND n.FinalApprovalApprovedDate IS NOT NULL
    AND n.DraftPostingMasterId IS NOT NULL
    AND n.IsDeleted = 0
    AND n.InterPostingWorkplaceSnapshotJson IS NULL;

PRINT CONCAT('Approved inter-posting workplace snapshots backfilled: ', @@ROWCOUNT);
GO
