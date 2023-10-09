namespace Light.Easy.Domain.Data.DTO.Mongo
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Models.DTO.Booking;

    public class ProcessMG : MongoBase
    {
        public ProcessDTO Data { get; set; }

        public static async Task<ProcessMG> Auto(IMongoService mongo, ProcessDTO process)
        {
            var item = await mongo.FindAsync<ProcessMG>(process.Id.ToString());

            if (item == null)
            {
                item = new ProcessMG()
                {
                    Id = process.Id.ToString(),
                    Timestamp = System.DateTime.Now,
                    Username = process.Creator
                };

                await mongo.AddAsync(item);
            }
            else
            {
                item.Data = process;

                await mongo.UpdateAsync(item);
            }

            return item;
        }
    }
}