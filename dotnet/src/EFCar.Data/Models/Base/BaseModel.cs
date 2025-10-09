using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCar.Data.Models.Base;

public abstract class BaseModel
{
    // generated columns (private setter)
    public DateTime CreatedAt { get; private set; }

    protected static void ConfigureBase<T>(EntityTypeBuilder<T> entity)
        where T : BaseModel
    {
        // properties
        entity.Property(m => m.CreatedAt)
            .HasDefaultValueSql("now()");
        
        // indexes
        entity.HasIndex(m => m.CreatedAt);
    }
}