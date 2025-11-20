using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class ServiceExtensions
    {
        public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            // For PMS Data

            var PMSConnectionString = configuration.GetConnectionString("PMSConnectionString");
            var AuthConnectionString = configuration.GetConnectionString("AuthConnectionString");


            //services.AddDbContext<PmsDbContext>(options =>
            //    options.UseMySql(PMSConnectionString, ServerVersion.AutoDetect(PMSConnectionString)));


            //// For User/Auth

            //services.AddDbContext<AuthDbContext>(options =>
            //    options.UseMySql(AuthConnectionString, ServerVersion.AutoDetect(AuthConnectionString)));



        }
    }
}
