using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityPortal.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AssessmentFoundation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ObjectBaseValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProtectedObjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    BaseValueCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Value = table.Column<decimal>(type: "numeric", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ObjectBaseValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ObjectBaseValues_ProtectedObjects_ProtectedObjectId",
                        column: x => x.ProtectedObjectId,
                        principalTable: "ProtectedObjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionnaireSubmissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProtectedObjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionnaireCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionnaireSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionnaireSubmissions_ProtectedObjects_ProtectedObjectId",
                        column: x => x.ProtectedObjectId,
                        principalTable: "ProtectedObjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuestionnaireSubmissions_Users_SubmittedByUserId",
                        column: x => x.SubmittedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SecurityScores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProtectedObjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Value = table.Column<int>(type: "integer", nullable: false),
                    CalculatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SecurityScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SecurityScores_ProtectedObjects_ProtectedObjectId",
                        column: x => x.ProtectedObjectId,
                        principalTable: "ProtectedObjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Answers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Answers_QuestionnaireSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "QuestionnaireSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Answers_SubmissionId_QuestionCode",
                table: "Answers",
                columns: new[] { "SubmissionId", "QuestionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ObjectBaseValues_ProtectedObjectId_BaseValueCode",
                table: "ObjectBaseValues",
                columns: new[] { "ProtectedObjectId", "BaseValueCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireSubmissions_ProtectedObjectId_SubmittedAt",
                table: "QuestionnaireSubmissions",
                columns: new[] { "ProtectedObjectId", "SubmittedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionnaireSubmissions_SubmittedByUserId",
                table: "QuestionnaireSubmissions",
                column: "SubmittedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SecurityScores_ProtectedObjectId_CalculatedAt",
                table: "SecurityScores",
                columns: new[] { "ProtectedObjectId", "CalculatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Answers");

            migrationBuilder.DropTable(
                name: "ObjectBaseValues");

            migrationBuilder.DropTable(
                name: "SecurityScores");

            migrationBuilder.DropTable(
                name: "QuestionnaireSubmissions");
        }
    }
}
