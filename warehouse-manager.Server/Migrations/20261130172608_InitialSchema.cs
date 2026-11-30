using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace warehouse_manager.Server.Migrations;

/// <inheritdoc />
public partial class _20261130172608_InitialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "suppliers",
            columns: table => new
            {
                supplier_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                nip = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                contact_email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_suppliers", x => x.supplier_id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                user_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.user_id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            columns: table => new
            {
                product_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                supplier_id = table.Column<int>(type: "integer", nullable: false),
                sku = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                unit_price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                physical_stock = table.Column<int>(type: "integer", nullable: false),
                reserved_stock = table.Column<int>(type: "integer", nullable: false),
                min_stock_threshold = table.Column<int>(type: "integer", nullable: false),
                reorder_quantity = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.product_id);
                table.ForeignKey(
                    name: "FK_products_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "supplier_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "orders",
            columns: table => new
            {
                order_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                total_amount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                invoice_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orders", x => x.order_id);
                table.ForeignKey(
                    name: "FK_orders_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "order_items",
            columns: table => new
            {
                order_item_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<int>(type: "integer", nullable: false),
                product_id = table.Column<int>(type: "integer", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                unit_price = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_order_items", x => x.order_item_id);
                table.ForeignKey(
                    name: "FK_order_items_orders_order_id",
                    column: x => x.order_id,
                    principalTable: "orders",
                    principalColumn: "order_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_order_items_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "product_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stock_movements",
            columns: table => new
            {
                movement_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_id = table.Column<int>(type: "integer", nullable: false),
                user_id = table.Column<int>(type: "integer", nullable: false),
                supplier_id = table.Column<int>(type: "integer", nullable: true),
                order_id = table.Column<int>(type: "integer", nullable: true),
                type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                quantity_change = table.Column<int>(type: "integer", nullable: false),
                reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stock_movements", x => x.movement_id);
                table.ForeignKey(
                    name: "FK_stock_movements_orders_order_id",
                    column: x => x.order_id,
                    principalTable: "orders",
                    principalColumn: "order_id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_stock_movements_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "product_id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "supplier_id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_stock_movements_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "user_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stock_reservations",
            columns: table => new
            {
                reservation_id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                order_id = table.Column<int>(type: "integer", nullable: false),
                product_id = table.Column<int>(type: "integer", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stock_reservations", x => x.reservation_id);
                table.ForeignKey(
                    name: "FK_stock_reservations_orders_order_id",
                    column: x => x.order_id,
                    principalTable: "orders",
                    principalColumn: "order_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_stock_reservations_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "product_id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_order_items_order_id",
            table: "order_items",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_items_product_id",
            table: "order_items",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_user_id",
            table: "orders",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_sku",
            table: "products",
            column: "sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_products_supplier_id",
            table: "products",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_order_id",
            table: "stock_movements",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_product_id",
            table: "stock_movements",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_supplier_id",
            table: "stock_movements",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_user_id",
            table: "stock_movements",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_reservations_order_id",
            table: "stock_reservations",
            column: "order_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_reservations_product_id",
            table: "stock_reservations",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_users_email",
            table: "users",
            column: "email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "order_items");

        migrationBuilder.DropTable(
            name: "stock_movements");

        migrationBuilder.DropTable(
            name: "stock_reservations");

        migrationBuilder.DropTable(
            name: "orders");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "suppliers");
    }
}
