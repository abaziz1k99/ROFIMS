using rab.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using MediatR;
using System.Threading.Tasks;
using System.Threading;
using Interfaces;
using ViewModels;
using Queries.NoteSheetInfo;
using Microsoft.EntityFrameworkCore;

namespace Handler.NoteSheetInfo
{
	public class GetNoteSheetInfoOnKeysHandler : IRequestHandler<GetNoteSheetInfoOnKeys, IQueryable<rab.Models.NoteSheetInfo>>
	{
		private readonly INoteSheetInfo inotesheetinfo;
		private readonly Entity _db;

		public GetNoteSheetInfoOnKeysHandler(INoteSheetInfo _inotesheetinfo, Entity db)
		{
			inotesheetinfo = _inotesheetinfo;
			_db = db;
		}

		public async Task<IQueryable<rab.Models.NoteSheetInfo>> Handle(GetNoteSheetInfoOnKeys request, CancellationToken cancellationToken)
		{
			try
			{
				var data = await inotesheetinfo.FindByConditionAsync(x => x.NoteSheetId == request.NoteSheetId);
				var list = data.ToList();

				// Bring the subject in by relation: General note-sheets store NoteSheetSubjectId —
				// resolve the master's BN/EN text (by TextType) into Subject so every consumer
				// (preview / edit / list / exports) shows the up-to-date subject text by id.
				await ResolveSubjectsAsync(list, cancellationToken);

				return list.AsQueryable();
			}
			catch (Exception)
			{
				throw;
			}
		}

		/// <summary>Overwrite Subject with the NoteSheetSubject master text (looked up by id), per TextType.</summary>
		private async Task ResolveSubjectsAsync(List<rab.Models.NoteSheetInfo> list, CancellationToken ct)
		{
			var ids = list
				.Where(n => n.NoteSheetSubjectId.HasValue && n.NoteSheetSubjectId.Value > 0)
				.Select(n => n.NoteSheetSubjectId.Value)
				.Distinct()
				.ToList();

			if (ids.Count == 0) return;

			var subjects = await _db.NoteSheetSubject
				.AsNoTracking()
				.Where(s => ids.Contains(s.Id))
				.ToDictionaryAsync(s => s.Id, ct);

			foreach (var ns in list)
			{
				if (ns.NoteSheetSubjectId is int sid && subjects.TryGetValue(sid, out var subj))
				{
					var bn = ns.TextType == 1;
					var text = bn
						? (string.IsNullOrWhiteSpace(subj.SubjectBN) ? subj.SubjectEN : subj.SubjectBN)
						: (string.IsNullOrWhiteSpace(subj.SubjectEN) ? subj.SubjectBN : subj.SubjectEN);

					if (!string.IsNullOrWhiteSpace(text))
						ns.Subject = text;
				}
			}
		}
	}
}
