using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Elite_Services_Hub.Model;
using Elite_Services_Hub.Model.Custom;
using Xamarin.Forms;
using System.ComponentModel.DataAnnotations.Schema;

namespace Elite_Services_Hub.Model
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<BoostAd> BoostAds { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Message> Messages { get; set; }
       
        public DbSet<NotificationType> NotificationTypes { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        public DbSet<Payment> Payments { get; set; }
        public DbSet<PricingUnit> PricingUnits { get; set; }
        public DbSet<Role> Roles { get; set; }
      
        public DbSet<AdType> AdTypes { get; set; }
        public DbSet<Methodtype> Methodtypes { get; set; }
        public DbSet<AdminActionLog> AdminActionLogs { get; set; }
        public DbSet<UserStatus> UserStatus { get; set; }
        public DbSet<ApplicationUserStatus> ApplicationUserStatus { get; set; }
        public DbSet<ApplicationUserType> ApplicationUserTypeEnum { get; set; }
        public DbSet<FeedbackStatus> FeedbackStatuses { get; set; }
        public DbSet<ComplaintStatus> ComplaintStatuses { get; set; }
        public DbSet<BookingStatus> BookingStatuses { get; set; }
        public DbSet<PaymentStatus> PaymentStatuses { get; set; }
        public DbSet<BoostAdStatus> BoostAdStatuses { get; set; }
        public DbSet<ServiceStatus> ServicesStatus { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Ignore<Xamarin.Forms.Element>();
            modelBuilder.Ignore<Xamarin.Forms.Brush>();
            modelBuilder.Ignore<Xamarin.Forms.Style>();
            modelBuilder.Ignore<Xamarin.Forms.Behavior>();
            modelBuilder.Ignore<Xamarin.Forms.BindableProperty>();
            modelBuilder.Ignore<Xamarin.Forms.ColumnDefinition>();
            modelBuilder.Ignore<Xamarin.Forms.RowDefinition>();
            modelBuilder.Ignore<Xamarin.Forms.Grid>();
            //modelBuilder.Ignore<Xamarin.Forms.Color>(); // NEW!

            // modelBuilder.Entity<PricingUnit>().HasNoKey();
            //  modelBuilder.Entity<Methodtype>().HasNoKey();
            //  modelBuilder.Entity<AdType>().HasNoKey();
            // modelBuilder.Entity<NotificationType>().HasNoKey();
            //  modelBuilder.Entity<Role>().HasNoKey();
            // modelBuilder.Entity<Status>().HasNoKey();
            // Service
            // Category -> Admin (ApplicationUser)
            modelBuilder.Entity<ServiceStatus>(entity =>
            {
                entity.ToTable("ServiceStatus");
                entity.HasKey(e => e.ServiceStatusId);
                entity.Property(e => e.ServiceStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<PaymentStatus>(entity =>
            {
                entity.ToTable("PaymentStatus");
                entity.HasKey(e => e.PaymentStatusId);
                entity.Property(e => e.PaymentStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<FeedbackStatus>(entity =>
            {
                entity.ToTable("FeedbackStatus");
                entity.HasKey(e => e.FeedbackStatusId);
                entity.Property(e => e.FeedbackStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<ComplaintStatus>(entity =>
            {
                entity.ToTable("ComplaintStatus");
                entity.HasKey(e => e.ComplaintStatusId);
                entity.Property(e => e.ComplaintStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<BoostAdStatus>(entity =>
            {
                entity.ToTable("BoostAdStatus");
                entity.HasKey(e => e.BoostAdStatusId);
                entity.Property(e => e.BoostAdStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<BookingStatus>(entity =>
            {
                entity.ToTable("BookingStatus");
                entity.HasKey(e => e.BookingStatusId);
                entity.Property(e => e.BookingStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });
            modelBuilder.Entity<ApplicationUserType>(entity =>
            {
                entity.ToTable("ApplicationUserType");
                entity.HasKey(e => e.ApplicationUserTypeId);
                entity.Property(e => e.ApplicationUserTypeId).ValueGeneratedNever();
                entity.Property(e => e.Type).HasMaxLength(100);
            });
            modelBuilder.Entity<ApplicationUserStatus>(entity =>
            {
                entity.ToTable("ApplicationUserStatus");
                entity.HasKey(e => e.ApplicationUserStatusId);
                entity.Property(e => e.ApplicationUserStatusId).ValueGeneratedNever();
                entity.Property(e => e.Name).HasMaxLength(100);
            });





            modelBuilder.Entity<Category>()
                .HasOne(c => c.Admin_Id)
                .WithMany()
                .HasForeignKey(c => c.AdminId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascading delete

            // Service -> Category
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Category)
                .WithMany(c => c.Services)
                .HasForeignKey(s => s.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascading delete

            // Service -> Provider
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Provider)
                .WithMany()
                .HasForeignKey(s => s.ProviderId)
                .OnDelete(DeleteBehavior.Cascade); // Keep one Cascade if needed

            // Service -> Unit
            modelBuilder.Entity<Service>()
                .HasOne(s => s.PricingUnit)
                .WithMany()
                .HasForeignKey(s => s.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // Service -> ServiceStatusId
            modelBuilder.Entity<Service>()
                .HasOne(s => s.Servicestatus)
                .WithMany()
                .HasForeignKey(s => s.ServiceStatusId)
                .OnDelete(DeleteBehavior.Restrict);


            // BoostAd
            modelBuilder.Entity<BoostAd>(entity =>
            {
                entity.HasKey(e => e.AdId);

                entity.HasOne(e => e.Provider)
                      .WithMany(p => p.BoostAd)
                      .HasForeignKey(e => e.ProviderId)
                      .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascade

                entity.HasOne(e => e.Service)
                      .WithMany(s => s.BoostAds)
                      .HasForeignKey(e => e.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascade

                entity.HasOne(e => e.BoostAdStatus)
                      .WithMany(s => s.BoostAds)
                      .HasForeignKey(e => e.BoostAdStatusId)
                      .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascade

                entity.HasOne(e => e.AdType)
                      .WithMany(a => a.BoostAd)
                      .HasForeignKey(e => e.AdTypeId)
                      .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascade
            });



            // Booking

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingStatus)
                .WithMany()
                .HasForeignKey(b => b.BookingStatusId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany()
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Provider)
                .WithMany()
                .HasForeignKey(b => b.ProviderId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany()
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Restrict); // Or keep Cascade here if needed



            //Feedback
            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.HasOne(e => e.Customer)
                      .WithMany(u => u.Feedbacks)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Provider)
                      .WithMany()
                      .HasForeignKey(e => e.ProviderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Service)
                      .WithMany(s => s.Feedbacks)
                      .HasForeignKey(e => e.ServiceId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Booking)
                      .WithMany(b => b.Feedbacks)
                      .HasForeignKey(e => e.BookingId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.FeedbackStatus)
                      .WithMany(s => s.Feedbacks)
                      .HasForeignKey(e => e.FeedbackStatusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Complaint
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.HasOne(e => e.Customer)
                      .WithMany(u => u.Complaints)
                      .HasForeignKey(e => e.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Provider)
                      .WithMany()
                      .HasForeignKey(e => e.ProviderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Booking)
                      .WithMany(b => b.Complaints)
                      .HasForeignKey(e => e.BookingId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ComplaintStatus)
                      .WithMany(s => s.Complaints)
                      .HasForeignKey(e => e.ComplaintStatusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(e => e.Booking)
                      .WithMany(b => b.Payments)
                      .HasForeignKey(e => e.BookingId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MethodType)
                      .WithMany(m => m.Payments)
                      .HasForeignKey(e => e.MethodTypeId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PaymentStatus)
                      .WithMany(s => s.Payments)
                      .HasForeignKey(e => e.PaymentStatusId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Adtype)
                      .WithMany(a => a.Payments)
                      .HasForeignKey(e => e.AdTypeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Notification
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasOne(e => e.ApplicationUser)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.NotificationType)
                      .WithMany(n => n.Notifications)
                      .HasForeignKey(e => e.NotificationTypeId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Message
            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasOne(e => e.Sender)
                      .WithMany()
                      .HasForeignKey(e => e.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Reciver)
                      .WithMany()
                      .HasForeignKey(e => e.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Booking)
                      .WithMany()
                      .HasForeignKey(e => e.BookingId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(e => e.Admin_Id)
                      .WithMany(u => u.Catagories)
                      .HasForeignKey(e => e.AdminId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ApplicationUser
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
               /* entity.HasOne(e => e.Role)
                      .WithMany(r => r.Applictionuser)
                      .HasForeignKey(e => e.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);*/

                entity.HasOne(e => e.ApplicationUserStatus)
                      .WithMany(s => s.ApplicationUsers)
                      .HasForeignKey(e => e.ApplicationUserStatusId)
                      .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<ApplicationUser>()
                    .HasOne(e => e.ApplicationUserType)
                    .WithMany(i => i.ApplicationUsers)
                    .HasForeignKey(e => e.ApplicationUserTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

            });

            // AdminActionLog
            modelBuilder.Entity<AdminActionLog>(entity =>
            {
                entity.HasKey(e => e.LogId);

                entity.HasOne(log => log.Admin)
                      .WithMany()
                      .HasForeignKey(log => log.AdminId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_AdminActionLog_Admin");

                entity.HasOne(log => log.TargetUser)
                      .WithMany()
                      .HasForeignKey(log => log.TargetId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_AdminActionLog_TargetUser");
            });
            // Service
            /* modelBuilder.Entity<Service>(entity =>
             {
                 entity.HasOne(e => e.Category)
                       .WithMany(c => c.Services)
                       .HasForeignKey(e => e.CategoryId);

                 entity.HasOne(e => e.Provider)
                       .WithMany(u => u.Services)
                       .HasForeignKey(e => e.ProviderId);

                 entity.HasOne(e => e.PricingUnit)
                       .WithMany(u => u.Services)
                       .HasForeignKey(e => e.UnitId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.Services)
                       .HasForeignKey(e => e.StatusId);
             });

             // BoostAd
             modelBuilder.Entity<BoostAd>(entity =>
             {
                 entity.HasOne(e => e.Provider)
                       .WithMany(p => p.BoostAd)
                       .HasForeignKey(e => e.ProviderId);

                 entity.HasOne(e => e.Service)
                       .WithMany(s => s.BoostAds)
                       .HasForeignKey(e => e.ServiceId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.BoostAds)
                       .HasForeignKey(e => e.StatusId);

                 entity.HasOne(e => e.AdType)
                       .WithMany(a => a.BoostAd)
                       .HasForeignKey(e => e.AdTypeId);
             });

             // Booking
             modelBuilder.Entity<Booking>(entity =>
             {
                 entity.HasOne(e => e.Customer)
                       .WithMany(u => u.Bookings)
                       .HasForeignKey(e => e.CustomerId);

                 entity.HasOne(e => e.Provider)
                       .WithMany()
                       .HasForeignKey(e => e.ProviderId);

                 entity.HasOne(e => e.Service)
                       .WithMany(s => s.Bookings)
                       .HasForeignKey(e => e.ServiceId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.Bookings)
                       .HasForeignKey(e => e.StatusId);
             });

             // Feedback
             modelBuilder.Entity<Feedback>(entity =>
             {
                 entity.HasOne(e => e.Customer)
                       .WithMany(u => u.Feedbacks)
                       .HasForeignKey(e => e.CustomerId);

                 entity.HasOne(e => e.Provider)
                       .WithMany()
                       .HasForeignKey(e => e.ProviderId);

                 entity.HasOne(e => e.Service)
                       .WithMany(s => s.Feedbacks)
                       .HasForeignKey(e => e.ServiceId);

                 entity.HasOne(e => e.Booking)
                       .WithMany(b => b.Feedbacks)
                       .HasForeignKey(e => e.BookingId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.Feedbacks)
                       .HasForeignKey(e => e.StatusId);
             });

             // Complaint
             modelBuilder.Entity<Complaint>(entity =>
             {
                 entity.HasOne(e => e.Customer)
                       .WithMany(u => u.Complaints)
                       .HasForeignKey(e => e.CustomerId);

                 entity.HasOne(e => e.Provider)
                       .WithMany()
                       .HasForeignKey(e => e.ProviderId);

                 entity.HasOne(e => e.Booking)
                       .WithMany(b => b.Complaints)
                       .HasForeignKey(e => e.BookingId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.Complaints)
                       .HasForeignKey(e => e.StatusId);
             });

             // Payment
             modelBuilder.Entity<Payment>(entity =>
             {
                 entity.HasOne(e => e.Booking)
                       .WithMany(b => b.Payments)
                       .HasForeignKey(e => e.BookingId);

                 entity.HasOne(e => e.MethodType)
                       .WithMany(m => m.Payments)
                       .HasForeignKey(e => e.MethodTypeId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.Payments)
                       .HasForeignKey(e => e.StatusId);

                 entity.HasOne(e => e.Adtype)
                       .WithMany(a => a.Payments)
                       .HasForeignKey(e => e.AdTypeId);
             });

             // Notification
             modelBuilder.Entity<Notification>(entity =>
             {
                 entity.HasOne(e => e.ApplicationUser)
                       .WithMany(u => u.Notifications)
                       .HasForeignKey(e => e.UserId);

                 entity.HasOne(e => e.NotificationType)
                       .WithMany(n => n.Notifications)
                       .HasForeignKey(e => e.NotificationTypeId);
             });

             // Message
             modelBuilder.Entity<Message>(entity =>
             {
                 entity.HasOne(e => e.Sender)
                       .WithMany()
                       .HasForeignKey(e => e.SenderId);

                 entity.HasOne(e => e.Reciver)
                       .WithMany()
                       .HasForeignKey(e => e.ReceiverId);

                 entity.HasOne(e => e.Booking)
                       .WithMany()
                       .HasForeignKey(e => e.BookingId);
             });

             // Category
             modelBuilder.Entity<Category>(entity =>
             {
                 entity.HasOne(e => e.Admin_Id)
                       .WithMany(u => u.Catagories)
                       .HasForeignKey(e => e.AdminId);
             });

             // ApplicationUser
             modelBuilder.Entity<ApplicationUser>(entity =>
             {
                 entity.HasOne(e => e.Role)
                       .WithMany(r => r.Applictionuser)
                       .HasForeignKey(e => e.RoleId);

                 entity.HasOne(e => e.Status)
                       .WithMany(s => s.ApplicationUsers)
                       .HasForeignKey(e => e.Status_Id);
             });

             // AdminActionLog (Optional, based on structure)
             modelBuilder.Entity<AdminActionLog>(entity =>
             {
                 entity.HasOne(log => log.Admin)
                       .WithMany()
                       .HasForeignKey(log => log.AdminId)
                       .OnDelete(DeleteBehavior.Restrict)
                       .HasConstraintName("FK_AdminActionLog_Admin");

                 entity.HasOne(log => log.TargetUser)
                       .WithMany()
                       .HasForeignKey(log => log.TargetId)
                       .OnDelete(DeleteBehavior.Restrict)
                       .HasConstraintName("FK_AdminActionLog_TargetUser");
             });*/

        }
    }
}
