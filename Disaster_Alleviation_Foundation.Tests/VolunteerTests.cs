using Disaster_Alleviation_Foundation.Data;
using Disaster_Alleviation_Foundation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Disaster_Alleviation_Foundation.Tests
{
    [TestClass]
    public class VolunteerTests
    {
        [TestMethod]
        public async Task AddVolunteer_ShouldSaveSuccessfully()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "VolunteerTestDB")
                .Options;

            // Act
            using (var context = new ApplicationDbContext(options))
            {
                var volunteer = new Volunteer
                {
                    UserId = "test-user-001", // ✅ required field added
                    FullName = "Jane Smith",
                    Email = "jane@example.com",
                    Skills = "Medical Assistance",
                    Availability = "Weekends"
                };

                context.Volunteers.Add(volunteer);
                await context.SaveChangesAsync();
            }

            // Assert
            using (var context = new ApplicationDbContext(options))
            {
                var savedVolunteer = await context.Volunteers
                    .FirstOrDefaultAsync(v => v.Email == "jane@example.com");

                Assert.IsNotNull(savedVolunteer);
                Assert.AreEqual("Jane Smith", savedVolunteer.FullName);
                Assert.AreEqual("test-user-001", savedVolunteer.UserId);
            }
        }
    }
}
