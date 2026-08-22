using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Perdios.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFinanceTracker : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "finance_categories",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_finance_categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "recurring_transaction_templates",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FinanceCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    BankAccountId = table.Column<long>(type: "bigint", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Frequency = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    NextDueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recurring_transaction_templates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recurring_transaction_templates_bank_accounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalTable: "bank_accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_recurring_transaction_templates_finance_categories_FinanceC~",
                        column: x => x.FinanceCategoryId,
                        principalTable: "finance_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "finance_transactions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FinanceCategoryId = table.Column<long>(type: "bigint", nullable: false),
                    BankAccountId = table.Column<long>(type: "bigint", nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RecurringTemplateId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_finance_transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_finance_transactions_bank_accounts_BankAccountId",
                        column: x => x.BankAccountId,
                        principalTable: "bank_accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_finance_transactions_finance_categories_FinanceCategoryId",
                        column: x => x.FinanceCategoryId,
                        principalTable: "finance_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_finance_transactions_recurring_transaction_templates_Recurr~",
                        column: x => x.RecurringTemplateId,
                        principalTable: "recurring_transaction_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_finance_categories_UserId",
                table: "finance_categories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_finance_transactions_BankAccountId",
                table: "finance_transactions",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_finance_transactions_Date",
                table: "finance_transactions",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_finance_transactions_FinanceCategoryId",
                table: "finance_transactions",
                column: "FinanceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_finance_transactions_RecurringTemplateId",
                table: "finance_transactions",
                column: "RecurringTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_finance_transactions_UserId",
                table: "finance_transactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_recurring_transaction_templates_BankAccountId",
                table: "recurring_transaction_templates",
                column: "BankAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_recurring_transaction_templates_FinanceCategoryId",
                table: "recurring_transaction_templates",
                column: "FinanceCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_recurring_transaction_templates_IsActive",
                table: "recurring_transaction_templates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_recurring_transaction_templates_NextDueDate",
                table: "recurring_transaction_templates",
                column: "NextDueDate");

            migrationBuilder.CreateIndex(
                name: "IX_recurring_transaction_templates_UserId",
                table: "recurring_transaction_templates",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "finance_transactions");

            migrationBuilder.DropTable(
                name: "recurring_transaction_templates");

            migrationBuilder.DropTable(
                name: "finance_categories");
        }
    }
}
