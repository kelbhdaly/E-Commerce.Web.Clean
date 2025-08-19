using DomainLayer.Contract;
using DomainLayer.Model.IdentityModule;
using DomainLayer.Model.OrderModule;
using DomainLayer.Model.ProductModules;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.DbContexts;
using Persistence.Identity;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext, UserManager<ApplicationUser> _userManager,
        RoleManager<IdentityRole> _roleManager ,  StoreIdentityDbContext _identityDbContext) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();

                if (pendingMigrations.Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }



                if (!_dbContext.ProductBrands.Any())
                {
                    var ProductBrandData = File.OpenRead(@"..\Persistence\DataSeed\brands.json");
                    var ProductBrand = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandData);
                    if (ProductBrand != null && ProductBrand.Any())
                        await _dbContext.ProductBrands.AddRangeAsync(ProductBrand);
                }

                if (!_dbContext.ProductTypes.Any())
                {
                    var ProductTypData = File.OpenRead(@"D:..\\Persistence\\DataSeed\\types.json");
                    var ProductType = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypData);
                    if (ProductType != null && ProductType.Any())
                        await _dbContext.ProductTypes.AddRangeAsync(ProductType);
                }
                if (!_dbContext.Products.Any())
                {
                    var ProductData = File.OpenRead(@"..\\Persistence\\DataSeed\\products.json");
                    var Product = await JsonSerializer.DeserializeAsync<List<Product>>(ProductData);
                    if (Product != null && Product.Any())
                        await _dbContext.Products.AddRangeAsync(Product);
                }

                if (!_dbContext.Set<DeliveryMethod>().Any())
                {
                    var deliveryData = File.OpenRead(@"..\\Persistence\\DataSeed\\delivery.json");
                    var deliveryMethod = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(deliveryData);
                    if (deliveryMethod != null && deliveryMethod.Any())
                        await _dbContext.Set<DeliveryMethod>().AddRangeAsync(deliveryMethod);
                }
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //TODO
            }

        }

        public async Task IdentityDataSeedAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("Super Admin"));
                }
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        Email = "khaled@gmail.com",
                        DisplayName = "Khaled Mohamed",
                        PhoneNumber = "1234567890",
                        UserName = "KhaledMohamed"
                    };
                    var user02 = new ApplicationUser()
                    {
                        Email = "Ali@gmail.com",
                        DisplayName = "Ali Mohamed",
                        PhoneNumber = "1234567890",
                        UserName = "AliMohamed"
                    };
                    await _userManager.CreateAsync(user02, "k5240585");
                    await _userManager.CreateAsync(user01, "1250ssdd");
                    await _userManager.AddToRoleAsync(user01, "Admin");
                    await _userManager.AddToRoleAsync(user02, "Super Admin");

                }

               await _identityDbContext.SaveChangesAsync();
            }
            catch(Exception ex) 
            {

            }
        }
    }

}
