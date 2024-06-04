namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Domain.Model;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using Light.Easy.Domain.Common.Extensions;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Bson.Serialization;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Shared.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using MongoDB.Bson;
    using static Light.Easy.Domain.Common.Constants;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Abstractions;
    using System.Threading.Tasks;

    public class CustomerPassword : PasswordMask, IHasCreator, IHasId, IHasVoid, IMongoIndexedCollection<CustomerPassword>
    {
        private static int MinInputLenght = 3;

        private static int MaxLength = 6;

        private static int MaskLength = 2;

        private static int MaxTry = 3;

        private static int TresholdSuccessMatch = 3;

        public static readonly char MaskChar = '*';

        public static readonly char InputChar = '?';

        public static readonly int YearToken = 1976;

        public Block Blocked { get; set; }

        public bool IsBlocked
        {
            get
            {
                if (this.Blocked == null)
                {
                    return false;
                }
                else
                {
                    return this.Blocked.Unitil > DateTime.UtcNow;
                }
            }
        }

        public object GetId() => this.Key;

        public string ForUI()
        {
            var s = this.Mask;

            for (int i = 0; i < s.Length - 1; i++)
            {
                if (s[i] != MaskChar)
                {
                    s = s.SetCharAt(i, CustomerPassword.InputChar);
                }
            }

            return s;
        }

        public void Block()
        {
            if (this.Blocked == null)
            {
                this.Blocked = new Block();
            }

            this.Blocked.Start();
        }

        public static string MaskPassword(string input)
        {
            string result = "".PadRight(CustomerPassword.MaxLength, CustomerPassword.MaskChar);

            // validate length.
            if (input == null || input.Length < CustomerPassword.MinInputLenght)
            {
                throw new ArgumentException("Password length.");
            }

            // random should be not bigger then input but smaller than MaxLength
            int limit = input.Length > CustomerPassword.MaxLength ? CustomerPassword.MaxLength : input.Length;

            for (int i = 0; i < MaskLength;)
            {
                var next = NumericExtensions.RandomInRange(0, limit - 1);

                if (result[next] != MaskChar)
                {
                    continue;
                }

                result = result.SetCharAt(next, input[next]);

                i++;
            }

            return result;
        }

        private bool ValidatePassword(string input)
        {
            // 1 to 1 validation
            if (input.Contains(CustomerPassword.MaskChar))
            {
                for (int i = 0; i < this.Mask.Length - 1; i++)
                {
                    // vf passwords are case-insensitive
                    if (this.Mask[i] != CustomerPassword.MaskChar && this.Mask[i].ToString().ToLower() != input[i].ToString().ToLower())
                    {
                        return false;
                    }
                }
            }
            else
            {
                for (int i = 0, j = 0; i < this.Mask.Length - 1; i++)
                {
                    if (this.Mask[i] != CustomerPassword.MaskChar)
                    {
                        if (this.Mask[i] != input[j])
                        {
                            return false;
                        }

                        j++;
                    }
                }
            }

            return true;
        }

        private void IncTryCounter()
        {
            if (this.Blocked == null)
            {
                this.Blocked = new Block();
            }

            this.Blocked.Increment();
        }

        public async Task<bool> Validate(ICache cache, OperationContextTyped<PasswordMaskValidate> context)
        {
            var model = context.GetModel();

            if (model.BrandId == BrandKeys.Otelo)
            {
                if (!(await this.ValidateWithCacheAsync(cache, context)))
                {
                    this.IncTryCounter();

                    return false;
                }

                return true;
            }

            if (!this.ValidatePassword(model.Input))
            {
                this.IncTryCounter();

                return false;
            }

            return true;
        }

        public async Task<bool> ValidateWithCacheAsync(ICache cache, OperationContextTyped<PasswordMaskValidate> context)
        {
            var model = context.GetModel();

            var process = await new CustomerCacheService(cache, context.Principal.VoId, model.Username).GetAsync();

            try
            {
                int match = 0;

                if (process.Customer.Birthday.HasValue && process.Customer.Birthday.Value.Date.ToString(Defaults.DefaultDateFormatIso) == model.Birthday) match++;
                if (process.Customer.Address.Zip == model.Zip) match++;
                if (process.Customer.Payment.Iban == model.Iban) match++;
                if (process.Customer.CustomerId == model.CustomerId) match++;

                if (match >= TresholdSuccessMatch) return true;
            }
            catch (Exception e)
            {
                throw new Exception("Validation of remote customer failed.", e);
            }

            return false;
        }

        public string GetConfirmToken()
        {
            var s = $"{(new DateTime(CustomerPassword.YearToken, DateTime.Now.Month, DateTime.Now.Day)).ToString(Defaults.DateTimePlain)}{this.Username.Substring(3, 3)}";

            return PasswordManager.CreateHash(s);
        }

        public CustomerPassword Create(PasswordMask model)
        {
            this.Mask = CustomerPassword.MaskPassword(model.Password);

            return this;
        }

        public CustomerPassword ReCreate()
        {
            this.Mask = CustomerPassword.MaskPassword(this.Password);

            return this;
        }

        public IEnumerable<CreateIndexModel<CustomerPassword>> GetIndexes()
        {
            var res = new List<CreateIndexModel<CustomerPassword>>();

            res.Add(new CreateIndexModel<CustomerPassword>(
                 new IndexKeysDefinitionBuilder<CustomerPassword>()
                    .Ascending(x => x.Creator),
                 new CreateIndexOptions() { }));

            res.Add(new CreateIndexModel<CustomerPassword>(
                 new IndexKeysDefinitionBuilder<CustomerPassword>()
                    .Ascending(x => x.Void),
                 new CreateIndexOptions() { }));

            res.Add(new CreateIndexModel<CustomerPassword>(
                 new IndexKeysDefinitionBuilder<CustomerPassword>()
                    .Ascending(x => x.Creator)
                    .Ascending(x => x.Username)
                    .Ascending(x => x.Brand),
                 new CreateIndexOptions() { }));

            return res;
        }
    }

    public class CustomerPasswordMG : EntityMG<CustomerPasswordMG, CustomerPassword>, IMongoBase, IHasVoid, IHasId
    {
        [BsonElement("_void")]
        [BsonRepresentation(BsonType.String)]
        public string Void { get; set; }

        public override void Apply<TSource, TTarget>(TSource wrapper, TTarget target)
        {
            if (wrapper is IHasVoid && target is IHasCreator)
            {
                (wrapper as IHasVoid).Void = VodafoneUsername.Parse((target as IHasCreator).Creator).Void;
            }
        }

        public CustomerPassword Model { get { return (CustomerPassword)this.Data; } }
    }

    public class CustomerPasswordMap : BsonClassMap<CustomerPassword>
    {
        public CustomerPasswordMap()
        {
            this.AutoMap();
            this.SetDiscriminator("CustomerPassword");
        }
    }
}
