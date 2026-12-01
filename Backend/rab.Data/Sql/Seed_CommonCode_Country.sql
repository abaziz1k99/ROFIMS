-- ============================================================================
-- Seed Country values into dbo.CommonCode
--   CodeType = 'Country'  (CodeValueEN / CodeValueBN / Status)
-- Idempotent: re-runnable; existence checked by (CodeType, CodeValueEN).
-- Bangladesh is listed first (SortOrder 1); remaining countries A-Z.
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId int = 1;   -- adjust if your tenant uses a different OrgId

BEGIN TRY
BEGIN TRAN;

;WITH Seed (CodeValueEN, CodeValueBN, SortOrder) AS (
  -- Bangladesh pinned first; all others alphabetical (ISO 3166 sovereign states + common dependencies)
  SELECT N'Bangladesh',                          N'বাংলাদেশ',                              1 UNION ALL
  SELECT N'Afghanistan',                         N'আফগানিস্তান',                          2 UNION ALL
  SELECT N'Albania',                             N'আলবেনিয়া',                             3 UNION ALL
  SELECT N'Algeria',                             N'আলজেরিয়া',                             4 UNION ALL
  SELECT N'Andorra',                             N'অ্যান্ডোরা',                            5 UNION ALL
  SELECT N'Angola',                              N'অ্যাঙ্গোলা',                            6 UNION ALL
  SELECT N'Antigua and Barbuda',                 N'অ্যান্টিগুয়া ও বার্বুডা',              7 UNION ALL
  SELECT N'Argentina',                           N'আর্জেন্টিনা',                          8 UNION ALL
  SELECT N'Armenia',                             N'আর্মেনিয়া',                            9 UNION ALL
  SELECT N'Australia',                           N'অস্ট্রেলিয়া',                          10 UNION ALL
  SELECT N'Austria',                             N'অস্ট্রিয়া',                            11 UNION ALL
  SELECT N'Azerbaijan',                          N'আজারবাইজান',                           12 UNION ALL
  SELECT N'Bahamas',                             N'বাহামা',                               13 UNION ALL
  SELECT N'Bahrain',                             N'বাহরাইন',                              14 UNION ALL
  SELECT N'Barbados',                            N'বার্বাডোস',                            15 UNION ALL
  SELECT N'Belarus',                             N'বেলারুশ',                              16 UNION ALL
  SELECT N'Belgium',                             N'বেলজিয়াম',                            17 UNION ALL
  SELECT N'Belize',                              N'বেলিজ',                                18 UNION ALL
  SELECT N'Benin',                               N'বেনিন',                                19 UNION ALL
  SELECT N'Bhutan',                              N'ভুটান',                                20 UNION ALL
  SELECT N'Bolivia',                             N'বলিভিয়া',                              21 UNION ALL
  SELECT N'Bosnia and Herzegovina',              N'বসনিয়া ও হার্জেগোভিনা',               22 UNION ALL
  SELECT N'Botswana',                            N'বতসোয়ানা',                            23 UNION ALL
  SELECT N'Brazil',                              N'ব্রাজিল',                              24 UNION ALL
  SELECT N'Brunei',                              N'ব্রুনাই',                              25 UNION ALL
  SELECT N'Bulgaria',                            N'বুলগেরিয়া',                            26 UNION ALL
  SELECT N'Burkina Faso',                        N'বুর্কিনা ফাসো',                        27 UNION ALL
  SELECT N'Burundi',                             N'বুরুন্ডি',                             28 UNION ALL
  SELECT N'Cabo Verde',                          N'কেপ ভার্দে',                           29 UNION ALL
  SELECT N'Cambodia',                            N'কম্বোডিয়া',                            30 UNION ALL
  SELECT N'Cameroon',                            N'ক্যামেরুন',                            31 UNION ALL
  SELECT N'Canada',                              N'কানাডা',                               32 UNION ALL
  SELECT N'Central African Republic',            N'মধ্য আফ্রিকান প্রজাতন্ত্র',            33 UNION ALL
  SELECT N'Chad',                                N'চাদ',                                  34 UNION ALL
  SELECT N'Chile',                               N'চিলি',                                 35 UNION ALL
  SELECT N'China',                               N'চীন',                                  36 UNION ALL
  SELECT N'Colombia',                            N'কলম্বিয়া',                             37 UNION ALL
  SELECT N'Comoros',                             N'কোমোরোস',                              38 UNION ALL
  SELECT N'Congo (Brazzaville)',                 N'কঙ্গো (ব্রাজাভিল)',                    39 UNION ALL
  SELECT N'Congo (Kinshasa)',                    N'কঙ্গো (কিনশাসা)',                      40 UNION ALL
  SELECT N'Costa Rica',                          N'কোস্টা রিকা',                          41 UNION ALL
  SELECT N'Cote d''Ivoire',                      N'আইভরি কোস্ট',                          42 UNION ALL
  SELECT N'Croatia',                             N'ক্রোয়েশিয়া',                           43 UNION ALL
  SELECT N'Cuba',                                N'কিউবা',                                44 UNION ALL
  SELECT N'Cyprus',                              N'সাইপ্রাস',                             45 UNION ALL
  SELECT N'Czech Republic',                      N'চেক প্রজাতন্ত্র',                      46 UNION ALL
  SELECT N'Denmark',                             N'ডেনমার্ক',                             47 UNION ALL
  SELECT N'Djibouti',                            N'জিবুতি',                               48 UNION ALL
  SELECT N'Dominica',                            N'ডোমিনিকা',                             49 UNION ALL
  SELECT N'Dominican Republic',                  N'ডোমিনিকান প্রজাতন্ত্র',                50 UNION ALL
  SELECT N'Ecuador',                             N'ইকুয়েডর',                              51 UNION ALL
  SELECT N'Egypt',                               N'মিশর',                                 52 UNION ALL
  SELECT N'El Salvador',                         N'এল সালভাদর',                           53 UNION ALL
  SELECT N'Equatorial Guinea',                   N'নিরক্ষীয় গিনি',                        54 UNION ALL
  SELECT N'Eritrea',                             N'ইরিত্রিয়া',                            55 UNION ALL
  SELECT N'Estonia',                             N'এস্তোনিয়া',                            56 UNION ALL
  SELECT N'Eswatini',                            N'এসওয়াতিনি',                            57 UNION ALL
  SELECT N'Ethiopia',                            N'ইথিওপিয়া',                             58 UNION ALL
  SELECT N'Fiji',                                N'ফিজি',                                 59 UNION ALL
  SELECT N'Finland',                             N'ফিনল্যান্ড',                           60 UNION ALL
  SELECT N'France',                              N'ফ্রান্স',                              61 UNION ALL
  SELECT N'Gabon',                               N'গ্যাবন',                               62 UNION ALL
  SELECT N'Gambia',                              N'গাম্বিয়া',                             63 UNION ALL
  SELECT N'Georgia',                             N'জর্জিয়া',                              64 UNION ALL
  SELECT N'Germany',                             N'জার্মানি',                             65 UNION ALL
  SELECT N'Ghana',                               N'ঘানা',                                 66 UNION ALL
  SELECT N'Greece',                              N'গ্রিস',                                67 UNION ALL
  SELECT N'Grenada',                             N'গ্রেনাডা',                             68 UNION ALL
  SELECT N'Guatemala',                           N'গুয়াতেমালা',                           69 UNION ALL
  SELECT N'Guinea',                              N'গিনি',                                 70 UNION ALL
  SELECT N'Guinea-Bissau',                       N'গিনি-বিসাউ',                           71 UNION ALL
  SELECT N'Guyana',                              N'গায়ানা',                               72 UNION ALL
  SELECT N'Haiti',                               N'হাইতি',                                73 UNION ALL
  SELECT N'Honduras',                            N'হন্ডুরাস',                             74 UNION ALL
  SELECT N'Hungary',                             N'হাঙ্গেরি',                             75 UNION ALL
  SELECT N'Iceland',                             N'আইসল্যান্ড',                           76 UNION ALL
  SELECT N'India',                               N'ভারত',                                 77 UNION ALL
  SELECT N'Indonesia',                           N'ইন্দোনেশিয়া',                          78 UNION ALL
  SELECT N'Iran',                                N'ইরান',                                 79 UNION ALL
  SELECT N'Iraq',                                N'ইরাক',                                 80 UNION ALL
  SELECT N'Ireland',                             N'আয়ারল্যান্ড',                          81 UNION ALL
  SELECT N'Israel',                              N'ইসরায়েল',                              82 UNION ALL
  SELECT N'Italy',                               N'ইতালি',                                83 UNION ALL
  SELECT N'Jamaica',                             N'জ্যামাইকা',                            84 UNION ALL
  SELECT N'Japan',                               N'জাপান',                                85 UNION ALL
  SELECT N'Jordan',                              N'জর্ডান',                               86 UNION ALL
  SELECT N'Kazakhstan',                          N'কাজাখস্তান',                           87 UNION ALL
  SELECT N'Kenya',                               N'কেনিয়া',                               88 UNION ALL
  SELECT N'Kiribati',                            N'কিরিবাতি',                             89 UNION ALL
  SELECT N'Kosovo',                              N'কসোভো',                                90 UNION ALL
  SELECT N'Kuwait',                              N'কুয়েত',                               91 UNION ALL
  SELECT N'Kyrgyzstan',                          N'কিরগিজস্তান',                          92 UNION ALL
  SELECT N'Laos',                                N'লাওস',                                 93 UNION ALL
  SELECT N'Latvia',                              N'লাটভিয়া',                              94 UNION ALL
  SELECT N'Lebanon',                             N'লেবানন',                               95 UNION ALL
  SELECT N'Lesotho',                             N'লেসোথো',                               96 UNION ALL
  SELECT N'Liberia',                             N'লাইবেরিয়া',                            97 UNION ALL
  SELECT N'Libya',                               N'লিবিয়া',                               98 UNION ALL
  SELECT N'Liechtenstein',                       N'লিচেনস্টাইন',                          99 UNION ALL
  SELECT N'Lithuania',                           N'লিথুয়ানিয়া',                          100 UNION ALL
  SELECT N'Luxembourg',                          N'লুক্সেমবার্গ',                         101 UNION ALL
  SELECT N'Madagascar',                          N'মাদাগাস্কার',                          102 UNION ALL
  SELECT N'Malawi',                              N'মালাউই',                               103 UNION ALL
  SELECT N'Malaysia',                            N'মালয়েশিয়া',                           104 UNION ALL
  SELECT N'Maldives',                            N'মালদ্বীপ',                             105 UNION ALL
  SELECT N'Mali',                                N'মালি',                                 106 UNION ALL
  SELECT N'Malta',                               N'মাল্টা',                               107 UNION ALL
  SELECT N'Marshall Islands',                    N'মার্শাল দ্বীপপুঞ্জ',                   108 UNION ALL
  SELECT N'Mauritania',                          N'মৌরিতানিয়া',                           109 UNION ALL
  SELECT N'Mauritius',                           N'মরিশাস',                               110 UNION ALL
  SELECT N'Mexico',                              N'মেক্সিকো',                             111 UNION ALL
  SELECT N'Micronesia',                          N'মাইক্রোনেশিয়া',                        112 UNION ALL
  SELECT N'Moldova',                             N'মলদোভা',                               113 UNION ALL
  SELECT N'Monaco',                              N'মোনাকো',                               114 UNION ALL
  SELECT N'Mongolia',                            N'মঙ্গোলিয়া',                            115 UNION ALL
  SELECT N'Montenegro',                          N'মন্টিনিগ্রো',                          116 UNION ALL
  SELECT N'Morocco',                             N'মরক্কো',                               117 UNION ALL
  SELECT N'Mozambique',                          N'মোজাম্বিক',                            118 UNION ALL
  SELECT N'Myanmar',                             N'মিয়ানমার',                             119 UNION ALL
  SELECT N'Namibia',                             N'নামিবিয়া',                             120 UNION ALL
  SELECT N'Nauru',                               N'নাউরু',                                121 UNION ALL
  SELECT N'Nepal',                               N'নেপাল',                                122 UNION ALL
  SELECT N'Netherlands',                         N'নেদারল্যান্ডস',                        123 UNION ALL
  SELECT N'New Zealand',                         N'নিউজিল্যান্ড',                         124 UNION ALL
  SELECT N'Nicaragua',                           N'নিকারাগুয়া',                           125 UNION ALL
  SELECT N'Niger',                               N'নাইজার',                               126 UNION ALL
  SELECT N'Nigeria',                             N'নাইজেরিয়া',                            127 UNION ALL
  SELECT N'North Korea',                         N'উত্তর কোরিয়া',                         128 UNION ALL
  SELECT N'North Macedonia',                     N'উত্তর মেসিডোনিয়া',                     129 UNION ALL
  SELECT N'Norway',                              N'নরওয়ে',                                130 UNION ALL
  SELECT N'Oman',                                N'ওমান',                                 131 UNION ALL
  SELECT N'Pakistan',                            N'পাকিস্তান',                            132 UNION ALL
  SELECT N'Palau',                               N'পালাউ',                                133 UNION ALL
  SELECT N'Palestine',                           N'ফিলিস্তিন',                            134 UNION ALL
  SELECT N'Panama',                              N'পানামা',                               135 UNION ALL
  SELECT N'Papua New Guinea',                    N'পাপুয়া নিউ গিনি',                      136 UNION ALL
  SELECT N'Paraguay',                            N'প্যারাগুয়ে',                           137 UNION ALL
  SELECT N'Peru',                                N'পেরু',                                 138 UNION ALL
  SELECT N'Philippines',                         N'ফিলিপাইন',                            139 UNION ALL
  SELECT N'Poland',                              N'পোল্যান্ড',                            140 UNION ALL
  SELECT N'Portugal',                            N'পর্তুগাল',                             141 UNION ALL
  SELECT N'Qatar',                               N'কাতার',                                142 UNION ALL
  SELECT N'Romania',                             N'রোমানিয়া',                             143 UNION ALL
  SELECT N'Russia',                              N'রাশিয়া',                               144 UNION ALL
  SELECT N'Rwanda',                              N'রুয়ান্ডা',                             145 UNION ALL
  SELECT N'Saint Kitts and Nevis',              N'সেন্ট কিটস ও নেভিস',                   146 UNION ALL
  SELECT N'Saint Lucia',                         N'সেন্ট লুসিয়া',                          147 UNION ALL
  SELECT N'Saint Vincent and the Grenadines',   N'সেন্ট ভিনসেন্ট ও গ্রেনাডাইনস',         148 UNION ALL
  SELECT N'Samoa',                               N'সামোয়া',                               149 UNION ALL
  SELECT N'San Marino',                          N'সান মারিনো',                           150 UNION ALL
  SELECT N'Sao Tome and Principe',               N'সাও টোমে ও প্রিন্সিপে',                151 UNION ALL
  SELECT N'Saudi Arabia',                        N'সৌদি আরব',                             152 UNION ALL
  SELECT N'Senegal',                             N'সেনেগাল',                              153 UNION ALL
  SELECT N'Serbia',                              N'সার্বিয়া',                             154 UNION ALL
  SELECT N'Seychelles',                          N'সেশেলস',                               155 UNION ALL
  SELECT N'Sierra Leone',                        N'সিয়েরা লিওন',                          156 UNION ALL
  SELECT N'Singapore',                           N'সিঙ্গাপুর',                            157 UNION ALL
  SELECT N'Slovakia',                            N'স্লোভাকিয়া',                           158 UNION ALL
  SELECT N'Slovenia',                            N'স্লোভেনিয়া',                           159 UNION ALL
  SELECT N'Solomon Islands',                     N'সলোমন দ্বীপপুঞ্জ',                     160 UNION ALL
  SELECT N'Somalia',                             N'সোমালিয়া',                             161 UNION ALL
  SELECT N'South Africa',                        N'দক্ষিণ আফ্রিকা',                       162 UNION ALL
  SELECT N'South Korea',                         N'দক্ষিণ কোরিয়া',                        163 UNION ALL
  SELECT N'South Sudan',                         N'দক্ষিণ সুদান',                         164 UNION ALL
  SELECT N'Spain',                               N'স্পেন',                                165 UNION ALL
  SELECT N'Sri Lanka',                           N'শ্রীলঙ্কা',                            166 UNION ALL
  SELECT N'Sudan',                               N'সুদান',                                167 UNION ALL
  SELECT N'Suriname',                            N'সুরিনাম',                              168 UNION ALL
  SELECT N'Sweden',                              N'সুইডেন',                               169 UNION ALL
  SELECT N'Switzerland',                         N'সুইজারল্যান্ড',                        170 UNION ALL
  SELECT N'Syria',                               N'সিরিয়া',                               171 UNION ALL
  SELECT N'Taiwan',                              N'তাইওয়ান',                              172 UNION ALL
  SELECT N'Tajikistan',                          N'তাজিকিস্তান',                          173 UNION ALL
  SELECT N'Tanzania',                            N'তানজানিয়া',                            174 UNION ALL
  SELECT N'Thailand',                            N'থাইল্যান্ড',                           175 UNION ALL
  SELECT N'Timor-Leste',                         N'পূর্ব তিমুর',                          176 UNION ALL
  SELECT N'Togo',                                N'টোগো',                                 177 UNION ALL
  SELECT N'Tonga',                               N'টোঙ্গা',                               178 UNION ALL
  SELECT N'Trinidad and Tobago',                 N'ত্রিনিদাদ ও টোবাগো',                   179 UNION ALL
  SELECT N'Tunisia',                             N'তিউনিসিয়া',                            180 UNION ALL
  SELECT N'Turkey',                              N'তুরস্ক',                               181 UNION ALL
  SELECT N'Turkmenistan',                        N'তুর্কমেনিস্তান',                       182 UNION ALL
  SELECT N'Tuvalu',                              N'টুভালু',                               183 UNION ALL
  SELECT N'Uganda',                              N'উগান্ডা',                              184 UNION ALL
  SELECT N'Ukraine',                             N'ইউক্রেন',                              185 UNION ALL
  SELECT N'United Arab Emirates',                N'সংযুক্ত আরব আমিরাত',                   186 UNION ALL
  SELECT N'United Kingdom',                      N'যুক্তরাজ্য',                           187 UNION ALL
  SELECT N'United States',                       N'যুক্তরাষ্ট্র',                         188 UNION ALL
  SELECT N'Uruguay',                             N'উরুগুয়ে',                              189 UNION ALL
  SELECT N'Uzbekistan',                          N'উজবেকিস্তান',                          190 UNION ALL
  SELECT N'Vanuatu',                             N'ভানুয়াতু',                             191 UNION ALL
  SELECT N'Vatican City',                        N'ভ্যাটিকান সিটি',                       192 UNION ALL
  SELECT N'Venezuela',                           N'ভেনেজুয়েলা',                           193 UNION ALL
  SELECT N'Vietnam',                             N'ভিয়েতনাম',                             194 UNION ALL
  SELECT N'Yemen',                               N'ইয়েমেন',                              195 UNION ALL
  SELECT N'Zambia',                              N'জাম্বিয়া',                             196 UNION ALL
  SELECT N'Zimbabwe',                            N'জিম্বাবুয়ে',                           197
)
INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, SortOrder, CreatedBy, LastUpdatedBy)
SELECT @OrgId, 'Country', s.CodeValueEN, s.CodeValueBN, 1, s.SortOrder, 'System', 'System'
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.CommonCode c
  WHERE c.CodeType = 'Country' AND c.CodeValueEN = s.CodeValueEN
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'Country');
PRINT 'Country seed completed. Rows now: ' + CAST(@Count AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
