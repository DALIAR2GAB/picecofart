using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace picecofart.Migrations
{
    /// <inheritdoc />
    public partial class piece : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    customerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    customername = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    customeremail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.customerId);
                });

            migrationBuilder.CreateTable(
                name: "artpieces",
                columns: table => new
                {
                    artpieceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    artpiecetitle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    artpiecedescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    artpieceprice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    customerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_artpieces", x => x.artpieceId);
                    table.ForeignKey(
                        name: "FK_artpieces_customers_customerId",
                        column: x => x.customerId,
                        principalTable: "customers",
                        principalColumn: "customerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "loyaltyCards",
                columns: table => new
                {
                    LoyaltyCardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoyaltyCardcardNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    LoyaltyCardbalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    customerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_loyaltyCards", x => x.LoyaltyCardId);
                    table.ForeignKey(
                        name: "FK_loyaltyCards_customers_customerId",
                        column: x => x.customerId,
                        principalTable: "customers",
                        principalColumn: "customerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categoryartpiece",
                columns: table => new
                {
                    artpiecesartpieceId = table.Column<int>(type: "int", nullable: false),
                    categoriesCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categoryartpiece", x => new { x.artpiecesartpieceId, x.categoriesCategoryId });
                    table.ForeignKey(
                        name: "FK_Categoryartpiece_artpieces_artpiecesartpieceId",
                        column: x => x.artpiecesartpieceId,
                        principalTable: "artpieces",
                        principalColumn: "artpieceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Categoryartpiece_categories_categoriesCategoryId",
                        column: x => x.categoriesCategoryId,
                        principalTable: "categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_artpieces_customerId",
                table: "artpieces",
                column: "customerId");

            migrationBuilder.CreateIndex(
                name: "IX_Categoryartpiece_categoriesCategoryId",
                table: "Categoryartpiece",
                column: "categoriesCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_loyaltyCards_customerId",
                table: "loyaltyCards",
                column: "customerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categoryartpiece");

            migrationBuilder.DropTable(
                name: "loyaltyCards");

            migrationBuilder.DropTable(
                name: "artpieces");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "customers");
        }
    }
}
