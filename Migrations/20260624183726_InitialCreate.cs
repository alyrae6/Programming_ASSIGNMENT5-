using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Programming_ASSIGNMENT5.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Computers",
                columns: table => new
                {
                    CompID = table.Column<string>(type: "TEXT", nullable: false),
                    MFGName = table.Column<string>(type: "TEXT", nullable: false),
                    MFGModel = table.Column<string>(type: "TEXT", nullable: false),
                    ProcType = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Computers", x => x.CompID);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    EmpNum = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EmpFirst = table.Column<string>(type: "TEXT", nullable: false),
                    EmpLast = table.Column<string>(type: "TEXT", nullable: false),
                    EmpPhone = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.EmpNum);
                });

            migrationBuilder.CreateTable(
                name: "Packages",
                columns: table => new
                {
                    PackID = table.Column<string>(type: "TEXT", nullable: false),
                    PackName = table.Column<string>(type: "TEXT", nullable: false),
                    PackVer = table.Column<string>(type: "TEXT", nullable: false),
                    PackType = table.Column<string>(type: "TEXT", nullable: false),
                    PackCost = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Packages", x => x.PackID);
                });

            migrationBuilder.CreateTable(
                name: "PCs",
                columns: table => new
                {
                    TagNum = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CompID = table.Column<string>(type: "TEXT", nullable: false),
                    EmpNum = table.Column<int>(type: "INTEGER", nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PCs", x => x.TagNum);
                });

            migrationBuilder.CreateTable(
                name: "Softwares",
                columns: table => new
                {
                    PackID = table.Column<string>(type: "TEXT", nullable: false),
                    TagNum = table.Column<int>(type: "INTEGER", nullable: false),
                    InstDate = table.Column<string>(type: "TEXT", nullable: false),
                    SoftCost = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Softwares", x => new { x.PackID, x.TagNum });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Computers");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Packages");

            migrationBuilder.DropTable(
                name: "PCs");

            migrationBuilder.DropTable(
                name: "Softwares");
        }
    }
}
