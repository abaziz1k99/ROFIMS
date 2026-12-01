using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Queries.NoteSheetReferenceEmployee;
using rab.Models;

namespace Handler.NoteSheetReferenceEmployee
{
    public class GetNoteSheetReferenceEmployeesByNoteSheetIdHandler : IRequestHandler<GetNoteSheetReferenceEmployeesByNoteSheetId, IQueryable<rab.Models.NoteSheetReferenceEmployee>>
    {
        private readonly Entity _db;
        public GetNoteSheetReferenceEmployeesByNoteSheetIdHandler(Entity db)
        {
            _db = db;
        }

        /// <summary>
        /// Members come back in posting order (same keys as sp_GetDraftPostingEmployees), so callers
        /// render them as-is instead of downloading the rank/org ladders and sorting client-side.
        /// Keys are read from the member's InformationJson snapshot (armyRankId, motherOrganizationId,
        /// trade, serviceId) so the order matches what the note sheet shows, even after a promotion:
        /// RAB-equivalent rank → mother-org rank → root mother org → trade → numeric service id.
        /// NULL keys sort last within their group; Id is the final tie-break.
        /// </summary>
        public async Task<IQueryable<rab.Models.NoteSheetReferenceEmployee>> Handle(GetNoteSheetReferenceEmployeesByNoteSheetId request, CancellationToken cancellationToken)
        {
            const string sql = """
                    SELECT r.*
                    FROM [dbo].[NoteSheetReferenceEmployee] r
                    CROSS APPLY (
                        SELECT CASE WHEN ISJSON(r.[InformationJson]) = 1 THEN r.[InformationJson] END AS J
                    ) js
                    CROSS APPLY (
                        SELECT TRY_CAST(JSON_VALUE(js.J, '$.values.armyRankId') AS INT)           AS RankId,
                               TRY_CAST(JSON_VALUE(js.J, '$.values.motherOrganizationId') AS INT) AS OrgId,
                               NULLIF(LTRIM(RTRIM(JSON_VALUE(js.J, '$.values.trade'))), N'')     AS Trade,
                               JSON_VALUE(js.J, '$.values.serviceId')                            AS ServiceId
                    ) k
                    OUTER APPLY (
                        SELECT TOP (1) re.[EquivalentNameID]
                        FROM [dbo].[RankEquivalent] re
                        WHERE re.[MotherOrgRankId] = k.RankId
                        ORDER BY re.[SortOrder], re.[EquivalentNameID]
                    ) rabrank
                    LEFT JOIN [dbo].[CommonCode] cc_rabrank
                        ON cc_rabrank.[CodeId] = rabrank.[EquivalentNameID]
                       AND cc_rabrank.[CodeType] = N'EquivalentName'
                    LEFT JOIN [dbo].[CommonCode] cc_rank
                        ON cc_rank.[CodeId] = k.RankId
                    -- The snapshot may hold the leaf unit or the root org: group by the root either way.
                    LEFT JOIN [dbo].[MotherOrg] mo
                        ON mo.[OrgId] = k.OrgId
                    LEFT JOIN [dbo].[MotherOrg] mo_parent
                        ON mo_parent.[OrgId] = mo.[ParentOrg]
                    CROSS APPLY (
                        SELECT CASE WHEN mo_parent.[OrgId] IS NOT NULL THEN mo_parent.[SortOrder] ELSE mo.[SortOrder] END AS OrgSortOrder
                    ) org
                    WHERE r.[NoteSheetId] = @noteSheetId
                    ORDER BY CASE WHEN cc_rabrank.[SortOrder] IS NULL THEN 1 ELSE 0 END,
                             cc_rabrank.[SortOrder],
                             CASE WHEN cc_rank.[SortOrder] IS NULL THEN 1 ELSE 0 END,
                             cc_rank.[SortOrder],
                             CASE WHEN org.OrgSortOrder IS NULL THEN 1 ELSE 0 END,
                             org.OrgSortOrder,
                             CASE WHEN k.Trade IS NULL THEN 1 ELSE 0 END,
                             k.Trade,
                             TRY_CAST(k.ServiceId AS BIGINT),
                             k.ServiceId,
                             r.[Id]
                    """;

            // FromSql is composable by EF Core and wraps this SELECT as a derived table.
            // SQL Server rejects its ORDER BY in that position, so execute the ordered query
            // directly and materialize the entity from the reader.
            var connection = _db.Database.GetDbConnection();
            var closeConnection = connection.State != System.Data.ConnectionState.Open;
            if (closeConnection)
                await _db.Database.OpenConnectionAsync(cancellationToken);

            var rows = new List<rab.Models.NoteSheetReferenceEmployee>();
            try
            {
                await using var command = connection.CreateCommand();
                command.CommandText = sql;
                command.CommandType = System.Data.CommandType.Text;
                var transaction = _db.Database.CurrentTransaction;
                if (transaction is not null)
                    command.Transaction = transaction.GetDbTransaction();

                var parameter = command.CreateParameter();
                parameter.ParameterName = "@noteSheetId";
                parameter.Value = request.NoteSheetId;
                command.Parameters.Add(parameter);

                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                var ordinals = Enumerable.Range(0, reader.FieldCount)
                    .ToDictionary(reader.GetName, i => i, StringComparer.OrdinalIgnoreCase);
                while (await reader.ReadAsync(cancellationToken))
                {
                    object? Value(string name) => reader.IsDBNull(ordinals[name]) ? null : reader.GetValue(ordinals[name]);

                    rows.Add(new rab.Models.NoteSheetReferenceEmployee
                    {
                        Id = Convert.ToInt32(Value("Id")),
                        NoteSheetId = Convert.ToInt32(Value("NoteSheetId")),
                        EmployeeId = Convert.ToInt32(Value("EmployeeId")),
                        PostedOutId = Value("PostedOutId") is { } postedOutId ? Convert.ToInt32(postedOutId) : null,
                        InformationJson = Value("InformationJson") as string,
                        CreatedBy = Value("CreatedBy") as string,
                        CreatedDate = (DateTimeOffset)Value("CreatedDate")!,
                        LastUpdatedBy = Value("LastUpdatedBy") as string,
                        Lastupdate = (DateTimeOffset)Value("Lastupdate")!
                    });
                }
            }
            finally
            {
                if (closeConnection)
                    await _db.Database.CloseConnectionAsync();
            }

            return rows.AsQueryable();
        }
    }
}
