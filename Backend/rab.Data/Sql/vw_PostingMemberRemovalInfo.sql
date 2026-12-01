-- View: Posting Member Removal Info
-- Returns removal history with all fields needed to construct the remark:
-- "পোস্টিং অর্ডার নং {no} তারিখ {date} এর মাধ্যমে {fromUnit} হতে {toHierarchy} এর অনুকূলে জারিকৃত আন্তঃ বদলির আদেশ বাতিল করা হয়েছে।"

CREATE OR ALTER VIEW [dbo].[vw_PostingMemberRemovalInfo] AS
SELECT
    h.[Id],
    h.[EmployeeId],
    h.[DraftPostingMasterId],
    h.[IsInterPosting],
    h.[DraftPostingNo],
    h.[PostingOrderMasterId],
    h.[PostingOrderNo],
    h.[PostingOrderApprovalStatusAtRemoval],
    h.[OriginalTransferRabUnitId],
    h.[CreatedDate]                                AS RemovedDate,

    -- Transfer TO: full hierarchy path top→bottom (CONCAT_WS skips NULLs)
    CONCAT_WS(', ', n4.[CodeValueEN], n3.[CodeValueEN], n2.[CodeValueEN], n1.[CodeValueEN], n0.[CodeValueEN])
                                                   AS TransferToUnitName,
    CONCAT_WS(', ', n4.[CodeValueBN], n3.[CodeValueBN], n2.[CodeValueBN], n1.[CodeValueBN], n0.[CodeValueBN])
                                                   AS TransferToUnitNameBN,

    -- Transfer FROM unit: employee's currently active RAB unit
    cc_from.[CodeValueEN]                          AS TransferFromUnitName,
    cc_from.[CodeValueBN]                          AS TransferFromUnitNameBN,

    -- Posting order date
    po.[PostingOrderDate]                          AS PostingOrderDate,

    -- Pre-built formatted remark (English unit names)
    -- Only for: InterPosting + removed after approved posting order
    CASE
        WHEN h.[IsInterPosting] = 1
             AND h.[PostingOrderApprovalStatusAtRemoval] = N'approve'
             AND COALESCE(h.[PostingOrderNo], h.[DraftPostingNo]) IS NOT NULL
             AND cc_from.[CodeValueEN] IS NOT NULL
             AND n0.[CodeValueEN] IS NOT NULL
        THEN N'পোস্টিং অর্ডার নং '
             + COALESCE(h.[PostingOrderNo], h.[DraftPostingNo])
             + CASE WHEN po.[PostingOrderDate] IS NOT NULL
                    THEN N' তারিখ ' + FORMAT(po.[PostingOrderDate], 'dd-MM-yyyy')
                    ELSE N'' END
             + N' এর মাধ্যমে '
             + cc_from.[CodeValueEN]
             + N' হতে '
             + CONCAT_WS(', ', n4.[CodeValueEN], n3.[CodeValueEN], n2.[CodeValueEN], n1.[CodeValueEN], n0.[CodeValueEN])
             + N' এর অনুকূলে জারিকৃত আন্তঃ বদলির আদেশ বাতিল করা হয়েছে।'
        WHEN h.[IsInterPosting] = 1
             AND h.[PostingOrderApprovalStatusAtRemoval] = N'approve'
             AND COALESCE(h.[PostingOrderNo], h.[DraftPostingNo]) IS NOT NULL
        THEN N'পোস্টিং অর্ডার নং '
             + COALESCE(h.[PostingOrderNo], h.[DraftPostingNo])
             + CASE WHEN po.[PostingOrderDate] IS NOT NULL
                    THEN N' তারিখ ' + FORMAT(po.[PostingOrderDate], 'dd-MM-yyyy')
                    ELSE N'' END
             + N' এর আন্তঃ বদলির আদেশ বাতিল করা হয়েছে।'
        ELSE NULL
    END                                            AS RemovalRemark,

    -- Pre-built formatted remark (Bangla unit names)
    -- Only for: InterPosting + removed after approved posting order
    CASE
        WHEN h.[IsInterPosting] = 1
             AND h.[PostingOrderApprovalStatusAtRemoval] = N'approve'
             AND COALESCE(h.[PostingOrderNo], h.[DraftPostingNo]) IS NOT NULL
             AND cc_from.[CodeValueBN] IS NOT NULL
             AND n0.[CodeValueBN] IS NOT NULL
        THEN N'পোস্টিং অর্ডার নং '
             + COALESCE(h.[PostingOrderNo], h.[DraftPostingNo])
             + CASE WHEN po.[PostingOrderDate] IS NOT NULL
                    THEN N' তারিখ ' + FORMAT(po.[PostingOrderDate], 'dd-MM-yyyy')
                    ELSE N'' END
             + N' এর মাধ্যমে '
             + cc_from.[CodeValueBN]
             + N' হতে '
             + CONCAT_WS(', ', n4.[CodeValueBN], n3.[CodeValueBN], n2.[CodeValueBN], n1.[CodeValueBN], n0.[CodeValueBN])
             + N' এর অনুকূলে জারিকৃত আন্তঃ বদলির আদেশ বাতিল করা হয়েছে।'
        WHEN h.[IsInterPosting] = 1
             AND h.[PostingOrderApprovalStatusAtRemoval] = N'approve'
             AND COALESCE(h.[PostingOrderNo], h.[DraftPostingNo]) IS NOT NULL
        THEN N'পোস্টিং অর্ডার নং '
             + COALESCE(h.[PostingOrderNo], h.[DraftPostingNo])
             + CASE WHEN po.[PostingOrderDate] IS NOT NULL
                    THEN N' তারিখ ' + FORMAT(po.[PostingOrderDate], 'dd-MM-yyyy')
                    ELSE N'' END
             + N' এর আন্তঃ বদলির আদেশ বাতিল করা হয়েছে।'
        ELSE NULL
    END                                            AS RemovalRemarkBN

FROM [dbo].[PostingMemberRemovalHistory] h

-- Walk up CommonCode parent chain for transfer-TO unit hierarchy (max 5 levels)
LEFT JOIN [dbo].[CommonCode] n0 ON n0.[CodeId] = h.[OriginalTransferRabUnitId]
LEFT JOIN [dbo].[CommonCode] n1 ON n1.[CodeId] = n0.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n2 ON n2.[CodeId] = n1.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n3 ON n3.[CodeId] = n2.[ParentCodeId]
LEFT JOIN [dbo].[CommonCode] n4 ON n4.[CodeId] = n3.[ParentCodeId]

-- Transfer FROM: employee's current active RAB unit
OUTER APPLY (
    SELECT TOP (1) p.[RABUnitCodeId]
    FROM [dbo].[PreviousRABServiceInfo] p
    WHERE p.[EmployeeID] = h.[EmployeeId]
      AND p.[IsCurrentlyActive] = 1
    ORDER BY p.[PreviousRABServiceID] DESC
) prs

LEFT JOIN [dbo].[CommonCode] cc_from
    ON cc_from.[CodeId] = prs.[RABUnitCodeId]
   AND cc_from.[CodeType] IN (N'RABUNIT', N'RabUnit')

-- Posting order date
LEFT JOIN [dbo].[PostingOrderMaster] po
    ON po.[Id] = h.[PostingOrderMasterId];

GO
