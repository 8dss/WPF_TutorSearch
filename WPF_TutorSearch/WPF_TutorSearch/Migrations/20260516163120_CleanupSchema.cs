using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WPF_TutorSearch.Migrations
{
    /// <inheritdoc />
    public partial class CleanupSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server cannot reference newly added columns in the same batch — split into steps.

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'AccountName') IS NULL
                    ALTER TABLE Tutors ADD AccountName NVARCHAR(MAX) NOT NULL
                        CONSTRAINT DF_Tutors_AccountName DEFAULT '';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'Email') IS NULL
                    ALTER TABLE Tutors ADD Email NVARCHAR(450) NOT NULL
                        CONSTRAINT DF_Tutors_Email DEFAULT '';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'Password') IS NULL
                    ALTER TABLE Tutors ADD Password NVARCHAR(MAX) NOT NULL
                        CONSTRAINT DF_Tutors_Password DEFAULT '';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'DocumentPhotoPath') IS NULL
                    ALTER TABLE Tutors ADD DocumentPhotoPath NVARCHAR(MAX) NOT NULL
                        CONSTRAINT DF_Tutors_DocumentPhotoPath DEFAULT '';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'OwnerEmail') IS NOT NULL
                    UPDATE Tutors
                    SET Email = OwnerEmail
                    WHERE OwnerEmail <> '' AND (Email = '' OR Email IS NULL);
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID('TutorUsers', 'U') IS NOT NULL
                BEGIN
                    UPDATE t SET
                        t.AccountName = COALESCE(NULLIF(t.AccountName, ''), tu.Name),
                        t.Email = COALESCE(NULLIF(t.Email, ''), tu.Email),
                        t.Password = COALESCE(NULLIF(t.Password, ''), tu.Password),
                        t.DocumentPhotoPath = COALESCE(NULLIF(t.DocumentPhotoPath, ''), tu.DocumentPhotoPath)
                    FROM Tutors t
                    INNER JOIN TutorUsers tu
                        ON tu.Email = t.Email OR tu.Email = t.OwnerEmail;
                END
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID('TutorUsers', 'U') IS NOT NULL
                   AND COL_LENGTH('Tutors', 'IsOnline') IS NOT NULL
                BEGIN
                    INSERT INTO Tutors (
                        AccountName, Email, Password, DocumentPhotoPath,
                        ShortName, FullName, Description, ImagePaths, Subjects,
                        Rating, PricePerHour, IsOnline, PendingIsOnline, City, Experience,
                        ApprovalStatus, Discount, PurchasedCount, LessonsCount, OwnerEmail,
                        HasPendingUpdate, PendingShortName, PendingFullName, PendingDescription,
                        PendingImagePaths, PendingSubjects, PendingPricePerHour, PendingCity, PendingExperience)
                    SELECT
                        tu.Name, tu.Email, tu.Password, tu.DocumentPhotoPath,
                        '', '', '', '[]', '[]',
                        0, 0, 0, 0, '', 0,
                        'NoProfile', 0, 0, 0, tu.Email,
                        0, '', '', '', '[]', '[]', 0, '', 0
                    FROM TutorUsers tu
                    WHERE NOT EXISTS (
                        SELECT 1 FROM Tutors t
                        WHERE t.Email = tu.Email OR t.OwnerEmail = tu.Email
                    );
                END
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'IsOnline') IS NOT NULL
                   AND COL_LENGTH('Tutors', 'CanTeachOnline') IS NULL
                    EXEC sp_rename 'Tutors.IsOnline', 'CanTeachOnline', 'COLUMN';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'PendingIsOnline') IS NOT NULL
                   AND COL_LENGTH('Tutors', 'CanTeachOffline') IS NULL
                    EXEC sp_rename 'Tutors.PendingIsOnline', 'CanTeachOffline', 'COLUMN';
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'HasPendingUpdate') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN HasPendingUpdate;
                IF COL_LENGTH('Tutors', 'PendingShortName') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingShortName;
                IF COL_LENGTH('Tutors', 'PendingFullName') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingFullName;
                IF COL_LENGTH('Tutors', 'PendingDescription') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingDescription;
                IF COL_LENGTH('Tutors', 'PendingImagePaths') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingImagePaths;
                IF COL_LENGTH('Tutors', 'PendingSubjects') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingSubjects;
                IF COL_LENGTH('Tutors', 'PendingPricePerHour') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingPricePerHour;
                IF COL_LENGTH('Tutors', 'PendingCity') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingCity;
                IF COL_LENGTH('Tutors', 'PendingExperience') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PendingExperience;
                IF COL_LENGTH('Tutors', 'Discount') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN Discount;
                IF COL_LENGTH('Tutors', 'PurchasedCount') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN PurchasedCount;
                IF COL_LENGTH('Tutors', 'LessonsCount') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN LessonsCount;
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Tutors', 'OwnerEmail') IS NOT NULL
                    ALTER TABLE Tutors DROP COLUMN OwnerEmail;
                """);

            migrationBuilder.Sql("""
                IF COL_LENGTH('Bookings', 'ClientId') IS NULL
                    ALTER TABLE Bookings ADD ClientId INT NOT NULL
                        CONSTRAINT DF_Bookings_ClientId DEFAULT 0;
                """);

            migrationBuilder.Sql("""
                UPDATE b SET b.ClientId = c.Id
                FROM Bookings b
                INNER JOIN Clients c ON c.Email = b.ClientEmail
                WHERE b.ClientId = 0;
                """);

            migrationBuilder.Sql("""
                IF OBJECT_ID('TutorUsers', 'U') IS NOT NULL
                    DROP TABLE TutorUsers;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Tutors_Email",
                table: "Tutors",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_SlotId",
                table: "Bookings",
                column: "SlotId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Clients_ClientId",
                table: "Bookings",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_ScheduleSlots_SlotId",
                table: "Bookings",
                column: "SlotId",
                principalTable: "ScheduleSlots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Clients_ClientId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_ScheduleSlots_SlotId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Tutors_Email",
                table: "Tutors");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_SlotId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "Bookings");
        }
    }
}
