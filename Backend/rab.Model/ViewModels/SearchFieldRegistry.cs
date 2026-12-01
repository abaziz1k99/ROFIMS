using System.Collections.Generic;
using System.Linq;

namespace ViewModels;

public static class SearchFieldRegistry
{
    private static readonly List<SearchFieldDefinition> AllFields = new()
    {
        // ===== Employee Category =====
        new() { FieldKey = "rabId",             DisplayLabel = "RAB ID",            DisplayLabelBN = "RAB ID",              FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "RABID" },
        new() { FieldKey = "serviceId",         DisplayLabel = "Service ID",        DisplayLabelBN = "Service ID",          FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "ServiceId" },
        new() { FieldKey = "nid",               DisplayLabel = "NID",               DisplayLabelBN = "NID",                 FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "NID" },
        new() { FieldKey = "nameEnglish",       DisplayLabel = "Name (English)",    DisplayLabelBN = "Name (English)",      FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "NameEnglish" },
        new() { FieldKey = "nameBangla",        DisplayLabel = "Name (Bangla)",     DisplayLabelBN = "Name (Bangla)",       FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "NameBangla" },
        new() { FieldKey = "mobileNo",          DisplayLabel = "Mobile No",         DisplayLabelBN = "Mobile No",           FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "MobileNo" },
        new() { FieldKey = "email",             DisplayLabel = "Email",             DisplayLabelBN = "Email",               FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "Email" },
        new() { FieldKey = "bloodGroup",        DisplayLabel = "Blood Group",       DisplayLabelBN = "Blood Group",         FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "BloodGroup", IsStringId = true,
            Options = new()
            {
                new() { Label = "A+",  Value = "A+"  },
                new() { Label = "A-",  Value = "A-"  },
                new() { Label = "B+",  Value = "B+"  },
                new() { Label = "B-",  Value = "B-"  },
                new() { Label = "O+",  Value = "O+"  },
                new() { Label = "O-",  Value = "O-"  },
                new() { Label = "AB+", Value = "AB+" },
                new() { Label = "AB-", Value = "AB-" },
            }
        },
        new() { FieldKey = "rank",              DisplayLabel = "Rank",              DisplayLabelBN = "Rank",                FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "ArmyRankId",           CodeType = "MotherOrgRank" },
        new() { FieldKey = "corps",             DisplayLabel = "Corps/Branch",      DisplayLabelBN = "Corps/Branch",        FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "CorpsId",              CodeType = "Corps" },
        new() { FieldKey = "trade",             DisplayLabel = "Trade",             DisplayLabelBN = "Trade",               FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "TradeId",              CodeType = "Trade" },
        new() { FieldKey = "appointment",       DisplayLabel = "Appointment",       DisplayLabelBN = "Appointment",         FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "AppointmentId",        CodeType = "AppointmentCategory" },
        new() { FieldKey = "memberType",        DisplayLabel = "Member Type",       DisplayLabelBN = "Member Type",         FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "MemberTypeId",         CodeType = "EmployeeType" },
        new() { FieldKey = "gender",            DisplayLabel = "Gender",            DisplayLabelBN = "Gender",              FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "GenderId",             CodeType = "Gender" },
        new() { FieldKey = "rabUnit",           DisplayLabel = "RAB Unit",          DisplayLabelBN = "RAB Unit",            FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "RABUnitId",            CodeType = "RabUnit" },
        new() { FieldKey = "permanentDistrict", DisplayLabel = "Home District",     DisplayLabelBN = "Home District",       FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "PermanentDistrictType", CodeType = "District" },
        new() { FieldKey = "religion",          DisplayLabel = "Religion",          DisplayLabelBN = "Religion",            FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "ReligionId",           CodeType = "Religion" },
        new() { FieldKey = "maritalStatus",     DisplayLabel = "Marital Status",    DisplayLabelBN = "Marital Status",      FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "MaritalStatusId",      CodeType = "MaritalStatus" },
        new() { FieldKey = "dob",               DisplayLabel = "Date of Birth",     DisplayLabelBN = "Date of Birth",       FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "DOB" },
        new() { FieldKey = "joiningDate",       DisplayLabel = "Date of Joining in RAB", DisplayLabelBN = "Date of Joining in RAB", FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "JoiningDate" },
        new() { FieldKey = "commissionDate",    DisplayLabel = "Commission Date",   DisplayLabelBN = "Commission Date",     FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "DateOfCommission" },
        new() { FieldKey = "dateOfJoinService", DisplayLabel = "Date of Joining in Service/Training", DisplayLabelBN = "Date of Joining in Service/Training", FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "DateOfJoiningInServiceTraining" },
        new() { FieldKey = "rabServiceFrom",    DisplayLabel = "RAB Service From",  DisplayLabelBN = "RAB Service From",    FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "RABServiceFrom" },
        new() { FieldKey = "rabServiceTo",      DisplayLabel = "RAB Service To",    DisplayLabelBN = "RAB Service To",      FieldType = SearchFieldType.DateRange, Category = SearchCategory.Employee, EntityProperty = "RABServiceTo" },
        new() { FieldKey = "prefix",            DisplayLabel = "Prefix",            DisplayLabelBN = "Prefix",              FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "PrefixId",             CodeType = "Prefix" },
        new() { FieldKey = "motherOrg",         DisplayLabel = "Mother Organization", DisplayLabelBN = "Mother Organization", FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "MotherOrganizationId", CodeType = "__MotherOrg" },
        new() { FieldKey = "motherUnit",        DisplayLabel = "Last Unit of Mother Organization", DisplayLabelBN = "Last Unit of Mother Organization", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "MotherUnitId", CodeType = "__MotherUnit" },
        new() { FieldKey = "tradeRemarks",      DisplayLabel = "Trade Remarks",     DisplayLabelBN = "Trade Remarks",       FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "TradeRemarks" },
        new() { FieldKey = "location",          DisplayLabel = "Location",          DisplayLabelBN = "Location",            FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "Location" },

        // ----- Identity / contact extras (PersonalInfo) -----
        new() { FieldKey = "passportNo",        DisplayLabel = "Passport No",       DisplayLabelBN = "Passport No",         FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "PassportNo" },
        new() { FieldKey = "identificationMark", DisplayLabel = "Identification Mark", DisplayLabelBN = "Identification Mark", FieldType = SearchFieldType.Text,    Category = SearchCategory.Employee, EntityProperty = "IdentificationMark" },
        new() { FieldKey = "emergencyContact",  DisplayLabel = "Emergency Contact", DisplayLabelBN = "Emergency Contact",   FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "EmergencyContact" },
        new() { FieldKey = "drivingLicenseNo",  DisplayLabel = "Driving License No", DisplayLabelBN = "Driving License No", FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "DrivingLicenseNo" },
        new() { FieldKey = "serviceIdCardNo",   DisplayLabel = "Service ID Card No", DisplayLabelBN = "Service ID Card No", FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "ServiceIdCardNo" },
        new() { FieldKey = "personalBatch",     DisplayLabel = "Batch",             DisplayLabelBN = "Batch",               FieldType = SearchFieldType.Text,      Category = SearchCategory.Employee, EntityProperty = "PersonalBatch" },
        // Awards column on PersonalInfo stores the decoration LABEL (string),
        // not a CommonCode id. The "__StringFromCode:Decoration" sentinel
        // tells the field-definitions handler to load CommonCode rows of
        // CodeType "Decoration" but write the row's English label into
        // FieldOption.Value (instead of the CodeId) so the search picks
        // produce the right string for a Contains match on Awards.
        new() { FieldKey = "awards",            DisplayLabel = "Gallantry Awards / Decoration", DisplayLabelBN = "Gallantry Awards / Decoration", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "Awards", IsStringId = true, CodeType = "__StringFromCode:Decoration" },
        // SpecialQualifications stores a comma-separated list of decoration
        // LABELS (string) — Contains match against the picked option label
        // (loaded via the __StringFromCode sentinel pattern, see awards).
        new() { FieldKey = "specialQualifications", DisplayLabel = "Special Qualifications", DisplayLabelBN = "Special Qualifications", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "SpecialQualifications", IsStringId = true, CodeType = "__StringFromCode:SpecialQualification" },

        // ----- Qualification / status dropdowns (CommonCode) -----
        // Professional/Personal Qualification are multi-select: the column holds a
        // CSV of CommonCode ids. The picked CodeId is matched via ',' padded
        // membership (see DynamicSearchQuery), so the ExactId/CodeType pattern stands.
        new() { FieldKey = "professionalQualification", DisplayLabel = "Professional Qualification", DisplayLabelBN = "Professional Qualification", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "ProfessionalQualification", CodeType = "ProfessionalQualification" },
        new() { FieldKey = "personalQualification", DisplayLabel = "Personal Qualification", DisplayLabelBN = "Personal Qualification", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "PersonalQualification", CodeType = "PersonalQualification" },
        new() { FieldKey = "lastEducation",     DisplayLabel = "Last Educational Qualification", DisplayLabelBN = "Last Educational Qualification", FieldType = SearchFieldType.ExactId, Category = SearchCategory.Employee, EntityProperty = "LastEducationalQualification", CodeType = "EducationQualification" },
        new() { FieldKey = "medicalCategory",   DisplayLabel = "Medical Category",  DisplayLabelBN = "Medical Category",    FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "MedicalCategory",      CodeType = "MedicalCategoryType" },
        new() { FieldKey = "officerType",       DisplayLabel = "Officer Type",      DisplayLabelBN = "Officer Type",        FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "OfficerTypeId",        CodeType = "OfficerType" },

        // ----- Yes/No flags. Stored as bool? or int? — registry exposes hardcoded 1/0 options
        // and the criterion handler maps the picked int to the correct comparison per field. -----
        new() { FieldKey = "leavingStatus",     DisplayLabel = "Leaving Status",    DisplayLabelBN = "Leaving Status",      FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "LeavingStatus",
            Options = new() { new() { Label = "Yes", Value = 1 }, new() { Label = "No", Value = 0 } } },
        new() { FieldKey = "tribal",            DisplayLabel = "Tribal",            DisplayLabelBN = "Tribal",              FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "Tribal",
            Options = new() { new() { Label = "Yes", Value = 1 }, new() { Label = "No", Value = 0 } } },
        new() { FieldKey = "freedomFighter",    DisplayLabel = "Freedom Fighter",   DisplayLabelBN = "Freedom Fighter",     FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "FreedomFighter",
            Options = new() { new() { Label = "Yes", Value = 1 }, new() { Label = "No", Value = 0 } } },

        // ----- Present Status (PersonalInfo.PresentStatus — string, values from PresentStatusType enum) -----
        new() { FieldKey = "presentStatus",     DisplayLabel = "Present Status",    DisplayLabelBN = "Present Status",      FieldType = SearchFieldType.ExactId,   Category = SearchCategory.Employee, EntityProperty = "PresentStatus", IsStringId = true,
            Options = new()
            {
                new() { Label = "On Duty",                  Value = "OnDuty"               },
                new() { Label = "Regular Posting Out",      Value = "RegularPostingOut"    },
                new() { Label = "RTU On Discipline Issue",  Value = "RTUOnDisciplineIssue" },
                new() { Label = "Deceased",                 Value = "Deceased"             },
                new() { Label = "Absent",                   Value = "Absent"               },
                new() { Label = "Arrested",                 Value = "Arrested"             },
            }
        },

        // ===== Office Management Category =====
        new() { FieldKey = "referenceNo",       DisplayLabel = "Reference No",      DisplayLabelBN = "Reference No",        FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "ReferenceNo" },
        new() { FieldKey = "subject",           DisplayLabel = "Subject",           DisplayLabelBN = "Subject",             FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "Subject" },
        new() { FieldKey = "employeeName",      DisplayLabel = "Employee Name",     DisplayLabelBN = "Employee Name",       FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "EmployeeName" },
        new() { FieldKey = "employeeServiceId", DisplayLabel = "Service ID",        DisplayLabelBN = "Service ID",          FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "ServiceId" },
        new() { FieldKey = "employeeRabId",     DisplayLabel = "RAB ID",            DisplayLabelBN = "RAB ID",              FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "RABID" },
        new() { FieldKey = "createdByName",     DisplayLabel = "Created By",        DisplayLabelBN = "Created By",          FieldType = SearchFieldType.Text,      Category = SearchCategory.OfficeManagement, EntityProperty = "CreatedByName" },
        new() { FieldKey = "recordType",        DisplayLabel = "Record Type",       DisplayLabelBN = "Record Type",         FieldType = SearchFieldType.ExactId,   Category = SearchCategory.OfficeManagement, EntityProperty = "RecordType", IsStringId = true,
            Options = new()
            {
                new() { Label = "NoteSheet",            Value = "NoteSheet" },
                new() { Label = "Posting Order",        Value = "PostingOrder" },
                new() { Label = "Leave Application",    Value = "LeaveApplication" },
                new() { Label = "Draft Posting",        Value = "DraftPosting" },
                new() { Label = "Draft Inter-Posting",  Value = "DraftInterPosting" }
            }
        },
        new() { FieldKey = "status",            DisplayLabel = "Status",            DisplayLabelBN = "Status",              FieldType = SearchFieldType.ExactId,   Category = SearchCategory.OfficeManagement, EntityProperty = "Status", IsStringId = true,
            Options = new()
            {
                new() { Label = "Draft",                Value = "draft" },
                new() { Label = "Draft (Published)",    Value = "Draft" },
                new() { Label = "Published",            Value = "Published" },
                new() { Label = "Cancelled",            Value = "Cancelled" },
                new() { Label = "Initiator",            Value = "initiator" },
                new() { Label = "Recommender",          Value = "recommender" },
                new() { Label = "Final Approval",       Value = "final_approval" },
                new() { Label = "Cancel",               Value = "cancel" },
                new() { Label = "Pending Approval",     Value = "PendingApproval" },
                new() { Label = "Approved",             Value = "Approved" },
                new() { Label = "Declined",             Value = "Declined" }
            }
        },
        new() { FieldKey = "recordDate",        DisplayLabel = "Date",              DisplayLabelBN = "Date",                FieldType = SearchFieldType.DateRange, Category = SearchCategory.OfficeManagement, EntityProperty = "RecordDate" },
        new() { FieldKey = "createdDate",       DisplayLabel = "Created Date",      DisplayLabelBN = "Created Date",        FieldType = SearchFieldType.DateRange, Category = SearchCategory.OfficeManagement, EntityProperty = "CreatedDate" },
    };

    public static List<SearchFieldDefinition> GetFieldsByCategory(SearchCategory category)
    {
        return AllFields.Where(f => f.Category == category).ToList();
    }

    public static SearchFieldDefinition GetField(string fieldKey)
    {
        return AllFields.FirstOrDefault(f => f.FieldKey == fieldKey);
    }

    public static List<SearchFieldDefinition> GetAllFields()
    {
        return AllFields.ToList();
    }
}
