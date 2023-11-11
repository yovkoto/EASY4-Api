namespace Light.Easy.Fraud.Domain.Mongo
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Fraud.Domain.Model;
    using MongoDB.Driver;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Shared.Error;
    using static Light.Easy.Domain.Common.Constants;
    using MongoDB.Bson.Serialization.Attributes;
    using MongoDB.Bson.Serialization;

    [BsonDiscriminator("CustomerPassword")]
    public class CustomerPassword : PasswordMask, IHasCreator, IHasId
    {
        private static int MinInputLenght = 6;

        private static int MaxLength = 6;

        private static int MaskLength = 2;

        private static int MaxTry = 3;

        public static readonly char MaskChar = '*';

        public static readonly char InputChar = '?';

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
                    return this.Blocked.Unitil > DateTime.Now;
                }
            }
        }

        public object GetId() => this.Key;

        public string ForUI()
        {
            var s = this.Mask;

            for(int i = 0; i < s.Length - 1; i++)
            {
                if (s[i] != MaskChar)
                {
                    s = s.SetCharAt(i, CustomerPassword.InputChar);
                }
            }

            return s;
        }

        public static string MaskPassword(string input)
        {
            string result = "".PadRight(CustomerPassword.MaxLength, CustomerPassword.MaskChar);

            // validate length.
            if (input == null || input.Length < CustomerPassword.MinInputLenght)
            {
                throw new ArgumentException("Password length.");
            }

            for (int i = 0; i < MaskLength; )
            {
                var next = NumericExtensions.RandomInRange(0, input.Length - 1);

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
                for(int i = 0; i < this.Mask.Length - 1; i ++)
                {
                    if (this.Mask[i] != CustomerPassword.MaskChar && this.Mask[i] != input[i])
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

        public bool Validate(string input)
        {
            if (!this.ValidatePassword(input))
            {
                this.IncTryCounter();

                if (this.IsBlocked)
                {
                    throw new EasyException(ErrorCodes.Fraud.Blocked);
                }

                return false;
            }

            return true;
        }

        public CustomerPassword Create(PasswordMask model)
        {
            this.Mask = CustomerPassword.MaskPassword(model.Password);

            return this;
        }
    }

    public class CustomerPasswordMG : EntityMG<CustomerPasswordMG, CustomerPassword>, IMongoBase, IHasId, IMongoIndexedCollection<CustomerPassword>
    {
        public IEnumerable<CreateIndexModel<CustomerPassword>> GetIndexes()
        {
            var res = new List<CreateIndexModel<CustomerPassword>>();

            res.Add(new CreateIndexModel<CustomerPassword>(
                 new IndexKeysDefinitionBuilder<CustomerPassword>()
                    .Ascending(x => x.Creator),
                 new CreateIndexOptions() { }));

            res.Add(new CreateIndexModel<CustomerPassword>(
                 new IndexKeysDefinitionBuilder<CustomerPassword>()
                    .Ascending(x => x.Creator)
                    .Ascending(x => x.Username)
                    .Ascending(x => x.Brand),
                 new CreateIndexOptions() { }));

            return res;
        }

        public CustomerPassword Model { get { return (CustomerPassword)this.Data; } }
    }

    public class CustomerPasswordMap : BsonClassMap<CustomerPassword>
    {
        public CustomerPasswordMap()
        {
            this.AutoMap();
        }
    }
}
