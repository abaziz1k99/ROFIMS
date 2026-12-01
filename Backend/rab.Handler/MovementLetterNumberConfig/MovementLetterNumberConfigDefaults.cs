using System.Linq;
using System.Threading.Tasks;
using Interfaces;

namespace Handler.MovementLetterNumberConfig
{
	/// <summary>
	/// Keeps the "default" (fallback) letter-number configuration unique per
	/// move-order type — only one CC config can be the default, one MO config, and
	/// so on. The DB backs this with the filtered unique index
	/// UQ_MovementLetterNumberConfig_Default; the Insert / Update handlers check in
	/// here first so the user gets a readable message instead of a constraint error.
	/// </summary>
	internal static class MovementLetterNumberConfigDefaults
	{
		/// <summary>
		/// The config already flagged IsDefault for <paramref name="moveOrderType"/>,
		/// or null when the flag is free. <paramref name="excludeConfigId"/> is the row
		/// being saved — it is skipped so re-saving the current default is not treated
		/// as a clash (pass 0 when inserting).
		/// </summary>
		public static async Task<rab.Models.MovementLetterNumberConfig> FindExistingDefaultAsync(
			IMovementLetterNumberConfig repo, int moveOrderType, int excludeConfigId)
		{
			var current = await repo.FindByConditionAsync(
				x => x.MoveOrderType == moveOrderType && x.IsDefault && x.ConfigId != excludeConfigId);

			return current.FirstOrDefault();
		}
	}
}
