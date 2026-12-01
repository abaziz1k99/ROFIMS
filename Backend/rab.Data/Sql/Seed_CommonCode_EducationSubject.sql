-- ============================================================================
-- Seed Education Subjects into dbo.CommonCode
--   CodeType     = 'EducationSubject'
--   ParentCodeId = CodeId of the parent 'EducationalDepartment' row
-- Idempotent: re-runnable; existence checked by (CodeType, ParentCodeId, CodeValueEN).
-- Requires Seed_CommonCode_EducationalDepartment.sql to have run first
-- (parent departments are matched by CodeValueEN = 'Department of <name>').
-- Subjects whose parent department is not found are skipped (and reported).
-- ============================================================================

SET NOCOUNT ON;
DECLARE @OrgId INT = 1;                       -- adjust if your tenant uses a different OrgId
DECLARE @User  NVARCHAR(100) = N'System';
DECLARE @Now   DATETIMEOFFSET = SYSDATETIMEOFFSET();

BEGIN TRY
BEGIN TRAN;

-- DeptNameEN must match the seeded EducationalDepartment CodeValueEN exactly.
DECLARE @Subj TABLE (SortOrder int IDENTITY(1,1), DeptNameEN nvarchar(255), NameEN nvarchar(255), NameBN nvarchar(512));
INSERT INTO @Subj (DeptNameEN, NameEN, NameBN) VALUES
    -- Civil Engineering
    (N'Department of Civil Engineering', N'Engineering Mechanics',                 N'প্রকৌশল বলবিজ্ঞান'),
    (N'Department of Civil Engineering', N'Structural Analysis',                   N'কাঠামো বিশ্লেষণ'),
    (N'Department of Civil Engineering', N'Reinforced Concrete Design',            N'রিইনফোর্সড কংক্রিট ডিজাইন'),
    (N'Department of Civil Engineering', N'Steel Structure Design',                N'ইস্পাত কাঠামো ডিজাইন'),
    (N'Department of Civil Engineering', N'Geotechnical Engineering',              N'ভূ-কারিগরি প্রকৌশল'),
    (N'Department of Civil Engineering', N'Foundation Engineering',                N'ভিত্তি প্রকৌশল'),
    (N'Department of Civil Engineering', N'Fluid Mechanics',                       N'তরল বলবিজ্ঞান'),
    (N'Department of Civil Engineering', N'Hydraulics and Hydraulic Machines',     N'হাইড্রলিক্স ও হাইড্রলিক যন্ত্রপাতি'),
    (N'Department of Civil Engineering', N'Surveying and Levelling',               N'জরিপ ও সমতলকরণ'),
    (N'Department of Civil Engineering', N'Transportation Engineering',            N'পরিবহন প্রকৌশল'),
    (N'Department of Civil Engineering', N'Highway and Railway Engineering',       N'সড়ক ও রেলপথ প্রকৌশল'),
    (N'Department of Civil Engineering', N'Environmental Engineering',             N'পরিবেশ প্রকৌশল'),
    (N'Department of Civil Engineering', N'Water Supply and Sanitation',           N'পানি সরবরাহ ও স্যানিটেশন'),
    (N'Department of Civil Engineering', N'Construction Management',               N'নির্মাণ ব্যবস্থাপনা'),
    (N'Department of Civil Engineering', N'Engineering Materials',                 N'প্রকৌশল উপকরণ'),
    (N'Department of Civil Engineering', N'Numerical Methods in Engineering',      N'প্রকৌশলে সংখ্যাগত পদ্ধতি'),
    -- Architecture
    (N'Department of Architecture', N'Architectural Design',                       N'স্থাপত্য নকশা'),
    (N'Department of Architecture', N'History of Architecture',                    N'স্থাপত্যের ইতিহাস'),
    (N'Department of Architecture', N'Building Construction',                      N'ভবন নির্মাণ'),
    (N'Department of Architecture', N'Structural Systems in Architecture',         N'স্থাপত্যে কাঠামো ব্যবস্থা'),
    (N'Department of Architecture', N'Urban Design and Planning',                  N'নগর নকশা ও পরিকল্পনা'),
    (N'Department of Architecture', N'Environmental Control in Buildings',         N'ভবনে পরিবেশ নিয়ন্ত্রণ'),
    (N'Department of Architecture', N'Professional Practice',                      N'পেশাদার অনুশীলন'),
    (N'Department of Architecture', N'Computer Aided Design',                      N'কম্পিউটার সহায়তায় নকশা'),
    (N'Department of Architecture', N'Landscape Architecture',                     N'ভূদৃশ্য স্থাপত্য'),
    (N'Department of Architecture', N'Interior Architecture',                      N'অভ্যন্তরীণ স্থাপত্য'),
    (N'Department of Architecture', N'Building Services and Utilities',            N'ভবন সেবা ও সুযোগ-সুবিধা'),
    (N'Department of Architecture', N'Vernacular Architecture of Bangladesh',      N'বাংলাদেশের আঞ্চলিক স্থাপত্য'),
    -- Urban and Regional Planning
    (N'Department of Urban and Regional Planning', N'Introduction to Urban and Regional Planning', N'নগর ও অঞ্চল পরিকল্পনা পরিচিতি'),
    (N'Department of Urban and Regional Planning', N'Land Use Planning',           N'ভূমি ব্যবহার পরিকল্পনা'),
    (N'Department of Urban and Regional Planning', N'Urban Transportation Planning', N'নগর পরিবহন পরিকল্পনা'),
    (N'Department of Urban and Regional Planning', N'Housing and Settlement Planning', N'আবাসন ও বসতি পরিকল্পনা'),
    (N'Department of Urban and Regional Planning', N'GIS and Remote Sensing',      N'জিআইএস ও দূর অনুধাবন'),
    (N'Department of Urban and Regional Planning', N'Urban Economics',             N'নগর অর্থনীতি'),
    (N'Department of Urban and Regional Planning', N'Environmental Planning',      N'পরিবেশ পরিকল্পনা'),
    (N'Department of Urban and Regional Planning', N'Planning Law and Administration', N'পরিকল্পনা আইন ও প্রশাসন'),
    (N'Department of Urban and Regional Planning', N'Development Control and Regulation', N'উন্নয়ন নিয়ন্ত্রণ ও বিধিমালা'),
    (N'Department of Urban and Regional Planning', N'Disaster Risk Reduction Planning', N'দুর্যোগ ঝুঁকি হ্রাস পরিকল্পনা'),
    -- Water Resources Engineering
    (N'Department of Water Resources Engineering', N'Hydrology',                   N'জলবিদ্যা'),
    (N'Department of Water Resources Engineering', N'Open Channel Flow',           N'উন্মুক্ত নালা প্রবাহ'),
    (N'Department of Water Resources Engineering', N'Irrigation and Drainage Engineering', N'সেচ ও নিষ্কাশন প্রকৌশল'),
    (N'Department of Water Resources Engineering', N'Coastal Engineering',         N'উপকূলীয় প্রকৌশল'),
    (N'Department of Water Resources Engineering', N'River Engineering',           N'নদী প্রকৌশল'),
    (N'Department of Water Resources Engineering', N'Groundwater Hydrology',       N'ভূ-গর্ভস্থ পানিবিজ্ঞান'),
    (N'Department of Water Resources Engineering', N'Flood Management',            N'বন্যা ব্যবস্থাপনা'),
    (N'Department of Water Resources Engineering', N'Water Quality Engineering',   N'পানি মান প্রকৌশল'),
    (N'Department of Water Resources Engineering', N'Dam and Reservoir Engineering', N'বাঁধ ও জলাধার প্রকৌশল'),
    (N'Department of Water Resources Engineering', N'Numerical Modelling of Water Flow', N'পানি প্রবাহের সংখ্যাগত মডেলিং'),
    -- Electrical and Electronic Engineering
    (N'Department of Electrical and Electronic Engineering', N'Circuit Theory',    N'বর্তনী তত্ত্ব'),
    (N'Department of Electrical and Electronic Engineering', N'Electrical Machines', N'তড়িৎ যন্ত্রপাতি'),
    (N'Department of Electrical and Electronic Engineering', N'Power Systems',     N'বিদ্যুৎ ব্যবস্থা'),
    (N'Department of Electrical and Electronic Engineering', N'Power Electronics', N'বিদ্যুৎ ইলেকট্রনিক্স'),
    (N'Department of Electrical and Electronic Engineering', N'Electronics',       N'ইলেকট্রনিক্স'),
    (N'Department of Electrical and Electronic Engineering', N'Digital Electronics', N'ডিজিটাল ইলেকট্রনিক্স'),
    (N'Department of Electrical and Electronic Engineering', N'Signals and Systems', N'সংকেত ও ব্যবস্থা'),
    (N'Department of Electrical and Electronic Engineering', N'Communication Engineering', N'যোগাযোগ প্রকৌশল'),
    (N'Department of Electrical and Electronic Engineering', N'Control Systems',   N'নিয়ন্ত্রণ ব্যবস্থা'),
    (N'Department of Electrical and Electronic Engineering', N'Electromagnetic Fields and Waves', N'তড়িচ্চুম্বকীয় ক্ষেত্র ও তরঙ্গ'),
    (N'Department of Electrical and Electronic Engineering', N'Microprocessors and Microcontrollers', N'মাইক্রোপ্রসেসর ও মাইক্রোকন্ট্রোলার'),
    (N'Department of Electrical and Electronic Engineering', N'VLSI Design',       N'ভিএলএসআই ডিজাইন'),
    (N'Department of Electrical and Electronic Engineering', N'Renewable Energy Systems', N'নবায়নযোগ্য শক্তি ব্যবস্থা'),
    (N'Department of Electrical and Electronic Engineering', N'High Voltage Engineering', N'উচ্চ ভোল্টেজ প্রকৌশল'),
    (N'Department of Electrical and Electronic Engineering', N'Instrumentation and Measurement', N'যন্ত্রবিজ্ঞান ও পরিমাপ'),
    -- Electronics and Communication Engineering
    (N'Department of Electronics and Communication Engineering', N'Analog Electronics', N'অ্যানালগ ইলেকট্রনিক্স'),
    (N'Department of Electronics and Communication Engineering', N'Digital Signal Processing', N'ডিজিটাল সংকেত প্রক্রিয়াকরণ'),
    (N'Department of Electronics and Communication Engineering', N'Mobile Communication', N'মোবাইল যোগাযোগ'),
    (N'Department of Electronics and Communication Engineering', N'Optical Fiber Communication', N'আলোক তন্তু যোগাযোগ'),
    (N'Department of Electronics and Communication Engineering', N'Antenna and Wave Propagation', N'অ্যান্টেনা ও তরঙ্গ বিস্তার'),
    (N'Department of Electronics and Communication Engineering', N'Microwave Engineering', N'মাইক্রোওয়েভ প্রকৌশল'),
    (N'Department of Electronics and Communication Engineering', N'Satellite Communication', N'স্যাটেলাইট যোগাযোগ'),
    (N'Department of Electronics and Communication Engineering', N'Embedded Systems', N'এমবেডেড সিস্টেম'),
    (N'Department of Electronics and Communication Engineering', N'Image Processing', N'ইমেজ প্রক্রিয়াকরণ'),
    (N'Department of Electronics and Communication Engineering', N'Internet of Things', N'ইন্টারনেট অব থিংস'),
    (N'Department of Electronics and Communication Engineering', N'VLSI and IC Design', N'ভিএলএসআই ও আইসি ডিজাইন'),
    (N'Department of Electronics and Communication Engineering', N'Wireless Networks', N'বেতার নেটওয়ার্ক'),
    -- Biomedical Engineering
    (N'Department of Biomedical Engineering', N'Anatomy and Physiology',           N'শরীর গঠন ও শারীরবিদ্যা'),
    (N'Department of Biomedical Engineering', N'Bioinstrumentation',               N'বায়োইন্সট্রুমেন্টেশন'),
    (N'Department of Biomedical Engineering', N'Medical Imaging',                  N'মেডিক্যাল ইমেজিং'),
    (N'Department of Biomedical Engineering', N'Biosignal Processing',             N'বায়োসিগন্যাল প্রক্রিয়াকরণ'),
    (N'Department of Biomedical Engineering', N'Biomechanics',                     N'বায়োমেকানিক্স'),
    (N'Department of Biomedical Engineering', N'Biomaterials',                     N'বায়োমেটেরিয়ালস'),
    (N'Department of Biomedical Engineering', N'Hospital Management Systems',      N'হাসপাতাল ব্যবস্থাপনা সিস্টেম'),
    (N'Department of Biomedical Engineering', N'Rehabilitation Engineering',       N'পুনর্বাসন প্রকৌশল'),
    (N'Department of Biomedical Engineering', N'Telemedicine',                     N'টেলিমেডিসিন'),
    (N'Department of Biomedical Engineering', N'Clinical Engineering',             N'ক্লিনিক্যাল প্রকৌশল'),
    -- Mechanical Engineering
    (N'Department of Mechanical Engineering', N'Engineering Mechanics',            N'প্রকৌশল বলবিজ্ঞান'),
    (N'Department of Mechanical Engineering', N'Thermodynamics',                   N'তাপগতিবিজ্ঞান'),
    (N'Department of Mechanical Engineering', N'Fluid Mechanics and Machinery',    N'তরল বলবিজ্ঞান ও যন্ত্রপাতি'),
    (N'Department of Mechanical Engineering', N'Heat Transfer',                    N'তাপ স্থানান্তর'),
    (N'Department of Mechanical Engineering', N'Strength of Materials',            N'উপকরণের শক্তি'),
    (N'Department of Mechanical Engineering', N'Machine Design',                   N'যন্ত্র নকশা'),
    (N'Department of Mechanical Engineering', N'Manufacturing Processes',          N'উৎপাদন প্রক্রিয়া'),
    (N'Department of Mechanical Engineering', N'Internal Combustion Engines',      N'অভ্যন্তরীণ দহন ইঞ্জিন'),
    (N'Department of Mechanical Engineering', N'Refrigeration and Air Conditioning', N'শীতলীকরণ ও শীতাতপনিয়ন্ত্রণ'),
    (N'Department of Mechanical Engineering', N'Vibration and Noise Control',      N'কম্পন ও শব্দ নিয়ন্ত্রণ'),
    (N'Department of Mechanical Engineering', N'CAD/CAM',                          N'ক্যাড/ক্যাম'),
    (N'Department of Mechanical Engineering', N'Finite Element Method',            N'সীমিত উপাদান পদ্ধতি'),
    (N'Department of Mechanical Engineering', N'Power Plant Engineering',          N'বিদ্যুৎকেন্দ্র প্রকৌশল'),
    (N'Department of Mechanical Engineering', N'Mechatronics',                     N'মেকাট্রনিক্স'),
    (N'Department of Mechanical Engineering', N'Engineering Materials and Metallurgy', N'প্রকৌশল উপকরণ ও ধাতুবিজ্ঞান'),
    -- Industrial and Production Engineering
    (N'Department of Industrial and Production Engineering', N'Industrial Engineering', N'শিল্প প্রকৌশল'),
    (N'Department of Industrial and Production Engineering', N'Operations Research', N'অপারেশন্স রিসার্চ'),
    (N'Department of Industrial and Production Engineering', N'Production Planning and Control', N'উৎপাদন পরিকল্পনা ও নিয়ন্ত্রণ'),
    (N'Department of Industrial and Production Engineering', N'Quality Control and Management', N'মান নিয়ন্ত্রণ ও ব্যবস্থাপনা'),
    (N'Department of Industrial and Production Engineering', N'Work Study and Ergonomics', N'কার্য-অধ্যয়ন ও এরগোনমিক্স'),
    (N'Department of Industrial and Production Engineering', N'Supply Chain Management', N'সাপ্লাই চেইন ম্যানেজমেন্ট'),
    (N'Department of Industrial and Production Engineering', N'CNC Machining and Automation', N'সিএনসি মেশিনিং ও অটোমেশন'),
    (N'Department of Industrial and Production Engineering', N'Inventory Management', N'মজুদ ব্যবস্থাপনা'),
    (N'Department of Industrial and Production Engineering', N'Lean Manufacturing', N'লিন ম্যানুফ্যাকচারিং'),
    (N'Department of Industrial and Production Engineering', N'Simulation and Modelling', N'সিমুলেশন ও মডেলিং'),
    (N'Department of Industrial and Production Engineering', N'Occupational Safety and Health', N'পেশাগত নিরাপত্তা ও স্বাস্থ্য'),
    (N'Department of Industrial and Production Engineering', N'Project Management', N'প্রকল্প ব্যবস্থাপনা'),
    -- Naval Architecture and Marine Engineering
    (N'Department of Naval Architecture and Marine Engineering', N'Ship Design and Construction', N'জাহাজ নকশা ও নির্মাণ'),
    (N'Department of Naval Architecture and Marine Engineering', N'Ship Hydrostatics and Stability', N'জাহাজ হাইড্রোস্ট্যাটিক্স ও স্থিতিশীলতা'),
    (N'Department of Naval Architecture and Marine Engineering', N'Marine Hydrodynamics', N'সামুদ্রিক হাইড্রোডাইনামিক্স'),
    (N'Department of Naval Architecture and Marine Engineering', N'Marine Propulsion Systems', N'সামুদ্রিক চালন ব্যবস্থা'),
    (N'Department of Naval Architecture and Marine Engineering', N'Offshore Engineering', N'অফশোর প্রকৌশল'),
    (N'Department of Naval Architecture and Marine Engineering', N'Ship Structural Analysis', N'জাহাজ কাঠামো বিশ্লেষণ'),
    (N'Department of Naval Architecture and Marine Engineering', N'Marine Electrical Systems', N'সামুদ্রিক তড়িৎ ব্যবস্থা'),
    (N'Department of Naval Architecture and Marine Engineering', N'Maritime Law and Regulation', N'সামুদ্রিক আইন ও বিধিমালা'),
    (N'Department of Naval Architecture and Marine Engineering', N'Dredging and Port Engineering', N'ড্রেজিং ও বন্দর প্রকৌশল'),
    (N'Department of Naval Architecture and Marine Engineering', N'Ocean Wave Mechanics', N'সমুদ্র তরঙ্গ বলবিজ্ঞান'),
    -- Computer Science and Engineering
    (N'Department of Computer Science and Engineering', N'Programming Fundamentals', N'প্রোগ্রামিং মূলনীতি'),
    (N'Department of Computer Science and Engineering', N'Data Structures and Algorithms', N'ডেটা স্ট্রাকচার ও অ্যালগরিদম'),
    (N'Department of Computer Science and Engineering', N'Discrete Mathematics',   N'বিচ্ছিন্ন গণিত'),
    (N'Department of Computer Science and Engineering', N'Object Oriented Programming', N'অবজেক্ট ওরিয়েন্টেড প্রোগ্রামিং'),
    (N'Department of Computer Science and Engineering', N'Database Management Systems', N'ডেটাবেজ ব্যবস্থাপনা সিস্টেম'),
    (N'Department of Computer Science and Engineering', N'Operating Systems',      N'অপারেটিং সিস্টেম'),
    (N'Department of Computer Science and Engineering', N'Computer Networks',      N'কম্পিউটার নেটওয়ার্ক'),
    (N'Department of Computer Science and Engineering', N'Software Engineering',   N'সফটওয়্যার প্রকৌশল'),
    (N'Department of Computer Science and Engineering', N'Artificial Intelligence', N'কৃত্রিম বুদ্ধিমত্তা'),
    (N'Department of Computer Science and Engineering', N'Machine Learning',       N'মেশিন লার্নিং'),
    (N'Department of Computer Science and Engineering', N'Computer Architecture',  N'কম্পিউটার আর্কিটেকচার'),
    (N'Department of Computer Science and Engineering', N'Theory of Computation',  N'গণনার তত্ত্ব'),
    (N'Department of Computer Science and Engineering', N'Compiler Design',        N'কম্পাইলার ডিজাইন'),
    (N'Department of Computer Science and Engineering', N'Cybersecurity',          N'সাইবার নিরাপত্তা'),
    (N'Department of Computer Science and Engineering', N'Cloud Computing',        N'ক্লাউড কম্পিউটিং'),
    (N'Department of Computer Science and Engineering', N'Web Technologies',       N'ওয়েব প্রযুক্তি'),
    -- Information Technology
    (N'Department of Information Technology', N'Information Systems',              N'তথ্য ব্যবস্থা'),
    (N'Department of Information Technology', N'Network Administration',           N'নেটওয়ার্ক প্রশাসন'),
    (N'Department of Information Technology', N'System Analysis and Design',       N'সিস্টেম বিশ্লেষণ ও নকশা'),
    (N'Department of Information Technology', N'IT Project Management',            N'আইটি প্রকল্প ব্যবস্থাপনা'),
    (N'Department of Information Technology', N'E-Commerce and E-Business',        N'ই-কমার্স ও ই-ব্যবসা'),
    (N'Department of Information Technology', N'Data Mining and Warehousing',      N'ডেটা মাইনিং ও ওয়্যারহাউসিং'),
    (N'Department of Information Technology', N'Mobile Application Development',   N'মোবাইল অ্যাপ্লিকেশন উন্নয়ন'),
    (N'Department of Information Technology', N'ERP Systems',                      N'ইআরপি সিস্টেম'),
    (N'Department of Information Technology', N'IT Governance and Audit',          N'আইটি গভর্ন্যান্স ও নিরীক্ষা'),
    (N'Department of Information Technology', N'Digital Forensics',                N'ডিজিটাল ফরেনসিক্স'),
    (N'Department of Information Technology', N'Business Intelligence',            N'বিজনেস ইন্টেলিজেন্স'),
    (N'Department of Information Technology', N'Cybersecurity',                    N'সাইবার নিরাপত্তা'),
    -- Software Engineering
    (N'Department of Software Engineering', N'Software Requirements Engineering',  N'সফটওয়্যার চাহিদা প্রকৌশল'),
    (N'Department of Software Engineering', N'Software Design and Architecture',   N'সফটওয়্যার ডিজাইন ও আর্কিটেকচার'),
    (N'Department of Software Engineering', N'Software Testing and Quality Assurance', N'সফটওয়্যার পরীক্ষা ও মান নিশ্চিতকরণ'),
    (N'Department of Software Engineering', N'Agile and Scrum Methodologies',      N'অ্যাজাইল ও স্ক্রাম পদ্ধতি'),
    (N'Department of Software Engineering', N'DevOps',                             N'ডেভঅপস'),
    (N'Department of Software Engineering', N'Human Computer Interaction',         N'মানব-কম্পিউটার মিথস্ক্রিয়া'),
    (N'Department of Software Engineering', N'Software Metrics and Estimation',    N'সফটওয়্যার পরিমাপ ও অনুমান'),
    (N'Department of Software Engineering', N'Open Source Software Development',   N'ওপেন সোর্স সফটওয়্যার উন্নয়ন'),
    (N'Department of Software Engineering', N'Microservices Architecture',         N'মাইক্রোসার্ভিসেস আর্কিটেকচার'),
    (N'Department of Software Engineering', N'Software Project Management',        N'সফটওয়্যার প্রকল্প ব্যবস্থাপনা'),
    -- Chemical Engineering
    (N'Department of Chemical Engineering', N'Chemical Process Calculations',      N'রাসায়নিক প্রক্রিয়া গণনা'),
    (N'Department of Chemical Engineering', N'Chemical Engineering Thermodynamics', N'রাসায়নিক প্রকৌশল তাপগতিবিজ্ঞান'),
    (N'Department of Chemical Engineering', N'Fluid Flow and Heat Transfer',       N'তরল প্রবাহ ও তাপ স্থানান্তর'),
    (N'Department of Chemical Engineering', N'Mass Transfer Operations',           N'ভর স্থানান্তর ক্রিয়াকলাপ'),
    (N'Department of Chemical Engineering', N'Chemical Reaction Engineering',      N'রাসায়নিক বিক্রিয়া প্রকৌশল'),
    (N'Department of Chemical Engineering', N'Process Control and Instrumentation', N'প্রক্রিয়া নিয়ন্ত্রণ ও যন্ত্রবিজ্ঞান'),
    (N'Department of Chemical Engineering', N'Polymer Technology',                 N'পলিমার প্রযুক্তি'),
    (N'Department of Chemical Engineering', N'Petroleum Refining',                 N'পেট্রোলিয়াম পরিশোধন'),
    (N'Department of Chemical Engineering', N'Biochemical Engineering',            N'জৈব-রাসায়নিক প্রকৌশল'),
    (N'Department of Chemical Engineering', N'Safety in Chemical Industries',      N'রাসায়নিক শিল্পে নিরাপত্তা'),
    (N'Department of Chemical Engineering', N'Plant Design and Economics',         N'প্ল্যান্ট নকশা ও অর্থনীতি'),
    -- Materials and Metallurgical Engineering
    (N'Department of Materials and Metallurgical Engineering', N'Engineering Materials Science', N'প্রকৌশল পদার্থবিজ্ঞান'),
    (N'Department of Materials and Metallurgical Engineering', N'Physical Metallurgy', N'ভৌত ধাতুবিজ্ঞান'),
    (N'Department of Materials and Metallurgical Engineering', N'Extractive Metallurgy', N'নিষ্কাশনমূলক ধাতুবিজ্ঞান'),
    (N'Department of Materials and Metallurgical Engineering', N'Casting and Welding Technology', N'ঢালাই ও ঝালাই প্রযুক্তি'),
    (N'Department of Materials and Metallurgical Engineering', N'Corrosion Engineering', N'ক্ষয় প্রকৌশল'),
    (N'Department of Materials and Metallurgical Engineering', N'Powder Metallurgy', N'পাউডার ধাতুবিজ্ঞান'),
    (N'Department of Materials and Metallurgical Engineering', N'Semiconductor Materials', N'অর্ধপরিবাহী পদার্থ'),
    (N'Department of Materials and Metallurgical Engineering', N'Composite Materials', N'যৌগিক পদার্থ'),
    (N'Department of Materials and Metallurgical Engineering', N'Nanomaterials and Nanotechnology', N'ন্যানোপদার্থ ও ন্যানো প্রযুক্তি'),
    (N'Department of Materials and Metallurgical Engineering', N'Heat Treatment of Metals', N'ধাতুর তাপ প্রক্রিয়াকরণ'),
    -- Textile Engineering
    (N'Department of Textile Engineering', N'Yarn Manufacturing Technology',      N'সুতা উৎপাদন প্রযুক্তি'),
    (N'Department of Textile Engineering', N'Fabric Manufacturing Technology',    N'কাপড় উৎপাদন প্রযুক্তি'),
    (N'Department of Textile Engineering', N'Wet Processing Technology',          N'আর্দ্র প্রক্রিয়াকরণ প্রযুক্তি'),
    (N'Department of Textile Engineering', N'Textile Dyeing and Printing',        N'বস্ত্র রঞ্জন ও মুদ্রণ'),
    (N'Department of Textile Engineering', N'Apparel Manufacturing',              N'পোশাক উৎপাদন'),
    (N'Department of Textile Engineering', N'Textile Fibre Science',              N'বস্ত্র তন্তু বিজ্ঞান'),
    (N'Department of Textile Engineering', N'Textile Testing and Quality Control', N'বস্ত্র পরীক্ষা ও মান নিয়ন্ত্রণ'),
    (N'Department of Textile Engineering', N'Knitting Technology',                N'নিটিং প্রযুক্তি'),
    (N'Department of Textile Engineering', N'Technical Textiles',                 N'কারিগরি বস্ত্র'),
    (N'Department of Textile Engineering', N'Textile Business Management',        N'বস্ত্র ব্যবসায় ব্যবস্থাপনা'),
    (N'Department of Textile Engineering', N'Sustainable Textile Production',     N'টেকসই বস্ত্র উৎপাদন'),
    (N'Department of Textile Engineering', N'CAD for Textile',                    N'বস্ত্রের জন্য ক্যাড'),
    -- Agricultural Engineering
    (N'Department of Agricultural Engineering', N'Farm Machinery and Equipment',  N'কৃষি যন্ত্রপাতি ও সরঞ্জাম'),
    (N'Department of Agricultural Engineering', N'Irrigation and Drainage',       N'সেচ ও নিষ্কাশন'),
    (N'Department of Agricultural Engineering', N'Soil and Water Conservation',   N'মৃত্তিকা ও পানি সংরক্ষণ'),
    (N'Department of Agricultural Engineering', N'Agricultural Structures',       N'কৃষি কাঠামো'),
    (N'Department of Agricultural Engineering', N'Post-Harvest Technology',       N'ফসল পরবর্তী প্রযুক্তি'),
    (N'Department of Agricultural Engineering', N'Renewable Energy in Agriculture', N'কৃষিতে নবায়নযোগ্য শক্তি'),
    (N'Department of Agricultural Engineering', N'Agricultural Process Engineering', N'কৃষি প্রক্রিয়া প্রকৌশল'),
    (N'Department of Agricultural Engineering', N'Remote Sensing in Agriculture', N'কৃষিতে দূর অনুধাবন'),
    (N'Department of Agricultural Engineering', N'Aquaculture Engineering',       N'মৎস্যচাষ প্রকৌশল'),
    (N'Department of Agricultural Engineering', N'Environmental Engineering in Agriculture', N'কৃষিতে পরিবেশ প্রকৌশল'),
    -- Food Processing and Engineering
    (N'Department of Food Processing and Engineering', N'Food Chemistry',         N'খাদ্য রসায়ন'),
    (N'Department of Food Processing and Engineering', N'Food Microbiology',      N'খাদ্য অণুজীববিজ্ঞান'),
    (N'Department of Food Processing and Engineering', N'Food Processing Technology', N'খাদ্য প্রক্রিয়াকরণ প্রযুক্তি'),
    (N'Department of Food Processing and Engineering', N'Food Packaging Technology', N'খাদ্য প্যাকেজিং প্রযুক্তি'),
    (N'Department of Food Processing and Engineering', N'Food Quality Control and Safety', N'খাদ্য মান নিয়ন্ত্রণ ও নিরাপত্তা'),
    (N'Department of Food Processing and Engineering', N'Cereal and Bakery Technology', N'শস্য ও বেকারি প্রযুক্তি'),
    (N'Department of Food Processing and Engineering', N'Dairy Technology',       N'দুগ্ধ প্রযুক্তি'),
    (N'Department of Food Processing and Engineering', N'Beverage Technology',    N'পানীয় প্রযুক্তি'),
    (N'Department of Food Processing and Engineering', N'Cold Chain and Refrigeration', N'ঠান্ডা শৃঙ্খল ও শীতলীকরণ'),
    (N'Department of Food Processing and Engineering', N'Halal Food Processing',  N'হালাল খাদ্য প্রক্রিয়াকরণ'),
    (N'Department of Food Processing and Engineering', N'Nutraceuticals and Functional Foods', N'নিউট্রাসিউটিক্যালস ও ফাংশনাল ফুড'),
    -- Power Engineering
    (N'Department of Power Engineering', N'Power Plant Engineering',              N'বিদ্যুৎকেন্দ্র প্রকৌশল'),
    (N'Department of Power Engineering', N'Power System Analysis',                N'বিদ্যুৎ ব্যবস্থা বিশ্লেষণ'),
    (N'Department of Power Engineering', N'Switchgear and Protection',            N'সুইচগিয়ার ও সুরক্ষা'),
    (N'Department of Power Engineering', N'HVDC Transmission',                    N'এইচভিডিসি ট্রান্সমিশন'),
    (N'Department of Power Engineering', N'Smart Grid Technology',                N'স্মার্ট গ্রিড প্রযুক্তি'),
    (N'Department of Power Engineering', N'Solar Power Engineering',              N'সৌর শক্তি প্রকৌশল'),
    (N'Department of Power Engineering', N'Wind Energy Engineering',              N'বায়ু শক্তি প্রকৌশল'),
    (N'Department of Power Engineering', N'Energy Audit and Management',          N'শক্তি নিরীক্ষা ও ব্যবস্থাপনা'),
    (N'Department of Power Engineering', N'Nuclear Power Engineering',            N'পারমাণবিক বিদ্যুৎ প্রকৌশল'),
    (N'Department of Power Engineering', N'Electrical Energy Storage Systems',    N'তড়িৎ শক্তি সংরক্ষণ ব্যবস্থা'),
    -- Glass and Ceramic Engineering
    (N'Department of Glass and Ceramic Engineering', N'Ceramic Raw Materials',    N'সেরামিক কাঁচামাল'),
    (N'Department of Glass and Ceramic Engineering', N'Glass Technology',         N'কাঁচ প্রযুক্তি'),
    (N'Department of Glass and Ceramic Engineering', N'Ceramic Processing',       N'সেরামিক প্রক্রিয়াকরণ'),
    (N'Department of Glass and Ceramic Engineering', N'Refractories Technology',  N'অগ্নি-নিরোধক প্রযুক্তি'),
    (N'Department of Glass and Ceramic Engineering', N'Whitewares and Structural Ceramics', N'হোয়াইটওয়্যার ও কাঠামোগত সেরামিক'),
    (N'Department of Glass and Ceramic Engineering', N'Advanced Ceramics',        N'উন্নত সেরামিক'),
    (N'Department of Glass and Ceramic Engineering', N'Cement Technology',        N'সিমেন্ট প্রযুক্তি'),
    (N'Department of Glass and Ceramic Engineering', N'Thermal Analysis of Ceramics', N'সেরামিকের তাপীয় বিশ্লেষণ'),
    (N'Department of Glass and Ceramic Engineering', N'Ceramic Kiln Design',      N'সেরামিক চুল্লি নকশা'),
    (N'Department of Glass and Ceramic Engineering', N'Electronic and Functional Ceramics', N'ইলেকট্রনিক ও ফাংশনাল সেরামিক'),
    -- Leather Engineering and Technology
    (N'Department of Leather Engineering and Technology', N'Hide and Skin Processing', N'লুকস ও চামড়া প্রক্রিয়াকরণ'),
    (N'Department of Leather Engineering and Technology', N'Tanning Technology',   N'ট্যানিং প্রযুক্তি'),
    (N'Department of Leather Engineering and Technology', N'Leather Finishing',    N'চামড়া পরিসজ্জা'),
    (N'Department of Leather Engineering and Technology', N'Footwear Technology',  N'পাদুকা প্রযুক্তি'),
    (N'Department of Leather Engineering and Technology', N'Leather Goods Manufacturing', N'চামড়াজাত পণ্য উৎপাদন'),
    (N'Department of Leather Engineering and Technology', N'Effluent Treatment in Tannery', N'ট্যানারিতে বর্জ্য পানি শোধন'),
    (N'Department of Leather Engineering and Technology', N'Leather Chemistry',    N'চামড়া রসায়ন'),
    (N'Department of Leather Engineering and Technology', N'Synthetic Leather Technology', N'কৃত্রিম চামড়া প্রযুক্তি'),
    (N'Department of Leather Engineering and Technology', N'Quality Inspection in Leather', N'চামড়ায় মান পরীক্ষণ'),
    (N'Department of Leather Engineering and Technology', N'Export Management for Leather', N'চামড়ার রপ্তানি ব্যবস্থাপনা'),
    -- Nuclear Engineering
    (N'Department of Nuclear Engineering', N'Nuclear Physics',                    N'পারমাণবিক পদার্থবিজ্ঞান'),
    (N'Department of Nuclear Engineering', N'Reactor Theory',                     N'চুল্লি তত্ত্ব'),
    (N'Department of Nuclear Engineering', N'Nuclear Reactor Engineering',        N'পারমাণবিক চুল্লি প্রকৌশল'),
    (N'Department of Nuclear Engineering', N'Radiation Protection and Safety',    N'বিকিরণ সুরক্ষা ও নিরাপত্তা'),
    (N'Department of Nuclear Engineering', N'Nuclear Fuel Cycle',                 N'পারমাণবিক জ্বালানি চক্র'),
    (N'Department of Nuclear Engineering', N'Thermal Hydraulics',                 N'তাপীয় হাইড্রলিক্স'),
    (N'Department of Nuclear Engineering', N'Nuclear Instrumentation',            N'পারমাণবিক যন্ত্রবিজ্ঞান'),
    (N'Department of Nuclear Engineering', N'Radioactive Waste Management',       N'তেজস্ক্রিয় বর্জ্য ব্যবস্থাপনা'),
    (N'Department of Nuclear Engineering', N'Nuclear Power Plant Systems',        N'পারমাণবিক বিদ্যুৎ কেন্দ্র ব্যবস্থা'),
    (N'Department of Nuclear Engineering', N'Nuclear Non-Proliferation and Security', N'পারমাণবিক অপ্রসার ও নিরাপত্তা'),
    -- Mechatronics Engineering
    (N'Department of Mechatronics Engineering', N'Sensors and Actuators',         N'সেন্সর ও অ্যাকচুয়েটর'),
    (N'Department of Mechatronics Engineering', N'Programmable Logic Controllers', N'প্রোগ্রামযোগ্য যুক্তি নিয়ন্ত্রক'),
    (N'Department of Mechatronics Engineering', N'Robotics and Automation',       N'রোবোটিক্স ও অটোমেশন'),
    (N'Department of Mechatronics Engineering', N'Control Engineering',           N'নিয়ন্ত্রণ প্রকৌশল'),
    (N'Department of Mechatronics Engineering', N'Signal Processing',             N'সংকেত প্রক্রিয়াকরণ'),
    (N'Department of Mechatronics Engineering', N'Embedded Control Systems',      N'এমবেডেড নিয়ন্ত্রণ ব্যবস্থা'),
    (N'Department of Mechatronics Engineering', N'Industrial Automation',         N'শিল্প অটোমেশন'),
    (N'Department of Mechatronics Engineering', N'Machine Vision',                N'মেশিন ভিশন'),
    (N'Department of Mechatronics Engineering', N'SCADA Systems',                 N'স্ক্যাডা সিস্টেম'),
    (N'Department of Mechatronics Engineering', N'3D Printing and Additive Manufacturing', N'থ্রিডি প্রিন্টিং ও অ্যাডিটিভ ম্যানুফ্যাকচারিং'),
    (N'Department of Mechatronics Engineering', N'Human Robot Interaction',       N'মানব-রোবট মিথস্ক্রিয়া'),
    -- Environmental Engineering
    (N'Department of Environmental Engineering', N'Air Pollution Control',        N'বায়ু দূষণ নিয়ন্ত্রণ'),
    (N'Department of Environmental Engineering', N'Water and Wastewater Treatment', N'পানি ও বর্জ্যপানি শোধন'),
    (N'Department of Environmental Engineering', N'Solid Waste Management',       N'কঠিন বর্জ্য ব্যবস্থাপনা'),
    (N'Department of Environmental Engineering', N'Environmental Impact Assessment', N'পরিবেশগত প্রভাব মূল্যায়ন'),
    (N'Department of Environmental Engineering', N'Climate Change Engineering',   N'জলবায়ু পরিবর্তন প্রকৌশল'),
    (N'Department of Environmental Engineering', N'Noise Pollution Control',      N'শব্দ দূষণ নিয়ন্ত্রণ'),
    (N'Department of Environmental Engineering', N'Environmental Monitoring',     N'পরিবেশ পর্যবেক্ষণ'),
    (N'Department of Environmental Engineering', N'Industrial Ecology',           N'শিল্প বাস্তুসংস্থান'),
    (N'Department of Environmental Engineering', N'Remediation Engineering',      N'প্রতিকার প্রকৌশল'),
    (N'Department of Environmental Engineering', N'Green Building Technology',    N'সবুজ ভবন প্রযুক্তি'),
    -- Petroleum and Mining Engineering
    (N'Department of Petroleum and Mining Engineering', N'Petroleum Geology',     N'পেট্রোলিয়াম ভূতত্ত্ব'),
    (N'Department of Petroleum and Mining Engineering', N'Reservoir Engineering', N'জলাধার প্রকৌশল'),
    (N'Department of Petroleum and Mining Engineering', N'Drilling Engineering',  N'ড্রিলিং প্রকৌশল'),
    (N'Department of Petroleum and Mining Engineering', N'Production Engineering', N'উৎপাদন প্রকৌশল'),
    (N'Department of Petroleum and Mining Engineering', N'Natural Gas Engineering', N'প্রাকৃতিক গ্যাস প্রকৌশল'),
    (N'Department of Petroleum and Mining Engineering', N'Petroleum Refining Technology', N'পেট্রোলিয়াম পরিশোধন প্রযুক্তি'),
    (N'Department of Petroleum and Mining Engineering', N'Mining Methods and Equipment', N'খনন পদ্ধতি ও সরঞ্জাম'),
    (N'Department of Petroleum and Mining Engineering', N'Rock Mechanics',        N'শিলা বলবিজ্ঞান'),
    (N'Department of Petroleum and Mining Engineering', N'Mine Safety Engineering', N'খনি নিরাপত্তা প্রকৌশল'),
    (N'Department of Petroleum and Mining Engineering', N'Seismic Exploration',   N'ভূকম্পীয় অনুসন্ধান');

