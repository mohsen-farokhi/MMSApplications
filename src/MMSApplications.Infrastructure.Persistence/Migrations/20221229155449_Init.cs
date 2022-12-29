using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MMSApplications.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Value = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Value);
                });

            migrationBuilder.CreateTable(
                name: "ContractStates",
                columns: table => new
                {
                    Value = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractStates", x => x.Value);
                });

            migrationBuilder.CreateTable(
                name: "OutboxIntegrationEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxIntegrationEvents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    State = table.Column<int>(type: "int", nullable: false),
                    Iban = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    BankId = table.Column<int>(type: "int", nullable: false),
                    ContractNo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracts_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "Value",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Merchants",
                columns: table => new
                {
                    ContractId = table.Column<long>(type: "bigint", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "date", nullable: true),
                    CorporationName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CorporationNationalId = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    EnFatherName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    EnFirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    EnLastName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NationalCode = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "date", nullable: true),
                    RegistrationLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RegistrationNumber = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Merchants", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_Merchants_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Shop",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EnName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    OwnerName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OwnerLastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReceiptName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Supporter = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BusinessLicense = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    BusinessTypeId = table.Column<short>(type: "smallint", nullable: false),
                    SubBusinessTypeId = table.Column<short>(type: "smallint", nullable: false),
                    ProjectTypeId = table.Column<short>(type: "smallint", nullable: false),
                    PropertyTypeId = table.Column<int>(type: "int", nullable: true),
                    SuggestedPSPTypeId = table.Column<int>(type: "int", nullable: true),
                    GroupId = table.Column<short>(type: "smallint", nullable: false),
                    NationalCode = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    PostalCode = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber1 = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    PhoneNumber2 = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    ContractId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shop", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shop_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Banks",
                columns: new[] { "Value", "Name" },
                values: new object[,]
                {
                    { 12, "Mellat" },
                    { 17, "Meli" },
                    { 54, "Parsian" },
                    { 56, "Saman" },
                    { 62, "Ayandeh" }
                });

            migrationBuilder.InsertData(
                table: "ContractStates",
                columns: new[] { "Value", "Name" },
                values: new object[,]
                {
                    { 1, "Draft" },
                    { 2, "NeedToBeCorrected" },
                    { 3, "InitialConfirmation" },
                    { 4, "WaitingForTheDefinition" },
                    { 5, "Defined" },
                    { 6, "SerialAssignment" },
                    { 7, "Installed" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_BankId",
                table: "Contracts",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_Shop_ContractId",
                table: "Shop",
                column: "ContractId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContractStates");

            migrationBuilder.DropTable(
                name: "Merchants");

            migrationBuilder.DropTable(
                name: "OutboxIntegrationEvents");

            migrationBuilder.DropTable(
                name: "Shop");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "Banks");
        }
    }
}
