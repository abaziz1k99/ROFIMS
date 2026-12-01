-- ============================================================================
-- Seed Bangladesh scheduled banks into dbo.Bank
--   Columns: BankNameEN, BankNameBN, SwiftCode (+ audit columns)
-- Source: Bangladesh Bank list (English / Bengali names + SWIFT codes)
-- Idempotent: re-runnable; existence checked by SwiftCode (unique per bank).
-- ============================================================================

SET NOCOUNT ON;

BEGIN TRY
BEGIN TRAN;

;WITH Seed (BankNameEN, BankNameBN, SwiftCode) AS (
  SELECT N'AB Bank PLC',                                                  N'এবি ব্যাংক পিএলসি',                                            'ABBLBDDH' UNION ALL
  SELECT N'Agrani Bank PLC',                                              N'অগ্রণী ব্যাংক পিএলসি',                                          'AGBKBDDH' UNION ALL
  SELECT N'Al-Arafah Islami Bank PLC',                                    N'আল-আরাফাহ ইসলামী ব্যাংক পিএলসি',                               'ALARBDDH' UNION ALL
  SELECT N'Bangladesh Commerce Bank Limited',                            N'বাংলাদেশ কমার্স ব্যাংক লিমিটেড',                                'BCBLBDDH' UNION ALL
  SELECT N'Bangladesh Development Bank Limited',                         N'বাংলাদেশ উন্নয়ন ব্যাংক লিমিটেড',                               'BDDBBDDH' UNION ALL
  SELECT N'Bangladesh Krishi Bank',                                      N'বাংলাদেশ কৃষি ব্যাংক',                                          'BKBABDDH' UNION ALL
  SELECT N'Bangladesh Small Industries and Commerce Bank Limited',       N'বাংলাদেশ ক্ষুদ্র শিল্প ও বাণিজ্য ব্যাংক লিমিটেড',                'BKSIBDDH' UNION ALL
  SELECT N'Bank Alfalah Limited',                                        N'ব্যাংক আল ফালাহ লিমিটেড',                                       'ALFHBDDH' UNION ALL
  SELECT N'Bank Asia Limited',                                           N'ব্যাংক এশিয়া লিমিটেড',                                          'BALBBDDH' UNION ALL
  SELECT N'BRAC Bank PLC',                                               N'ব্র্যাক ব্যাংক পিএলসি',                                          'BRAKBDDH' UNION ALL
  SELECT N'Citibank N.A',                                                N'সিটিব্যাংক এন.এ',                                               'CITIBDDX' UNION ALL
  SELECT N'Citizens Bank PLC',                                           N'সিটিজেন্স ব্যাংক পিএলসি',                                        'CIZSBDDH' UNION ALL
  SELECT N'Commercial Bank of Ceylon Limited',                          N'কমার্শিয়াল ব্যাংক অফ সিলন লিমিটেড',                            'CCEYBDDH' UNION ALL
  SELECT N'Community Bank Bangladesh PLC',                              N'কমিউনিটি ব্যাংক বাংলাদেশ পিএলসি',                               'COYMBDDD' UNION ALL
  SELECT N'Dhaka Bank PLC',                                              N'ঢাকা ব্যাংক পিএলসি',                                            'DHBLBDDH' UNION ALL
  SELECT N'Dutch-Bangla Bank PLC',                                       N'ডাচ-বাংলা ব্যাংক পিএলসি',                                       'DBBLBDDH' UNION ALL
  SELECT N'Eastern Bank PLC',                                            N'ইস্টার্ন ব্যাংক পিএলসি',                                         'EBLDBDDH' UNION ALL
  SELECT N'Export Import Bank of Bangladesh PLC',                       N'এক্সপোর্ট ইমপোর্ট ব্যাংক অফ বাংলাদেশ পিএলসি',                   'EXBKBDDH' UNION ALL
  SELECT N'First Security Islami Bank PLC',                             N'ফার্স্ট সিকিউরিটি ইসলামী ব্যাংক পিএলসি',                         'FSEBBDDH' UNION ALL
  SELECT N'Global Islami Bank PLC',                                      N'গ্লোবাল ইসলামী ব্যাংক পিএলসি',                                   'NGBLBDDH' UNION ALL
  SELECT N'Habib Bank Limited',                                          N'হাবিব ব্যাংক লিমিটেড',                                          'HABBBDDH' UNION ALL
  SELECT N'ICB Islamic Bank Limited',                                    N'আইসিবি ইসলামী ব্যাংক লিমিটেড',                                  'BBSHBDDH' UNION ALL
  SELECT N'International Finance Investment and Commerce Bank PLC',     N'ইন্টারন্যাশনাল ফাইন্যান্স ইনভেস্টমেন্ট এন্ড কমার্স ব্যাংক পিএলসি', 'IFICBDDH' UNION ALL
  SELECT N'Islami Bank Bangladesh PLC',                                  N'ইসলামী ব্যাংক বাংলাদেশ পিএলসি',                                  'IBBLBDDH' UNION ALL
  SELECT N'Jamuna Bank Limited',                                         N'যমুনা ব্যাংক লিমিটেড',                                          'JAMUBDDH' UNION ALL
  SELECT N'Janata Bank PLC',                                            N'জনতা ব্যাংক পিএলসি',                                            'JANBBDDH' UNION ALL
  SELECT N'Meghna Bank PLC',                                            N'মেঘনা ব্যাংক পিএলসি',                                            'MGBLBDDH' UNION ALL
  SELECT N'Mercantile Bank PLC',                                        N'মার্কেন্টাইল ব্যাংক পিএলসি',                                      'MBLBBDDH' UNION ALL
  SELECT N'Midland Bank PLC',                                           N'মিডল্যান্ড ব্যাংক পিএলসি',                                       'MDBLBDDH' UNION ALL
  SELECT N'Modhumoti Bank PLC',                                         N'মধুমতি ব্যাংক পিএলসি',                                           'MODHBDDH' UNION ALL
  SELECT N'Mutual Trust Bank PLC',                                      N'মিউচুয়াল ট্রাস্ট ব্যাংক পিএলসি',                                  'MTBLBDDH' UNION ALL
  SELECT N'National Bank Limited',                                      N'ন্যাশনাল ব্যাংক লিমিটেড',                                        'NBLBBDDH' UNION ALL
  SELECT N'National Bank of Pakistan',                                  N'ন্যাশনাল ব্যাংক অফ পাকিস্তান',                                   'NBPABDDH' UNION ALL
  SELECT N'NCC Bank PLC',                                               N'এনসিসি ব্যাংক পিএলসি',                                           'NCCLBDDH' UNION ALL
  SELECT N'NRB Bank Limited',                                           N'এনআরবি ব্যাংক লিমিটেড',                                          'NRBDBDDH' UNION ALL
  SELECT N'NRBC Bank PLC',                                              N'এনআরবিসি ব্যাংক পিএলসি',                                         'NRBBBDDH' UNION ALL
  SELECT N'One Bank PLC',                                               N'ওয়ান ব্যাংক পিএলসি',                                            'ONEBBDDH' UNION ALL
  SELECT N'Padma Bank PLC',                                             N'পদ্মা ব্যাংক পিএলসি',                                            'FRMSBDDH' UNION ALL
  SELECT N'Prime Bank PLC',                                             N'প্রাইম ব্যাংক পিএলসি',                                           'PRBLBDDH' UNION ALL
  SELECT N'Pubali Bank PLC',                                            N'পাবলি ব্যাংক পিএলসি',                                            'PUBABDDH' UNION ALL
  SELECT N'Rupali Bank PLC',                                            N'রূপালী ব্যাংক পিএলসি',                                           'RUPBBDDH' UNION ALL
  SELECT N'Shahjalal Islami Bank PLC',                                  N'শাহজালাল ইসলামী ব্যাংক পিএলসি',                                  'SJBLBDDH' UNION ALL
  SELECT N'Social Islami Bank PLC',                                     N'সোশ্যাল ইসলামী ব্যাংক পিএলসি',                                   'SOIVBDDH' UNION ALL
  SELECT N'Sonali Bank PLC',                                            N'সোনালী ব্যাংক পিএলসি',                                           'BSONBDDH' UNION ALL
  SELECT N'South Bangla Agriculture & Commerce Bank PLC',              N'সাউথ বাংলা এগ্রিকালচার এন্ড কমার্স ব্যাংক পিএলসি',               'SBACBDDH' UNION ALL
  SELECT N'Southeast Bank PLC',                                         N'সাউথইস্ট ব্যাংক পিএলসি',                                         'SEBDBDDH' UNION ALL
  SELECT N'Standard Bank PLC',                                          N'স্ট্যান্ডার্ড ব্যাংক পিএলসি',                                     'SDBLBDDH' UNION ALL
  SELECT N'Standard Chartered Bank',                                    N'স্ট্যান্ডার্ড চার্টার্ড ব্যাংক',                                   'SCBLBDDX' UNION ALL
  SELECT N'State Bank of India',                                        N'স্টেট ব্যাংক অফ ইন্ডিয়া',                                        'SBINBDDH' UNION ALL
  SELECT N'The City Bank PLC',                                          N'দ্য সিটি ব্যাংক পিএলসি',                                          'CIBLBDDH' UNION ALL
  SELECT N'The Hongkong and Shanghai Banking Corporation Limited',     N'দ্য হংকং এন্ড শাংহাই ব্যাংকিং কর্পোরেশন লিমিটেড',                'HSBCBDDH' UNION ALL
  SELECT N'The Premier Bank PLC',                                       N'দ্য প্রিমিয়ার ব্যাংক পিএলসি',                                    'PRMRBDDH' UNION ALL
  SELECT N'Trust Bank PLC',                                             N'ট্রাস্ট ব্যাংক পিএলসি',                                           'TTBLBDDH' UNION ALL
  SELECT N'Union Bank PLC',                                             N'ইউনিয়ন ব্যাংক পিএলসি',                                          'UBLDBDDH' UNION ALL
  SELECT N'United Commercial Bank PLC',                                 N'ইউনাইটেড কমার্শিয়াল ব্যাংক পিএলসি',                              'UCBLBDDH' UNION ALL
  SELECT N'Uttara Bank PLC',                                            N'উত্তরা ব্যাংক পিএলসি',                                           'UTBLBDDH' UNION ALL
  SELECT N'Woori Bank Bangladesh',                                      N'উরি ব্যাংক বাংলাদেশ',                                            'HVBKBDDH'
)
INSERT INTO dbo.Bank (BankNameEN, BankNameBN, SwiftCode, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT s.BankNameEN, s.BankNameBN, s.SwiftCode, 'System', SYSDATETIMEOFFSET(), 'System', SYSDATETIMEOFFSET()
FROM Seed s
WHERE NOT EXISTS (
  SELECT 1 FROM dbo.Bank b WHERE b.SwiftCode = s.SwiftCode
);

COMMIT TRAN;
DECLARE @BankCount int = (SELECT COUNT(*) FROM dbo.Bank);
PRINT 'Bank seed completed. Rows now: ' + CAST(@BankCount AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