INSERT INTO dbo.CommonCode (OrgId, CodeType, CodeValueEN, CodeValueBN, Status, ParentCodeId, SortOrder, Level, CreatedBy, CreatedDate, LastUpdatedBy, Lastupdate)
SELECT @OrgId, 'EducationSubject', s.NameEN, MAX(s.NameBN), 1, d.CodeId, MIN(s.SortOrder), 2, @User, @Now, @User, @Now
FROM @Subj s
INNER JOIN dbo.CommonCode d
    ON d.OrgId = @OrgId AND d.CodeType = 'EducationalDepartment' AND d.CodeValueEN = s.DeptNameEN
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.CommonCode e
    WHERE e.CodeType = 'EducationSubject'
      AND e.ParentCodeId = d.CodeId
      AND e.CodeValueEN = s.NameEN
)
GROUP BY s.NameEN, d.CodeId;

-- Report any subjects whose parent department was not found (skipped above)
DECLARE @Skipped int = (
    SELECT COUNT(*) FROM @Subj s
    WHERE NOT EXISTS (
        SELECT 1 FROM dbo.CommonCode d
        WHERE d.OrgId = @OrgId AND d.CodeType = 'EducationalDepartment' AND d.CodeValueEN = s.DeptNameEN
    )
);

COMMIT TRAN;
DECLARE @Count int = (SELECT COUNT(*) FROM dbo.CommonCode WHERE CodeType = 'EducationSubject');
PRINT 'EducationSubject seed completed. Rows now: ' + CAST(@Count AS varchar(10))
    + '. Subjects skipped (department not found): ' + CAST(@Skipped AS varchar(10));
END TRY
BEGIN CATCH
  IF @@TRANCOUNT > 0 ROLLBACK TRAN;
  THROW;
END CATCH;
