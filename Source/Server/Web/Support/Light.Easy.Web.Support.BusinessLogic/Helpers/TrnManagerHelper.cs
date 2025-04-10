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
    using Microsoft.Extensions.Logging;
    using static Light.Easy.Domain.Common.Constants;

    public class TrnManagerHelper
    {
        private const string CustomFormat = "yyyy-MM-dd'T'HH:mm:ss.fff";
        private readonly IAccountRepository _accountRepository;
        private readonly BookingDbContext _dbContext;
        private readonly ILogger<TrnManagerHelper> _logger;

        public TrnManagerHelper(IAccountRepository accountRepository, BookingDbContext dbContext, ILogger<TrnManagerHelper> logger)
        {
            this._accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            this._dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public TransactionModel MapToTransactionModel(string processId, OrderDTO order)
        {
            TransactionModel transaction = new TransactionModel
            {
                Id = order?.Id != Guid.Empty ? order.Id : Guid.NewGuid(),
                ProcessId = processId,
                Imei = order?.Config?.FirstOrDefault()?.Imei ?? string.Empty,
                MSISDN = order?.Config?.FirstOrDefault()?.Msisdn ?? string.Empty,
                TransactionTypeName = order != null ? $"{order.BrandId} {order.ActivationType.ToString()}" : string.Empty,
                TransDateTime = order?.ActivationDate != null ? this.DateTimeParser(order.ActivationDate) : string.Empty,
                LastUpdateDateTime = this.DateTimeParser(DateTime.Now),
                ContractId = order?.Contract?.ContractId ?? string.Empty,
                ConvergedCounter = 0,
                Activity = order?.ActivityId ?? string.Empty,
                ProductMarket = (ETmProductMarket?)order.CreditDebitType,
                SimType = ETmSimType.Physical,
            };

            this.SetTransactionBrandAndStack(transaction, order);

            this.SetTransactionType(transaction, order);

            this.SetTransactionMarket(transaction, order);

            transaction.Status = ETmStatus.done; // "done" just for test. Need to be implemented

            this.SetTransactionDealer(transaction, order, this._accountRepository);

            this.SetTransactionCustomer(transaction, order);

            this.SetTransactionBasket(transaction, order, this._dbContext);

            this.SetTransactionHistory(transaction, order);

            this.SetTransactionConfig(transaction, order);

            this.SetTransactionFiles(transaction, order);

            return transaction;
        }

        private void SetTransactionFiles(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                for (int i = 0; i < order?.Documents?.Count; i++)
                {
                    var document = order?.Documents[i];

                    transaction.Files = new List<FileModel>
                    {
                        new FileModel
                        {
                            Id = document?.Id ?? Guid.NewGuid().ToString(),
                            Path = document?.Name,
                            Name = document?.Name,
                            DateTime = this.DateTimeParser(document.Created),
                            InitiateId = string.Empty,
                            ConfirmId = string.Empty,
                            Type = (ETmFileType?)document?.Type,
                            Status = (ETmStatus?)document?.State,
                        }
                    };

                    this._logger.LogInformation(
                        "Processed file {Name},\nId: {FileId},\nOrderId: {OrderId}",
                        document.Name, document.Id, order?.Id);
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error processing transaction file for OrderId {OrderId}",
                    order?.Id);
                throw;
            }
        }

        private void SetTransactionHistory(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                for (int i = 0; i < order?.History?.Count; i++)
                {
                    // Format the order history id int as a 32-character zero-padded string and then convert it as guid
                    // becouse th KTM expects guid format.
                    string guidString = order?.History[i]?.Id.ToString("D32");
                    var orderHistoryIdAsGuid = Guid.Parse(guidString);

                    transaction.TransactionHistory = new List<TransactionHistoryModel>
                    {
                        new TransactionHistoryModel
                        {
                            Id = orderHistoryIdAsGuid.ToString(),
                            Changed = this.DateTimeParser((DateTime)order?.History[i]?.Changed),
                            Msisdn = order?.Config?.FirstOrDefault().Msisdn,
                            Text = order?.History[i]?.Text ?? string.Empty,
                            Status = ETmStatus.done
                        }
                    };

                    this._logger.LogInformation(
                        "Processed transaction history,\nHistory Id: {HistoryId},\nOrderId: {OrderId}",
                        orderHistoryIdAsGuid, order?.Id);
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error processing transaction histtory for order {OrderId}",
                    order?.Id);
                throw;
            }
        }

        private void SetTransactionConfig(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                for (int i = 0; i < order?.Config?.Count; i++)
                {
                    var config = order?.Config[i];

                    transaction.TransactionConfig = new List<TransactionConfig>
                    {
                        new TransactionConfig
                        {
                            Id = config?.Id,
                            Msisdn = config?.Msisdn ?? string.Empty,
                            Imei = config?.Imei ?? string.Empty,
                            Sim = config?.Sim ?? string.Empty,
                            Network = config?.Network ?? string.Empty,
                            Provider = config?.Provider ?? string.Empty,
                        }
                    };

                    this._logger.LogInformation(
                        "Processed transaction config,\nConfigId: {ConfigId},\nOrderId: {OrderId}",
                        config.Id, order?.Id);
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error processing transaction config for orderId {OrderId}",
                    order?.Id);
                throw;
            }
        }

        private string DateTimeParser(DateTime dateToFormat)
        {
            string formattedDate = dateToFormat.ToString(CustomFormat, CultureInfo.InvariantCulture);

            return formattedDate;
        }

        private async void SetTransactionDealer(TransactionModel transaction, OrderDTO order, IAccountRepository accountRepository)
        {
            try
            {
                if (order?.Creator == null)
                {
                    this._logger.LogWarning(
                        "Order creator is null. Skipping account lookup.\nOrderId: {OrderId}",
                        order?.Id);
                    return;
                }

                var voId = VodafoneId.Parse(order.Creator);
                this._logger.LogInformation("Parsed VodafoneId: {VoId}", voId.VoId);

                var accTask = this._accountRepository.GetByVoid(voId.VoId);

                var acc = await accTask;

                if (acc == null)
                {
                    this._logger.LogWarning(
                        "No account found for VodafoneId: {VoId}.\nOrderId: {OrderId}",
                        voId.VoId, order.Id);
                    return;
                }

                transaction.Dealer = new DealerModel
                {
                    Id = acc.Id?.ToString() ?? string.Empty,
                    Username = order?.Creator ?? string.Empty,
                    Vpkn = acc.Vpkn ?? string.Empty,
                    UnitySalesId = acc.UnitySalesId ?? string.Empty,
                    Fnvoid = acc.Fnvoid ?? string.Empty,
                    Rmsid = acc.RmsId ?? string.Empty,
                    Void = voId.VoId ?? string.Empty,
                };

                this._logger.LogInformation("Dealer successfully created for Order Creator: {Creator}", order?.Creator);
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error processing dealer for Creator: {Creator}.\nOrderId: {OrderId}",
                    order?.Creator, order?.Id);
                throw;
            }
        }

        private void SetTransactionBasket(
            TransactionModel transaction,
            OrderDTO order,
            BookingDbContext db)
        {
            if (order == null)
            {
                this._logger.LogError("Order is null");
                return;
            }

            if (!string.IsNullOrWhiteSpace(order?.Selection?.Id))
            {
                var basket = this.MapSelectionToBasket(order?.Selection, db);

                transaction.Basket = basket;
            }
            else
            {
                if (order.Selection == null)
                {
                    this._logger.LogError("Selection is null");
                }
                else
                {
                    this._logger.LogError("Selection Id is null or empty string");
                }
            }
        }

        private void SetTransactionCustomer(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                CustomerModel customer = new CustomerModel
                {
                    Id = order?.Customer?.CustomerId ?? string.Empty,
                    FirstName = order?.Customer?.Firstname ?? string.Empty,
                    Surname = order?.Customer?.Surname ?? string.Empty,
                    Address = new AddressModel
                    {
                        Id = order?.Customer?.Address?.Id ?? string.Empty,
                        District = order?.Customer?.Address?.District ?? string.Empty,
                        Zip = order?.Customer?.Address?.Zip ?? string.Empty,
                        City = order?.Customer?.Address?.City ?? string.Empty,
                        Street = order?.Customer?.Address?.Street ?? string.Empty,
                        HouseNumber = order?.Customer?.Address?.HouseNumber ?? string.Empty,
                        HouseNumberExtra = order?.Customer?.Address?.HouseNumberExtra ?? string.Empty,
                    },
                };

                this.SetCustomerSalutation(customer, order);

                if (order?.DeliverySite != null && order?.DeliverySite?.Address != null)
                {
                    customer.DeliveryAddress = new AddressModel
                    {
                        Id = order?.DeliverySite?.Address?.Id ?? string.Empty,
                        District = order?.DeliverySite?.Address?.District ?? string.Empty,
                        Zip = order?.DeliverySite?.Address?.Zip ?? string.Empty,
                        City = order?.DeliverySite?.Address?.City ?? string.Empty,
                        Street = order?.DeliverySite?.Address?.Street ?? string.Empty,
                        HouseNumber = order?.DeliverySite?.Address?.HouseNumber ?? string.Empty,
                        HouseNumberExtra = order?.DeliverySite?.Address?.Nre ?? string.Empty
                    };
                }

                if (order?.InstallationSite != null && order?.InstallationSite?.Address != null)
                {
                    customer.InstallationAddress = new AddressModel
                    {
                        Id = order?.InstallationSite?.Address?.Id ?? string.Empty,
                        District = order?.InstallationSite?.Address?.District ?? string.Empty,
                        Zip = order?.InstallationSite?.Address?.Zip ?? string.Empty,
                        City = order?.InstallationSite?.Address?.City ?? string.Empty,
                        Street = order?.InstallationSite?.Address?.Street ?? string.Empty,
                        HouseNumber = order?.InstallationSite?.Address?.HouseNumber ?? string.Empty,
                        HouseNumberExtra = order?.InstallationSite?.Address?.Nre ?? string.Empty
                    };
                }

                transaction.Customer = customer;

                this._logger.LogInformation(
                    "Customer successfully mapped.\nCustomerId: {CustomerId},\nOrderId: {OrderId}",
                    customer.Id, order?.Id);
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error occurred while mapping customer data.\nOrderId: {OrdrId}",
                    order?.Id);
                throw;
            }
        }

        private void SetCustomerSalutation(CustomerModel customer, OrderDTO order)
        {
            try
            {
                switch (order?.Customer?.Salutation.ToString())
                {
                    case "male":
                        customer.Salutation = ETmSalutation.Herr;
                        break;
                    case "female":
                        customer.Salutation = ETmSalutation.Frau;
                        break;
                    default:
                        customer.Salutation = (ETmSalutation?)order?.Customer?.Salutation;
                        break;
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(
                    ex, "Error occurred while mapping customer salutation.\nOrderId: {OrderId}",
                    order?.Id);  // Safely log 'order?.Id' to prevent null reference errors
                throw;
            }
        }

        private void SetTransactionMarket(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                if (order != null)
                {
                    if (order.BrandId == BrandKeys.VodafoneBusiness)
                    {
                        transaction.Market = ETmMarket.business;
                    }
                    else
                    {
                        transaction.Market = (ETmMarket?)order.Customer?.CustomerType ?? ETmMarket.undefined;
                    }

                    this._logger.LogInformation(
                        "Transaction market successfully mapped.\nOrderId: {OrderId}",
                        order.Id);
                }
                else
                {
                    transaction.Market = ETmMarket.undefined;
                    this._logger.LogWarning("Order is null. Default market assigned.\nOrderId: {OrderId}", order?.Id);
                }
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error setting transaction market for orderId: {OrderId}",
                    order?.Id);
                throw;
            }
        }

        private void SetTransactionType(TransactionModel transaction, OrderDTO order)
        {
            if (order != null)
            {
                switch (order.ActivationType)
                {
                    case EActivationType.portPre:
                        transaction.TransactionType = ETmTransactionType.portPredate;
                        break;
                    case EActivationType.updateContract:
                        transaction.TransactionType = ETmTransactionType.contractExtension;
                        break;
                    case EActivationType.dcChangePartnerCard:
                        transaction.TransactionType = ETmTransactionType.creditDebitChangePartnerCard;
                        break;
                    case EActivationType.vvlMitVfHardware:
                        transaction.TransactionType = ETmTransactionType.contractExtensionWithVfHardware;
                        break;
                    default:
                        transaction.TransactionType = (ETmTransactionType?)order.ActivationType;
                        break;
                }
            }
            else
            {
                // If order is null continue smoothly
                transaction.TransactionType = ETmTransactionType.undefined;
            }
        }

        private void SetTransactionBrandAndStack(TransactionModel transaction, OrderDTO order)
        {
            try
            {
                if (string.IsNullOrEmpty(order?.BrandId))
                {
                    throw new ArgumentNullException(nameof(order.BrandId), "BrandId is null or empty");
                }

                var brandId = order.BrandId.ToLower().Trim();

                switch (brandId)
                {
                    case "vf":
                        transaction.Brand = ETmBrand.vf;
                        transaction.Stack = ETmTransactionStack.mobile;
                        break;
                    case "otelo":
                        transaction.Brand = ETmBrand.otelo;
                        transaction.Stack = ETmTransactionStack.mobile;
                        break;
                    case "dsl":
                    case "dsl2":
                        transaction.Brand = ETmBrand.DSL;
                        transaction.Stack = ETmTransactionStack.@fixed;
                        break;
                    case "tivano":
                    case "fibre":
                        transaction.Brand = ETmBrand.Tivano;
                        transaction.Stack = ETmTransactionStack.fiber;
                        break;
                    case "cable":
                    case "kabel":
                        transaction.Brand = ETmBrand.cable;
                        if (order.BrandId.Contains("tv-"))
                        {
                            transaction.Stack = ETmTransactionStack.tv;
                        }
                        else
                        {
                            transaction.Stack = ETmTransactionStack.cable;
                        }

                        break;
                    case "unity":
                        transaction.Brand = ETmBrand.UnityMedia;
                        transaction.Stack = ETmTransactionStack.cable;
                        break;
                    case "vfb":
                        transaction.Brand = ETmBrand.vfb;
                        transaction.Stack = ETmTransactionStack.mobile;
                        break;
                    default:
                        throw new ArgumentException($"Unsupported BrandId: \"{order.BrandId}\"");
                }

                this._logger.LogInformation(
                    "Transaction brand and stack set successfully for BrandId: {BrandId}\nOrderId: {OrdrId}",
                    order.BrandId, order.Id);
            }
            catch (ArgumentNullException ex)
            {
                // Log or handle the null/empty BrandId case
                this._logger.LogError($"Error: {ex.Message}");
                transaction.Brand = ETmBrand.vf; // Default safe option
                transaction.Stack = ETmTransactionStack.mobile;
            }
            catch (ArgumentException ex)
            {
                // Log or handle unknown BrandId cases
                this._logger.LogError($"Error: {ex.Message}");
                transaction.Brand = ETmBrand.vf; // Default safe option
                transaction.Stack = ETmTransactionStack.mobile;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error setting transaction brand and stack for BrandId: {BrandId}\nOrderId: {OrdrId}",
                    order.BrandId, order.Id);
                transaction.Brand = ETmBrand.vf;
                transaction.Stack = ETmTransactionStack.mobile;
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

            if (product != null)
            {
                productModel.Name = product.Id.ToString();
                productModel.Type = ETmProductType.Product;
            }
            else
            {
                var hardware = db.Hardware.Where(x => x.Id.ToString() == root.Id).FirstOrDefault();
                if (hardware != null)
                {
                    productModel.Name = hardware.HardwareId;
                    productModel.Type = ETmProductType.Hardware;
                }
                else
                {
                    var option = db.Options.Where(x => x.Id.ToString() == root.Id).FirstOrDefault();

                    if (option != null)
                    {
                        productModel.Name = option.OptionId;
                        productModel.Type = ETmProductType.Service;
                    }
                    else
                    {
                        this._logger.LogWarning($"Could not find id: {root.Id} \r\n value: {value} in DB.");

                        productModel.Name = value;
                        productModel.Type = ETmProductType.Device;
                    }
                }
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
