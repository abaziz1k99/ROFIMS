using System;
using System.Linq;

namespace Handler.NoteSheetStyleConfig
{
	/// <summary>
	/// Built-in style used when a note-sheet type has no saved row. These values must
	/// match the fallbacks written in the preview SCSS (var(--ns-..., default)) so an
	/// unsaved type renders exactly as it did before style configuration existed.
	/// </summary>
	internal static class NoteSheetStyleConfigDefaults
	{
		private static readonly string[] PageSizes = { "A4", "Legal" };

		public static rab.Models.NoteSheetStyleConfig Create(string noteSheetType)
		{
			var d = new rab.Models.NoteSheetStyleConfig
			{
				ConfigId = 0,
				NoteSheetType = noteSheetType,
				FontDelta = 0m,
				DefaultPageSize = "Legal",
				ApproverGapPx = 24,
				ApproverGapEm = 6.25m,
				SigDateGapEm = 1m,
				InitiatorTopMarginPx = 25,
				ApproverMinHeightPx = 45,
				Status = true,
				CreatedBy = "",
				LastUpdatedBy = ""
			};
			switch (noteSheetType)
			{
				case "General":
					d.DefaultPageSize = "A4";
					d.ApproverGapEm = 0m;
					d.SigDateGapEm = 2m;
					d.InitiatorTopMarginPx = 24;
					d.ApproverMinHeightPx = 90;
					break;
				case "ExBDLeave":
					d.SigDateGapEm = 2m;
					d.InitiatorTopMarginPx = 40;
					d.ApproverMinHeightPx = 90;
					break;
			}
			return d;
		}

		/// <summary>Readable error message, or null when the model is acceptable.</summary>
		public static string Validate(rab.Models.NoteSheetStyleConfig m)
		{
			if (m == null) return "Style configuration is required.";
			if (string.IsNullOrWhiteSpace(m.NoteSheetType)) return "NoteSheetType is required.";
			if (m.FontDelta < -2m || m.FontDelta > 2m) return "Font size change must be between -2 and +2 pt.";
			if (!PageSizes.Contains(m.DefaultPageSize)) return "Page size must be A4 or Legal.";
			if (m.ApproverGapPx < 0 || m.ApproverGapPx > 200) return "Approver gap (px) must be between 0 and 200.";
			if (m.ApproverGapEm < 0m || m.ApproverGapEm > 30m) return "Approver gap (lines) must be between 0 and 30.";
			if (m.SigDateGapEm < 0m || m.SigDateGapEm > 10m) return "Signature date gap must be between 0 and 10.";
			if (m.InitiatorTopMarginPx < 0 || m.InitiatorTopMarginPx > 200) return "Initiator top margin must be between 0 and 200 px.";
			if (m.ApproverMinHeightPx < 0 || m.ApproverMinHeightPx > 300) return "Approver block height must be between 0 and 300 px.";
			return null;
		}
	}
}
