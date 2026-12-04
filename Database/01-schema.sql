IF DB_ID('EduSphereDB') IS NULL CREATE DATABASE EduSphereDB;
GO
USE EduSphereDB;
GO
IF OBJECT_ID('dbo.Accounts') IS NULL CREATE TABLE dbo.Accounts(Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL, DateOfBirth date NOT NULL, Designation nvarchar(20) NOT NULL CHECK(Designation IN ('Teacher','Student')), Email nvarchar(254) NOT NULL UNIQUE, PasswordHash nvarchar(500) NOT NULL);
IF OBJECT_ID('dbo.Courses') IS NULL CREATE TABLE dbo.Courses(Id int IDENTITY PRIMARY KEY, Code nvarchar(20) NOT NULL UNIQUE, Title nvarchar(150) NOT NULL, Description nvarchar(1000) NULL, Credits int NOT NULL CHECK(Credits BETWEEN 1 AND 10), TeacherId int NOT NULL REFERENCES dbo.Accounts(Id), CreatedAt datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
GO
