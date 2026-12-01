using System.Collections.Generic;
using MediatR;
using rab.Models;
using ViewModels;

namespace Queries.DynamicSearch;

public record DynamicSearchOffice(DynamicSearchRequest Request)
    : IRequest<(List<DynamicSearchOfficeView> Items, int TotalCount)>;
