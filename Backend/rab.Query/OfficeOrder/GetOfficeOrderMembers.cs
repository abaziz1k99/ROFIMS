using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.OfficeOrder;

/// <summary>Members of an office order generated without a note sheet.</summary>
public record GetOfficeOrderMembersRequest(int OfficeOrderId) : IRequest<List<OfficeOrderMemberDto>>;
