namespace Light.Easy.Brand.Domain
{
    using Light.Easy.Domain.Shared.Models;

    public class DocumentDownload : Easy.Domain.Shared.Models.Document
    {
        /// <summary>
        /// Data of currently logged customer
        /// </summary>
        public CustomerLogin login { get; set; }
    }
}
