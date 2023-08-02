namespace Light.Easy.Domain.Data.DTO
{
    public class RoleDTO
    {
        public string Name { get; set; }

        public bool IsSelectable { get; set; }

        public bool IsVisible { get; set; }

        public string Label { get; set; }

        public string Description { get; set; }

        public bool Selected { get; set; }
    }

    public class RoleRequest
    {
        public string Name { get; set; }

        public bool IsSelectable { get; set; }

        public bool IsVisible { get; set; }

        public string Text { get; set; }

        public string Value { get; set; }

        public bool Selected { get; set; }
    }


}
