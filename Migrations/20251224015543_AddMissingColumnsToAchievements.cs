using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Luxe.Api.Migrations
{
    public partial class AddMissingColumnsToAchievementsOnly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ⬇️ أضف الأعمدة المفقودة فقط لـ Achievements
            migrationBuilder.AddColumn<string>(
                name: "Value",
                table: "Achievements",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Icon",
                table: "Achievements",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "Achievements",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Achievements",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Achievements",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Achievements",
                type: "TEXT",
                nullable: true);

            // ⬇️ أضف أيضاً CustomerPhone لـ Orders (الخطأ الأساسي)
            migrationBuilder.AddColumn<string>(
                name: "CustomerPhone",
                table: "Orders",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "+20123456789");

            // ⬇️ أضف أعمدة Offers المفقودة
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Offers",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountPercentage",
                table: "Offers",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Offers",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidFrom",
                table: "Offers",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now')");

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidTo",
                table: "Offers",
                type: "TEXT",
                nullable: false,
                defaultValueSql: "datetime('now', '+30 days')");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Offers",
                type: "INTEGER",
                nullable: false,
                defaultValue: true);

            // ⬇️ فهارس للمساعدة
            migrationBuilder.CreateIndex(
                name: "IX_Achievements_Order",
                table: "Achievements",
                column: "Order");

            migrationBuilder.CreateIndex(
                name: "IX_Achievements_IsActive",
                table: "Achievements",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_IsActive",
                table: "Offers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Offers_ValidTo",
                table: "Offers",
                column: "ValidTo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // التراجع عن التغييرات
            migrationBuilder.DropIndex(
                name: "IX_Achievements_Order",
                table: "Achievements");

            migrationBuilder.DropIndex(
                name: "IX_Achievements_IsActive",
                table: "Achievements");

            migrationBuilder.DropIndex(
                name: "IX_Offers_IsActive",
                table: "Offers");

            migrationBuilder.DropIndex(
                name: "IX_Offers_ValidTo",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "Value",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "Icon",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Achievements");

            migrationBuilder.DropColumn(
                name: "CustomerPhone",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "DiscountPercentage",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "ValidFrom",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "ValidTo",
                table: "Offers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Offers");
        }
    }
}