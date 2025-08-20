namespace Light.Easy.Booking.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.Booking.DataAccess;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Booking.Domain.Filter;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Attributes;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Filter;
    using Light.Easy.Domain.Shared.Utils.Mongo;
    using Light.Easy.Domain.Web.Attributes;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.EPM.Domain;
    using Light.Easy.Web.Support.Abstractions;
    using MassTransit;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using MongoDB.Driver;
    using Newtonsoft.Json;
    using OfficeOpenXml;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    public class BookingService : IBookingService
    {
        private readonly IBookingRepository bookingReposiotry;
        private readonly IOrderRepository orderRepository;
        private readonly IContractRepository contractRepository;
        private readonly ICustomerRepository customerRepository;
        private readonly IOptionRepository optionRepository;
        private readonly IOrderConfigRepository orderConfigRepository;
        private readonly IOrderHistoryRepository orderHistoryRepository;
        private readonly IPaymentRepository paymentRepository;
        private readonly IMapper mapper;
        private readonly IConfiguration configuration;
        private readonly ICmSupportCache cmSupportCache;
        private readonly IDigitalSignArchiveRepository digitalSignArchiveRepository;
        private readonly BookingDbContext bookingDbContext;
        private readonly ICache cache;
        private readonly IMongoService mongoService;
        private readonly IBus bus;
        private readonly GlobalEpmCache epmCache;
        private readonly ITmFacade tmFacade;
        private readonly ILogger<BookingService> logger;

        public BookingService(
            IBookingRepository bookingReposiotry,
            IOrderRepository orderReposiotry,
            IMapper mapper,
            IConfiguration configuration,
            IContractRepository contractRepository,
            ICustomerRepository customerRepository,
            IOptionRepository optionRepository,
            IOrderConfigRepository orderConfigRepository,
            IOrderHistoryRepository orderHistoryRepository,
            IPaymentRepository paymentRepository,
            BookingDbContext bookingDbContext,
            IMongoService mongoService,
            IDigitalSignArchiveRepository digitalSignArchiveRepository,
            ICache cache,
            IBus bus,
            ITmFacade tmFacade,
            ILogger<BookingService> logger)
        {
            this.bookingReposiotry = bookingReposiotry;
            this.orderRepository = orderReposiotry;
            this.contractRepository = contractRepository;
            this.customerRepository = customerRepository;
            this.optionRepository = optionRepository;
            this.orderConfigRepository = orderConfigRepository;
            this.orderHistoryRepository = orderHistoryRepository;
            this.paymentRepository = paymentRepository;
            this.configuration = configuration;
            this.digitalSignArchiveRepository = digitalSignArchiveRepository;
            this.cache = cache;
            this.mongoService = mongoService;
            this.bus = bus;
            this.logger = logger;

            this.epmCache = new GlobalEpmCache(this.cache);
            this.cmSupportCache = CmSupportCache.CreateInstance(this.cache, this.mongoService, this.configuration);
            this.mapper = mapper;
            this.bookingDbContext = bookingDbContext;
            this.tmFacade = tmFacade;
        }

        public async Task<ProcessDTO> Auto(ProcessDTO process)
        {
            var existing = await this.GetProcess(process.Id);

            var postDelete = new List<object>();

            if (existing == null)
            {
                var p = MappingProfile.MapperInstance.Map<Process>(process);

                // var spd = MappingProfile.MapperInstance.Map<Process>(process);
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

                // Transaction Manager Entry Point
                // this.tmFacade.AddTransactionsForProcess(process);
            }
            else
            {
                var newone = MappingProfile.MapperInstance.Map<ProcessDTO, Process>(process);

                existing = MappingProfile.MapperInstance.Map(process, existing);

                this.PrepareDifferences(postDelete, newone, existing);

                postDelete = this.ApplySelection(postDelete, process, existing);

                this.PrepareProcessWithChilds(existing);

                await this.bookingReposiotry.Update(existing);

                if (postDelete.Count > 0)
                {
                    foreach (var o in postDelete)
                    {
                        this.bookingDbContext.Remove(o);
                    }

                    await this.bookingDbContext.SaveChangesAsync();
                }

                // Transaction Manager Entry Point
                // this.tmFacade.UpdateTransactionsForProcess(process);
            }

            return process;
        }

        public async Task TrackSupport(ProcessDTO process)
        {
            await this.cmSupportCache.Process(process);
        }

        public async Task<IEnumerable<DigitalSignArchive>> GetDigitalSignArchives()
        {
            return await this.bookingDbContext.DigitalSignArchives.ToListAsync();
        }

        public async Task<ProcessDTO> Initiate(Guid orderId)
        {
            var order = await this.orderRepository.Query()
                .FirstOrDefaultAsync(x => x.Id == orderId)
                ?? throw new EasyException(ErrorCodes.Booking.OrderNotExist);

            var process = await this.GetProcess(order.ProcessId);
            var processDto = MappingProfile.MapperInstance.Map<ProcessDTO>(process);

            processDto.Orders.ForEach(o =>
                o.Selection = process.Orders.First(x => x.Id == o.Id).GetTree());

            processDto.ProcessOrder = order.Id;

            return processDto;
        }

        public static LogContextBase GetLogContext(string group) => new LogContextBase(Constants.LogEvents.Booking, group);

        public async Task<LinqFilterResponse> LinqFilter(ProcessFilterCriteria model)
        {
            var query = this.bookingDbContext.Process
                .Where(x => x.Creator.Contains(model.Needle ?? string.Empty))
                .OrderByDescending(x => x.Created)
                .Select(x => new LinqProcessFilterModel
                {
                    Date = x.Created,
                    Void = x.Creator,
                    Orders = x.Orders.Select(order => MappingProfile.MapperInstance.Map<OrderBoDTO>(order)).ToList()
                });

            var all = await query.CountAsync();

            model.Paging.All = all;

            var result = new LinqFilterResponse
            {
                Data = new List<ILinqFilterResponseModel>(),
                Paging = new Pagination { All = model.Paging.All, PageSize = model.Paging.PageSize, Start = model.Paging.Start }
            };

            if (model.Paging.Start == 0)
            {
                model.Paging.Start = 1;
            }

            if (model.Sort == null || !model.Sort.Any())
            {
                // No sorting
                await query
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .OrderByDescending(x => x.Date)
                    .ForEachAsync(processDto =>
                    {
                        var linqProcessFilterModel = MappingProfile.MapperInstance.Map<LinqProcessFilterModel>(processDto);
                        result.Data.Add(linqProcessFilterModel);
                    });
            }
            else
            {
                // Sorting
                var sort = model.Sort.First();

                IOrderedQueryable<LinqProcessFilterModel> final = this.GetOrderedQuery(query, sort, true);

                for (int i = 1; i < model.Sort.Count(); i++)
                {
                    sort = model.Sort.ElementAt(i);
                    final = this.GetOrderedQuery(final, sort);
                }

                await final
                    .Skip(model.Paging.Start - 1)
                    .Take(model.Paging.PageSize)
                    .OrderBy(x => x.Date)
                    .ForEachAsync(x => result.Data.Add(MappingProfile.MapperInstance.Map<LinqProcessFilterModel>(x)));
            }

            return result;
        }

        private IOrderedQueryable<LinqProcessFilterModel> GetOrderedQuery(IQueryable<LinqProcessFilterModel> query, Sort sort, bool mainSort = false)
        {
            switch (sort.Column.ToLower())
            {
                default:
                    if (mainSort)
                    {
                        return sort.Direction == ESortDirection.desc
                            ? query.OrderByDescending(x => x.Date)
                            : query.OrderBy(x => x.Date);
                    }
                    else
                    {
                        var orderedQuery = query as IOrderedQueryable<LinqProcessFilterModel>;
                        return sort.Direction == ESortDirection.desc
                            ? orderedQuery.ThenByDescending(x => x.Date)
                            : orderedQuery.ThenBy(x => x.Date);
                    }
            }
        }

        public void PrepareProcessWithChilds(object source)
        {
            if (source == null)
            {
                return;
            }

            PropertyInfo[] properties = source.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (typeof(IEnumerable<IDirty>).IsAssignableFrom(property.PropertyType))
                {
                    var v = property.GetValue(source) as IEnumerable<IDirty>;

                    if (v != null)
                    {
                        foreach (var i in v)
                        {
                            if (i == null)
                            {
                                continue;
                            }

                            if (this.Work(property.Name, i))
                            {
                                this.PrepareProcessWithChilds(i);
                            }
                        }
                    }

                    // System.Diagnostics.Trace.WriteLine("prop" + property.Name);
                }
                else if (typeof(IDirty).IsAssignableFrom(property.PropertyType))
                {
                    // is not marked as parent to prevent nested calls
                    if (property.GetValue(source) is IDirty i && AttributeHelper.GetAttribute<ParentAttribute>(property) == null)
                    {
                        if (this.Work(property.Name, i))
                        {
                            this.PrepareProcessWithChilds(i);
                        }
                    }
                }
            }
        }

        public void PrepareDifferences(List<object> forRemoval, object source, object target)
        {
            if (source == null || target == null)
            {
                return;
            }

            PropertyInfo[] properties = target.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                // is a parent reference from EF so skip it
                if (AttributeHelper.GetAttribute<ParentAttribute>(property) != null)
                {
                    continue;
                }

                if (typeof(IEnumerable<IDirty>).IsAssignableFrom(property.PropertyType))
                {
                    var vs = property.GetValue(source) as IEnumerable<IDirty>;
                    var vt = property.GetValue(target) as IEnumerable<IDirty>;

                    if (vs != null)
                    {
                        foreach (var i in vs)
                        {
                            if (i == null)
                            {
                                continue;
                            }

                            var j = vt.Where(x => x.GetId().ToString() == i.GetId().ToString()).FirstOrDefault();

                            // has to be in the list
                            if (j != null)
                            {
                                this.PrepareDifferences(forRemoval, i, j);
                            }
                        }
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
                        if (vt is IDirty vtd && vtd.IsNew)
                        {
                            vtd.Dirty = Easy.Domain.Common.Enums.EDirty.inserted;
                        }
                    }

                    System.Diagnostics.Trace.WriteLine("cur:" + property.Name);
                    this.PrepareDifferences(forRemoval, vs, vt);
                }
            }
        }

        public async Task<OrderHistoryDTO> AddOrderHistoryAsync(OrderHistoryDTO orderHistory, string ktmToken = "")
        {
            var result = MappingProfile.MapperInstance.Map<OrderHistoryDTO>(await this.orderHistoryRepository.Add(MappingProfile.MapperInstance.Map<OrderHistory>(orderHistory)));

            // Transaction Manager Entry Point
            this.tmFacade.AddOrderHistory(result, ktmToken);

            return result;
        }

        public async Task<OrderDTO> GetOrderAsync(Guid id)
        {
            // 2023-08-30 sm => join Contract/Customer added for Ds.Confirm.
            // 2023-08-30 sm => join products etc.
            var o = await this.orderRepository.Query()
                .Where(x => x.Id == id)
                .Include(x => x.Contract)
                    .ThenInclude(x => x.Customer)
                .Include(x => x.Products)
                    .ThenInclude(x => x.Options)
                .Include(x => x.Config)
                .Include(x => x.Documents)
                .Include(x => x.History)
                .Include(x => x.Contract)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (o == null)
            {
                throw new EasyException(ErrorCodes.Booking.OrderNotExist);
            }

            var oo = MappingProfile.MapperInstance.Map<OrderDTO>(o);

            var pp = await this.bookingDbContext.Process
                .Where(x => x.Id == o.ProcessId)
                .Select(x => new { Creator = x.Creator, ProcessId = x.Id, CsInitiateId = x.CsInitiateId })
                .FirstOrDefaultAsync();

            // 2023-12-21 sm: creator
            oo.Creator = pp.Creator;

            // 2023-12-12 sm: recheck with ml.
            // 2023-12-19 sm: switched to processId
            oo.ContractSummaryId = pp.ProcessId.ToString();

            // 2023-08-30 sm => fix in navigation property above solves the problem with missing contract. As fallback leave the code.
            if (o.Contract == null)
            {
                var c = await this.contractRepository
                    .Query()
                    .Where(x => x.OrderId == id)
                    .FirstOrDefaultAsync();

                if (c != null)
                {
                    oo.Contract = MappingProfile.MapperInstance.Map<ContractDTO>(c);
                }
            }

            return oo;
        }

        public async Task<ProcessDTO> GetProcessAsync(Guid id)
        {
            var p = await this.GetProcess(id);

            if (p != null)
            {
                return MappingProfile.MapperInstance.Map<ProcessDTO>(p);
            }

            throw new EasyException(ErrorCodes.Booking.ProcessNotExist);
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

        public async Task<OrderDocumentsDTO> AddDocumentsToOrderAsync(OperationContext context)
        {
            var model = context.Model as OrderDocumentsDTO;

            var o = await this.orderRepository.AddDocuments(
                model.Id,
                context.Principal.Username,
                model.Documents.Select(x => MappingProfile.MapperInstance.Map<Easy.Domain.Shared.Models.Document>(x)).ToList());

            model.Documents.ForEach(x =>
            {
                this.logger.Information($"Add document to order: {x.Name} -> {model.Id}", BookingService.GetLogContext(model.Id.ToString()));
            });

            return model;
        }

        public async Task<OrderDTO> AddDocumentToOrderAsync(IAddDocumentToOrder model)
        {
            var doc = model.document;

            var o = await this.orderRepository.AddDocuments(model.orderId, model.username, doc.SingleToList());

            this.logger.Information($"Add document to order: {doc.Name} -> {model.orderId}", BookingService.GetLogContext(model.orderId.ToString()));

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
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.orderRepository.Add(this.mapper.Map<Order>(order)));
            }
            else
            {
                return MappingProfile.MapperInstance.Map<OrderDTO>(this.mapper.Map<Order>(order));
            }
        }

        [Easy3]
        /// <summary>
        /// Function will be used temptorary just to transfer some data from E3 in order to confirm Ds sessions.
        /// </summary>
        /// <param name="contract"><see cref="UpdateContractRequestDTO"/>.</param>
        /// <returns>Nothing special.</returns>
        /// <exception cref="EasyException">Different checks.</exception>
        public async Task UpdateContract(UpdateContractRequestDTO model)
        {
            if (string.IsNullOrWhiteSpace(model.ContractId))
            {
                throw new EasyException(ErrorCodes.Booking.ContractIdNotProvided);
            }

            if (model.BrandId == BrandKeys.Vodafone && model.Config.IsNullOrEmpty())
            {
                throw new EasyException(ErrorCodes.Booking.MsisdnNotProvided);
            }

            var order = await this.orderRepository
                .Query()
                .Include(c => c.Contract)
                    .ThenInclude(c => c.Customer)
                .Include(c => c.Config)
                .FirstOrDefaultAsync(c => c.Id == model.OrderId);

            if (order == null)
            {
                throw new EasyException(ErrorCodes.Booking.OrderNotFound);
            }

            var process = await this.bookingReposiotry
                .Query()
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == order.ProcessId);

            if (process.Customer == null)
            {
                throw new EasyException(ErrorCodes.Booking.CustomerNotFound);
            }

            if (model.CustomerId != null && string.IsNullOrEmpty(process.Customer.CustomerId))
            {
                process.Customer.CustomerId = model.CustomerId;

                await this.bookingReposiotry.Update(process);
            }

            // 2025-06-03 sm ensyure eposid is there.
            if (!string.IsNullOrEmpty(model.EposId) && (string.IsNullOrEmpty(order.EposId) || order.EposId != model.EposId))
            {
                order.EposId = model.EposId;
            }

            if (order.Contract == null)
            {
                order.Contract = new Contract()
                {
                    OrderId = order.Id,
                    ContractId = model.ContractId,
                    RemoteCustomerId = model.CustomerId, // 2023-10-20 sm customer added
                    BookingDate = model.BookingDate
                };
            }

            // 2025-04-04 sm: added vfb for the auto DS confirm.
            if (model.BrandId == BrandKeys.Vodafone || model.BrandId == BrandKeys.VodafoneBusiness)
            {
                foreach (var c in model.Config)
                {
                    var cc = order.Config.Where(x => x.Sim == c.Sim).FirstOrDefault();

                    if (cc == null)
                    {
                        cc = new OrderConfig()
                        {
                            OrderId = order.Id,
                            Msisdn = c.Msisdn,
                            Sim = c.Sim
                        };
                    }
                    else
                    {
                        cc.Msisdn = c.Msisdn;
                    }

                    if ((order.Config == null) || (order.Config != null && order.Config.Count == 0))
                    {
                        order.Config.Add(cc);
                    }
                }
            }

            await this.orderRepository.Update(order);
        }

        public async Task<ArchiveResponse> Archive(ProcessDTO process)
        {
            string fileName = "process.json";
            await File.WriteAllTextAsync(fileName, JsonConvert.SerializeObject(process));

            var zipName = $"{process.Creator.Replace("-", string.Empty)}-{DateTime.Now.ToString(Defaults.UniqueDateTime)}{Constants.FileExtension.DotZip}";
            using (var zipFile = File.Create(zipName))
            {
                using var archive = new ZipArchive(zipFile, ZipArchiveMode.Create, false);
                var zipEntry = archive.CreateEntryFromFile(fileName, Path.GetFileName(fileName));
            }

            var zipData = await File.ReadAllBytesAsync(zipName);

            File.Delete(fileName);
            File.Delete(zipName);

            return new ArchiveResponse
            {
                FileName = zipName,
                Data = zipData,
            };
        }

        public async Task<DigitalSignArchiveResponse> FilterDsArchive(DigitalSignArchiveFilterCriteria model)
        {
            if (model.Paging.Start == 0)
            {
                model.Paging.Start = 1;
            }

            model.Needle ??= string.Empty;

            var query = this.digitalSignArchiveRepository
                 .Query()
                 .Where(x =>
                     (
                         string.IsNullOrEmpty(model.Needle) ||
                         x.Creator.Contains(model.Needle) ||
                         x.RemoteOrderId.Contains(model.Needle) ||
                         x.Msisdn.Contains(model.Needle)) &&
                     x.Creator.Contains(model.Creator ?? string.Empty) &&
                     (model.ActivationType == null || x.ActivationType == model.ActivationType) &&
                     (model.BusinessCase == null || x.BusinessCase == model.BusinessCase) &&
                     (model.Brand == null || x.Brand == model.Brand) &&
                     (model.Status == null || x.StatusId == model.Status) &&
                     (model.CreateDateDate == null || x.CreateDate.Date == model.CreateDateDate.Value.Date))
                 .OrderBy(o => o.Id);

            var archives = await query
                            .Skip(model.Paging.Start - 1)
                            .Take(model.Paging.PageSize)
                            .ToListAsync();

            model.Paging.All = await query.CountAsync();

            return new DigitalSignArchiveResponse
            {
                Paging = model.Paging,
                DigitalSignArchives = archives.Select(MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>).ToList(),
            };
        }

        public async Task UpdateDsArchiveDownloadedInfo(Guid orderId, DateTime downloadedOn)
        {
            var archive = await this.digitalSignArchiveRepository
                .Query()
                .FirstOrDefaultAsync(x => x.OrderId == orderId) ?? throw new EasyException(ErrorCodes.Booking.OrderNotFound);

            archive.Downloaded = downloadedOn;

            await this.digitalSignArchiveRepository.Update(archive);
        }

        public async Task ImportOrderStateCable(List<ExcelRangeBase> records)
        {
            List<string?> values = new List<string?>();

            foreach (var record in records)
            {
                values.Add(record.Value?.ToString());
                if (values.Count < 6) continue;

                var importOrderState = new OrderStateCable
                {
                    Stack = values[0],
                    BackendCode = values[1],
                    MappingLayer = values[2],
                    MHVFrontendLabel = values[3],
                    VFEasyFrontendLabel = values[4],
                    Konditionenliste = values[5],
                };

                this.bookingDbContext.OrderStateCables.Add(importOrderState);
                this.bookingDbContext.SaveChanges();

                values.Clear();
            }
        }

        public async Task<IEnumerable<OrderStateCable>> Get() => await this.bookingDbContext.OrderStateCables.ToListAsync();

        public IEnumerable<ActivationType> GetActivationTypes() => this.bookingDbContext.ActivationType.ToList();

        public IEnumerable<BusinessCase> GetBysinessCaseTypes() => this.bookingDbContext.BusinessCase.ToList();

        public IEnumerable<PortationType> GetPortationTypes() => this.bookingDbContext.PortationType.ToList();

        public async Task<DigitalSignSkipReason> AddSkipReason(DigitalSignSkipReason skipReason)
        {
            await this.bookingDbContext.DigitalSignSkipReasons.AddAsync(skipReason);
            this.bookingDbContext.SaveChanges();

            return skipReason;
        }

        public async Task<DigitalSignSkipReason> AutoSkipReason(DigitalSignSkipReason skipReason)
        {
            var sr = await this.bookingDbContext.DigitalSignSkipReasons.Where(x => x.ContractId == skipReason.ContractId).FirstOrDefaultAsync();

            if (sr == null)
            {
                return await this.AddSkipReason(skipReason);
            }
            else
            {
                sr.SelectedReason = skipReason.SelectedReason;

                sr.Created = DateTime.Now;

                this.bookingDbContext.SaveChanges();

                return sr;
            }
        }

        public async Task SetEposId(Guid orderId, string eposId)
        {
            var order = await this.orderRepository.GetByKey(orderId);
            order.EposId = eposId;
            await this.bookingDbContext.SaveChangesAsync();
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
                // .Include(x => x.Orders)
                //    .ThenInclude(x => x.MnpCustomer)
                // .Include(x => x.Orders)
                //    .ThenInclude(x => x.AccessOwner)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.DeliverySite)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.InstallationSite)
                .Include(x => x.Orders)
                    .ThenInclude(x => x.Products)
                        .ThenInclude(x => x.Options)

                // 2023-07-10 sm -> moved below
                // .Include(x => x.Customer)
                //    .ThenInclude(x => x.Contracts)
                //        .ThenInclude(x => x.BookableProducts)
                //            .ThenInclude(x => x.Options)
                // .Include(x => x.Customer)
                //    .ThenInclude(x => x.Contracts)
                //        .ThenInclude(x => x.BookedProduct)
                //            .ThenInclude(x => x.Options)
                // .Include(x => x.Customer)
                //    .ThenInclude(x => x.Payment)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Evn)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Identification)
                .Include(x => x.Customer)
                    .ThenInclude(x => x.Consent);

            if (q.Count() != 1)
                return null;

            q.Include(x => x.Customer)
                .ThenInclude(x => x.Payment)
                    .Load();

            q.Include(x => x.Customer)
                .ThenInclude(x => x.Contracts)
                    .ThenInclude(x => x.BookableProducts)
                        .ThenInclude(x => x.Options);

            q.Include(x => x.Customer)
                .ThenInclude(x => x.Contracts)
                    .ThenInclude(x => x.BookedProduct)
                        .ThenInclude(x => x.Options);

            Process p = await q.FirstOrDefaultAsync();

            foreach (var o in p.Orders)
            {
                if (o.MnpCustomerId.HasValue)
                {
                    o.MnpCustomer = await this.customerRepository.Query().Where(x => x.Id == o.MnpCustomerId.Value).FirstOrDefaultAsync();
                }

                if (o.AccessOwnerId.HasValue)
                {
                    o.AccessOwner = await this.customerRepository.Query().Where(x => x.Id == o.AccessOwnerId.Value).FirstOrDefaultAsync();
                }
            }

            this.bookingReposiotry.ClearChangeTracker();

            return p;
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
            // how it used to be vg 2023012
            // if (source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.login || source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.bookService)
            // {
            //    return null;
            // }
            if (source.BusinessCase == Easy.Domain.Common.Enums.EBusinessCase.login)
            {
                return null;
            }

            void AddOptions(Product target, List<Easy.Domain.Shared.Models.Tree> source, string parent = null)
            {
                foreach (var option in source)
                {
                    var targetOption = target.Options.Where(x => x.OptionId == option.Id).FirstOrDefault();

                    // not found so add
                    if (targetOption == null)
                    {
                        target.Options.Add(new Option()
                        {
                            Dirty = Easy.Domain.Common.Enums.EDirty.inserted,
                            OptionId = option.Id,
                            ParentId = parent
                        });
                    }

                    if (option.Children != null && option.Children.Count > 0)
                    {
                        AddOptions(target, option.Children, option.Id);
                    }
                }
            }

            // todo: (2024-08-16 sm) -> check why crashing in epm
            async void AddHardware(Product target, IList<Tree> options)
            {
                return;

                var brand = (await this.epmCache.GetBrands<BrandEPM>()).FirstOrDefault(x => x.Id == BrandKeys.Cable2 || x.Id == BrandKeys.Cable);

                foreach (var o in options)
                {
                    var oo = brand.Hardware.Where(x => x.Id == o.Id).FirstOrDefault();

                    if (oo != null)
                    {
                        target.HardwareId = oo.Id;

                        break;
                    }
                }
            }

            foreach (var order in source.Orders)
            {
                var oo = target.Orders.First(x => x.Id == order.Id);

                // dont touch allready booked
                if (!oo.CanUpdate)
                {
                    continue;
                }

                // remove products whcih are no more part of the order
                if (oo.Products != null && oo.Products.Count > 0)
                {
                    for (int i = oo.Products.Count - 1; i >= 0; i--)
                    {
                        var p = oo.Products.ElementAt(i);

                        var stillOrdered = order.Selection.Children.Where(x => x.Id == p.ProductId).FirstOrDefault();

                        // allways remove the complete product with options etc. since its difficult to maintain the tree structure
                        if (true) // stillOrdered == null)
                        {
                            oo.Products.Remove(p);

                            forRemoval.Add(p);
                        }
                    }
                }

                foreach (var product in order.Selection.Children)
                {
                    if (oo.Products == null)
                    {
                        oo.Products = new List<Product>();
                    }

                    var targetProduct = oo.Products.Where(x => x.ProductId == product.Id).FirstOrDefault();

                    // product is not present
                    if (targetProduct == null)
                    {
                        targetProduct = new Product()
                        {
                            Dirty = Easy.Domain.Common.Enums.EDirty.inserted,
                            ProductId = product.Id,

                            // OrderId = oo.Id,
                            HardwareId = product.Children != null && product.Children.Count > 0 ? product.Children[0].Id : string.Empty, // g.p. In some cases there are no products, e.g. Vodafone TV Connect
                            Options = new List<Option>()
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

                    // assign the correct hardwar eto the product.
                    if (order.BrandId == BrandKeys.Cable || order.BrandId == BrandKeys.Unity)
                    {
                        AddHardware(targetProduct, product.Children);
                    }

                    // for cable all eements are childs of the main product, otherwiese product->hardware->options
                    AddOptions(targetProduct, order.BrandId == BrandKeys.Cable || order.BrandId == BrandKeys.Unity ? product.Children : product.Children[0].Children);
                }

                // this.orderRepository.Update(oo);
            }

            return forRemoval;
        }

        private bool Work(string prop, object o)
        {
            // if ("Products".Split(';').Contains(prop))
            //    return false;
            System.Diagnostics.Trace.WriteLine("work:" + o.GetType());
            this.bookingDbContext.Modify(o);

            return true;
        }
    }
}
