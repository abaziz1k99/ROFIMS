using MediatR;
using ViewModels;

namespace Commands.DraftCourse;

public record DeleteDraftRequest(int DraftListId) : IRequest<ResultViewModel>;
