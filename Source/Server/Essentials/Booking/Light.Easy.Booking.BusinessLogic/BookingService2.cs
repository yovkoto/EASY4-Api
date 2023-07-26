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
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.EntityFrameworkCore;

    public class BookingService2 : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IOrderRepository orderRepository;
        private readonly IContractRepository contractRepository;
        private readonly ICustomerRepository customerRepository;
        private readonly IOptionRepository optionRepository;
        private readonly IMnpRepository mnpRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly IMapper mapper;
        private readonly BookingDbContext bookingDbContext;

        public BookingService2(
            IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper,
            IContractRepository contractRepository,
            ICustomerRepository customerRepository,
            IOptionRepository optionRepository,
            IMnpRepository mnpRepository,
            IPaymentRepository paymentRepository, BookingDbContext bookingDbContext)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderRepository = orderReposiotry;
            this.contractRepository = contractRepository;
            this.customerRepository = customerRepository;
            this.optionRepository = optionRepository;
            this.mnpRepository = mnpRepository;
            this.paymentRepository = paymentRepository;

            this.mapper = mapper;
            this.bookingDbContext = bookingDbContext;
        }

        public async Task<ProcessDTO> Synchronise(OperationContext context)
        {
            var process = context.Model as ProcessDTO;

            var existing = await this.GetProcess(process.Id);

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);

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
                this.Preserve(process, existing);

                bool hasOrders = existing.Orders != null && existing.Orders.Count > 0;

                // ToDo: check why - losing mnp Id
                // ToDo: check why type gets lost too
                // 2021-11-23 sm preserves the mnp id
                if (existing.Orders != null && existing.Orders.Count > 0 && process.Orders.Count > 0 && process.Orders[0].Mnp != null)
                {
                    process.Orders.ElementAt(0).Mnp.Id = existing.Orders.ElementAt(0).Mnp.Id;
                }

                existing = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process, existing);

                this.bookingReposiotry.ClearChangeTracker();

                this.ApplySelection(process, existing);

                // ToDo: check why
                // 2021-10-13 sm added just for bookService, because the Map/Update does not add the incomming order to DB
                if (!hasOrders
                    && (process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.bookService) || process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.removeService)))
                {
                    await this.orderRepository.Add(existing.Orders.ElementAt(0));
                }

                await this.bookingReposiotry.Update(existing);
            }

            return process;
        }

        public async Task<ProcessDTO> Auto(ProcessDTO process)
        {
            var existing = await this.GetProcess(process.Id);

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);

                // var spd = MappingProfile.MapperInstance.Map<Process>(process);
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
                this.Preserve(process, existing);

                bool hasOrders = existing.Orders != null && existing.Orders.Count > 0;

                // ToDo: check why - losing mnp Id
                // ToDo: check why type gets lost too
                // 2021-11-23 sm preserves the mnp id
                // 20220530 v.g. what was the problem -> saving as a draft otelo porting and vf actdefault
                // upon opening the draft and moving into syncing the process with the db, the mnp block had the same Id
                // so when we try in the booking repository to add the process in the mnp table it breaks because there is already a record with such Id
                // the bottom case breaks because we ask for the 0 order which MIGHT not be otelo mnp order , in our case it was vf actdefault
                // and since easy does not allow multiple porting we can just search for the correct one
                if (existing.Orders != null && existing.Orders.Count > 0 && process.Orders.Count > 0 && process.Orders[0].Mnp != null)
                {
                    if (existing.Orders.Count == 1)
                    {
                        process.Orders.ElementAt(0).Mnp.Id = existing.Orders.ElementAt(0).Mnp.Id;
                    }
                    else
                    {
                        var index = existing.Orders.ToList().FindIndex(x => x.Mnp != null);
                        if (index >= 0)
                        {
                            process.Orders.ElementAt(0).Mnp.Id = existing.Orders.ElementAt(index).Mnp.Id;
                        }
                    }
                }

                existing = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process, existing);

                this.bookingReposiotry.ClearChangeTracker();

                this.ApplySelection(process, existing);

                // ToDo: check why
                // 2021-10-13 sm added just for bookService, because the Map/Update does not add the incomming order to DB
                if (!hasOrders
                    && (process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.bookService) || process.HasActivationType(Easy.Domain.Common.Enums.EActivationType.removeService)))
                {
                    await this.orderRepository.Add(existing.Orders.ElementAt(0));
                }

                // v.g. 20220617 update customer and bellow mnp table upon process update(from contract screen back to cust data and next to contract preview again)
                // probably the best will be set the state to modified to all entities and do savechanges once
                // in the mnprepo we will update the mnp in all orders even tho for now easy DOES NOT support multi porting
                await this.bookingReposiotry.Update(existing);
                await this.customerRepository.Update(existing.Customer);

                if (existing.Customer.Payment != null)
                {
                    await this.paymentRepository.Update(existing.Customer.Payment);
                }

                existing.Orders.ToList().ForEach(x =>
                 {
                     if (x.ActivationType == Easy.Domain.Common.Enums.EActivationType.portDefault
                     || x.ActivationType == Easy.Domain.Common.Enums.EActivationType.belatedPorting
                     || x.ActivationType == Easy.Domain.Common.Enums.EActivationType.partnerCardPortation)
                     {
                         this.mnpRepository.Update(x.Mnp);
                     }
                 });
            }

            return process;
        }

        private void Preserve(
            ProcessDTO process,
            Process existing)
        {
            var removed = existing.Orders.Where(x => !process.Orders.Select(x => x.Id).Contains(x.Id)).ToList();

            foreach (var o in removed)
            {
                this.orderRepository.Remove(o);
            }

            var added = process.Orders.Where(x => !existing.Orders.Select(x => x.Id).Contains(x.Id)).ToList();

            foreach (var o in added)
            {
                this.orderRepository.Add(MappingProfile.MapperInstance.Map<Order>(o));
            }

            foreach (var o in existing.Orders)
            {
                var source = process.Orders.Where(x => x.Id == o.Id).FirstOrDefault();

                if (source != null)
                {
                    source.Products = o.Products;
                }
            }
        }

        private void ApplySelection(ProcessDTO source, Process target)
        {
            if (source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.login || source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.bookService)
            {
                return;
            }

            foreach (var order in source.Orders)
            {
                var oo = target.Orders.First(x => x.Id == order.Id);

                // remove products whcih are no more part of the order
                if (oo.Products != null && oo.Products.Count > 0)
                {
                    for (int i = oo.Products.Count - 1; i >= 0; i--)
                    {
                        var p = oo.Products.ElementAt(i);

                        var stillOrdered = order.Selection.Children.Where(x => x.Id == p.ProductId).FirstOrDefault();

                        if (stillOrdered == null)
                        {
                            oo.Products.Remove(p);
                        }
                    }
                }

                foreach (var product in order.Selection.Children)
                {
                    if (oo.Products == null)
                    {
                        oo.Products = new List<Light.Easy.Booking.Domain.Product>();
                    }

                    var targetProduct = oo.Products.Where(x => x.ProductId == product.Id).FirstOrDefault();

                    // product is not present
                    if (targetProduct == null)
                    {
                        targetProduct = new Light.Easy.Booking.Domain.Product()
                        {
                            ProductId = product.Id,
                            HardwareId = product.Children[0].Id,
                            Options = new List<Light.Easy.Booking.Domain.Option>()
                        };

                        oo.Products.Add(targetProduct);
                    }
                    else
                    {
                        // remove options whcih are no more part of the order
                        if (targetProduct.Options != null && targetProduct.Options.Count > 0)
                        {
                            for (int i = targetProduct.Options.Count - 1; i >= 0; i--)
                            {
                                var p = targetProduct.Options.ElementAt(i);

                                var stillOrdered = product.Children[0].Children.Where(x => x.Id == p.OptionId).FirstOrDefault();

                                if (stillOrdered == null)
                                {
                                    targetProduct.Options.Remove(p);
                                }
                            }
                        }
                    }

                    foreach (var option in product.Children[0].Children)
                    {
                        var targetOption = targetProduct.Options.Where(x => x.OptionId == option.Id).FirstOrDefault();

                        // not found so add
                        if (targetOption == null)
                        {
                            targetProduct.Options.Add(new Light.Easy.Booking.Domain.Option()
                            {
                                OptionId = option.Id
                            });
                        }
                    }
                }
            }
        }

        private async Task<Process> GetProcess(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Mnp)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Documents)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Contract)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Products)
                        .ThenInclude(x => x.Options)

                // .Include(x => x.orders)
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
            var o = await this.orderRepository.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Contract)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            var oo = MappingProfile.MapperInstance.Map<OrderDTO>(o);

            var c = await this.contractRepository.Query()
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

        public async Task<ContractDTO> AddContractToOrderAsync(
            OrderDTO order,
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
            {
                await this.contractRepository.Add(c);
            }
            else
            {
                await this.contractRepository.Update(c);
            }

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
                c.BookedProduct.Options = new List<Light.Easy.Booking.Domain.Option>();
            }

            var o = MappingProfile.MapperInstance.Map<Light.Easy.Booking.Domain.Option>(option);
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
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.orderRepository.Add(this.mapper.Map<Order>(order)));
            }
            else
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.mapper.Map<Order>(order));
            }
        }

        public IEnumerable<ActivationType> GetActivationTypes() => this.bookingDbContext.ActivationType.ToList();

        public IEnumerable<BusinessCase> GetBysinessCaseTypes() => this.bookingDbContext.BusinessCase.ToList();

        public IEnumerable<PortationType> GetPortationTypes() => this.bookingDbContext.PortationType.ToList();
    }
}
