namespace Light.Easy.GraphQL.Domain
{
    using HotChocolate;
    using Light.Easy.Web.EPM.DataAccess;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    public class BookingProcessQuery
    {
        public IQueryable<Light.Easy.Domain.Data.Product> GetProducts([Service] EpmDbContext context)
        {
            try
            {
                return context.Products;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                Console.WriteLine(ex);

                // Throw a sanitized exception
                throw new GraphQLException("Failed to fetch products. Please try again.");
            }
        }

        public Light.Easy.Domain.Data.Product GetProductById(int id, [Service] EpmDbContext context)
        {
            return context.Products.FirstOrDefault(b => b.Id == id);
        }
    }

}
