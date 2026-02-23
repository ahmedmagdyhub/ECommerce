using ECommercee.Domain.Contracts;
using ECommercee.Domain.Entity.IdentityModule;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistance.IdentityData.DataSeed
{
    public class IdentityDataInitializer : IDataInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public IdentityDataInitializer(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task InitializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any()) 
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));


                }
                if (!_userManager.Users.Any())
                {
                    var user01 = new ApplicationUser()
                    {
                        DisPlayName = "Ahmed Magdy",
                        UserName = "ahmedmagdy",
                        Email = "ahmedkandil55666@gmail.com",
                        PhoneNumber = "01227840651"
                    };

                    var user02 = new ApplicationUser()
                    {
                        DisPlayName = "Ali Magdy",
                        UserName = "alimagdy",
                        Email = "alikandil55666@gmail.com",
                        PhoneNumber = "01278613686"
                    };
                    await _userManager.CreateAsync(user01,"P@ssw0rd");
                    await _userManager.CreateAsync(user02, "P@ssw0rd");

                    await _userManager.AddToRoleAsync(user01, "SuperAdmin");
                    await _userManager.AddToRoleAsync(user02, "Admin");


                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while seeding {ex}");
            }
        }
    }
}
