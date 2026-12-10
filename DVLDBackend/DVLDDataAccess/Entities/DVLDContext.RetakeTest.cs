
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess.Entities
{
    public partial class DVLDContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestAppointment>(entity =>
            {
                entity.Property(e => e.RetakeTestApplicationId)
                    .HasColumnName("RetakeTestApplicationID");

                entity.HasOne(d => d.RetakeTestApplication)
                    .WithMany()
                    .HasForeignKey(d => d.RetakeTestApplicationId)
                    .OnDelete(DeleteBehavior.NoAction)
                    .HasConstraintName("FK_TestAppointments_Applications_RetakeTest");
            });
        }
    }
}
