using Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations;

[DbContext(typeof(DatabaseContext))]
[Migration("20261229213000_PersistSegmentEffortDetails")]
public partial class PersistSegmentEffortDetails : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SummaryPRSegmentEffort",
            columns: table => new
            {
                PrActivityId = table.Column<long>(type: "bigint", nullable: true),
                PrElapsedTime = table.Column<int>(type: "integer", nullable: true),
                PrDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                EffortCount = table.Column<int>(type: "integer", nullable: true),
                SummarySegmentId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummaryPRSegmentEffort", x => x.SummarySegmentId);
                table.ForeignKey(
                    name: "FK_SummaryPRSegmentEffort_Segments_SummarySegmentId",
                    column: x => x.SummarySegmentId,
                    principalTable: "Segments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SummarySegmentEffort",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: true),
                ActivityId = table.Column<long>(type: "bigint", nullable: true),
                ElapsedTime = table.Column<int>(type: "integer", nullable: true),
                StartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                StartDateLocal = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                Distance = table.Column<float>(type: "real", nullable: true),
                IsKom = table.Column<bool>(type: "boolean", nullable: true),
                SummarySegmentId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SummarySegmentEffort", x => x.SummarySegmentId);
                table.ForeignKey(
                    name: "FK_SummarySegmentEffort_Segments_SummarySegmentId",
                    column: x => x.SummarySegmentId,
                    principalTable: "Segments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "SummaryPRSegmentEffort");
        migrationBuilder.DropTable(name: "SummarySegmentEffort");
    }
}
