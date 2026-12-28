using LearnIn.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LearnIn.Api.Extensions.Core;

public static class ApplicationExtensions
{
    public static WebApplication UseCoreApplication(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DataContext>();   
            db.Database.Migrate();
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors();
        app.UseStaticFiles();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapGraphQL("/graphql");

        return app;
    }
}