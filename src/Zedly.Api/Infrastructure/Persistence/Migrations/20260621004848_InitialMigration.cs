using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zedly.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "links",
                columns: table => new
                {
                    shortcode = table.Column<string>(type: "varchar(10)", nullable: false),
                    original_url = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_links", x => x.shortcode);
                });

            migrationBuilder.CreateTable(
                name: "outbox_messages",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    type = table.Column<string>(type: "varchar(255)", nullable: false),
                    payload = table.Column<string>(type: "jsonb", nullable: false),
                    occurred_on = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    processed_on = table.Column<DateTimeOffset>(type: "timestamptz", nullable: true),
                    error = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox_messages", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "link_accesses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    shortcode = table.Column<string>(type: "varchar(10)", nullable: false),
                    referrer = table.Column<string>(type: "text", nullable: true),
                    user_agent = table.Column<string>(type: "text", nullable: true),
                    ip_address = table.Column<string>(type: "varchar(45)", nullable: true),
                    device_type = table.Column<string>(type: "varchar(20)", nullable: true),
                    os = table.Column<string>(type: "varchar(50)", nullable: true),
                    browser = table.Column<string>(type: "varchar(50)", nullable: true),
                    geo_country = table.Column<string>(type: "varchar(100)", nullable: true),
                    geo_city = table.Column<string>(type: "varchar(100)", nullable: true),
                    clicked_url = table.Column<string>(type: "text", nullable: true),
                    processed_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false),
                    clicked_at = table.Column<DateTimeOffset>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_link_accesses", x => x.id);
                    table.ForeignKey(
                        name: "fk_link_accesses_links",
                        column: x => x.shortcode,
                        principalTable: "links",
                        principalColumn: "shortcode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_link_accesses_shortcode",
                table: "link_accesses",
                column: "shortcode");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_processed_on",
                table: "outbox_messages",
                column: "processed_on");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_messages_type",
                table: "outbox_messages",
                column: "type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "link_accesses");

            migrationBuilder.DropTable(
                name: "outbox_messages");

            migrationBuilder.DropTable(
                name: "links");
        }
    }
}
