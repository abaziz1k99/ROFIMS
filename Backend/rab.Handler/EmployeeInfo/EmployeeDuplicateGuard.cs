using System.Linq;
using System.Threading.Tasks;
using Interfaces;
using ViewModels;

namespace Handler.EmployeeInfo
{
	/// <summary>
	/// Server-side uniqueness guard for member identifiers.
	///
	/// The entry screens (serving-member-entry, emp-basic-info) check RAB ID and
	/// (Mother Organization + Prefix + Service ID) while the operator types, but that answer is
	/// stale by the time Save is pressed: two operators entering the same member concurrently
	/// both see "no duplicate" and both save. This runs the check server-side, immediately
	/// before the write, and against the whole table -- the UI check goes through SearchByIdAsyn,
	/// which also hides rows outside the caller's unit scope, so it can miss an existing member.
	///
	/// It narrows the race window but cannot remove it. The unique indexes
	/// UX_EmployeeInfo_RABID and UX_EmployeeInfo_Org_Prefix_ServiceId
	/// (rab.Data/Sql/EmployeeInfo_UniqueRabId_ServiceId.sql) are what actually make the write
	/// atomic; the loser of the race is reported as a 409 by RepositoryBase.SaveAsync/UpdateAsync.
	/// </summary>
	internal static class EmployeeDuplicateGuard
	{
		/// <summary>Message shown to the operator for any duplicate-identifier rejection.</summary>
		private const string DuplicateMessage = "RAB ID or Service ID already exist";


		/// <summary>
		/// Returns a 409 result when another member already holds this RAB ID, or the same
		/// Mother Organization + Prefix + Service ID combination. Null when the model is unique.
		/// The member's own row (matched on EmployeeID) never counts as a duplicate, so this is
		/// safe on update as well as insert.
		/// </summary>
		public static async Task<ResultViewModel> FindDuplicateAsync(IEmployeeInfo repository, rab.Models.EmployeeInfo model)
		{
			var employeeId = model.EmployeeID;

			var rabId = model.RABID?.Trim();
			if (!string.IsNullOrEmpty(rabId))
			{
				var byRabId = await repository.FindByConditionAsync(
					x => x.RABID == rabId && x.EmployeeID != employeeId);
				if (byRabId.Any())
					return Conflict("rabid", DuplicateMessage);
			}

			var serviceId = model.ServiceId?.Trim();
			if (!string.IsNullOrEmpty(serviceId) && model.OrgId.HasValue && model.Prefix.HasValue)
			{
				var orgId = model.OrgId.Value;
				var prefix = model.Prefix.Value;
				var byServiceId = await repository.FindByConditionAsync(
					x => x.ServiceId == serviceId
					  && x.OrgId == orgId
					  && x.Prefix == prefix
					  && x.EmployeeID != employeeId);
				if (byServiceId.Any())
					return Conflict("serviceId", DuplicateMessage);
			}

			return null;
		}

		/// <summary>
		/// Turns the generic 409 that RepositoryBase raises when a unique index rejects the write
		/// into the same field-specific result the pre-check produces. That path is the true
		/// simultaneous save: the pre-check passed, then the other operator's row landed first.
		/// Falls back to the generic result when the conflicting row can no longer be found
		/// (e.g. the winner was rolled back in between).
		/// </summary>
		public static async Task<ResultViewModel> DescribeConflictAsync(IEmployeeInfo repository, rab.Models.EmployeeInfo model, ResultViewModel generic)
		{
			if (generic == null || generic.StatusCode != 409)
				return generic;

			return await FindDuplicateAsync(repository, model) ?? generic;
		}

		/// <summary>
		/// Data carries the form control name so the entry screens can put the message under the
		/// offending input instead of only in a toast.
		/// </summary>
		private static ResultViewModel Conflict(string field, string description) => new ResultViewModel
		{
			StatusCode = 409,
			Description = description,
			Data = new { Field = field }
		};
	}
}
