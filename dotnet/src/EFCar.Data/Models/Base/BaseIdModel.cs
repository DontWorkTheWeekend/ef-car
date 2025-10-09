using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCar.Data.Models.Base;

public abstract class BaseIdModel : BaseModel
{
    // key (private setter)
    public Guid Id { get; private set; }
    
    protected new static void ConfigureBase<T>(EntityTypeBuilder<T> entity)
        where T : BaseIdModel
    {
        BaseModel.ConfigureBase(entity);
        
        // key
        entity.HasKey(m => m.Id);
    }
}