using MediatR;
using ViewModels;

namespace Queries.RftsCourseRef;

/// <summary>
/// Data for the RFTS orientation-training nominal roll export
/// (র‍্যাব ওরিয়েন্টেশন ট্রেনিং এ অংশগ্রহণের নিমিত্তে সংযুক্তকৃত র‍্যাব সদস্যদের নামীয় তালিকা).
/// Null when the course is missing or deleted.
/// </summary>
public record GetRftsCourseRefReportRequest(int Id) : IRequest<RftsCourseRefReportDto>;
