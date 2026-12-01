using MediatR;
using rab.Models;

namespace Queries.ExBdLeaveApplication;

public record GetExBdLeaveNoteSheetBodyData(int ExBdLeaveApplicationId) : IRequest<ExBdLeaveNoteSheetBodyData>;
