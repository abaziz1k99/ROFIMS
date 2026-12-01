using System;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>One selected member on an RFTS course / reference.</summary>
    public class RftsCourseRefMemberDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string ServiceId { get; set; }
        public string RabId { get; set; }
        public string FullNameEN { get; set; }
        public string RankName { get; set; }
        public string CorpsName { get; set; }
        public string TradeName { get; set; }
        public string MotherUnitName { get; set; }

        /// <summary>
        /// Live EmployeeInfo.IsRFTSComplted, not a snapshot. Completed members
        /// cannot be removed from a course, so the UI disables their remove action.
        /// </summary>
        public bool IsRftsCompleted { get; set; }
    }

    /// <summary>
    /// Read DTO for the RFTS Course / Reference grid and dropdowns.
    /// <see cref="Members"/> is only populated by the by-id read — the grid
    /// carries <see cref="MemberCount"/> alone so listing stays cheap.
    /// </summary>
    public class RftsCourseRefDto
    {
        public int Id { get; set; }
        public string CourseRefNo { get; set; }
        public DateOnly CourseDate { get; set; }
        public string Remarks { get; set; }
        public bool Status { get; set; }
        public int MemberCount { get; set; }
        public List<RftsCourseRefMemberDto> Members { get; set; } = new();
    }

    /// <summary>Paged result for the RFTS Course / Reference grid.</summary>
    public class PagedRftsCourseRefResult
    {
        public List<RftsCourseRefDto> Items { get; set; } = new();
        public int Total { get; set; }
    }

    /// <summary>
    /// One printable row of the RFTS orientation-training nominal roll. Values are
    /// read live (not from the member snapshot) because the export needs the Bangla
    /// forms, which the snapshot does not carry.
    /// </summary>
    public class RftsCourseRefReportRowDto
    {
        public int EmployeeId { get; set; }

        /// <summary>Root mother organisation — the band the row is grouped under.</summary>
        public string GroupNameEN { get; set; }
        public string GroupNameBN { get; set; }
        public int? GroupSortOrder { get; set; }

        /// <summary>মাতৃ ইউনিট — the employee's own mother unit.</summary>
        public string MotherUnitNameEN { get; set; }
        public string MotherUnitNameBN { get; set; }

        /// <summary>ব্যক্তিগত নং</summary>
        public string ServiceId { get; set; }
        /// <summary>র‍্যাব আইডি</summary>
        public string RabId { get; set; }

        /// <summary>পদবি</summary>
        public string RankNameEN { get; set; }
        public string RankNameBN { get; set; }
        public int? RankSortOrder { get; set; }

        /// <summary>নাম</summary>
        public string FullNameEN { get; set; }
        public string FullNameBN { get; set; }
    }

    /// <summary>
    /// Everything the RFTS nominal-roll export needs: the course header (which
    /// supplies the স্মারক নং and তারিখ lines) plus its rows, pre-sorted by
    /// group then rank.
    /// </summary>
    public class RftsCourseRefReportDto
    {
        public int Id { get; set; }
        public string CourseRefNo { get; set; }
        public DateOnly CourseDate { get; set; }
        public string Remarks { get; set; }
        public List<RftsCourseRefReportRowDto> Rows { get; set; } = new();
    }
}
