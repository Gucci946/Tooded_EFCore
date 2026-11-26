using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tooded_EFCore.Migrations.Tooded
{
    /// <inheritdoc />
    public partial class UniqueTooteNimetus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Toodetabel_Kategooriatabel_KategooriaId",
                table: "Toodetabel");

            migrationBuilder.AlterColumn<string>(
                name: "Toodenimetus",
                table: "Toodetabel",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "KategooriaNimetus",
                table: "Kategooriatabel",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Toodetabel",
                columns: new[] { "Id", "Hind", "KategooriaId", "Kogus", "Pilt", "Toodenimetus" },
                values: new object[,]
                {
                    { 1, 0.89f, 1, 30, "", "Vesi 1,5 l" },
                    { 2, 2.29f, 1, 18, "", "Apelsinimahl 1 l" },
                    { 3, 1.59f, 1, 24, "", "Koola 0,5 l" },
                    { 4, 1.49f, 2, 20, "", "Õunad 1 kg" },
                    { 5, 1.69f, 2, 15, "", "Banaanid 1 kg" },
                    { 6, 2.49f, 2, 12, "", "Tomatid 1 kg" },
                    { 7, 1.79f, 3, 25, "", "Piimašokolaad" },
                    { 8, 2.19f, 3, 16, "", "Küpsised" },
                    { 9, 1.29f, 3, 22, "", "Kummikommid" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Toodetabel_Toodenimetus",
                table: "Toodetabel",
                column: "Toodenimetus",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Toodetabel_Kategooriatabel_KategooriaId",
                table: "Toodetabel",
                column: "KategooriaId",
                principalTable: "Kategooriatabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Toodetabel_Kategooriatabel_KategooriaId",
                table: "Toodetabel");

            migrationBuilder.DropIndex(
                name: "IX_Toodetabel_Toodenimetus",
                table: "Toodetabel");

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Toodetabel",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.AlterColumn<string>(
                name: "Toodenimetus",
                table: "Toodetabel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "KategooriaNimetus",
                table: "Kategooriatabel",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_Toodetabel_Kategooriatabel_KategooriaId",
                table: "Toodetabel",
                column: "KategooriaId",
                principalTable: "Kategooriatabel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
