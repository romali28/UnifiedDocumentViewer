using Keyloop.DocumentViewer.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keyloop.DocumentViewer.Infrastructure
    .Persistence.Configurations;

public class SearchHistoryConfiguration
    : IEntityTypeConfiguration<SearchHistory>
{
    public void Configure(
        EntityTypeBuilder<SearchHistory> builder)
    {
        builder.ToTable("SearchHistories", table =>
        {
            table.HasCheckConstraint(
                "CK_SearchHistories_VinLength",
                "length(Vin) = 17");
            table.HasCheckConstraint(
                "CK_SearchHistories_TotalDocuments",
                "TotalDocuments >= 0");
            table.HasCheckConstraint(
                "CK_SearchHistories_DurationMs",
                "DurationMs >= 0");
            table.HasCheckConstraint(
                "CK_SearchHistories_Status",
                "Status IN (1, 2, 3)");
        });

        builder.HasKey(history => history.Id);
        builder.Property(history => history.Id)
            .ValueGeneratedNever();
        builder.Property(history => history.Vin)
            .IsRequired()
            .HasMaxLength(17);
        builder.Property(history => history.SearchedAt)
            .IsRequired();
        builder.Property(history => history.TotalDocuments)
            .IsRequired();
        builder.Property(history => history.Status)
            .HasConversion<int>()
            .IsRequired();
        builder.Property(history => history.SalesSucceeded)
            .IsRequired();
        builder.Property(history => history.ServiceSucceeded)
            .IsRequired();
        builder.Property(history => history.DurationMs)
            .IsRequired();
        builder.HasIndex(history => history.Vin)
            .HasDatabaseName("IX_SearchHistories_Vin");
    }
}
