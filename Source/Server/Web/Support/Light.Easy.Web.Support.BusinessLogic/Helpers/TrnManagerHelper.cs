namespace Light.Easy.Web.Support.BusinessLogic.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.Am.Abstractions;
    using Light.Easy.Web.Support.Domain.Models;
    using static Light.Easy.Domain.Common.Constants;

    public class TrnManagerHelper
    {
        private const string CustomFormat = "yyyy-MM-dd'T'HH:mm:ss.fff";
        private readonly IAccountRepository _accountRepository;
        private readonly BookingDbContext _dbContext;

        public TrnManagerHelper(IAccountRepository accountRepository, BookingDbContext dbContext)
        {
            this._accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            this._dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public TransactionModel MapToTransactionModel(OrderDTO order)
        {
            TransactionModel transaction = new TransactionModel
            {
                Id = order.Id != Guid.Empty ? order.Id : Guid.NewGuid(),
                ProcessId = order.Contract.RemoteProcessId ?? Guid.NewGuid().ToString(),
                //OrderId = order.Id,
                Imei = order.Config.First().Imei ?? string.Empty,
                MSISDN = order.Config.First().Msisdn ?? string.Empty,
                TransactionTypeName = $"{order.BrandId} {order.ActivationType.ToString()}" ?? string.Empty,
                TransDateTime = this.DateTimeParser(order.ActivationDate),
                LastUpdateDateTime = this.DateTimeParser(DateTime.Now),
                ContractId = order.Contract.ContractId ?? string.Empty,
                ConvergedCounter = 0,
                Activity = order.ActivityId ?? string.Empty,
                ProductMarket = order.CreditDebitType.ToString() ?? string.Empty,
                //SimType = order.Sim.Capacity.ToString()
            };

            this.SetTransactionBrand(transaction, order);

            this.SetTransactionStack(transaction, order);

            this.SetTransactionType(transaction, order);

            this.SetTransactionMarket(transaction, order);

            transaction.Status = "done"; // order.State.Value.ToString(); // "done"; // just for test. Need to be implemented

            this.SetTransactionDealer(transaction, order, this._accountRepository);

            this.SetTransactionCustomer(transaction, order);

            this.SetTransactionBasket(transaction, order, _dbContext);

            this.SetTransactionHistory(transaction, order);

            this.SetTransactionConfig(transaction, order);

            this.SetTransactionFiles(transaction, order);

            return transaction;
        }

        private void SetTransactionFiles(TransactionModel transaction, OrderDTO order)
        {
            for (int i = 0; i < order.Documents.Count; i++)
            {
                transaction.Files = new List<FileModel>
                {
                    new FileModel
                    {
                        Id = order.Documents[i].Id ?? Guid.NewGuid().ToString(),
                        Path = order.Documents[i].Content, // ??
                        Name = order.Documents[i].Name,
                        DateTime = this.DateTimeParser(order.Documents[i].Created),
                        InitiateId = order.Documents[i].Id ?? Guid.NewGuid().ToString(), // ??
                        ConfirmId = order.Documents[i].Id ?? Guid.NewGuid().ToString(), // ??
                        Type = order.Documents[i].Type.ToString(),
                        Status = order.Documents[i].State.ToString(),
                    }
                };
            }
        }

        private void SetTransactionHistory(TransactionModel transaction, OrderDTO order)
        {
            for (int i = 0; i < order.History.Count; i++)
            {
                // Format the order history id int as a 32-character zero-padded string and then convert it as guid
                // becouse th KTM expects guid format.
                string guidString = order.History[i].Id.ToString("D32");
                var orderHistoryIdAsGuid = Guid.Parse(guidString);

                transaction.TransactionHistory = new List<TransactionHistoryModel>
                {
                    new TransactionHistoryModel
                    {
                        Id = orderHistoryIdAsGuid.ToString(),
                        Changed = this.DateTimeParser((DateTime)order.History[i].Changed), // convert to right date format
                        Msisdn = order.Config.First().Msisdn,
                        Text = order.History[i].Text ?? string.Empty,
                        Status = "done"
                    }
                };
            }
        }

        private void SetTransactionConfig(TransactionModel transaction, OrderDTO order)
        {
            for (int i = 0; i < order.Config.Count; i++)
            {
                transaction.TransactionConfig = new List<TransactionConfig>
                {
                    new TransactionConfig
                    {
                        Id = order.Config[i].Id,
                        Msisdn = order.Config[i].Msisdn ?? string.Empty,
                        Imei = order.Config[i].Imei ?? string.Empty,
                        Sim = order.Config[i].Sim ?? string.Empty,
                        Network = order.Config[i].Network ?? string.Empty,
                        Provider = order.Config[i].Provider ?? string.Empty,
                    }
                };
            }
        }

        private string DateTimeParser(DateTime dateToFormat)
        {
            string formattedDate = dateToFormat.ToString(CustomFormat, CultureInfo.InvariantCulture);

            return formattedDate;
        }

        private void SetTransactionDealer(TransactionModel transaction, OrderDTO order, IAccountRepository accountRepository)
        {
            if (order.Creator != null)
            {
                var voId = VodafoneId.Parse(order.Creator);
                System.Threading.Tasks.Task<Am.Domain.Account> acc = accountRepository.GetByKey(voId.VoId);

                if (acc != null)
                {
                    transaction.Dealer = new DealerModel
                    {
                        Id = acc.Id.ToString() ?? string.Empty,
                        Username = order.Creator ?? string.Empty,
                        Vpkn = acc.Result.Vpkn ?? string.Empty,
                        UnitySalesId = acc.Result.UnitySalesId ?? string.Empty,
                        Fnvoid = acc.Result.Fnvoid ?? string.Empty,
                        Rmsid = acc.Result.RmsId ?? string.Empty,
                        Void = voId.VoId ?? string.Empty,
                    };
                }
            }
        }

        private void SetTransactionBasket(
            TransactionModel transaction,
            OrderDTO order,
            BookingDbContext db)
        {
            if (order.Selection.Id != null || order.Selection.Id != string.Empty)
            {
                var basket = this.MapSelectionToBasket(order.Selection, db);
               // basket.RemoveAt(0);

                transaction.Basket = basket;

                //if (order.CreditDebitType == ECreditDebitType.undefined)
                //{
                //    var key = basket[0].Value;
                //    var product = db.Product.Where(x => x.Order.Key == key).FirstOrDefault();

                //    if (product != null)
                //    {
                //        transaction.ProductMarket = product;
                //    }
                //}
            }
        }

        private void SetTransactionCustomer(TransactionModel transaction, OrderDTO order)
        {
            CustomerModel customer = new CustomerModel
            {
                Id = order.Customer.CustomerId ?? string.Empty,
                FirstName = order.Customer.Firstname ?? string.Empty,
                Surname = order.Customer.Surname ?? string.Empty,
                Address = new AddressModel
                {
                    Id = order.Customer.Address.Id ?? string.Empty,
                    District = order.Customer.Address.District ?? string.Empty,
                    Zip = order.Customer.Address.Zip ?? string.Empty,
                    City = order.Customer.Address.City ?? string.Empty,
                    Street = order.Customer.Address.Street ?? string.Empty,
                    HouseNumber = order.Customer.Address.HouseNumber ?? string.Empty,
                    HouseNumberExtra = order.Customer.Address.HouseNumberExtra ?? string.Empty,
                },
            };

            this.SetCustomerSalutation(customer, order);

            if (order.DeliverySite != null && order.DeliverySite.Address != null)
            {
                customer.DeliveryAddress = new AddressModel
                {
                    Id = order.DeliverySite.Address.Id ?? string.Empty,
                    District = order.DeliverySite.Address.District ?? string.Empty,
                    Zip = order.DeliverySite.Address.Zip ?? string.Empty,
                    City = order.DeliverySite.Address.City ?? string.Empty,
                    Street = order.DeliverySite.Address.Street ?? string.Empty,
                    HouseNumber = order.DeliverySite.Address.HouseNumber ?? string.Empty,
                    HouseNumberExtra = order.DeliverySite.Address?.Nre ?? string.Empty
                };
            }

            if (order.InstallationSite != null && order.InstallationSite.Address != null)
            {
                customer.InstallationAddress = new AddressModel
                {
                    Id = order.InstallationSite.Address.Id ?? string.Empty,
                    District = order.InstallationSite.Address.District ?? string.Empty,
                    Zip = order.InstallationSite.Address.Zip ?? string.Empty,
                    City = order.InstallationSite.Address.City ?? string.Empty,
                    Street = order.InstallationSite.Address.Street ?? string.Empty,
                    HouseNumber = order.InstallationSite.Address.HouseNumber ?? string.Empty,
                    HouseNumberExtra = order.InstallationSite.Address?.Nre ?? string.Empty
                };
            }

            transaction.Customer = customer;
        }

        private void SetCustomerSalutation(CustomerModel customer, OrderDTO order)
        {
            switch (order.Customer.Salutation.ToString())
            {
                case "male":
                    customer.Salutation = "Herr";
                    break;
                case "female":
                    customer.Salutation = "Frau";
                    break;
                default:
                    customer.Salutation = order.Customer.Salutation.ToString();
                    break;
            }
        }

        private void SetTransactionMarket(TransactionModel transaction, OrderDTO order)
        {
            if (order.BrandId == BrandKeys.VodafoneBusiness)
            {
                transaction.Market = ECustomerType.business.ToString("d");
            }
            else
            {
                transaction.Market = order.Customer.CustomerType.ToString("d");
            }
        }

        private void SetTransactionType(TransactionModel transaction, OrderDTO order)
        {
            switch (order.ActivationType)
            {
                case EActivationType.portPre:
                    transaction.TransactionType = "portPredate";
                    break;
                case EActivationType.updateContract:
                    transaction.TransactionType = "contractExtension";
                    break;
                case EActivationType.creditDebitChange:
                    transaction.TransactionType = "creditDebitChange";
                    break;
                case EActivationType.dcChangePartnerCard:
                    transaction.TransactionType = "creditDebitChangePartnerCard";
                    break;
                case EActivationType.vvlMitVfHardware:
                    transaction.TransactionType = "contractExtensionWithVfHardware";
                    break;
                default:
                    transaction.TransactionType = order.ActivationType.ToString();
                    break;
            }
        }

        private void SetTransactionStack(TransactionModel transaction, OrderDTO order)
        {
            switch (order.BrandId)
            {
                case "vf":
                    transaction.Stack = "mobile";
                    break;
                case "otelo":
                    transaction.Stack = "mobile";
                    break;
                case "dsl":
                    transaction.Stack = "fixed";
                    break;
                case "tivano":
                    transaction.Stack = "fiber";
                    break;
                case "cable":
                    if (order.BrandId.Contains("tv-"))
                    {
                        transaction.Stack = "tv";
                    }
                    else
                    {
                        transaction.Stack = "cable";
                    }

                    break;
                case "unity":
                    transaction.Stack = "cable";
                    break;
                case "vfb":
                    transaction.Stack = "mobile";
                    break;
                default:
                    transaction.Stack = string.Empty;
                    break;
            }
        }

        private void SetTransactionBrand(TransactionModel transaction, OrderDTO order)
        {
            switch (order.BrandId)
            {
                case "cable":
                    transaction.Brand = "kabel";
                    break;
                case "unity":
                    transaction.Brand = "unityMedia";
                    break;
                default:
                    transaction.Brand = order.BrandId;
                    break;
            }
        }

        private List<ProductModel> MapSelectionToBasket(Tree selection, BookingDbContext db)
        {
            List<ProductModel> products = new List<ProductModel>();
            this.FlattenSelection(selection, null, products, db);

            return products;
        }

        private void FlattenSelection(
            Tree root,
            string? parentId,
            List<ProductModel> products,
            BookingDbContext db)
        {
                var value = root.Id.Split('!')[0];
                var productModel = new ProductModel { Id = Guid.NewGuid().ToString(), ParentId = parentId, Value = value };

                var product = db.Product.Where(x => x.Id.ToString() == root.Id).FirstOrDefault();
                var hardware = db.Hardware.Where(x => x.Id.ToString() == root.Id).FirstOrDefault();
                var option = db.Options.Where(x => x.Id.ToString() == root.Id).FirstOrDefault();

                if (product != null)
                {
                    productModel.Name = product.Id.ToString();
                    productModel.Type = "Product";
                }
                else if (hardware != null)
                {
                    productModel.Name = hardware.HardwareId;
                    productModel.Type = "Hardware";
                }
                else if (option != null)
                {
                    productModel.Name = option.OptionId;
                    productModel.Type = "Service";
                }

                products.Add(productModel);

                if (root.Children != null && root.Children.Count > 0)
                {
                    foreach (Tree item in root.Children)
                    {
                        if (root.Id == "root")
                        {
                            this.FlattenSelection(item, null, products, db);
                        }
                        else
                        {
                            this.FlattenSelection(item, productModel.Id, products, db);
                        }
                    }
                }
        }
    }
}
