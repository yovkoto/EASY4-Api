namespace Light.Easy.Web.Log.DataAccess.ModelsConfiguration
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.Log.Domain;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class JournalTypesConfiguration : IEntityTypeConfiguration<JournalType>
    {
        public void Configure(EntityTypeBuilder<JournalType> builder)
        {
            builder.ToTable(nameof(JournalType), EntityShemas.TypeSchema);

            builder.HasKey(t => t.Id);

            builder.HasData(
                new JournalType { Id = (int)EJournalType.BookingPrint, Name = EJournalType.BookingPrint.ToString() },
                new JournalType { Id = (int)EJournalType.BookingConfirm, Name = EJournalType.BookingConfirm.ToString() },
                new JournalType { Id = (int)EJournalType.Login, Name = EJournalType.Login.ToString() },
                new JournalType { Id = (int)EJournalType.Exception, Name = EJournalType.Exception.ToString() },
                new JournalType { Id = (int)EJournalType.AddAccountFromProvis, Name = EJournalType.AddAccountFromProvis.ToString() },
                new JournalType { Id = (int)EJournalType.NewUserAdded, Name = EJournalType.NewUserAdded.ToString() }
                );
        }
    }
}
