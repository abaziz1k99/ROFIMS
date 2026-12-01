-- Stored Procedure: Returns ancestor chain for a CommonCode node (from leaf to root).
-- Used by GetParentalInfo API for tree pre-selection.
-- Must return ALL columns that EF Core's CommonCode entity expects (including IsDefault).

CREATE OR ALTER PROCEDURE [dbo].[usp_GetCommonCodeAncestors]
    @CodeId INT
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Ancestors AS (
        SELECT
            [OrgId], [CodeId], [CodeType], [CodeValueEN], [CodeValueBN],
            [CommCode], [DisplayCodeValueEN], [DisplayCodeValueBN],
            [Status], [ParentCodeId], [SortOrder], [Level], [IsDefault],
            [CreatedBy], [CreatedDate], [LastUpdatedBy], [Lastupdate]
        FROM [dbo].[CommonCode]
        WHERE [CodeId] = @CodeId

        UNION ALL

        SELECT
            cc.[OrgId], cc.[CodeId], cc.[CodeType], cc.[CodeValueEN], cc.[CodeValueBN],
            cc.[CommCode], cc.[DisplayCodeValueEN], cc.[DisplayCodeValueBN],
            cc.[Status], cc.[ParentCodeId], cc.[SortOrder], cc.[Level], cc.[IsDefault],
            cc.[CreatedBy], cc.[CreatedDate], cc.[LastUpdatedBy], cc.[Lastupdate]
        FROM [dbo].[CommonCode] cc
        INNER JOIN Ancestors a ON a.[ParentCodeId] = cc.[CodeId]
    )
    SELECT * FROM Ancestors;
END
GO
