using MediatR;
using Interfaces;
using ViewModels;
using Commands.NoteSheetReferenceEmployee;

namespace Handler.NoteSheetReferenceEmployee
{
    public class DeleteNoteSheetReferenceEmployeeHandler : IRequestHandler<DeleteNoteSheetReferenceEmployee, ResultViewModel>
    {
        private readonly INoteSheetReferenceEmployee _repo;
        public DeleteNoteSheetReferenceEmployeeHandler(INoteSheetReferenceEmployee repo)
        {
            _repo = repo;
        }
        public async Task<ResultViewModel> Handle(DeleteNoteSheetReferenceEmployee request, CancellationToken cancellationToken)
        {
            try
            {
                return await _repo.DeleteAsync(x => x.Id == request.Id);
            }
            catch (Exception) { throw; }
        }
    }
}
