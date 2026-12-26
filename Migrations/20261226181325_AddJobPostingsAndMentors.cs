using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MezunKariyerTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddJobPostingsAndMentors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('Graduates', 'IsMentor') IS NULL
    ALTER TABLE [Graduates] ADD [IsMentor] bit NOT NULL CONSTRAINT [DF_Graduates_IsMentor] DEFAULT CAST(0 AS bit);

IF COL_LENGTH('Graduates', 'MentorTopics') IS NULL
    ALTER TABLE [Graduates] ADD [MentorTopics] nvarchar(300) NULL;

IF OBJECT_ID(N'[JobPostings]', N'U') IS NULL
BEGIN
    CREATE TABLE [JobPostings] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [CompanyId] int NOT NULL,
        [Department] nvarchar(100) NULL,
        [EmploymentType] nvarchar(40) NOT NULL,
        [City] nvarchar(80) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [ApplicationUrl] nvarchar(300) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedByUserId] nvarchar(450) NULL,
        CONSTRAINT [PK_JobPostings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_JobPostings_Companies_CompanyId] FOREIGN KEY ([CompanyId]) REFERENCES [Companies] ([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_JobPostings_CompanyId] ON [JobPostings] ([CompanyId]);
END

IF OBJECT_ID(N'[JobApplications]', N'U') IS NULL
BEGIN
    CREATE TABLE [JobApplications] (
        [Id] int NOT NULL IDENTITY,
        [JobPostingId] int NOT NULL,
        [GraduateId] int NOT NULL,
        [Note] nvarchar(500) NULL,
        [AppliedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_JobApplications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_JobApplications_Graduates_GraduateId] FOREIGN KEY ([GraduateId]) REFERENCES [Graduates] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_JobApplications_JobPostings_JobPostingId] FOREIGN KEY ([JobPostingId]) REFERENCES [JobPostings] ([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_JobApplications_GraduateId] ON [JobApplications] ([GraduateId]);
    CREATE UNIQUE INDEX [IX_JobApplications_JobPostingId_GraduateId] ON [JobApplications] ([JobPostingId], [GraduateId]);
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplications");

            migrationBuilder.DropTable(
                name: "JobPostings");

            migrationBuilder.DropColumn(
                name: "IsMentor",
                table: "Graduates");

            migrationBuilder.DropColumn(
                name: "MentorTopics",
                table: "Graduates");
        }
    }
}
