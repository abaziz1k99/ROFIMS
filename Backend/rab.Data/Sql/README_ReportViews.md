# Employee report views

Run these scripts against your database (in order) so the report APIs work:

1. `vw_ReportMemberAppointment.sql`
2. `vw_ReportBatchCourse.sql`
3. `vw_ReportEducation.sql`
4. `vw_ReportMotherOrg.sql`
5. `vw_ReportOfficerType.sql`
6. `vw_ReportRabUnit.sql`
7. `vw_ReportWings.sql`
8. `vw_ReportMemberTypeServing.sql`
9. `vw_ReportUnitDurationNominalRoll.sql`
10. `vw_ReportLongStayNominalRoll.sql`
11. `vw_ReportCorps.sql`
12. `vw_ReportTrade.sql`
13. `vw_ReportDeceased.sql`

They depend on existing views: `vw_EmployeeServiceOverview`, and tables `PreviousRABServiceInfo`, `PermanentPostingMORecord`, `PermanentPostingJoineeDetail`, `MotherOrg`, `CourseInfo`, `EducationInfo`, `CommonCode`, `EmployeeInfo`.

**Server-side filtering:** Batch/Course report filters by `CourseNameId` (Common Code); Education report filters by `ExamNameId` (QualificationId) and `SubjectNameId` (SubjectId). Re-run the view scripts after any change to pick up new columns.
