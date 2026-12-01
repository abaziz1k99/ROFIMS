namespace ViewModels
{
    public class IdentityUserMappingDto
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeNameBN { get; set; }
        public string RABID { get; set; }
        public string ServiceId { get; set; }
        public string Rank { get; set; }
        public string RankBN { get; set; }
        public string MemberType { get; set; }
        public string Appointment { get; set; }
        public string AppointmentBN { get; set; }
    }

    public class EmployeeDropdownDto
    {
        public int EmployeeID { get; set; }
        public string FullNameEN { get; set; }
        public string RABID { get; set; }
        public string ServiceId { get; set; }
        public string Rank { get; set; }
        public string MemberType { get; set; }
    }

    public class ApprovalPersonDropdownDto
    {
        public int Value { get; set; }
        public string Label { get; set; }
    }
}
