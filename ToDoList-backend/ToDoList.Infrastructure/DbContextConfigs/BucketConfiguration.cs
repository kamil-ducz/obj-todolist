using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Newtonsoft.Json;
using ToDoList.Domain.Models;

namespace ToDoList.Infrastructure.DbContextConfigs;

public class BucketConfiguration : IEntityTypeConfiguration<Bucket>
{
    public void Configure(EntityTypeBuilder<Bucket> builder)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "DataPopulation", "bucket-population-data.json");

        if (!File.Exists(filePath))
        {
            return;
        }

        var json = File.ReadAllText(filePath);
        var bucketsData = JsonConvert.DeserializeObject<List<Bucket>>(json);

        if (bucketsData is { Count: > 0 })
        {
            builder.HasData(bucketsData);
        }
    }
}
