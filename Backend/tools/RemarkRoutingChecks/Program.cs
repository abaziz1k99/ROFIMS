using rab.Model.Enums;

// Run: dotnet run --project tools/RemarkRoutingChecks
// Both posting flows use this policy after resolving their own approved receive snapshot.
var checks = 0;
void Equal(string expected, string actual, string scenario)
{
    if (expected != actual) throw new InvalidOperationException("Failed: " + scenario);
    checks++;
}

Equal(null, SendingRemarkType.Normalize("   "), "empty selection normalizes to None");
Equal("text", SendingRemarkType.Normalize(" text "), "whitespace normalized");
Equal(null, SendingRemarkType.Validate("unclassified", null), "None retains written text");
if (SendingRemarkType.Validate(" ", SendingRemarkType.RequestPosting) == null)
    throw new InvalidOperationException("A classified remark needs text.");
checks++;
if (SendingRemarkType.Validate("text", "requestposting") == null)
    throw new InvalidOperationException("Invalid type accepted.");
checks++;
if (SendingRemarkType.Validate(new string('x', 501), SendingRemarkType.ConfidentialRemark) == null)
    throw new InvalidOperationException("An oversized classified remark was accepted.");
checks++;
Equal("requested", SendingRemarkType.HistoryRemarks("requested", SendingRemarkType.RequestPosting, null), "request reaches history");
Equal("requested\nJoining: joined", SendingRemarkType.HistoryRemarks("requested", SendingRemarkType.RequestPosting, "joined"), "joining remark preserved");
Equal("same", SendingRemarkType.HistoryRemarks("same", SendingRemarkType.RequestPosting, "same"), "identical remarks not duplicated");
Equal(null, SendingRemarkType.HistoryRemarks("secret", SendingRemarkType.ConfidentialRemark, null), "confidential text excluded from history");
Equal("joined", SendingRemarkType.HistoryRemarks("secret", SendingRemarkType.ConfidentialRemark, "joined"), "only joining text in confidential member history");
Equal("joined", SendingRemarkType.HistoryRemarks("previously classified", null, "joined"), "clearing the type stops routing");
Equal(null, SendingRemarkType.HistoryRemarks("unclassified", null, null), "legacy remarks not inferred");
var unicodeText = new string('\u09ac', 500);
Equal(null, SendingRemarkType.Validate(unicodeText, SendingRemarkType.RequestPosting), "500-character Bangla text accepted");
Equal(unicodeText + "\nJoining: " + new string('j', 500),
    SendingRemarkType.HistoryRemarks(unicodeText, SendingRemarkType.RequestPosting, new string('j', 500)),
    "long Unicode and joining remarks preserved without truncation");
Console.WriteLine($"Passed {checks} remark-routing policy checks.");
