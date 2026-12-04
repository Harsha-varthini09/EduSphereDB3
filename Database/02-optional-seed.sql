USE EduSphereDB;
GO
DECLARE @teacher int=(SELECT TOP 1 Id FROM dbo.Accounts WHERE Designation='Teacher' ORDER BY Id);
IF @teacher IS NOT NULL AND NOT EXISTS(SELECT 1 FROM dbo.Courses WHERE Code='CS101') INSERT dbo.Courses(Code,Title,Description,Credits,TeacherId) VALUES('CS101','Programming Fundamentals','Introduction to programming',3,@teacher);
