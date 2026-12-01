using MediatR;
using ViewModels;

namespace Commands.EmployeeImport;

/// <summary>Parses an uploaded .xlsx and inserts EmployeeInfo + one PreviousRABServiceInfo per row. Dedups on ServiceId+RABID.</summary>
public record ImportEmployeeBulk(byte[] FileContent, string CreatedBy) : IRequest<EmployeeImportResult>;
