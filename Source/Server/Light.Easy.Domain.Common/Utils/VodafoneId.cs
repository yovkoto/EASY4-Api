namespace Light.Easy.Domain.Common
{
    using Light.Easy.Domain.Common.Extensions;

    public class VodafoneId
    {
        private string _void;

        private int? _employeeId;

        public static int LengthEmployeeId
        {
            get { return 3; }
        }

        public string VoId => this._void;

        public bool IsValid => !string.IsNullOrEmpty(this._void) && this._employeeId.HasValue;

        public int EmployeeId
        {
            get { return this._employeeId ?? 0; }
        }

        public VodafoneId()
        {
            this._void = null;
            this._employeeId = 0;
        }

        public VodafoneId(string Id)
            : this()
        {
            VodafoneId o = Parse(Id);
            this._void = o._void;
            this._employeeId = o.EmployeeId;
        }

        public VodafoneId(string Void, int Employee)
        {
            this._void = Void;
            this._employeeId = Employee;
        }

        public override string ToString() => this._void.ToString() +
                "-" +
                (this.EmployeeId).ToString().PadLeft(VodafoneId.LengthEmployeeId, '0');

        public static VodafoneId Parse(string Id)
        {
            VodafoneId res = new VodafoneId();

            if (!string.IsNullOrEmpty(Id))
            {
                string[] sa = Id.Split('-');

                if (sa == null || sa.Length != 2 || sa[0].Length == 0 || !sa[1].IsNumeric())
                    return res;

                res._void = sa[0];

                res._employeeId = int.Parse(sa[1]);
            }

            return res;
        }
    }
}
