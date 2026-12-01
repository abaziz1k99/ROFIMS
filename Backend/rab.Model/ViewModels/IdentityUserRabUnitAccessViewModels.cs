using System.Collections.Generic;

namespace ViewModels
{
    public class UserRabUnitAccessDto
    {
        public string UserId { get; set; }
        /// <summary>
        /// CommonCode.CodeId values for the org-tree nodes this user has been
        /// granted. May live at any depth (Unit / Wing / Branch / Sub-Branch /
        /// Section / Sub-Section) since the picker became hierarchical. Backend
        /// data-scoping must resolve descendants via
        /// <c>GetAccessibleOrgNodeIdsAsync</c> before filtering records.
        /// </summary>
        public List<int> RabUnitIds { get; set; } = new();
        public List<string> RabUnitNames { get; set; } = new();
        /// <summary>
        /// Optional human-readable breadcrumb per selected node (e.g.
        /// "Unit A / Wing 1 / Branch X"). Index-aligned with
        /// <see cref="RabUnitIds"/>. Lets the UI disambiguate same-named nodes
        /// at different tree depths. Empty list is acceptable for older clients.
        /// </summary>
        public List<string> RabUnitPaths { get; set; } = new();
        /// <summary>
        /// Structured form of <see cref="RabUnitPaths"/>: each outer list element
        /// corresponds to one selected node and contains its full ancestor chain
        /// from root → leaf, with the CommonCode <c>CodeType</c> on each segment
        /// so the UI can colour each level (Unit / Wing / Branch / Sub-Branch /
        /// Section / Sub-Section) independently in the hover tooltip.
        /// Index-aligned with <see cref="RabUnitIds"/>.
        /// </summary>
        public List<List<OrgPathSegment>> RabUnitPathSegments { get; set; } = new();
    }

    public class OrgPathSegment
    {
        public string Name { get; set; }
        /// <summary>
        /// The CommonCode CodeType: e.g. "RabUnit", "RabWing", "RabBranch",
        /// "RabSubBranch", "RabSection", "RabSubSection". The frontend strips
        /// the "Rab" prefix to derive the level name used for colour lookup.
        /// </summary>
        public string CodeType { get; set; }
    }

    public class SetUserRabUnitAccessesRequest
    {
        public string UserId { get; set; }
        public List<int> RabUnitIds { get; set; } = new();
    }
}
