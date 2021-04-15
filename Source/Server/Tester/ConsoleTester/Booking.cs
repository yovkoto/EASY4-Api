namespace ConsoleTester
{
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.Domain;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    //public class BookingTester : TesterBase
    //{
    //    public BookingTester() : base("otelo")
    //    {
    //        this.configuration = new ConfigurationBuilder()
    //            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    //            .AddEnvironmentVariables()
    //            .Build();
    //    }

    //    public override async Task Run()
    //    {
    //        BookingDbContext db = new BookingDbContext(this.configuration);

    //        try
    //        {
    //            Process p = new Process()
    //            {
    //                creator = "99999999-004",
    //                customer = new Customer()
    //                {
    //                    firstname = "Stefan"
    //                },
    //                orders = new List<Order> {
    //                new Order() {
    //                    ActivationType = Light.Easy.Domain.Common.Enums.EActivationType.actDefault,
    //                    activationDate = DateTime.Now,
    //                    products = new List<Product>() {
    //                        new Product() {
    //                            productId = "55",
    //                            hardwareId = "SIM",
    //                            options = new List<Light.Easy.Booking.Domain.Option> {
    //                                new Option() { optionId = "1" }
    //                            }
    //                        }
    //                    }
    //                },
    //            }
    //            };

    //            db.Add(p);

    //            await db.SaveChangesAsync();
    //        }
    //        catch (Exception e)
    //        {
    //            Console.WriteLine(e);
    //        }
    //    }
    //}
}
