using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CryptoApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "customer",
                columns: table => new
                {
                    id_customer = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_parent = table.Column<int>(type: "integer", nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: false, defaultValueSql: "'1'"),
                    nombre = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    apellido_paterno = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    apellido_materno = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    fecha_nacimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    phone = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    email = table.Column<string>(type: "character varying(70)", maxLength: 70, nullable: false),
                    passwd_login = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    email_validated = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "'0'"),
                    cl_pais = table.Column<int>(type: "integer", nullable: true),
                    id_estado = table.Column<int>(type: "integer", nullable: true),
                    city = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    passwd_withdrawal = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    locked_up = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    failed_login_attempts = table.Column<int>(type: "integer", nullable: true, defaultValueSql: "'0'"),
                    accept_promo_email = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "'0'"),
                    arrival = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP"),
                    docs_validated = table.Column<bool>(type: "boolean", nullable: true, defaultValueSql: "'0'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer", x => x.id_customer);
                });

            migrationBuilder.CreateTable(
                name: "customer_ben",
                columns: table => new
                {
                    id_cb = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_customer = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    nombre = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    ape_pat = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    ape_mat = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    tel = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    relacion = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    porce = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_ben", x => x.id_cb);
                });

            migrationBuilder.CreateTable(
                name: "customer_pic",
                columns: table => new
                {
                    idcustomer_pic = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_customer = table.Column<int>(type: "integer", nullable: false),
                    type = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: false),
                    picture_front = table.Column<byte[]>(type: "bytea", nullable: true),
                    picture_back = table.Column<byte[]>(type: "bytea", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_pic", x => x.idcustomer_pic);
                });

            migrationBuilder.CreateTable(
                name: "customer_qrecovery",
                columns: table => new
                {
                    id_customer_qrecovery = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    question = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_qrecovery", x => x.id_customer_qrecovery);
                });

            migrationBuilder.CreateTable(
                name: "customer_withdrawals_wallet",
                columns: table => new
                {
                    idcustomer_withdrawals_wallet = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_customer = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_withdrawals_wallet", x => x.idcustomer_withdrawals_wallet);
                });

            migrationBuilder.CreateTable(
                name: "estados",
                columns: table => new
                {
                    id_estados = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CountryCode = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: true, defaultValueSql: "''"),
                    Estado = table.Column<string>(type: "character(20)", fixedLength: true, maxLength: 20, nullable: true, defaultValueSql: "''"),
                    id_erp = table.Column<int>(type: "integer", nullable: false),
                    lupdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_estados", x => x.id_estados);
                });

            migrationBuilder.CreateTable(
                name: "paises",
                columns: table => new
                {
                    CL_PAIS = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAIS = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true, defaultValueSql: "''"),
                    CountryCode = table.Column<string>(type: "character(2)", fixedLength: true, maxLength: 2, nullable: true, defaultValueSql: "''")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paises", x => x.CL_PAIS);
                });

            migrationBuilder.CreateTable(
                name: "customer_questions",
                columns: table => new
                {
                    id_customer_questions = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    id_customer = table.Column<int>(type: "integer", nullable: false),
                    id_question = table.Column<int>(type: "integer", nullable: false),
                    response = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customer_questions", x => x.id_customer_questions);
                    table.ForeignKey(
                        name: "customer_questions_ibfk_1",
                        column: x => x.id_customer,
                        principalTable: "customer",
                        principalColumn: "id_customer");
                    table.ForeignKey(
                        name: "customer_questions_ibfk_2",
                        column: x => x.id_question,
                        principalTable: "customer_qrecovery",
                        principalColumn: "id_customer_qrecovery");
                });

            migrationBuilder.CreateIndex(
                name: "email",
                table: "customer",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "id_parent",
                table: "customer",
                column: "id_parent");

            migrationBuilder.CreateIndex(
                name: "login",
                table: "customer",
                columns: new[] { "email", "passwd_login" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "phone",
                table: "customer",
                column: "phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "promo",
                table: "customer",
                columns: new[] { "accept_promo_email", "active" });

            migrationBuilder.CreateIndex(
                name: "id_customer",
                table: "customer_ben",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_customer1",
                table: "customer_pic",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_customer2",
                table: "customer_questions",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "id_question",
                table: "customer_questions",
                column: "id_question");

            migrationBuilder.CreateIndex(
                name: "id_customer3",
                table: "customer_withdrawals_wallet",
                column: "id_customer");

            migrationBuilder.CreateIndex(
                name: "CountryCode",
                table: "estados",
                column: "CountryCode");

            migrationBuilder.CreateIndex(
                name: "PAIS",
                table: "paises",
                column: "PAIS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "customer_ben");

            migrationBuilder.DropTable(
                name: "customer_pic");

            migrationBuilder.DropTable(
                name: "customer_questions");

            migrationBuilder.DropTable(
                name: "customer_withdrawals_wallet");

            migrationBuilder.DropTable(
                name: "estados");

            migrationBuilder.DropTable(
                name: "paises");

            migrationBuilder.DropTable(
                name: "customer");

            migrationBuilder.DropTable(
                name: "customer_qrecovery");
        }
    }
}
