namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels.ActivationCustomer
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Web.Vf.Domain.Xml.SubHandyResponse.CustomerUi;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System;
    using Light.Easy.Web.Vf.Domain.Xml.SharedModels.Constants;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Common.Extensions;

    [Serializable]
    public class ActivationCustomer
    {
        public string customerType { get; set; }

        public ESalutation salutation { get; set; }

        [MaxLength(30, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string firstname { get; set; }
        [MaxLength(30, ErrorMessageResourceName = "FieldLengthMaxErrMsgFormat", ErrorMessageResourceType = typeof(Validation))]
        public string surname { get; set; }
        public DateTime birthday { get; set; }

        public string password { get; set; }

        public string roleId { get; set; }

        public bool? groupInfoOutsidePartnercard { get; set; }

        public bool? waiveCS { get; set; }
        public bool? waiveTwoYearsContract { get; set; }
        public string email { get; set; }
        public string email2 { get; set; }
        public bool emailApproved { get; set; }
        public ECustomerType customerTypeEnum { get; set; }
        public EActionAddressType businessOrPrivateAddress { get; set; }
        public CustomerAddress businessAddress { get; set; }
        public BusinessAddressAdditionalModel businessAddressExtra { get; set; }
        public BusinessCustomerRegistrationNumber businessCustomereRegistrationNumber { get; set; }

        public CustomerAddress dslInstallationAddress { get; set; }
        public EActionAddressCustomerDSLType dslInstallationAddressType { get; set; }

        public string registerNumber { get; set; }
        public EActionDeviantOwnerType? deviantOwner { get; set; }

        [MaxLength(30)]
        public string title { get; set; }
        public string nationality { get; set; }

        public string fullname
        {
            get
            {
                // 2022-04-04 sm https://lightds.atlassian.net/browse/EO-1267
                if (this.customerTypeEnum == ECustomerType.business && this.businessAddressExtra != null && !string.IsNullOrEmpty(this.businessAddressExtra.firmName))
                    return this.businessAddressExtra.firmName;

                return (this.firstname + " " + this.surname).Length > 30 ? this.surname : string.Format("{0} {1}", this.firstname ?? "", this.surname ?? "");
            }
        }

        public ActivationTel tel { get; set; }
        public CustomerAddress address { get; set; }
        public ActivationMnp mnp { get; set; }
        public ActivationPayment payment { get; set; }
        public ActivationLegitimation legitimation { get; set; }
        public ActivationEVN evn { get; set; }
        public ActivationConsent bew { get; set; }
        public bool? withRemarks { get; set; }
        public string remarksText { get; set; }
        public CustomerAddress differentAddressForVF { get; set; }
        public EActionAddressType vfSpecTariffAddressType { get; set; }
        public SharedModels.FixedNetVoiceAccessProduct fixedNetVoiceAccess_Product { get; set; }
        public EActionAddressType deliveryType { get; set; }
        public EPreviousAccessOwner prevOwner { get; set; }
        public EEMailValidationStatus emailStatus { get; set; }

        [Required, ValidateObject]
        public PersonAndAddress delivery { get; set; }
        public EPhonebookType phonebook { get; set; }
        public EActionAddressType instType { get; set; }
        public PersonAndAddress inst { get; set; }
        public DesiredSchedule installationSchedule { get; set; }
        public CustomerAddress house { get; set; }
        public EActionNumberPortingType portOrKeepNumber { get; set; }
        public VFfnPortingModel vfFNtariffModel { get; set; }
        public AccessOwner previousAccessOwner { get; set; }
        public AccessNumber previousAccessNumber { get; set; }
        public Topup topup { get; set; }
        public List<Contract> contracts { get; set; }
        public DoCustomerModel.DoCustomerModel loginModel { get; set; }

        /// <summary>
        /// Contains one of the selected actions in UI
        /// eg. VVL or TW
        /// </summary>
        public CustomerAction action { get; set; }

        //for otelo
        public string securityQuestion { get; set; }
        public string securityAnswer { get; set; }

        //for number protation kabel
        public ActivationTel portNumber { get; set; }

        public Tel numberPort { get; set; }

        public int GetAge()
        {
            int age = DateTime.Now.Year - this.birthday.Year;

            if (DateTime.Now.Month < this.birthday.Month || DateTime.Now.Month == this.birthday.Month && DateTime.Now.Day < this.birthday.Day)
                age--;

            return age;
        }

        public string GetContactPerson() =>
            string.Format("{0} {1}", CultureInfo.CurrentCulture.TextInfo.ToTitleCase(this.firstname),
                 CultureInfo.CurrentCulture.TextInfo.ToTitleCase(this.surname)).PreventLength(30);

        public string binary { get; set; }

        /// <summary>
        /// will optimize some strings being manipulated by the GDPR
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string RevertGdpr(string input)
        {
            var needle = "\"birthday\":\"Gel";
            var i1 = input.IndexOf(needle);

            if (i1 > 0)
            {
                int i2 = input.IndexOf("\"", i1 + needle.Length);

                if (i2 > 0 && i2 > i1)
                {
                    string res = input.Substring(0, i1) +
                        "\"birthday\":\"1900-01-01\"" +
                        input.Substring(i2 + 1);

                    return res;
                }
            }

            return input;
        }
    }
}
