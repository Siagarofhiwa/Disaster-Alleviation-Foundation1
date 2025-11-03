using Disaster_Alleviation_Foundation.Data;
using Disaster_Alleviation_Foundation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;

namespace Disaster_Alleviation_Foundation.Tests
{
    [TestClass]
    public class DonationTests
    {
        [TestMethod]
        public async Task AddDonation_ShouldIncreaseCount()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "AddDonationTestDB")
                .Options;

            // Act
            using (var context = new ApplicationDbContext(options))
            {
                var donation = new Donation
                {
                    DonorName = "John Doe",
                    ItemName = "Food Packets",
                    Quantity = 10,
                    Status = "Pending",
                    Description = "Non-perishable food items for families affected by disaster.",
                    DonorUserId = "test-user-123" // mock user ID
                };


                context.Donations.Add(donation);
                await context.SaveChangesAsync();
            }

            // Assert
            using (var context = new ApplicationDbContext(options))
            {
                var count = await context.Donations.CountAsync();
                Assert.AreEqual(1, count);
            }
        }
    }
}
