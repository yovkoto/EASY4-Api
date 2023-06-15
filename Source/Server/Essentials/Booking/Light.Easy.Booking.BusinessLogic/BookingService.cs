namespace Light.Easy.Booking.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Models.DTO.Booking;
    using System;
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Services.Mapping;
    using System.Collections.Generic;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Booking.DataAccess;
    using static Light.Easy.Domain.Common.Constants;
    using System.Reflection;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Shared.Attributes;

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
        private readonly BookingDbContext bookingDbContext;

        public BookingService(IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper,
            IContractRepository contractRepository,
            ICustomerRepository customerRepository,
            IOptionRepository optionRepository,
            IOrderConfigRepository mnpRepository,
            IPaymentRepository paymentRepository, BookingDbContext bookingDbContext)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderRepository = orderReposiotry;
            this.contractRepository = contractRepository;
            this.customerRepository = customerRepository;
            this.optionRepository = optionRepository;
            this.orderConfigRepository = mnpRepository;
            this.paymentRepository = paymentRepository;

            this.mapper = mapper;
            this.bookingDbContext = bookingDbContext;
        }

        public async Task<ProcessDTO> Auto(ProcessDTO process)
        {
            var existing = await this.GetProcess(process.Id);

            var postDelete = new List<object>();

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);
                //var spd = MappingProfile.MapperInstance.Map<Process>(process);

                this.ApplySelection(process, p);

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
                //this.Preserve(process, existing);

                //bool hasOrders = existing.Orders != null && existing.Orders.Count > 0;

                // ToDo: check why - losing mnp Id
                // ToDo: check why type gets lost too
                // 2021-11-23 sm preserves the mnp id 
                // 20220530 v.g. what was the problem -> saving as a draft otelo porting and vf actdefault
                //upon opening the draft and moving into syncing the process with the db, the mnp block had the same Id
                //so when we try in the booking repository to add the process in the mnp table it breaks because there is already a record with such Id
                // the bottom case breaks because we ask for the 0 order which MIGHT not be otelo mnp order , in our case it was vf actdefault
                //and since easy does not allow multiple porting we can just search for the correct one

                /* 2023-05-31 sm
                if (existing.Orders != null && existing.Orders.Count > 0 && process.Orders.Count > 0 && process.Orders[0].Config != null)
                {
                    if (existing.Orders.Count == 1)
                    {
                        process.Orders.ElementAt(0).Config.Id = existing.Orders.ElementAt(0).Config.Id;
                    }
                    else
                    {
                        var index = existing.Orders.ToList().FindIndex(x => x.Mnp != null);
                        if (index >= 0)
                        {
                            process.Orders.ElementAt(0).Config.Id = existing.Orders.ElementAt(index).Mnp.Id;
                        }
                    }
                }
                */

                existing = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process, existing);

                postDelete = this.ApplySelection(process, existing);

                //this.bookingReposiotry.ClearChangeTracker();

                // ToDo: check why
                // 2021-10-13 sm added just for bookService, because the Map/Update does not add the incomming order to DB
                //if (!hasOrders
                //    && (process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.bookService) || process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.removeService)))
                //    await this.orderRepository.Add(existing.Orders.ElementAt(0));

                this.PrepareProcessWithChilds(existing);

                await this.bookingReposiotry.Update(existing);

                if (postDelete.Count > 0)
                {
                    foreach(var o in postDelete)
                        this.bookingDbContext.Remove(o);

                    await this.bookingDbContext.SaveChangesAsync();
                }
                //await this.customerRepository.Update(existing.Customer);

                //foreach (var o in existing.Orders)
                //    await this.orderRepository.Update(o);

                //if (existing.Customer.Payment != null)
                //{
                //    await this.paymentRepository.Update(existing.Customer.Payment);
                //}

                /* 2023-05-31 sm
                existing.Orders.ToList().ForEach(x =>
                {
                    if (x.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault
                    || x.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting
                    || x.ActivationType == Easy.Domain.Common.Enums.EActivationType.partnerCardPortation)
                    {
                        this.orderConfigRepository.Update(x.Mnp);
                    }
                });
                */

                //await this.bookingReposiotry.Update(existing);
            }

            return process;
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

                    if(v != null)
                        foreach (var i in v)
                        {
                            if (i == null)
                                continue;

                            if(Work(property.Name, i))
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

        private List<object> ApplySelection(ProcessDTO source, Process target)
        {
            List<object> forRemoval = new List<object>();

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
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Config)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Documents)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Contract)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Products)
                        .ThenInclude(x => x.Options)
                //.Include(x => x.orders)
                //    .ThenInclude(x => x.steps)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookableProducts)
                            .ThenInclude(x => x.Options)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Contracts)
                        .ThenInclude(x => x.BookedProduct)
                            .ThenInclude(x => x.Options)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Payment)
                .AsNoTracking()
                .FirstOrDefaultAsync();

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
