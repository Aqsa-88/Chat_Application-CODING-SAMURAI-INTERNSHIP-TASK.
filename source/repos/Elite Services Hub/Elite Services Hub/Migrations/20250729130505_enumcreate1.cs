using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elite_Services_Hub.Migrations
{
    /// <inheritdoc />
    public partial class enumcreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Statuses_Status_Id",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Statuses_StatusId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Statuses_StatusId1",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_BoostAds_Statuses_StatusId",
                table: "BoostAds");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Statuses_StatusId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_Statuses_StatusId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Statuses_StatusId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Statuses_StatusId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_Statuses_StatusId1",
                table: "Services");

            migrationBuilder.DropTable(
                name: "Statuses");

            migrationBuilder.RenameColumn(
                name: "StatusId1",
                table: "Services",
                newName: "ServiceStatusId1");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Services",
                newName: "ServiceStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Services_StatusId1",
                table: "Services",
                newName: "IX_Services_ServiceStatusId1");

            migrationBuilder.RenameIndex(
                name: "IX_Services_StatusId",
                table: "Services",
                newName: "IX_Services_ServiceStatusId");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Payments",
                newName: "PaymentStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Payments_StatusId",
                table: "Payments",
                newName: "IX_Payments_PaymentStatusId");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Feedbacks",
                newName: "FeedbackStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Feedbacks_StatusId",
                table: "Feedbacks",
                newName: "IX_Feedbacks_FeedbackStatusId");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Complaints",
                newName: "ComplaintStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Complaints_StatusId",
                table: "Complaints",
                newName: "IX_Complaints_ComplaintStatusId");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "BoostAds",
                newName: "BoostAdStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_BoostAds_StatusId",
                table: "BoostAds",
                newName: "IX_BoostAds_BoostAdStatusId");

            migrationBuilder.RenameColumn(
                name: "StatusId1",
                table: "Bookings",
                newName: "BookingStatusId1");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Bookings",
                newName: "BookingStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_StatusId1",
                table: "Bookings",
                newName: "IX_Bookings_BookingStatusId1");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_StatusId",
                table: "Bookings",
                newName: "IX_Bookings_BookingStatusId");

            migrationBuilder.RenameColumn(
                name: "Status_Id",
                table: "AspNetUsers",
                newName: "ApplicationUserStatusId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_Status_Id",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_ApplicationUserStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_ApplicationUserStatus_ApplicationUserStatusId",
                table: "AspNetUsers",
                column: "ApplicationUserStatusId",
                principalTable: "ApplicationUserStatus",
                principalColumn: "ApplicationUserStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_BookingStatus_BookingStatusId",
                table: "Bookings",
                column: "BookingStatusId",
                principalTable: "BookingStatus",
                principalColumn: "BookingStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_BookingStatus_BookingStatusId1",
                table: "Bookings",
                column: "BookingStatusId1",
                principalTable: "BookingStatus",
                principalColumn: "BookingStatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_BoostAds_BoostAdStatus_BoostAdStatusId",
                table: "BoostAds",
                column: "BoostAdStatusId",
                principalTable: "BoostAdStatus",
                principalColumn: "BoostAdStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_ComplaintStatus_ComplaintStatusId",
                table: "Complaints",
                column: "ComplaintStatusId",
                principalTable: "ComplaintStatus",
                principalColumn: "ComplaintStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_FeedbackStatus_FeedbackStatusId",
                table: "Feedbacks",
                column: "FeedbackStatusId",
                principalTable: "FeedbackStatus",
                principalColumn: "FeedbackStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_PaymentStatus_PaymentStatusId",
                table: "Payments",
                column: "PaymentStatusId",
                principalTable: "PaymentStatus",
                principalColumn: "PaymentStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceStatus_ServiceStatusId",
                table: "Services",
                column: "ServiceStatusId",
                principalTable: "ServiceStatus",
                principalColumn: "ServiceStatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_ServiceStatus_ServiceStatusId1",
                table: "Services",
                column: "ServiceStatusId1",
                principalTable: "ServiceStatus",
                principalColumn: "ServiceStatusId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_ApplicationUserStatus_ApplicationUserStatusId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_BookingStatus_BookingStatusId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_BookingStatus_BookingStatusId1",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_BoostAds_BoostAdStatus_BoostAdStatusId",
                table: "BoostAds");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_ComplaintStatus_ComplaintStatusId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Feedbacks_FeedbackStatus_FeedbackStatusId",
                table: "Feedbacks");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_PaymentStatus_PaymentStatusId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceStatus_ServiceStatusId",
                table: "Services");

            migrationBuilder.DropForeignKey(
                name: "FK_Services_ServiceStatus_ServiceStatusId1",
                table: "Services");

            migrationBuilder.RenameColumn(
                name: "ServiceStatusId1",
                table: "Services",
                newName: "StatusId1");

            migrationBuilder.RenameColumn(
                name: "ServiceStatusId",
                table: "Services",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Services_ServiceStatusId1",
                table: "Services",
                newName: "IX_Services_StatusId1");

            migrationBuilder.RenameIndex(
                name: "IX_Services_ServiceStatusId",
                table: "Services",
                newName: "IX_Services_StatusId");

            migrationBuilder.RenameColumn(
                name: "PaymentStatusId",
                table: "Payments",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Payments_PaymentStatusId",
                table: "Payments",
                newName: "IX_Payments_StatusId");

            migrationBuilder.RenameColumn(
                name: "FeedbackStatusId",
                table: "Feedbacks",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Feedbacks_FeedbackStatusId",
                table: "Feedbacks",
                newName: "IX_Feedbacks_StatusId");

            migrationBuilder.RenameColumn(
                name: "ComplaintStatusId",
                table: "Complaints",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Complaints_ComplaintStatusId",
                table: "Complaints",
                newName: "IX_Complaints_StatusId");

            migrationBuilder.RenameColumn(
                name: "BoostAdStatusId",
                table: "BoostAds",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_BoostAds_BoostAdStatusId",
                table: "BoostAds",
                newName: "IX_BoostAds_StatusId");

            migrationBuilder.RenameColumn(
                name: "BookingStatusId1",
                table: "Bookings",
                newName: "StatusId1");

            migrationBuilder.RenameColumn(
                name: "BookingStatusId",
                table: "Bookings",
                newName: "StatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_BookingStatusId1",
                table: "Bookings",
                newName: "IX_Bookings_StatusId1");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_BookingStatusId",
                table: "Bookings",
                newName: "IX_Bookings_StatusId");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserStatusId",
                table: "AspNetUsers",
                newName: "Status_Id");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_ApplicationUserStatusId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_Status_Id");

            migrationBuilder.CreateTable(
                name: "Statuses",
                columns: table => new
                {
                    StatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StatusType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuses", x => x.StatusId);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Statuses_Status_Id",
                table: "AspNetUsers",
                column: "Status_Id",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Statuses_StatusId",
                table: "Bookings",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Statuses_StatusId1",
                table: "Bookings",
                column: "StatusId1",
                principalTable: "Statuses",
                principalColumn: "StatusId");

            migrationBuilder.AddForeignKey(
                name: "FK_BoostAds_Statuses_StatusId",
                table: "BoostAds",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Statuses_StatusId",
                table: "Complaints",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Feedbacks_Statuses_StatusId",
                table: "Feedbacks",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Statuses_StatusId",
                table: "Payments",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Statuses_StatusId",
                table: "Services",
                column: "StatusId",
                principalTable: "Statuses",
                principalColumn: "StatusId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Services_Statuses_StatusId1",
                table: "Services",
                column: "StatusId1",
                principalTable: "Statuses",
                principalColumn: "StatusId");
        }
    }
}
