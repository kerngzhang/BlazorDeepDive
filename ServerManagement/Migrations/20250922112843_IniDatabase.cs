using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServerManagement.Migrations
{
    /// <inheritdoc />
    public partial class IniDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Servers",
                columns: table => new
                {
                    ServerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servers", x => x.ServerId);
                });

            migrationBuilder.InsertData(
                table: "Servers",
                columns: new[] { "ServerId", "City", "IsOnline", "Name" },
                values: new object[,]
                {
                    { 1, "BeiJing", true, "Server 1" },
                    { 2, "ShangHai", true, "Server 2" },
                    { 3, "SuZHou", true, "Server 3" },
                    { 4, "GuangZhou", false, "Server 4" },
                    { 5, "ChangSha", false, "Server 5" },
                    { 6, "BeiJing", true, "Server 6" },
                    { 7, "ShangHai", true, "Server 7" },
                    { 8, "SuZHou", true, "Server 8" },
                    { 9, "GuangZhou", true, "Server 9" },
                    { 10, "ChangSha", false, "Server 10" },
                    { 11, "BeiJing", true, "Server 11" },
                    { 12, "ShangHai", false, "Server 12" },
                    { 13, "SuZHou", true, "Server 13" },
                    { 14, "GuangZhou", false, "Server 14" },
                    { 15, "ChangSha", false, "Server 15" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Servers");
        }
    }
}
