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

    public class BookingService : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IOrderRepository orderRepository;
        private readonly IContractRepository contractRepository;
        private readonly ICustomerRepository customerRepository;
        private readonly IOptionRepository optionRepository;
        private readonly IMapper mapper;

        public BookingService(IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper,
            IContractRepository contractRepository,
            ICustomerRepository customerRepository)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderRepository = orderReposiotry;
            this.contractRepository = contractRepository;
            this.customerRepository = customerRepository;
            this.mapper = mapper;
        }

        public ProcessDTO Auto1(ProcessDTO process)
        {
            var p = MappingProfile.MapperInstance.Map<Process>(process);

            this.bookingReposiotry.Add(p);

            return process;
        }

        public async Task<ProcessDTO> Auto(ProcessDTO process)
        {
            var existing = await this.GetProcess(process.id);

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);

                this.ApplySelection(process, p);

                this.bookingReposiotry.Add(p);
            }
            else
            {
                this.Preserve(process, existing);

                existing = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process, existing);

                this.bookingReposiotry.Flush();

                this.ApplySelection(process, existing);

                this.bookingReposiotry.Update(existing);
            }

            return process;
        }

        private void Preserve(ProcessDTO process, Process existing) {
            foreach (var o in existing.orders)
            {
                var source = process.orders.Where(x => x.id == o.id).FirstOrDefault();

                if (source != null)
                {
                    source.products = o.products;
                }
            }
        }

        private void ApplySelection(ProcessDTO source, Process target) {
            if (source.businessCase == Easy.Domain.Common.Enums.EBusinessCase.login)
                return;

            foreach (var order in source.orders)
            {
                var oo = target.orders.First(x => x.id == order.id);

                // remove products whcih are no more part of the order
                if(oo.products != null && oo.products.Count > 0) 
                    for (int i = oo.products.Count - 1; i >= 0; i--)
                    {
                        var p = oo.products.ElementAt(i);

                        var stillOrdered = order.selection.children.Where(x => x.id == p.productId).FirstOrDefault();

                        if (stillOrdered == null)
                            oo.products.Remove(p);
                    }

                foreach (var product in order.selection.children)
                {
                    if (oo.products == null)
                        oo.products = new List<Product>();

                    var targetProduct = oo.products.Where(x => x.productId == product.id).FirstOrDefault();

                    // product is not present
                    if (targetProduct == null)
                    {
                        targetProduct = new Product()
                        {
                            productId = product.id,
                            hardwareId = product.children[0].id,
                            options = new List<Option>()
                        };

                        oo.products.Add(targetProduct);
                    }
                    else
                    {
                        // remove options whcih are no more part of the order
                        if(targetProduct.options != null && targetProduct.options.Count > 0)
                            for (int i = targetProduct.options.Count - 1; i >= 0; i--)
                            {
                                var p = targetProduct.options.ElementAt(i);

                                var stillOrdered = product.children[0].children.Where(x => x.id == p.optionId).FirstOrDefault();

                                if (stillOrdered == null)
                                    targetProduct.options.Remove(p);
                            }
                    }

                    foreach (var option in product.children[0].children)
                    {
                        var targetOption = targetProduct.options.Where(x => x.optionId == option.id).FirstOrDefault();

                        // not found so add
                        if (targetOption == null)
                            targetProduct.options.Add(new Option()
                            {
                                optionId = option.id
                            });
                    }
                }
            }
        }

        private async Task<Process> GetProcess(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.id == id)
                .Include(x => x.orders)
                    .ThenInclude(x => x.documents)
                .Include(x => x.orders)
                    .ThenInclude(x => x.products)
                        .ThenInclude(x => x.options)
                //.Include(x => x.orders)
                //    .ThenInclude(x => x.steps)
                .Include(x => x.customer)
                    .ThenInclude(x => x.contracts)
                        .ThenInclude(x => x.bookableProducts)
                            .ThenInclude(x => x.options)
                .Include(x => x.customer)
                    .ThenInclude(x => x.contracts)
                        .ThenInclude(x => x.bookedProduct)
                            .ThenInclude(x => x.options)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return p;
        }

        public async Task<ProcessDTO> GetProcessForExistingCustomerAsync(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.id == id)
                .Include(x => x.customer)
                    .ThenInclude(x => x.contracts)
                        .ThenInclude(x => x.bookableProducts)
                            .ThenInclude(x => x.options)
                .Include(x => x.customer)
                    .ThenInclude(x => x.contracts)
                        .ThenInclude(x => x.bookedProduct)
                            .ThenInclude(x => x.options)
                .FirstOrDefaultAsync();

            return MappingProfile.MapperInstance.Map<ProcessDTO>(p);
        }

        public async Task<ProcessDTO> GetProcessForNewCustomerAsync(Guid id)
        {
            var p = await this.bookingReposiotry.Query()
                .Where(x => x.id == id)
                .Include(x => x.customer)
                    .ThenInclude(x => x.payment)
                .Include(x => x.orders)
                    .ThenInclude(x => x.documents)
                .Include(x => x.orders)
                    .ThenInclude(x => x.steps)
                .FirstOrDefaultAsync();

            return MappingProfile.MapperInstance.Map<ProcessDTO>(p);
        }

        public async Task<OrderDTO> AddDocumentToOrderAsync(IAddDocumentToOrder model)
        {
            var o = await this.orderRepository.AddDocument(model.orderId, model.username, model.document);

            return MappingProfile.MapperInstance.Map<OrderDTO>(o);
        }

        public async Task<ContractDTO> AddContractToOrder(OrderDTO order,
            Action<Contract> apply)
        {
            var o = await this.orderRepository.GetEntityAsync(order.id); 

            Contract c = o.contract ?? new Contract() 
            { 
                created = DateTime.Now,
                orderId = order.id,
            };

            apply.Invoke(c);

            if(o.contract == null)
                this.contractRepository.Add(c);
            else 
                this.contractRepository.Update(c);

            return MappingProfile.MapperInstance.Map<ContractDTO>(c);
        }

        public async Task<ContractDTO> ConfirmContractAsync(ContractDTO contract) {
            var c = await this.contractRepository.GetEntityAsync(contract.id);

            MappingProfile.MapperInstance.Map<ContractDTO, Contract>(contract, c);

            c.bookingDate = DateTime.Now;

            this.contractRepository.Update(c);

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
            var c = await this.contractRepository.GetEntityAsync(contractId);

            if (c.bookedProduct.options == null)
            {
                c.bookedProduct.options = new List<Option>();
            }

            var o = MappingProfile.MapperInstance.Map<Option>(option);
            o.bookingDate = DateTime.Now;

            this.contractRepository.Update(c);

            return MappingProfile.MapperInstance.Map<ContractDTO>(c);
        }

        public ContractDTO GetContract(int contractId)
        {
            return MappingProfile.MapperInstance.Map<ContractDTO>(this.contractRepository.GetByKey(contractId));
        }

        public async Task<OrderDTO> GetOrderAsync(Guid id)
        {
            return MappingProfile.MapperInstance.Map<OrderDTO>(await this.orderRepository.GetEntityAsync(id));
        }

        public async Task<OrderDTO> CreateOrUpdateOrderAsync(OrderDTO order) {
            var o = await this.orderRepository.GetEntityAsync(order.id);

            if (o == null)
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.orderRepository.Add(mapper.Map<Order>(order)));
            }
            else
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(mapper.Map<Order>(order));
            }
        }
    }
}
