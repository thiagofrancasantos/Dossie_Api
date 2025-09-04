using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

public class FileUploadOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Parameters == null)
            operation.Parameters = new List<OpenApiParameter>();

        var fileParameter = new OpenApiParameter
        {
            Name = "file",
            In = ParameterLocation.Header,
            Description = "Upload file",
            Required = true,
            Schema = new OpenApiSchema
            {
                Type = "file"
            }
        };

        operation.Parameters.Add(fileParameter);
    }
}