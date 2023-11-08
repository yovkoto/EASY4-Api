namespace Light.Easy.Tests.Domain.Shared
{
    using Light.Easy.Domain.Shared.Brand;
    using System;
    using Xunit;
    using Xunit.Abstractions;

    public class EposContractidGeneratorTest
    {
        private readonly ITestOutputHelper output;

        public EposContractidGeneratorTest(ITestOutputHelper output)
        {
            this.output = output;
        }



        [Fact]
        public void Generate_ContractId()
        {
            // todo: (sm 2023-10-14)->(vg) repair
            /*
            var PrintBnt = EposContractId.GetNext("99999999-004", EEposRequestType.PrintBnt);
            var ActivateBnt = EposContractId.GetNext("99999999-004", EEposRequestType.ActivateBnt);
            var ActivateOption = EposContractId.GetNext("99999999-004", EEposRequestType.ActivateOption);
            var ActivateVvl = EposContractId.GetNext("99999999-004", EEposRequestType.ActivateVvl);
            var DslActivate = EposContractId.GetNext("99999999-004", EEposRequestType.DslActivate);
            var DslLogin = EposContractId.GetNext("99999999-004", EEposRequestType.DslLogin);
            var Login = EposContractId.GetNext("99999999-004", EEposRequestType.Login);
            var Undefined = EposContractId.GetNext("99999999-004", EEposRequestType.Undefined);
            var PrintVVL = EposContractId.GetNext("99999999-004", EEposRequestType.PrintVvl);
            var PrintOption = EposContractId.GetNext("99999999-004", EEposRequestType.PrintOption);
            var DSLPrint = EposContractId.GetNext("99999999-004", EEposRequestType.DslPrint);
            var VfPrint = EposContractId.GetNext("99999999-004", EEposRequestType.VfPrint);
            var VfActivate = EposContractId.GetNext("99999999-004", EEposRequestType.VfActivate);
            var VfLogin = EposContractId.GetNext("99999999-004", EEposRequestType.VfLogin);


            Assert.True(PrintBnt.Length <= 30);
            Assert.True(ActivateBnt.Length <= 30);
            Assert.True(ActivateOption.Length <= 30);
            Assert.True(ActivateVvl.Length <= 30);
            Assert.True(DslActivate.Length <= 30);
            Assert.True(DslLogin.Length <= 30);
            Assert.True(Login.Length <= 30);
            Assert.True(Undefined.Length <= 30);
            Assert.True(PrintVVL.Length <= 30);
            Assert.True(PrintOption.Length <= 30);
            Assert.True(DSLPrint.Length <= 30);
            Assert.True(VfPrint.Length <= 30);
            Assert.True(VfActivate.Length <= 30);
            Assert.True(VfLogin.Length <= 30);

            this.output.WriteLine("");
            */
        }
    }
}
