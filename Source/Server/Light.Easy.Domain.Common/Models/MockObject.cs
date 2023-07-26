namespace Light.Easy.Domain.Common.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class MockObject
    {
        /// <summary>
        /// http status of the mocked response
        /// </summary>
        public int Status { get; set; }

        public object Data { get; set; }
    }
}
