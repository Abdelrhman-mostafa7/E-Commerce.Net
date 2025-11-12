using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DomainLayer.Contracts;
using DomainLayer.Models;
using DomianLayer.Models.IdentityModule;
using DomianLayer.Models.OrderModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistance.Data.Identity;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Persistance.Data.DataSeed
{
    public class DataSeeding(StoreDbContext _dbContext,UserManager<ApplicationUser> _userManager, RoleManager<IdentityRole> _roleManager,StoreIdentityDbContext _identityDbContext) : IDataSeeding
    {
        public  async Task DataSeedAsync()
        {
            var PendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
             if (PendingMigrations.Any() )
            {
                _dbContext.Database.Migrate();
            }
            #region Seeding Data
            #region ProductBrand
             if(!_dbContext.ProductBrands.Any())
            {
                var BrandsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\brands.json");
                var Brands = await  JsonSerializer.DeserializeAsync<List<ProductBrand>>(BrandsData);
                 if(Brands is not null && Brands.Any())
                {
                  await   _dbContext.ProductBrands.AddRangeAsync(Brands);//Local
                }

            }

            #endregion
            #region ProductType
            if (!_dbContext.ProductTypes.Any())
            {
                var TypesData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\types.json");
                var Types =  await JsonSerializer.DeserializeAsync<List<ProductType>>(TypesData);
                if (Types is not null && Types.Any())
                {
                     await _dbContext.ProductTypes.AddRangeAsync(Types);//Local
                }

            }

            #endregion
            #region Product
            if (!_dbContext.Products.Any())
            {
                var ProductsData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\products.json");
                var Products =  await JsonSerializer.DeserializeAsync<List<Product>>(ProductsData);
                if (Products is not null && Products.Any())
                {
                    await  _dbContext.Products.AddRangeAsync(Products);//Local
                }

            }

            #endregion
            //delivery.json
            #region  DeliveryMethod
            if (!_dbContext.DeliveryMethods.Any())
            {
                var DeliveryData = File.OpenRead(@"..\Infrastructure\Persistance\Data\DataSeed\delivery.json");
                var Deliveris = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(DeliveryData);
                if (Deliveris is not null && Deliveris.Any())
                {
                    await _dbContext.DeliveryMethods.AddRangeAsync(Deliveris);//Local
                }

            }

            #endregion
            await _dbContext.SaveChangesAsync();
            #endregion

        }
        public async Task IdentityDataSeedAsync()
        {
            try
            {
                // 1️⃣ تأكدي من وجود الأدوار
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                // 2️⃣ تأكدي من المستخدمين
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser
                    {
                        Email = "rana447@gmail.com",
                        DisplayName = "Rana Hatem",
                        PhoneNumber = "0123456789",
                        UserName = "rana447@gmail.com", // يفضل أن يكون Email كـ UserName
                        EmailConfirmed = true
                    };

                    var user02 = new ApplicationUser
                    {
                        Email = "Ahmed447@gmail.com",
                        DisplayName = "Ahmed Ali",
                        PhoneNumber = "0123456789",
                        UserName = "Ahmed447@gmail.com",
                        EmailConfirmed = true
                    };

                    // 3️⃣ إنشاء المستخدمين
                    var result1 = await _userManager.CreateAsync(user01, "P@ssw0rd1!");
                    var result2 = await _userManager.CreateAsync(user02, "P@ssw0rd1!");

                    // ⚠️ تأكدي أن كلمة المرور تحقق متطلبات Identity
                    if (result1.Succeeded && result2.Succeeded)
                    {
                        await _userManager.AddToRoleAsync(user01, "Admin");
                        await _userManager.AddToRoleAsync(user02, "SuperAdmin");
                    }
                    else
                    {
                        // لو فشل الإنشاء، اطبعي الخطأ لتعرفي السبب الحقيقي
                        Console.WriteLine($"User creation failed:");
                        Console.WriteLine(string.Join(", ", result1.Errors.Select(e => e.Description)));
                        Console.WriteLine(string.Join(", ", result2.Errors.Select(e => e.Description)));
                    }
                }

                // 🚫 لا تستخدمي _identityDbContext.SaveChangesAsync() هنا
                // لأن UserManager و RoleManager يحفظان التغييرات بأنفسهما

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Identity seeding error: {ex.Message}");
            }
        }


        //public async Task IdentityDataSeedAsync()
        //{
        //    try
        //    {
        //        if (!_roleManager.Roles.Any())
        //        {
        //            await _roleManager.CreateAsync(new IdentityRole("Admin"));
        //            await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        //        }
        //        if (!_userManager.Users.Any())
        //        {
        //            var User01 = new ApplicationUser()
        //            {
        //                Email = "rana447@gmail.com",
        //                DisplayName = "Rana Hatem",
        //                PhoneNumber = "0123456789",
        //                UserName = "Rana Hatem"
        //            };
        //            var User02 = new ApplicationUser()
        //            {
        //                Email = "Ahmed447@gmail.com",
        //                DisplayName = "Ahmed Ali",
        //                PhoneNumber = "0123456789",
        //                UserName = "Ahmed Ali"
        //            };
        //            await _userManager.CreateAsync(User01, "P@ssw0rd");
        //            await _userManager.CreateAsync(User02, "P@ssw0rd");
        //            //-----------------
        //            await _userManager.AddToRoleAsync(User01, "Admin");
        //            await _userManager.AddToRoleAsync(User02, "SuperAdmin");

        //        }

        //        await _identityDbContext.SaveChangesAsync();

        //    }

        //     catch(Exception ex)
        //    {

        //    }
        //}
    }
}
