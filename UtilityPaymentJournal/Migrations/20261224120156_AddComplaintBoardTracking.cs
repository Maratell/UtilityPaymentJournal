using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace UtilityPaymentJournal.Migrations
{
    /// <inheritdoc />
    public partial class AddComplaintBoardTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "complaintassignments",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ComplaintId = table.Column<long>(type: "bigint", nullable: false),
                    AssignedDepartment = table.Column<int>(type: "integer", nullable: false),
                    Urgency = table.Column<int>(type: "integer", nullable: false),
                    DeadlineAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_complaintassignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_complaintassignments_complaints_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "public",
                        principalTable: "complaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "complaintnotifications",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ComplaintId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_complaintnotifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_complaintnotifications_aspnetusers_UserId",
                        column: x => x.UserId,
                        principalSchema: "public",
                        principalTable: "aspnetusers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_complaintnotifications_complaints_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "public",
                        principalTable: "complaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "complaintstatushistories",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ComplaintId = table.Column<long>(type: "bigint", nullable: false),
                    FromStatus = table.Column<int>(type: "integer", nullable: false),
                    ToStatus = table.Column<int>(type: "integer", nullable: false),
                    Note = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_complaintstatushistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_complaintstatushistories_complaints_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "public",
                        principalTable: "complaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 12, 1, 55, 921, DateTimeKind.Utc).AddTicks(3205));

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 12, 1, 55, 921, DateTimeKind.Utc).AddTicks(3208));

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 12, 24, 12, 1, 55, 921, DateTimeKind.Utc).AddTicks(3209));

            migrationBuilder.CreateIndex(
                name: "IX_complaintassignments_ComplaintId",
                schema: "public",
                table: "complaintassignments",
                column: "ComplaintId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_complaintnotifications_ComplaintId",
                schema: "public",
                table: "complaintnotifications",
                column: "ComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_complaintnotifications_UserId",
                schema: "public",
                table: "complaintnotifications",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_complaintstatushistories_ComplaintId",
                schema: "public",
                table: "complaintstatushistories",
                column: "ComplaintId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "complaintassignments",
                schema: "public");

            migrationBuilder.DropTable(
                name: "complaintnotifications",
                schema: "public");

            migrationBuilder.DropTable(
                name: "complaintstatushistories",
                schema: "public");

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreatedAt",
                value: new DateTime(2026, 9, 8, 18, 33, 48, 560, DateTimeKind.Utc).AddTicks(2513));

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreatedAt",
                value: new DateTime(2026, 9, 8, 18, 33, 48, 560, DateTimeKind.Utc).AddTicks(2515));

            migrationBuilder.UpdateData(
                schema: "public",
                table: "utilities",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreatedAt",
                value: new DateTime(2026, 9, 8, 18, 33, 48, 560, DateTimeKind.Utc).AddTicks(2516));
        }
    }
}
