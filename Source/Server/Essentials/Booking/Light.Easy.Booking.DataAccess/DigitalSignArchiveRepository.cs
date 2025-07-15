namespace Light.Easy.Booking.DataAccess
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.DataAccess;
    using Light.Easy.Domain.Services.Mapping;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    public class DigitalSignArchiveRepository : EntityFrameworkReadWriteRepository<DigitalSignArchive, DbContext>, IDigitalSignArchiveRepository
    {
        private readonly DbContext dbContext;

        public DigitalSignArchiveRepository(BookingDbContext dbContext) => this.dbContext = dbContext;

        public BookingDbContext Context
        {
            get { return this.dbContext as BookingDbContext; }
        }

        public async Task<DigitalSignArchiveDTO> ModifyAsync(
            Guid orderId,
            string idnowOrderId,
            Action<DigitalSignArchive> apply)
        {
            var d = idnowOrderId.IsNullOrEmpty() ? await this.GetActiveByOrder(orderId) : await this.GetByRemote(idnowOrderId);

            apply?.Invoke(d);

            await this.Update(d);

            return MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(d);
        }

        public async Task<DigitalSignArchiveDTO> AutoAsync(DigitalSignArchiveDTO item)
        {
            var entity = await this.Create(item);

            await this.ResetOlder(item.OrderId, item.RemoteOrderId);

            return MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(entity);
        }

        private async Task ResetOlder(Guid orderId, string remoteOrderId) =>
            await this.Context.DigitalSignArchive
                .Where(d => d.OrderId == orderId && d.RemoteOrderId != remoteOrderId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(d => d.IsActive, false));

        public async Task<DigitalSignArchiveDTO> AutoAsync1(DigitalSignArchiveDTO item)
        {
            var entity = await this.GetByOrder(item.OrderId);

            if (entity != null)
            {
                MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO, DigitalSignArchive>(item, entity);

                await this.Update(entity);
            }
            else
            {
                entity = await this.Create(item);
            }

            return MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(entity);
        }

        public async Task<DigitalSignArchiveDTO> Load(Guid orderId) => MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(await this.GetByOrder(orderId));


        public async Task<DigitalSignArchiveDTO> Last(Guid orderId) => MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(await this.GetActiveByOrder(orderId));

        public async Task<DigitalSignArchive> GetByRemote(string remoteOrderId) => await (this.dbContext as BookingDbContext).DigitalSignArchives
                .Where(x => x.RemoteOrderId == remoteOrderId)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync();

        public async Task<IList<DigitalSignArchiveDTO>> GetOpen(Guid orderId) => await (this.dbContext as BookingDbContext).DigitalSignArchives
                .Where(x => x.OrderId == orderId && x.CancelDate == null)
                .OrderByDescending(x => x.CreateDate)
                .Select(x => MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(x))
                .ToListAsync();

        public async Task<DigitalSignArchive> GetActiveByOrder(Guid orderId) => await (this.dbContext as BookingDbContext).DigitalSignArchives
                .Where(x => x.OrderId == orderId && x.IsActive == true)
                .OrderByDescending(x => x.CreateDate)
                .FirstOrDefaultAsync();

        protected override DbContext GetDbContext() => this.dbContext;

        private async Task<DigitalSignArchive> GetByOrder(Guid orderId) => await (this.dbContext as BookingDbContext).DigitalSignArchives
                .Where(x => x.OrderId == orderId)
                .FirstOrDefaultAsync();

        private async Task<DigitalSignArchive> GetByRemoteInner(string remoteOrderId) => await (this.dbContext as BookingDbContext).DigitalSignArchives
            .Where(x => x.RemoteOrderId == remoteOrderId)
            .FirstOrDefaultAsync();

        private async Task<DigitalSignArchive> Create(DigitalSignArchiveDTO archive)
        {
            var arch = (await (this.dbContext as BookingDbContext).DigitalSignArchives.AddAsync(MappingProfile.MapperInstance.Map<DigitalSignArchive>(archive))).Entity;

            await this.dbContext.SaveChangesAsync();

            return arch;
        }
    }
}