USE [MenuInteractivo];
GO

-- 1. VillarN
CREATE USER [VillarN]
WITH PASSWORD = 'Ojala#AcabemosHPA123!';

ALTER ROLE db_owner ADD MEMBER [VillarN];
ALTER ROLE db_datareader ADD MEMBER [VillarN];
ALTER ROLE db_datawriter ADD MEMBER [VillarN];
GO

-- 2. CisnerosL
CREATE USER [CisnerosL]
WITH PASSWORD = 'Ojala#AcabemosHPA456!';

ALTER ROLE db_owner ADD MEMBER [CisnerosL];
ALTER ROLE db_datareader ADD MEMBER [CisnerosL];
ALTER ROLE db_datawriter ADD MEMBER [CisnerosL];
GO

-- 3. RiosM
CREATE USER [RiosM]
WITH PASSWORD = 'Ojala#AcabemosHPA789!';

ALTER ROLE db_owner ADD MEMBER [RiosM];
ALTER ROLE db_datareader ADD MEMBER [RiosM];
ALTER ROLE db_datawriter ADD MEMBER [RiosM];
GO

-- 4. MedranoD
CREATE USER [MedranoD]
WITH PASSWORD = 'Ojala#AcabemosHPA000!';

ALTER ROLE db_owner ADD MEMBER [MedranoD];
ALTER ROLE db_datareader ADD MEMBER [MedranoD];
ALTER ROLE db_datawriter ADD MEMBER [MedranoD];
GO

-- 5. ProfeHPAIII
CREATE USER [ProfeHPAIII]
WITH PASSWORD = 'Proyecto#SemestralHPA3!';

ALTER ROLE db_owner ADD MEMBER [ProfeHPAIII];
ALTER ROLE db_datareader ADD MEMBER [ProfeHPAIII];
ALTER ROLE db_datawriter ADD MEMBER [ProfeHPAIII];
GO