USE [SimplusClinic];
GO
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    -- Keep the existing doctor records intact while adding a reference directory.
    IF OBJECT_ID(N'dbo.Specializations', N'U') IS NULL
        CREATE TABLE dbo.Specializations (
            Id int IDENTITY(1,1) PRIMARY KEY,
            Name nvarchar(120) NOT NULL UNIQUE,
            Division nvarchar(150) NOT NULL,
            Society nvarchar(300) NULL,
            IsActive bit NOT NULL DEFAULT 1
        );
    -- Import the supplied Philippine dataset without duplicating existing entries.
    INSERT dbo.Specializations (Name, Division, Society)
    SELECT v.Name, v.Division, v.Society
    FROM (VALUES
        (N'General Anesthesiology', N'Anesthesiology', N'Philippine Society of Anesthesiologists (PSA)'),
        (N'Cardiothoracic Anesthesiology', N'Anesthesiology', N'Philippine Society of Cardiothoracic Anesthesiologists, Inc. (PSCA)'),
        (N'Obstetric Anesthesiology', N'Anesthesiology', N'Society for Obstetric Anesthesia of the Philippines (SOAP)'),
        (N'Pain Medicine', N'Anesthesiology', N'Pain Society of the Philippines (PSP)'),
        (N'Pediatric Anesthesiology', N'Anesthesiology', N'Philippine Society of Pediatric Anesthesiologists (PSPA)'),
        (N'Family Medicine', N'Family and Community Medicine', N'Philippine Academy of Family Physicians (PAFP)'),
        (N'Emergency Medicine', N'Family and Community Medicine', N'Philippine College of Emergency Medicine (PCEM)'),
        (N'Occupational Medicine', N'Family and Community Medicine', N'Philippine College of Occupational Medicine (PCOM)'),
        (N'Hospice and Palliative Medicine', N'Family and Community Medicine', N'Philippine Academy of Family Physicians (PAFP) - Section on Hospice & Palliative Medicine'),
        (N'General Internal Medicine', N'Internal Medicine', N'Philippine College of Physicians (PCP)'),
        (N'Allergy, Asthma and Immunology', N'Internal Medicine', N'Philippine Society of Allergy, Asthma & Immunology, Inc. (PSAAI)'),
        (N'Cardiology', N'Internal Medicine', N'Philippine Heart Association (PHA)'),
        (N'Dermatology', N'Internal Medicine', N'Philippine Dermatological Society (PDS)'),
        (N'Diabetology', N'Internal Medicine', N'Diabetes Philippines'),
        (N'Endocrinology, Diabetes and Metabolism', N'Internal Medicine', N'Philippine College of Endocrinology, Diabetes and Metabolism (PCEDM)'),
        (N'Gastroenterology', N'Internal Medicine', N'Philippine Society of Gastroenterology (PSG)'),
        (N'Geriatric Medicine', N'Internal Medicine', N'Philippine College of Geriatric Medicine (PCGM)'),
        (N'Hematology and Blood Transfusion', N'Internal Medicine', N'Philippine Society for Hematology and Blood Transfusion (PSHBT)'),
        (N'Infectious Diseases', N'Internal Medicine', N'Philippine Society for Microbiology and Infectious Diseases (PSMID)'),
        (N'Medical Oncology', N'Internal Medicine', N'Philippine Society of Medical Oncology (PSMO)'),
        (N'Nephrology', N'Internal Medicine', N'Philippine Society of Nephrology (PSN)'),
        (N'Neurology', N'Internal Medicine', N'Philippine Neurological Association (PNA)'),
        (N'Nuclear Medicine', N'Internal Medicine', N'Philippine Society of Nuclear Medicine (PSNM)'),
        (N'Pulmonology', N'Internal Medicine', N'Philippine College of Chest Physicians (PCCP)'),
        (N'Rheumatology', N'Internal Medicine', N'Philippine Rheumatology Association (PRA)'),
        (N'General Obstetrics and Gynecology', N'Obstetrics and Gynecology', N'Philippine Obstetrical and Gynecological Society (POGS)'),
        (N'Cervical Pathology and Colposcopy', N'Obstetrics and Gynecology', N'Philippine Society for Cervical Pathology and Colposcopy (PSCPC)'),
        (N'Climacteric Medicine', N'Obstetrics and Gynecology', N'Philippine Society of Climacteric Medicine (PSCM)'),
        (N'Gynecologic Endoscopy', N'Obstetrics and Gynecology', N'Philippine Society for Gynecologic Endoscopy (PSGE)'),
        (N'Gynecologic Oncology', N'Obstetrics and Gynecology', N'Society of Gynecologic Oncology of the Philippines (SGOP)'),
        (N'Maternal-Fetal Medicine', N'Obstetrics and Gynecology', N'Philippine Society of Maternal Fetal Medicine (PSMFM)'),
        (N'Perinatology', N'Obstetrics and Gynecology', N'Perinatal Association of the Philippines (PAP)'),
        (N'Reproductive Endocrinology and Infertility', N'Obstetrics and Gynecology', N'Philippine Society of Reproductive Endocrinology and Infertility, Inc. (PSREI)'),
        (N'Trophoblastic Diseases', N'Obstetrics and Gynecology', N'Philippine Society for the Study of Trophoblastic Diseases (PSSTD)'),
        (N'Ultrasound in Obstetrics and Gynecology', N'Obstetrics and Gynecology', N'Philippine Society of Ultrasound in Obstetrics & Gynecology (PSUOG)'),
        (N'Urogynecology and Reconstructive Pelvic Surgery', N'Obstetrics and Gynecology', N'Philippine Society of Urogynecology and Reconstructive Pelvic Surgery (PSURPS)'),
        (N'Anatomic Pathology', N'Pathology', N'Philippine Society of Pathologists, Inc. (PSP)'),
        (N'Clinical Pathology', N'Pathology', N'Philippine Society of Pathologists, Inc. (PSP)'),
        (N'Anatomic and Clinical Pathology', N'Pathology', N'Philippine Society of Pathologists, Inc. (PSP)'),
        (N'General Pediatrics', N'Pediatrics', N'Philippine Pediatric Society (PPS)'),
        (N'Adolescent Medicine', N'Pediatrics', N'Philippine Society of Adolescent Medicine Specialists (PSAMS)'),
        (N'Ambulatory Pediatrics', N'Pediatrics', N'Philippine Ambulatory Pediatric Association, Inc. (PAPA)'),
        (N'Child Neurology', N'Pediatrics', N'Child Neurology Society of the Philippines (CNSP)'),
        (N'Community Pediatrics', N'Pediatrics', N'Community Pediatrics Society of the Philippines (CPSP)'),
        (N'Developmental and Behavioral Pediatrics', N'Pediatrics', N'Philippine Society for Developmental and Behavioral Pediatrics (PSDBP)'),
        (N'Neonatology (Newborn Medicine)', N'Pediatrics', N'Philippine Society of Newborn Medicine (PSNbM)'),
        (N'Pediatric Allergy and Immunology', N'Pediatrics', N'PPS Section on Allergy & Immunology'),
        (N'Pediatric Cardiology', N'Pediatrics', N'Philippine Society of Pediatric Cardiology (PSPC)'),
        (N'Pediatric Critical Care Medicine', N'Pediatrics', N'Society of Pediatric Critical Care Medicine (SPCCM)'),
        (N'Pediatric Gastroenterology, Hepatology and Nutrition', N'Pediatrics', N'Philippine Society for Pediatric Gastroenterology, Hepatology and Nutrition (PSPGHAN)'),
        (N'Pediatric Hematology', N'Pediatrics', N'Philippine Society of Pediatric Hematology (PSPH)'),
        (N'Pediatric Infectious Diseases', N'Pediatrics', N'Pediatric Infectious Disease Society of the Philippines, Inc. (PIDSP)'),
        (N'Pediatric Metabolism and Endocrinology', N'Pediatrics', N'Philippine Society of Pediatric Metabolism and Endocrinology (PSPME)'),
        (N'Pediatric Nephrology', N'Pediatrics', N'Pediatric Nephrology Society of the Philippines (PNSP)'),
        (N'Pediatric Oncology', N'Pediatrics', N'Philippine Society of Pediatric Oncology (PSPO)'),
        (N'Pediatric Pulmonology', N'Pediatrics', N'Philippine Academy of Pediatric Pulmonologists, Inc. (PAPP)'),
        (N'Clinical Genetics', N'Pediatrics', N'PPS Section of Genetics'),
        (N'Diagnostic Radiology', N'Radiology', N'Philippine College of Radiology (PCR)'),
        (N'Computed Tomography and Magnetic Resonance Imaging (CT-MRI)', N'Radiology', N'Computed Tomography Magnetic Resonance Imaging Society of the Philippines (CT-MRISP)'),
        (N'Radiation Oncology', N'Radiology', N'Philippine Radiation Oncology Society (PROS)'),
        (N'Ultrasound', N'Radiology', N'Ultrasound Society of the Philippines (USP)'),
        (N'Vascular and Interventional Radiology', N'Radiology', N'Philippine Society of Vascular and Interventional Radiology (PSVIR)'),
        (N'General Surgery', N'Surgery', N'Philippine Society of General Surgeons, Inc. (PSGS)'),
        (N'Colon and Rectal Surgery', N'Surgery', N'Philippine Society of Colon & Rectal Surgeons (PSCRS)'),
        (N'Head and Neck Surgery', N'Surgery', N'Philippine Academy for Head and Neck Surgery, Inc. (PAHNSI)'),
        (N'Hepatopancreatobiliary Surgery', N'Surgery', N'Philippine Association of Hepato-Pancreato-Biliary Surgeons (PAHPBS)'),
        (N'Hip and Knee Surgery', N'Surgery', N'Philippine Hip and Knee Society (PHKS)'),
        (N'Laparoscopic and Endoscopic Surgery', N'Surgery', N'Philippine Society of Laparoscopic & Endoscopic Surgeons (PALES)'),
        (N'Neurosurgery', N'Surgery', N'Academy of Filipino Neurosurgeons (AFN)'),
        (N'Ophthalmology', N'Surgery', N'Philippine Academy of Ophthalmology (PAO)'),
        (N'Orthopedic Surgery', N'Surgery', N'Philippine Orthopaedic Association, Inc. (POA)'),
        (N'Otolaryngology - Head and Neck Surgery (ENT)', N'Surgery', N'Philippine Society of Otolaryngology - Head and Neck Surgery, Inc. (PSO-HNS)'),
        (N'Pediatric Surgery', N'Surgery', N'Philippine Society of Pediatric Surgeons (PSPS)'),
        (N'Plastic, Reconstructive and Aesthetic Surgery', N'Surgery', N'Philippine Association of Plastic, Reconstructive & Aesthetic Surgeons (PAPRAS)'),
        (N'Spine Surgery', N'Surgery', N'Philippine Spine Society (PSS)'),
        (N'Surgical Oncology', N'Surgery', N'Surgical Oncology Society of the Philippines (SOSP)'),
        (N'Thoracic and Cardiovascular Surgery', N'Surgery', N'Philippine Association of Thoracic & Cardiovascular Surgeons, Inc. (PATACSI)'),
        (N'Transplant Surgery', N'Surgery', N'Philippine Society for Transplant Surgeons (PSTS)'),
        (N'Trauma Surgery', N'Surgery', N'Philippine Society for the Surgery of Trauma (PSST)'),
        (N'Ultrasound in Surgery', N'Surgery', N'Philippine Society of Ultrasound in Surgery (PSUS)'),
        (N'Urology', N'Surgery', N'Philippine Urological Association (PUA)'),
        (N'Vascular Surgery', N'Surgery', N'Philippine Society for Vascular Surgery (PSVS)'),
        (N'Psychiatry', N'Psychiatry', N'Philippine Psychiatric Association (PPA)'),
        (N'Child and Adolescent Psychiatry', N'Psychiatry', NULL),
        (N'Consultation-Liaison Psychiatry', N'Psychiatry', NULL),
        (N'Addiction Psychiatry', N'Psychiatry', NULL),
        (N'Geriatric Psychiatry', N'Psychiatry', NULL),
        (N'Forensic Psychiatry', N'Psychiatry', NULL),
        (N'Physical Medicine and Rehabilitation', N'Physical Medicine and Rehabilitation', N'Philippine Academy of Rehabilitation Medicine (PARM)')
    ) v(Name, Division, Society)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Specializations s WITH (UPDLOCK, HOLDLOCK) WHERE s.Name = v.Name);
    IF DATABASE_PRINCIPAL_ID(N'clinic_staff') IS NOT NULL
        GRANT SELECT ON dbo.Specializations TO clinic_staff;
    COMMIT;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK;
    THROW;
END CATCH;
GO
SELECT COUNT(*) AS CatalogEntries FROM dbo.Specializations;
SELECT Name, Division, Society FROM dbo.Specializations ORDER BY Division, Name;
