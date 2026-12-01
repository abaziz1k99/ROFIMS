using System.Collections.Generic;
using MediatR;
using ViewModels;

namespace Queries.DynamicSearch;

public record GetDynamicSearchFields(SearchCategory Category)
    : IRequest<List<SearchFieldDefinition>>;
