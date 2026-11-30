using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetClinic.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "breeds",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    species = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_breeds", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "owners",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_owners", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "specializations",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    species = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specializations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pets",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    breed_id = table.Column<int>(type: "integer", nullable: false),
                    owner_id = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                    weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pets", x => x.id);
                    table.CheckConstraint("ck_pets_weight_positive", "weight > 0");
                    table.ForeignKey(
                        name: "fk_pets_breeds_breed_id",
                        column: x => x.breed_id,
                        principalTable: "breeds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pets_owners_owner_id",
                        column: x => x.owner_id,
                        principalTable: "owners",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "veterinarians",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    specialization_id = table.Column<int>(type: "integer", nullable: false),
                    passport_number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    birth_year = table.Column<int>(type: "integer", nullable: false),
                    experience_years = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_veterinarians", x => x.id);
                    table.ForeignKey(
                        name: "fk_veterinarians_specializations_specialization_id",
                        column: x => x.specialization_id,
                        principalTable: "specializations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "appointments",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pet_id = table.Column<int>(type: "integer", nullable: false),
                    veterinarian_id = table.Column<int>(type: "integer", nullable: false),
                    visit_date_time = table.Column<DateTime>(type: "timestamp", nullable: false),
                    room_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    is_follow_up = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_appointments", x => x.id);
                    table.ForeignKey(
                        name: "fk_appointments_pets_pet_id",
                        column: x => x.pet_id,
                        principalTable: "pets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_appointments_veterinarians_veterinarian_id",
                        column: x => x.veterinarian_id,
                        principalTable: "veterinarians",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "breeds",
                columns: new[] { "id", "name", "species" },
                values: new object[,]
                {
                    { 1, "Мейн-кун", "Cat" },
                    { 2, "Британская короткошёрстная", "Cat" },
                    { 3, "Сиамская", "Cat" },
                    { 4, "Немецкая овчарка", "Dog" },
                    { 5, "Лабрадор-ретривер", "Dog" },
                    { 6, "Вельш-корги", "Dog" },
                    { 7, "Джунгарский хомяк", "Rodent" },
                    { 8, "Морская свинка", "Rodent" },
                    { 9, "Карликовый кролик", "Rabbit" },
                    { 10, "Волнистый попугай", "Bird" },
                    { 11, "Корелла", "Bird" },
                    { 12, "Красноухая черепаха", "Reptile" },
                    { 13, "Бородатая агама", "Reptile" },
                    { 14, "Хорёк домашний", "Ferret" }
                });

            migrationBuilder.InsertData(
                table: "owners",
                columns: new[] { "id", "address", "full_name", "phone_number" },
                values: new object[,]
                {
                    { 1, "ул. Ленина, 12, кв. 4", "Никитина Анна Сергеевна", "+7 900 111-22-01" },
                    { 2, "ул. Садовая, 5, кв. 18", "Абрамов Игорь Петрович", "+7 900 111-22-02" },
                    { 3, "пр. Мира, 44, кв. 71", "Волков Денис Олегович", "+7 900 111-22-03" },
                    { 4, "ул. Полевая, 8, кв. 2", "Гурьева Марина Львовна", "+7 900 111-22-04" },
                    { 5, "ул. Речная, 23, кв. 56", "Дементьев Павел Игоревич", "+7 900 111-22-05" },
                    { 6, "ул. Зелёная, 3, кв. 9", "Ермакова Ольга Дмитриевна", "+7 900 111-22-06" },
                    { 7, "пр. Победы, 17, кв. 30", "Жукова Татьяна Романовна", "+7 900 111-22-07" },
                    { 8, null, "Зайцев Кирилл Андреевич", "+7 900 111-22-08" },
                    { 9, "ул. Лесная, 61, кв. 12", "Иванцов Роман Сергеевич", "+7 900 111-22-09" },
                    { 10, "ул. Северная, 2, кв. 88", "Ковалёв Артём Юрьевич", "+7 900 111-22-10" },
                    { 11, "ул. Южная, 19, кв. 43", "Лапшина Елена Викторовна", "+7 900 111-22-11" },
                    { 12, null, "Мельникова Дарья Олеговна", "+7 900 111-22-12" }
                });

            migrationBuilder.InsertData(
                table: "specializations",
                columns: new[] { "id", "name", "species" },
                values: new object[,]
                {
                    { 1, "Терапевт", "Cat" },
                    { 2, "Хирург", "Cat" },
                    { 3, "Терапевт", "Dog" },
                    { 4, "Хирург", "Dog" },
                    { 5, "Стоматолог", "Dog" },
                    { 6, "Дерматолог", "Cat" },
                    { 7, "Родентолог", "Rodent" },
                    { 8, "Ортопед", "Rabbit" },
                    { 9, "Орнитолог", "Bird" },
                    { 10, "Герпетолог", "Reptile" },
                    { 11, "Кардиолог", "Cat" },
                    { 12, "Офтальмолог", "Dog" },
                    { 13, "Специалист по экзотическим животным", "Ferret" }
                });

            migrationBuilder.InsertData(
                table: "pets",
                columns: new[] { "id", "birth_date", "breed_id", "name", "owner_id", "weight" },
                values: new object[,]
                {
                    { 1, new DateOnly(2019, 4, 12), 1, "Мурзик", 1, 7.4000000000000004 },
                    { 2, new DateOnly(2021, 6, 30), 3, "Ася", 1, 3.7999999999999998 },
                    { 3, new DateOnly(2018, 9, 5), 4, "Граф", 2, 34.5 },
                    { 4, new DateOnly(2020, 2, 17), 5, "Белла", 2, 28.899999999999999 },
                    { 5, new DateOnly(2022, 11, 23), 6, "Тимон", 3, 12.1 },
                    { 6, new DateOnly(2017, 1, 19), 2, "Пушок", 4, 5.5999999999999996 },
                    { 7, new DateOnly(2024, 3, 8), 7, "Соня", 5, 0.050000000000000003 },
                    { 8, new DateOnly(2023, 7, 14), 8, "Кроха", 5, 0.90000000000000002 },
                    { 9, new DateOnly(2022, 5, 2), 9, "Ушастик", 6, 1.7 },
                    { 10, new DateOnly(2023, 10, 11), 10, "Кеша", 7, 0.040000000000000001 },
                    { 11, new DateOnly(2021, 12, 1), 11, "Лора", 7, 0.089999999999999997 },
                    { 12, new DateOnly(2015, 8, 21), 12, "Тортилла", 8, 1.2 },
                    { 13, new DateOnly(2022, 2, 28), 14, "Фред", 9, 1.1000000000000001 },
                    { 14, new DateOnly(2020, 6, 15), 13, "Зевс", 10, 0.45000000000000001 },
                    { 15, new DateOnly(2019, 3, 30), 4, "Найда", 11, 31.199999999999999 },
                    { 16, new DateOnly(2023, 1, 9), 1, "Симба", 12, 6.2999999999999998 }
                });

            migrationBuilder.InsertData(
                table: "veterinarians",
                columns: new[] { "id", "birth_year", "experience_years", "full_name", "passport_number", "specialization_id" },
                values: new object[,]
                {
                    { 1, 1985, 15, "Смирнов Алексей Иванович", "4512 345678", 1 },
                    { 2, 1990, 10, "Егорова Мария Павловна", "4513 221100", 2 },
                    { 3, 1978, 22, "Панин Сергей Викторович", "4514 778899", 4 },
                    { 4, 1992, 8, "Ларина Ольга Николаевна", "4515 553311", 3 },
                    { 5, 1995, 5, "Кузнецов Дмитрий Артёмович", "4516 909090", 5 },
                    { 6, 1988, 12, "Белкина Ирина Вадимовна", "4517 161616", 6 },
                    { 7, 1975, 25, "Родин Виктор Семёнович", "4518 242424", 7 },
                    { 8, 1993, 7, "Сафина Алина Рустамовна", "4519 313131", 8 },
                    { 9, 1987, 13, "Тихонов Егор Максимович", "4520 424242", 9 },
                    { 10, 1982, 17, "Успенская Вера Львовна", "4521 505050", 10 },
                    { 11, 1991, 9, "Фомин Илья Олегович", "4522 616161", 11 },
                    { 12, 1996, 4, "Хабиров Ренат Маратович", "4523 727272", 12 },
                    { 13, 1989, 11, "Царёв Никита Борисович", "4524 838383", 13 }
                });

            migrationBuilder.InsertData(
                table: "appointments",
                columns: new[] { "id", "is_follow_up", "pet_id", "room_number", "veterinarian_id", "visit_date_time" },
                values: new object[,]
                {
                    { 1, false, 1, "101", 1, new DateTime(2026, 7, 6, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 2, false, 3, "102", 4, new DateTime(2026, 7, 6, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, false, 7, "201", 7, new DateTime(2026, 7, 10, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, true, 1, "101", 1, new DateTime(2026, 7, 20, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, false, 12, "202", 10, new DateTime(2026, 7, 22, 16, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 6, false, 2, "103", 6, new DateTime(2026, 8, 3, 12, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, false, 4, "201", 3, new DateTime(2026, 8, 5, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, true, 4, "201", 3, new DateTime(2026, 8, 19, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, false, 9, "202", 8, new DateTime(2026, 8, 11, 15, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, false, 10, "103", 9, new DateTime(2026, 8, 14, 10, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 11, false, 6, "101", 11, new DateTime(2026, 8, 25, 13, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, false, 15, "102", 12, new DateTime(2026, 8, 27, 11, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 13, false, 1, "101", 2, new DateTime(2026, 9, 2, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, false, 5, "102", 5, new DateTime(2026, 9, 3, 10, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 15, false, 16, "101", 1, new DateTime(2026, 9, 4, 11, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 16, false, 8, "201", 7, new DateTime(2026, 9, 7, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 17, false, 13, "202", 13, new DateTime(2026, 9, 8, 16, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, true, 2, "103", 6, new DateTime(2026, 9, 9, 12, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 19, false, 3, "201", 3, new DateTime(2026, 9, 10, 9, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 20, true, 15, "201", 3, new DateTime(2026, 9, 11, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, false, 14, "202", 10, new DateTime(2026, 9, 14, 15, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 22, false, 11, "103", 9, new DateTime(2026, 9, 15, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, true, 16, "101", 1, new DateTime(2026, 9, 17, 9, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 24, true, 6, "101", 11, new DateTime(2026, 9, 18, 13, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 25, true, 9, "202", 8, new DateTime(2026, 9, 21, 15, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, true, 5, "102", 5, new DateTime(2026, 9, 24, 10, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 27, false, 12, "202", 10, new DateTime(2026, 9, 28, 16, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 28, true, 1, "101", 1, new DateTime(2026, 9, 29, 9, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 29, true, 4, "201", 3, new DateTime(2026, 10, 1, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, false, 10, "103", 9, new DateTime(2026, 10, 2, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, false, 7, "101", 7, new DateTime(2026, 10, 5, 14, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_pet_id",
                table: "appointments",
                column: "pet_id");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_room_number_visit_date_time",
                table: "appointments",
                columns: new[] { "room_number", "visit_date_time" });

            migrationBuilder.CreateIndex(
                name: "ix_appointments_veterinarian_id",
                table: "appointments",
                column: "veterinarian_id");

            migrationBuilder.CreateIndex(
                name: "ux_breeds_name_species",
                table: "breeds",
                columns: new[] { "name", "species" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_owners_full_name",
                table: "owners",
                column: "full_name");

            migrationBuilder.CreateIndex(
                name: "ix_pets_breed_id",
                table: "pets",
                column: "breed_id");

            migrationBuilder.CreateIndex(
                name: "ix_pets_owner_id",
                table: "pets",
                column: "owner_id");

            migrationBuilder.CreateIndex(
                name: "ux_specializations_name_species",
                table: "specializations",
                columns: new[] { "name", "species" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_veterinarians_full_name",
                table: "veterinarians",
                column: "full_name");

            migrationBuilder.CreateIndex(
                name: "ix_veterinarians_specialization_id",
                table: "veterinarians",
                column: "specialization_id");

            migrationBuilder.CreateIndex(
                name: "ux_veterinarians_passport_number",
                table: "veterinarians",
                column: "passport_number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "appointments");

            migrationBuilder.DropTable(
                name: "pets");

            migrationBuilder.DropTable(
                name: "veterinarians");

            migrationBuilder.DropTable(
                name: "breeds");

            migrationBuilder.DropTable(
                name: "owners");

            migrationBuilder.DropTable(
                name: "specializations");
        }
    }
}
