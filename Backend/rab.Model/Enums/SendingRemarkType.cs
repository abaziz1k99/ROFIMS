namespace rab.Model.Enums;

/// <summary>Destination of a new or inter-posting sending remark when the member joins.</summary>
public static class SendingRemarkType
{
    public const string RequestPosting = "RequestPosting";
    public const string ConfidentialRemark = "ConfidentialRemark";

    public static string Normalize(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string Validate(string text, string type)
    {
        if (type != null && type != RequestPosting && type != ConfidentialRemark)
            return "Invalid sending remark type.";
        if (text?.Length > 500)
            return "Sending remark cannot exceed 500 characters.";
        if (type != null && string.IsNullOrWhiteSpace(text))
            return "Enter a sending remark for the selected remark type.";
        return null;
    }

    public static string HistoryRemarks(string text, string type, string joiningRemark)
    {
        text = Normalize(text);
        joiningRemark = Normalize(joiningRemark);
        if (type != RequestPosting || text == null) return joiningRemark;
        return joiningRemark == null || joiningRemark == text
            ? text : text + "\nJoining: " + joiningRemark;
    }
}
