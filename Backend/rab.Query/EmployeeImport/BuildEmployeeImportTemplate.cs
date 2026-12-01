using MediatR;

namespace Queries.EmployeeImport;

/// <summary>Builds the bulk-employee-import .xlsx template (data sheet + hidden lookups + dropdowns). Returns the file bytes.</summary>
public record BuildEmployeeImportTemplate() : IRequest<byte[]>;
