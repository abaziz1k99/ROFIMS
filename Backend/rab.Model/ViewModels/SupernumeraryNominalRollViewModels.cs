using System;
using System.Collections.Generic;

namespace ViewModels
{
    /// <summary>
    /// One printable row of the "নতুন আগত সদস্যদের র‍্যাব আইডি বরাদ্দকরণ" roll.
    /// Bangla values are read live from the base tables; the English forms are
    /// carried alongside as fallbacks for rows with no Bangla data.
    /// </summary>
    public class SupernumeraryRollRowDto
    {
        public int EmployeeId { get; set; }

        /// <summary>Root mother organisation — the band the row is grouped under.</summary>
        public string GroupNameEN { get; set; }
        public string GroupNameBN { get; set; }
        public int? GroupSortOrder { get; set; }

        /// <summary>ব্যক্তিগত নং</summary>
        public string ServiceId { get; set; }

        /// <summary>পদবি</summary>
        public string RankNameEN { get; set; }
        public string RankNameBN { get; set; }
        public int? RankSortOrder { get; set; }

        /// <summary>নাম</summary>
        public string FullNameEN { get; set; }
        public string FullNameBN { get; set; }

        /// <summary>নিজ জেলা — district of the member's Permanent address.</summary>
        public string OwnDistrictEN { get; set; }
        public string OwnDistrictBN { get; set; }

        /// <summary>স্ত্রী'র জেলা — district of the spouse's permanent address.</summary>
        public string SpouseDistrictEN { get; set; }
        public string SpouseDistrictBN { get; set; }

        /// <summary>
        /// পূর্ববর্তী কর্মস্থল — the mother unit, followed by its district.
        /// Assembled on the client so the comma is only added when a district exists.
        /// </summary>
        public string MotherUnitNameEN { get; set; }
        public string MotherUnitNameBN { get; set; }
        public string MotherUnitDistrictEN { get; set; }
        public string MotherUnitDistrictBN { get; set; }

        /// <summary>যোগদানে তারিখ</summary>
        public DateOnly? JoiningDate { get; set; }

        /// <summary>র‍্যাব আইডি</summary>
        public string RabId { get; set; }
    }

    /// <summary>Rows for the supernumerary RAB-ID allocation roll, pre-sorted by group then rank.</summary>
    public class SupernumeraryRollDto
    {
        public List<SupernumeraryRollRowDto> Rows { get; set; } = new();
    }
}
