namespace ConsoleTester
{
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Domain.Abstractions;

    public class CacheTester : TesterBase
    {
        private readonly ICache cache;

        public CacheTester(ICache cache, IMapper mapper)
            : base("cache", mapper)
        {
            this.cache = cache;
        }

        public override async Task Run()
        {
            await this.cache.SetObjectAsync("test", "tt");
            string result = await this.cache.GetObjectAsync<string>("test");
            if (result != "tt")
            {
                throw new System.Exception("Cache is not good");
            }

            await this.cache.RemoveAsync("test");
        }
    }
}
