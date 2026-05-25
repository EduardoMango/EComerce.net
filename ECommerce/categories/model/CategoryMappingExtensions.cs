namespace ECommerce.categories.model;

public static class CategoryMappingExtensions
{
    // El 'this' nos permite hacer: miEntity.ToResponse()
    public static CategoryResponse ToResponse(this CategoryEntity entity)
    {
        return new CategoryResponse(entity.Id, entity.Name, entity.Description);
    }


    public static CategoryEntity ToEntity(this CategoryRequest request)
    {
        return new CategoryEntity
        {
            Name = request.Name,
            Description = request.Description
        };
    }
}