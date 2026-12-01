using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Queries.NoteSheetReferenceEmployee;
using rab.Model.Enums;
using rab.Models;
using ViewModels;

namespace Handler.NoteSheetReferenceEmployee
{
    public class GetApprovedNoteSheetsByEmployeeIdHandler : IRequestHandler<GetApprovedNoteSheetsByEmployeeId, List<EmployeeApprovedNoteSheetDto>>
    {
        private readonly Entity _db;

        public GetApprovedNoteSheetsByEmployeeIdHandler(Entity db)
        {
            _db = db;
        }

        public async Task<List<EmployeeApprovedNoteSheetDto>> Handle(GetApprovedNoteSheetsByEmployeeId request, CancellationToken cancellationToken)
        {
            var result = await (
                from re in _db.NoteSheetReferenceEmployee.AsNoTracking()
                join ns in _db.NoteSheetInfo.AsNoTracking()
                    on re.NoteSheetId equals ns.NoteSheetId
                where re.EmployeeId == request.EmployeeId
                      && ns.CurrentStatus == NoteSheetCurrentStatus.FinalApproval
                      && ns.NoteSheetType == NoteSheetType.General
                      && !ns.IsDeleted
                join oo in _db.GeneralNotesheetOfficeOrder.AsNoTracking().Where(o => !o.IsDeleted)
                    on (int?)ns.NoteSheetId equals oo.NoteSheetId into ooJoin
                from oo in ooJoin.DefaultIfEmpty()
                orderby ns.NoteSheetId descending
                select new EmployeeApprovedNoteSheetDto
                {
                    NoteSheetId = ns.NoteSheetId,
                    NoteSheetNo = ns.NoteSheetNo,
                    NoteSheetDate = ns.NoteSheetDate.ToString("yyyy-MM-dd"),
                    Subject = ns.Subject,
                    FinalApprovalApprovedDate = ns.FinalApprovalApprovedDate != null
                        ? ns.FinalApprovalApprovedDate.Value.ToString("yyyy-MM-dd")
                        : null,
                    OfficeOrderId = oo != null ? oo.Id : (int?)null,
                    OfficeOrderLetterNo = oo != null ? oo.LetterNo : null,
                    OfficeOrderLetterDate = oo != null ? oo.LetterDate.ToString("yyyy-MM-dd") : null,
                    OfficeOrderStatus = oo != null ? oo.Status : null
                }
            ).ToListAsync(cancellationToken);

            // Approved office orders generated without a note sheet, linked through their own member rows.
            var withoutNoteSheet = await (
                from m in _db.GeneralNotesheetOfficeOrderMember.AsNoTracking()
                join oo in _db.GeneralNotesheetOfficeOrder.AsNoTracking()
                    on m.OfficeOrderId equals oo.Id
                where m.EmployeeId == request.EmployeeId
                      && oo.NoteSheetId == null
                      && !oo.IsDeleted
                      && oo.ApprovalStatus == ApprovalStatus.Approve
                orderby oo.Id descending
                select new EmployeeApprovedNoteSheetDto
                {
                    NoteSheetId = null,
                    NoteSheetNo = null,
                    NoteSheetDate = null,
                    Subject = oo.Subject,
                    FinalApprovalApprovedDate = oo.ApprovalDate != null
                        ? oo.ApprovalDate.Value.ToString("yyyy-MM-dd")
                        : null,
                    OfficeOrderId = oo.Id,
                    OfficeOrderLetterNo = oo.LetterNo,
                    OfficeOrderLetterDate = oo.LetterDate.ToString("yyyy-MM-dd"),
                    OfficeOrderStatus = oo.Status
                }
            ).ToListAsync(cancellationToken);

            result.AddRange(withoutNoteSheet);
            return result;
        }
    }
}
