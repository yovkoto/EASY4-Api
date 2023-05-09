namespace Light.Easy.Shop.BusinessLogic
{
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Shop.Abstractions;
    using Light.Easy.Shop.DataAccess;
    using Light.Easy.Shop.Domain;
    using Light.Easy.Shop.Domain.DTO;
    using Light.Easy.Shop.Domain.Enums;
    using Light.Easy.Shop.Domain.Filter;
    using Light.Easy.Shop.Domain.RequestModels;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Security.Principal;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class OrderService : IOrderService
    {
        private readonly ShopDbContext dbContext;
        private readonly IOrderRepository mainRepository;
        private readonly IOrderProductRepository orderProductRepository;
        private readonly IProductService productService;
        public OrderService(IOrderRepository mainRepository,
            IOrderProductRepository orderProductRepository,
            IProductService productService,
            ShopDbContext dbContext)
        {
            this.dbContext = dbContext;
            this.mainRepository = mainRepository;
            this.orderProductRepository = orderProductRepository;
            this.productService = productService;
        }

        public async Task<ShopOrderDTO> Add(ShopOrderDTO entity)
        {
            var order = MappingProfile.MapperInstance.Map<Order>(entity);
            var addedOrder = await this.mainRepository.Add(order);

            foreach (var requestProduct in entity.Products)
            {
                var productEntity = await this.productService.GetByKeyRaw(requestProduct.Id);
                await this.orderProductRepository.Add(new OrderProduct
                {
                    OrderId = addedOrder.Id,
                    ProductId = productEntity.Id,
                    Price = requestProduct.Price,
                    Amount = requestProduct.Amount,
                });
            }


            return MappingProfile.MapperInstance.Map<ShopOrderDTO>(addedOrder);
        }

        public async Task<IEnumerable<ShopOrderDTO>> AddRange(IEnumerable<ShopOrderDTO> entities)
        {
            var orders = MappingProfile.MapperInstance.Map<IEnumerable<ShopOrderDTO>, IEnumerable<Order>>(entities);
            await this.mainRepository.AddRange(orders);
            return entities;
        }

        public async Task<ShopOrderDTO> ChangeOrderStatus(int id, ChangeOrderStatusRequest model)
        {
            var order = await this.GetById(id);

            order.StatusId = (int)model.StatusId;

            order.Text = model.Text;

            await this.mainRepository.Update(order);

            return MappingProfile.MapperInstance.Map<Order, ShopOrderDTO>(order);
        }

        public async void Clear() => await this.mainRepository.Clear();

        public async Task<OrderFilterResponse> Filter(IPrincipal principal, OrderFilterCriteria model)
        {
            var orderResponse = await this.mainRepository.Filter(principal, model);

            return await this.PrepareFilterData(orderResponse);
        }

        public async Task<IEnumerable<ShopOrderDTO>> Get()
        {
            var orders = await this.mainRepository.Get();
            return MappingProfile.MapperInstance.Map<IEnumerable<Order>, IEnumerable<ShopOrderDTO>>(orders);
        }

        public async Task<Order> GetById(int id) => await this.mainRepository
                .Query()
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

        public async Task<ShopOrderDTO> GetByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Shop.KeyNotProvided);
            }

            var all = keyValues
                .Where(x => x != null && int.TryParse(x.ToString(), out _))
                .Select(x => int.Parse(x.ToString()))
                .ToList();

            var order = await this.mainRepository
                  .Query()
                  .AsNoTracking()
                  .Include(o => o.Products)
                    .ThenInclude(p => p.Product)
                  .FirstOrDefaultAsync(x => all.Contains(x.Id));

            if (order == null)
            {
                throw new EasyException(ErrorCodes.Shop.OrderNotFound);
            }

            return MappingProfile.MapperInstance.Map<ShopOrderDTO>(order);
        }

        public async Task<IEnumerable<ShopOrderDTO>> GetByVoid(string _void)
        {
            if (_void == null)
            {
                throw new EasyException(ErrorCodes.Shop.VoidNotProvided);
            }

            var orders = await this.mainRepository
                .Query()
                .AsNoTracking()
                  .Include(o => o.Products)
                    .ThenInclude(p => p.Product)
                .Where(o => o.Void == _void)
                .Include(o => o.StatusType)
                .ToListAsync();

            return MappingProfile.MapperInstance.Map<IEnumerable<ShopOrderDTO>>(orders);
        }

        public async Task<OrderFilterResponse> PrepareFilterData(OrderFilterResponse model)
        {
            var ids = model.TempSet.Select(x => x.Id).ToList();

            var orders = await this.mainRepository
                .Query()
                .AsNoTracking()
                .Where(o => ids.Contains(o.Id))
                .ToListAsync();

            var sortedOrders = ids
                              .Select(id => orders.SingleOrDefault(o => o.Id == id))
                              .Where(o => o != null)
                              .ToList();

            model.Orders = MappingProfile.MapperInstance.Map<List<ShopOrderDTO>>(sortedOrders);

            model.Orders.ForEach(x => x.ProductsCount = model.TempSet.First(y => y.Id == x.Id).ProductsCount);

            model.Orders.ForEach(x =>
            {
                var found = model.TempSet.First(y => y.Id == x.Id);
                x.ProductsCount = found.ProductsCount;
                x.RegionId = found.RegionId;
            });

            return model;
        }

        public async Task Remove(ShopOrderDTO entity)
        {
            var order = MappingProfile.MapperInstance.Map<Order>(entity);
            await this.mainRepository.Remove(order);
        }

        public async Task RemoveByKey(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0)
            {
                throw new EasyException(ErrorCodes.Shop.KeyNotProvided);
            }

            var existing = await this.mainRepository.GetByKey(keyValues);

            if (existing == null)
            {
                throw new EasyException(ErrorCodes.Shop.OrderNotFound);
            }

            await this.mainRepository.Remove(existing);
        }

        public async Task Update(ShopOrderDTO entity)
        {
            var originalOrder = await this.GetByKey(entity.Id);

            if (originalOrder == null)
            {
                throw new EasyException(ErrorCodes.Shop.OrderNotFound);
            }

            var order = MappingProfile.MapperInstance.Map<Light.Easy.Shop.Domain.Order>(entity);

            await this.mainRepository.Update(MappingProfile.MapperInstance.Map<Light.Easy.Shop.Domain.Order>(originalOrder), order, typeof(ShopOrderDTO));
        }
    }
}
