using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PackWholesalePrice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "ProductCodes",
                startValue: 10001L);

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                defaultValueSql: "CONVERT(nvarchar(64), NEXT VALUE FOR ProductCodes)",
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            // The products added before this also get a code
            migrationBuilder.Sql("UPDATE Products SET Barcode = CONVERT(nvarchar(64), NEXT VALUE FOR ProductCodes) WHERE Barcode IS NULL AND IsDeleted = 0");

            migrationBuilder.AddColumn<decimal>(
                name: "WholesalePrice",
                table: "ProductPacks",
                type: "decimal(15,2)",
                precision: 15,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WholesalePrice",
                table: "ProductPacks");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true,
                oldDefaultValueSql: "CONVERT(nvarchar(64), NEXT VALUE FOR ProductCodes)");

            // After the column, because its default value uses the sequence
            migrationBuilder.DropSequence(
                name: "ProductCodes");
        }
    }
}
