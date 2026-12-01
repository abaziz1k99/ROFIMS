using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using rab.Models;
using ViewModels;

namespace Interfaces;

public interface IPostingOrderService
{
    Task<ResultViewModel> CreatePostingOrderAsync(
        string postingOrderNo,
        string postingOrderDate,
        string postingType,
        int noteSheetId,
        int? refPostingOrderMasterId,
        string referenceNumber,
        string subject,
        string mainText,
        string subText,
        string textType,
        string filesReferences,
        string remarks,
        string footerText,
        List<int> employeeIds,
        string createdBy,
        CancellationToken cancellationToken = default,
        int? postingOrderNumberConfigId = null,
        int? approvalEmployeeId = null,
        List<PostingOrderMemberInput> members = null);

    Task<ResultViewModel> UpdatePostingOrderAsync(
        int id,
        string postingOrderNo,
        string postingOrderDate,
        string postingType,
        int? refPostingOrderMasterId,
        string referenceNumber,
        string subject,
        string mainText,
        string subText,
        string textType,
        string filesReferences,
        string status,
        string remarks,
        string footerText,
        List<int> employeeIds,
        string updatedBy,
        CancellationToken cancellationToken = default,
        int? approvalEmployeeId = null);

    Task<List<PostingOrderMasterDto>> GetPostingOrderMastersAsync(CancellationToken cancellationToken = default);
    Task<PostingOrderMasterWithDetailsDto> GetPostingOrderByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<VwNewPostingOrderWithEmployees>> GetPostingOrderEmployeesAsync(int postingOrderMasterId, CancellationToken cancellationToken = default);

    Task<ResultViewModel> ApprovePostingOrderAsync(int id, string approvalNote, string approvedBy, CancellationToken cancellationToken = default);
    Task<ResultViewModel> CancelPostingOrderAsync(int id, string cancelReason, string cancelledBy, CancellationToken cancellationToken = default);
}
