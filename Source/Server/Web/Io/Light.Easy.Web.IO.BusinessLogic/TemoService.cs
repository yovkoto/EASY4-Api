namespace Light.Easy.Web.IO.BusinessLogic
{
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Web.IO.Abstractions;
    using Light.Easy.Web.IO.DataAccess;
    using Light.Easy.Web.IO.Domain.Temo;
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    public class TemoService : ITemoService
    {
        private readonly IoDbContext context;

        public TemoService(IoDbContext context)
        {
            this.context = context;
        }

        public async Task<object> ImportUctDialer(string content)
        {
            try
            {
                var all = CsvHelper.ParseScv(content);

                foreach (var a in all)
                {
                    if (!CsvHelper.IsRowValid(a))
                    {
                        continue;
                    }

                    var entity = new UctDialer();

                    entity.MapCsv<UctDialer>(0, 30, a);

                    entity.Changed = DateTime.Now;

                    this.context.UctDialer.Add(entity);
                }

                await this.context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                System.Diagnostics.Trace.WriteLine(e);
            }

            return "ok";
        }

        public async Task<object> Find(string customerId)
        {
            var c = this.context.UctDialer
                .Where(x => x.CustomerNumber == customerId)
                .FirstOrDefault();

            return c;
        }
    }
}
