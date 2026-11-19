using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tooded_EFCore.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Kategooriatabel",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Kategooria_nimetus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Kirjeldus = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Kategooriatabel", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Kasutajad",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ParoolHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Roll = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Kasutajad", x => x.Id));

        migrationBuilder.CreateTable(
            name: "Toodetabel",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Toodenimetus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Kogus = table.Column<int>(type: "int", nullable: false),
                Hind = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Pilt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                KategooriaId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Toodetabel", x => x.Id);
                table.ForeignKey(
                    name: "FK_Toodetabel_Kategooriatabel_KategooriaId",
                    column: x => x.KategooriaId,
                    principalTable: "Kategooriatabel",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Kasutajad_Email",
            table: "Kasutajad",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Toodetabel_KategooriaId",
            table: "Toodetabel",
            column: "KategooriaId");

        migrationBuilder.InsertData(
            table: "Kategooriatabel",
            columns: new[] { "Id", "Kategooria_nimetus", "Kirjeldus" },
            values: new object[,]
            {
                { 1, "Joogid", "Külmad ja kuumad joogid" },
                { 2, "Puu- ja köögiviljad", "Värsked puu- ja köögiviljad" },
                { 3, "Maiustused", "Šokolaadid ja muud maiustused" }
            });

        migrationBuilder.InsertData(
            table: "Toodetabel",
            columns: new[] { "Id", "Toodenimetus", "Kogus", "Hind", "Pilt", "KategooriaId" },
            values: new object[,]
            {
                { 1, "Vesi 1,5 l", 30, 0.89m, null, 1 },
                { 2, "Apelsinimahl 1 l", 18, 2.29m, null, 1 },
                { 3, "Koola 0,5 l", 24, 1.59m, null, 1 },
                { 4, "Õunad 1 kg", 20, 1.49m, null, 2 },
                { 5, "Banaanid 1 kg", 15, 1.69m, null, 2 },
                { 6, "Tomatid 1 kg", 12, 2.49m, null, 2 },
                { 7, "Piimašokolaad", 25, 1.79m, null, 3 },
                { 8, "Küpsised", 16, 2.19m, null, 3 },
                { 9, "Kummikommid", 22, 1.29m, null, 3 }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Kasutajad");
        migrationBuilder.DropTable(name: "Toodetabel");
        migrationBuilder.DropTable(name: "Kategooriatabel");
    }
}
