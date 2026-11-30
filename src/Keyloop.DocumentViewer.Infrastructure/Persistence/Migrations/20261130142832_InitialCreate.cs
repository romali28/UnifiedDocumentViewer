using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Keyloop.DocumentViewer.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SearchHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Vin = table.Column<string>(type: "TEXT", maxLength: 17, nullable: false),
                    SearchedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    TotalDocuments = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    SalesSucceeded = table.Column<bool>(type: "INTEGER", nullable: false),
                    ServiceSucceeded = table.Column<bool>(type: "INTEGER", nullable: false),
                    DurationMs = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchHistories", x => x.Id);
                    table.CheckConstraint("CK_SearchHistories_DurationMs", "DurationMs >= 0");
                    table.CheckConstraint("CK_SearchHistories_Status", "Status IN (1, 2, 3)");
                    table.CheckConstraint("CK_SearchHistories_TotalDocuments", "TotalDocuments >= 0");
                    table.CheckConstraint("CK_SearchHistories_VinLength", "length(Vin) = 17");
                });

            migrationBuilder.CreateIndex(
                name: "IX_SearchHistories_Vin",
                table: "SearchHistories",
                column: "Vin");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SearchHistories");
        }
    }
}
