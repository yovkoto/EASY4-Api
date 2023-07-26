namespace Light.Easy.Booking.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.EntityFrameworkCore;
    using static Light.Easy.Domain.Common.Constants;
    using System.Reflection;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Error;
    using Microsoft.Extensions.Configuration;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Shared.Models;
    using Newtonsoft.Json;
    using Light.Easy.Domain;
    using MongoDB.Driver.Core.Configuration;
    using MongoDB.Driver;
    using Newtonsoft.Json.Linq;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Domain.Abstractions;

    public class BookingService : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IOrderRepository orderRepository;
        private readonly IContractRepository contractRepository;
        private readonly ICustomerRepository customerRepository;
        private readonly IOptionRepository optionRepository;
        private readonly IOrderConfigRepository orderConfigRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;
        private readonly IBasketSupportCache basketSupportCache;
        private readonly BookingDbContext bookingDbContext;

        public BookingService(IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper,
            IConfiguration configuration,
            IContractRepository contractRepository,
            ICustomerRepository customerRepository,
            IOptionRepository optionRepository,
            IOrderConfigRepository mnpRepository,
            IPaymentRepository paymentRepository,
            IBasketSupportCache basketSupportCache,
            BookingDbContext bookingDbContext)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderRepository = orderReposiotry;
            this.contractRepository = contractRepository;
            this.customerRepository = customerRepository;
            this.optionRepository = optionRepository;
            this.orderConfigRepository = mnpRepository;
            this.paymentRepository = paymentRepository;
            this.configuration = configuration;

            this.basketSupportCache = basketSupportCache;
            this.mapper = mapper;
            this.bookingDbContext = bookingDbContext;
        }

        public async Task<ProcessDTO> Auto(ProcessDTO process)
        {
            var existing = await this.GetProcess(process.Id);

            var postDelete = new List<object>();

            foreach (var order in process.Orders.Where(x => x.BrandId == "cable" || x.BrandId == "unity"))
            {
                string collectionName = "ProductMap";

                try
                {
                    var mongoConnectionString = this.configuration.GetValue<string>("Easy:Global:Bus:Repository:Url");

                    MongoUrl url = new MongoUrl(mongoConnectionString);
                    MongoClient client = new MongoClient(url);
                    var mongoDb = client.GetDatabase(url.DatabaseName);
                    var collection = mongoDb.GetCollection<MongoProductEntity>(collectionName);

                    if (collection == null)
                    {
                        throw new EasyException(ErrorCodes.Mongo.CollectionNotFound, "Collection was not found");
                    }

                    List<string> allIds = new List<string>();
                    this.TraverseTreeAndCollectIds(order.Selection, allIds);

                    var filter = Builders<MongoProductEntity>.Filter.And(
                        Builders<MongoProductEntity>.Filter.In(e => e.Key, allIds),
                        Builders<MongoProductEntity>.Filter.Eq(e => e.Brand, order.BrandId));

                    var matchingProducts = await collection.Find(filter).ToListAsync();

                    foreach (var id in allIds)
                    {
                        var currentProductNode = FindTreeNodeByKey(order.Selection, id);

                        if (!matchingProducts.Any(p => p.Key == id))
                        {
                            var newProduct = new MongoProductEntity
                            {
                                Key = id,
                                Brand = order.BrandId,
                                OsfKey = currentProductNode.OsfKey,
                            };
                            matchingProducts.Add(newProduct);
                        }
                    }

                    foreach (var result in matchingProducts)
                    {
                        string osfKey = result.OsfKey;
                        string brand = result.Brand;

                        if (this.TryFindElementWithKey(order.Selection, result.Key, out var matchingNode))
                        {
                            if (osfKey != matchingNode.OsfKey)
                            {
                                result.OsfKey = matchingNode.OsfKey;

                                var productFilter = Builders<MongoProductEntity>.Filter.Eq(x => x.Id, result.Id);
                                var updateOsfKey = Builders<MongoProductEntity>.Update.Set("_osfKey", matchingNode.OsfKey);

                                collection.UpdateOne(productFilter, updateOsfKey);
                            }
                        }
                    }

                    await this.basketSupportCache.SetCachedData(matchingProducts);
                }
                catch (EasyException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);
                //var spd = MappingProfile.MapperInstance.Map<Process>(process);

                this.ApplySelection(postDelete, process, p);

                // 2021-10-12 sm sometines we transfer contract inormation from easy3 e.g. bookService
                // in this case the contract does not have accurate value for created field so set it
                if (process.BusinessCase != Easy.Domain.Common.Enums.EBusinessCase.bnt)
                {
                    if (p.Customer.Contracts != null
                        && p.Customer.Contracts.Count > 0
                        && p.Customer.Contracts.First().Created.HasValue
                        && p.Customer.Contracts.First().Created.Value.Year < 1900)
                    {
                        p.Customer.Contracts.ElementAt(0).Created = DateTime.Now;
                    }
                }

                p = await this.bookingReposiotry.Add(p);
            }
            else
            {
                var newone = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process);

                existing = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process, existing);

                this.PrepareDifferences(postDelete, newone, existing);

                postDelete = this.ApplySelection(postDelete, process, existing);

                this.PrepareProcessWithChilds(existing);

                await this.bookingReposiotry.Update(existing);

                if (postDelete.Count > 0)
                {
                    foreach (var o in postDelete)
                        this.bookingDbContext.Remove(o);

                    await this.bookingDbContext.SaveChangesAsync();
                }
            }

            return process;
        }

        private Tree FindTreeNodeByKey(Tree rootNode, string key)
        {
            if (rootNode.Id == key)
                return rootNode;

            foreach (var childNode in rootNode.Children)
            {
                var foundNode = FindTreeNodeByKey(childNode, key);
                if (foundNode != null)
                    return foundNode;
            }

            return null;
        }

        bool TryFindElementWithKey(Tree node, string key, out Tree foundNode)
        {
            foundNode = null;

            if (node.Id == key)
            {
                foundNode = node;
                return true;
            }

            foreach (var child in node.Children)
            {
                if (TryFindElementWithKey(child, key, out foundNode))
                    return true;
            }

            return false;
        }


        void TraverseTreeAndCollectIds(Tree tree, List<string> ids, int depthLevel = 0)
        {
            if (depthLevel > 0)
            {
                ids.Add(tree.Id);
            }

            foreach (var child in tree.Children)
            {
                TraverseTreeAndCollectIds(child, ids, depthLevel + 1);
            }
        }

        bool CheckId(Tree tree, string id)
        {
            if (tree.Id == id)
            {
                return true;
            }

            foreach (var child in tree.Children)
            {
                if (CheckId(child, id))
                {
                    return true;
                }
            }

            return false;
        }

        bool CheckIdRecusively(Tree tree, string id)
        {
            if (CheckId(tree, id))
            {
                return true;
            }

            foreach (var child in tree.Children)
            {
                if (CheckIdRecusively(child, id))
                {
                    return true;
                }
            }

            return false;
        }

        public async Task<ProcessDTO> Initiate(Guid orderId)
        {
            var order = await this.orderRepository.Query().Where(x => x.Id == orderId).FirstOrDefaultAsync();

            if (order == null)
                throw new EasyException(ErrorCodes.Booking.OrderNotExist);

            var process = await this.GetProcess(order.ProcessId);

            var res = MappingProfile.MapperInstance.Map<ProcessDTO>(process);

            foreach (var o in res.Orders)
                o.Selection = process.Orders.Where(x => x.Id == o.Id).First().GetTree();

            res.ProcessOrder = order.Id;

            return res;
        }

        bool Work(string prop, object o)
        {
            //if ("Products".Split(';').Contains(prop))
            //    return false;
            System.Diagnostics.Trace.WriteLine("work:" + o.GetType());
            bookingDbContext.Modify(o);

            return true;
        }

        public void PrepareProcessWithChilds(object source)
        {
            if (source == null)
                return;

            PropertyInfo[] properties = source.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (typeof(IEnumerable<IDirty>).IsAssignableFrom(property.PropertyType))
                {
                    var v = property.GetValue(source) as IEnumerable<IDirty>;

                    if (v != null)
                        foreach (var i in v)
                        {
                            if (i == null)
                                continue;

                            if (Work(property.Name, i))
                                this.PrepareProcessWithChilds(i);
                        }
                    //System.Diagnostics.Trace.WriteLine("prop" + property.Name);
                }
                else if (typeof(IDirty).IsAssignableFrom(property.PropertyType))
                {
                    var i = property.GetValue(source) as IDirty;

                    // is not marked as parent to prevent nested calls
                    if (i != null && AttributeHelper.GetAttribute<ParentAttribute>(property) == null)
                    {
                        if (Work(property.Name, i))
                            this.PrepareProcessWithChilds(i);
                    }
                }
            }
        }

        public void PrepareDifferences(List<object> forRemoval, object source, object target)
        {
            if (source == null || target == null)
                return;

            PropertyInfo[] properties = target.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                // is a parent reference from EF so skip it
                if (AttributeHelper.GetAttribute<ParentAttribute>(property) != null)
                    continue;

                if (typeof(IEnumerable<IDirty>).IsAssignableFrom(property.PropertyType))
                {
                    var vs = property.GetValue(source) as IEnumerable<IDirty>;
                    var vt = property.GetValue(target) as IEnumerable<IDirty>;

                    if (vs != null)
                        foreach (var i in vs)
                        {
                            if (i == null)
                                continue;

                            var j = vt.Where(x => x.GetId().ToString() == i.GetId().ToString()).FirstOrDefault();

                            // has to be in the list
                            if (j != null)
                                this.PrepareDifferences(forRemoval, i, j);
                        }
                }
                else if (typeof(IDirty).IsAssignableFrom(property.PropertyType))
                {
                    var vs = property.GetValue(source) as IDirty;
                    var vt = property.GetValue(target) as IDirty;

                    // removed from source 
                    if (vs == null)
                    {
                        if (vt != null)
                        {
                            (vt as IDirty).Dirty = Easy.Domain.Common.Enums.EDirty.deleted;
                            forRemoval.Add(vt);
                        }
                    }
                    else
                    {
                        var vtd = (vt as IDirty);

                        if (vtd != null && vtd.IsNew)
                        {
                            vtd.Dirty = Easy.Domain.Common.Enums.EDirty.inserted;
                        }
                    }
                    System.Diagnostics.Trace.WriteLine("cur:" + property.Name);
                    PrepareDifferences(forRemoval, vs, vt);
                }
            }
        }

        private void Preserve(ProcessDTO process, Process existing)
        {
            foreach (var o in existing.Orders)
            {
                var source = process.Orders.Where(x => x.Id == o.Id).FirstOrDefault();

                if (source != null)
                {
                    source.Products = o.Products;
                }
            }
        }

        private List<object> ApplySelection(List<object> forRemoval, ProcessDTO source, Process target)
        {
            if (source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.login || source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.bookService)
                return null;

            void addOptions(Product target, List<Easy.Domain.Shared.Models.Tree> source, string parent = null)
            {
                foreach (var option in source)
                {
                    var targetOption = target.Options.Where(x => x.OptionId == option.Id).FirstOrDefault();

                    // not found so add
                    if (targetOption == null)
                        target.Options.Add(new Option()
                        {
                            Dirty = Easy.Domain.Common.Enums.EDirty.inserted,
                            OptionId = option.Id,
                            ParentId = parent
                        });

                    if (option.Children != null && option.Children.Count > 0)
                    {
                        addOptions(target, option.Children, option.Id);
                    }
                }
            }

            foreach (var order in source.Orders)
            {
                var oo = target.Orders.First(x => x.Id == order.Id);

                // dont touch allready booked
                if (!oo.CanUpdate)
                    continue;

                // remove products whcih are no more part of the order
                if (oo.Products != null && oo.Products.Count > 0)
                    for (int i = oo.Products.Count - 1; i >= 0; i--)
                    {
                        var p = oo.Products.ElementAt(i);

                        var stillOrdered = order.Selection.Children.Where(x => x.Id == p.ProductId).FirstOrDefault();

                        // allways remove the complete product with options etc. since its difficult to maintain the tree structure
                        if (true) //stillOrdered == null)
                        {
                            oo.Products.Remove(p);

                            forRemoval.Add(p);
                        }
                    }

                foreach (var product in order.Selection.Children)
                {
                    if (oo.Products == null)
                        oo.Products = new List<Product>();

                    var targetProduct = oo.Products.Where(x => x.ProductId == product.Id).FirstOrDefault();

                    // product is not present
                    if (targetProduct == null)
                    {
                        targetProduct = new Product()
                        {
                            Dirty = Easy.Domain.Common.Enums.EDirty.inserted,
                            ProductId = product.Id,
                            //OrderId = oo.Id,
                            HardwareId = product.Children[0].Id,
                            Options = new List<Option>()
                        };

                        oo.Products.Add(targetProduct);
                    }
                    else
                    {
                        // remove options whcih are no more part of the order
                        if (targetProduct.Options != null && targetProduct.Options.Count > 0)
                            for (int i = targetProduct.Options.Count - 1; i >= 0; i--)
                            {
                                var p = targetProduct.Options.ElementAt(i);

                                var stillOrdered = product.Children[0].Children.Where(x => x.Id == p.OptionId).FirstOrDefault();

                                if (stillOrdered == null)
                                    targetProduct.Options.Remove(p);
                            }
                    }

                    // for cable all eements are childs of the main product, otherwiese product->hardware->options
                    addOptions(targetProduct, order.BrandId == BrandKeys.Cable ? product.Children : product.Children[0].Children);
                }

                //this.orderRepository.Update(oo);
            }

            return forRemoval;
        }

        private async Task<Process> GetProcess(Guid id)
        {
            var q = this.bookingReposiotry.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Config)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Documents)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Contract)
                // 2023-06-25 sm -> very very slow
                //.Include(x => x.Orders)
                //    .ThenInclude(x => x.MnpCustomer)
                //.Include(x => x.Orders)
                //    .ThenInclude(x => x.AccessOwner)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.DeliverySite)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Products)
                        .ThenInclude(x => x.Options)
                // 2023-07-10 sm -> moved below
                //.Include(x => x.Customer)
                //    .ThenInclude(x => x.Contracts)
                //        .ThenInclude(x => x.BookableProducts)
                //            .ThenInclude(x => x.Options)
                //.Include(x => x.Customer)
                //    .ThenInclude(x => x.Contracts)
                //        .ThenInclude(x => x.BookedProduct)
                //            .ThenInclude(x => x.Options)
                //.Include(x => x.Customer)
                //    .ThenInclude(x => x.Payment)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Evn)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Identification)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Consent);

            var sql = q.ToQueryString();

            Process p = null;

            if (q.Count() == 1)
            {
                q.Include(x => x.Customer)
                    .ThenInclude(x => x.Payment)
                        .Load();

                q.Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookableProducts)
                            .ThenInclude(x => x.Options)
                                .Load();

                q.Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookedProduct)
                            .ThenInclude(x => x.Options)
                                .Load();

                p = await q.FirstOrDefaultAsync();


                foreach (var o in p.Orders)
                {
                    if (o.MnpCustomerId.HasValue)
                        o.MnpCustomer = await this.customerRepository.Query().Where(x => x.Id == o.MnpCustomerId.Value).FirstOrDefaultAsync();

                    if (o.AccessOwnerId.HasValue)
                        o.AccessOwner = await this.customerRepository.Query().Where(x => x.Id == o.AccessOwnerId.Value).FirstOrDefaultAsync();
                }
            }

            this.bookingReposiotry.ClearChangeTracker();

            return p;
        }

        public async Task<OrderDTO> GetOrderAsync(Guid id)
        {
            var o = await orderRepository.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Contract)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var oo = MappingProfile.MapperInstance.Map<OrderDTO>(o);

            var c = await contractRepository.Query()
                .Where(x => x.OrderId == id)
                .FirstOrDefaultAsync();

            if (c != null)
            {
                oo.Contract = MappingProfile.MapperInstance.Map<ContractDTO>(c);
            }

            return oo;
        }

        public async Task<ProcessDTO> GetProcessForExistingCustomerAsync(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookableProducts)
                            .ThenInclude(x => x.Options)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookedProduct)
                            .ThenInclude(x => x.Options)
                .FirstOrDefaultAsync();

            return MappingProfile.MapperInstance.Map<ProcessDTO>(p);
        }

        public async Task<ProcessDTO> GetProcessForNewCustomerAsync(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Payment)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Documents)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Steps)
                .FirstOrDefaultAsync();

            return MappingProfile.MapperInstance.Map<ProcessDTO>(p);
        }

        public async Task<OrderDTO> AddDocumentToOrderAsync(IAddDocumentToOrder model)
        {
            var o = await this.orderRepository.AddDocument(model.orderId, model.username, model.document);

            return MappingProfile.MapperInstance.Map<OrderDTO>(o);
        }

        public async Task<ContractDTO> AddContractToOrderAsync(OrderDTO order,
            Action<Contract> apply)
        {
            var o = await this.orderRepository.GetByKey(order.Id);

            Contract c = o.Contract ?? new Contract()
            {
                Created = DateTime.Now,
                OrderId = order.Id,
            };

            apply.Invoke(c);

            if (o.Contract == null)
                await this.contractRepository.Add(c);
            else
                await this.contractRepository.Update(c);

            return MappingProfile.MapperInstance.Map<ContractDTO>(c);
        }

        public async Task<ContractDTO> ConfirmContractAsync(ContractDTO contract)
        {
            var c = await this.contractRepository.GetByKey(contract.Id);

            MappingProfile.MapperInstance.Map<ContractDTO, Contract>(contract, c);

            // this will mean the contract is final and activated/booked
            c.BookingDate = DateTime.Now;

            await this.contractRepository.Update(c);

            return MappingProfile.MapperInstance.Map<ContractDTO>(c);
        }

        /// <summary>
        /// Will add the given option to the contract.booked product
        /// </summary>
        /// <param name="contractId"></param>
        /// <param name="option"></param>
        /// <returns></returns>
        public async Task<ContractDTO> ConfirmAddOptionAsync(int contractId, OptionDTO option)
        {
            var c = await this.contractRepository.GetByKey(contractId);

            if (c.BookedProduct.Options == null)
            {
                c.BookedProduct.Options = new List<Option>();
            }

            var o = MappingProfile.MapperInstance.Map<Option>(option);
            o.BookingDate = DateTime.Now;

            await this.contractRepository.Update(c);

            return MappingProfile.MapperInstance.Map<ContractDTO>(c);
        }

        public ContractDTO GetContract(int contractId)
        {
            return MappingProfile.MapperInstance.Map<ContractDTO>(this.contractRepository.GetByKey(contractId));
        }

        public async Task<OrderDTO> CreateOrUpdateOrderAsync(OrderDTO order)
        {
            var o = await this.orderRepository.GetByKey(order.Id);

            if (o == null)
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.orderRepository.Add(mapper.Map<Order>(order)));
            }
            else
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(mapper.Map<Order>(order));
            }
        }

        public IEnumerable<ActivationType> GetActivationTypes() => this.bookingDbContext.ActivationType.ToList();
        public IEnumerable<BusinessCase> GetBysinessCaseTypes() => this.bookingDbContext.BusinessCase.ToList();
        public IEnumerable<PortationType> GetPortationTypes() => this.bookingDbContext.PortationType.ToList();
    }
}
