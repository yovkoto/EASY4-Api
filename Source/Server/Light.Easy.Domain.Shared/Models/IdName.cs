namespace Light.Easy.Domain.Shared.Models
{
    public class IdName
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public IdName() { }

        public IdName(string id, string name)
         => (this.Id, this.Name) = (id, name);
    }
}
