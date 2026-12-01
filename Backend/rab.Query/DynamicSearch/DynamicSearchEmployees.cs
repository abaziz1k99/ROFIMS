using System.Collections.Generic;
using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.DynamicSearch;

public record DynamicSearchEmployees(DynamicSearchRequest Request, string CurrentUserId)
    : IRequest<(List<DynamicSearchEmployeeView> Items, int TotalCount, bool OrgScopeRestricted)>;
