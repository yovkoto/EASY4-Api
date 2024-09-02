namespace Light.Easy.Fraud.Domain.Model
{
    public class PasswordMaskValidate : PasswordMask
    {
        public string Input { get; set; }

        public EPasswordMaskType Type { get; set; }
    }
}
