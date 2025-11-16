using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalApplication.Repository.Data.Migrations
{
    /// <inheritdoc />
    public partial class initial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientDepartments_Departments_DepartmentId",
                table: "PatientDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientDepartments_Patients_PatientId",
                table: "PatientDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_Treatments_Patients_PatientId",
                table: "Treatments");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "Treatments",
                newName: "PatientID");

            migrationBuilder.RenameColumn(
                name: "FollowUpRequested",
                table: "Treatments",
                newName: "FollowUpRequired");

            migrationBuilder.RenameIndex(
                name: "IX_Treatments_PatientId",
                table: "Treatments",
                newName: "IX_Treatments_PatientID");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "PatientDepartments",
                newName: "PatientID");

            migrationBuilder.RenameColumn(
                name: "DepartmentId",
                table: "PatientDepartments",
                newName: "DepartmentID");

            migrationBuilder.RenameIndex(
                name: "IX_PatientDepartments_PatientId",
                table: "PatientDepartments",
                newName: "IX_PatientDepartments_PatientID");

            migrationBuilder.RenameIndex(
                name: "IX_PatientDepartments_DepartmentId",
                table: "PatientDepartments",
                newName: "IX_PatientDepartments_DepartmentID");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateAdminstered",
                table: "Treatments",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "Patients",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "PatientDepartments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Floor",
                table: "Departments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PatientDepartments_OwnerId",
                table: "PatientDepartments",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientDepartments_AspNetUsers_OwnerId",
                table: "PatientDepartments",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientDepartments_Departments_DepartmentID",
                table: "PatientDepartments",
                column: "DepartmentID",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientDepartments_Patients_PatientID",
                table: "PatientDepartments",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Treatments_Patients_PatientID",
                table: "Treatments",
                column: "PatientID",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PatientDepartments_AspNetUsers_OwnerId",
                table: "PatientDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientDepartments_Departments_DepartmentID",
                table: "PatientDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientDepartments_Patients_PatientID",
                table: "PatientDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_Treatments_Patients_PatientID",
                table: "Treatments");

            migrationBuilder.DropIndex(
                name: "IX_PatientDepartments_OwnerId",
                table: "PatientDepartments");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "PatientDepartments");

            migrationBuilder.RenameColumn(
                name: "PatientID",
                table: "Treatments",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "FollowUpRequired",
                table: "Treatments",
                newName: "FollowUpRequested");

            migrationBuilder.RenameIndex(
                name: "IX_Treatments_PatientID",
                table: "Treatments",
                newName: "IX_Treatments_PatientId");

            migrationBuilder.RenameColumn(
                name: "PatientID",
                table: "PatientDepartments",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "DepartmentID",
                table: "PatientDepartments",
                newName: "DepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientDepartments_PatientID",
                table: "PatientDepartments",
                newName: "IX_PatientDepartments_PatientId");

            migrationBuilder.RenameIndex(
                name: "IX_PatientDepartments_DepartmentID",
                table: "PatientDepartments",
                newName: "IX_PatientDepartments_DepartmentId");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateAdminstered",
                table: "Treatments",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Departments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Floor",
                table: "Departments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientDepartments_Departments_DepartmentId",
                table: "PatientDepartments",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientDepartments_Patients_PatientId",
                table: "PatientDepartments",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Treatments_Patients_PatientId",
                table: "Treatments",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
