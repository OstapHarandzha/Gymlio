using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GymlioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddedMembershipId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupTrainingUser_GroupTrainings_GroupTrainingsGroupTrainin~",
                table: "GroupTrainingUser");

            migrationBuilder.DropForeignKey(
                name: "FK_MembershipUser_Memberships_MembershipsMembershipName",
                table: "MembershipUser");

            migrationBuilder.DropTable(
                name: "AmentyMembership");

            migrationBuilder.DropTable(
                name: "Amenties");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MembershipUser",
                table: "MembershipUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "MembershipsMembershipName",
                table: "MembershipUser");

            migrationBuilder.RenameColumn(
                name: "TrainerId",
                table: "Trainers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "PersonalTrainingId",
                table: "PersonalTrainings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "PaymentId",
                table: "Payments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "GroupTrainingsGroupTrainingId",
                table: "GroupTrainingUser",
                newName: "GroupTrainingsId");

            migrationBuilder.RenameColumn(
                name: "GroupTrainingId",
                table: "GroupTrainings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "EquipmentId",
                table: "Equipment",
                newName: "Id");

            migrationBuilder.AddColumn<int>(
                name: "MembershipsId",
                table: "MembershipUser",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "Memberships",
                type: "integer",
                nullable: false,
                defaultValue: 0)
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AlterColumn<string>(
                name: "GroupTrainingName",
                table: "GroupTrainings",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Equipment",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MembershipUser",
                table: "MembershipUser",
                columns: new[] { "MembershipsId", "UsersId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Amenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AmenityMembership",
                columns: table => new
                {
                    AmenitiesId = table.Column<int>(type: "integer", nullable: false),
                    MembershipsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AmenityMembership", x => new { x.AmenitiesId, x.MembershipsId });
                    table.ForeignKey(
                        name: "FK_AmenityMembership_Amenities_AmenitiesId",
                        column: x => x.AmenitiesId,
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AmenityMembership_Memberships_MembershipsId",
                        column: x => x.MembershipsId,
                        principalTable: "Memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AmenityMembership_MembershipsId",
                table: "AmenityMembership",
                column: "MembershipsId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupTrainingUser_GroupTrainings_GroupTrainingsId",
                table: "GroupTrainingUser",
                column: "GroupTrainingsId",
                principalTable: "GroupTrainings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MembershipUser_Memberships_MembershipsId",
                table: "MembershipUser",
                column: "MembershipsId",
                principalTable: "Memberships",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupTrainingUser_GroupTrainings_GroupTrainingsId",
                table: "GroupTrainingUser");

            migrationBuilder.DropForeignKey(
                name: "FK_MembershipUser_Memberships_MembershipsId",
                table: "MembershipUser");

            migrationBuilder.DropTable(
                name: "AmenityMembership");

            migrationBuilder.DropTable(
                name: "Amenities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MembershipUser",
                table: "MembershipUser");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships");

            migrationBuilder.DropColumn(
                name: "MembershipsId",
                table: "MembershipUser");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "Memberships");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Trainers",
                newName: "TrainerId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "PersonalTrainings",
                newName: "PersonalTrainingId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Payments",
                newName: "PaymentId");

            migrationBuilder.RenameColumn(
                name: "GroupTrainingsId",
                table: "GroupTrainingUser",
                newName: "GroupTrainingsGroupTrainingId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "GroupTrainings",
                newName: "GroupTrainingId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Equipment",
                newName: "EquipmentId");

            migrationBuilder.AddColumn<string>(
                name: "MembershipsMembershipName",
                table: "MembershipUser",
                type: "character varying(255)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "GroupTrainingName",
                table: "GroupTrainings",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Equipment",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MembershipUser",
                table: "MembershipUser",
                columns: new[] { "MembershipsMembershipName", "UsersId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Memberships",
                table: "Memberships",
                column: "MembershipName");

            migrationBuilder.CreateTable(
                name: "Amenties",
                columns: table => new
                {
                    AmentyId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenties", x => x.AmentyId);
                });

            migrationBuilder.CreateTable(
                name: "AmentyMembership",
                columns: table => new
                {
                    AmentiesAmentyId = table.Column<int>(type: "integer", nullable: false),
                    MembershipsMembershipName = table.Column<string>(type: "character varying(255)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AmentyMembership", x => new { x.AmentiesAmentyId, x.MembershipsMembershipName });
                    table.ForeignKey(
                        name: "FK_AmentyMembership_Amenties_AmentiesAmentyId",
                        column: x => x.AmentiesAmentyId,
                        principalTable: "Amenties",
                        principalColumn: "AmentyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AmentyMembership_Memberships_MembershipsMembershipName",
                        column: x => x.MembershipsMembershipName,
                        principalTable: "Memberships",
                        principalColumn: "MembershipName",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AmentyMembership_MembershipsMembershipName",
                table: "AmentyMembership",
                column: "MembershipsMembershipName");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupTrainingUser_GroupTrainings_GroupTrainingsGroupTrainin~",
                table: "GroupTrainingUser",
                column: "GroupTrainingsGroupTrainingId",
                principalTable: "GroupTrainings",
                principalColumn: "GroupTrainingId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MembershipUser_Memberships_MembershipsMembershipName",
                table: "MembershipUser",
                column: "MembershipsMembershipName",
                principalTable: "Memberships",
                principalColumn: "MembershipName",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
