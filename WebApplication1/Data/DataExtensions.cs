using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public static class DataExtensions
    {
        public static void MigrateDb(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider
                .GetRequiredService<GameStoreContext>();
            db.Database.Migrate();
        }

        public static void AddGameStoreDb(this WebApplicationBuilder builder)
        {
            var connString = builder.Configuration.GetConnectionString("GameStore");

            // DbContext має життєвий цикл **Scoped**, тому що:
            // 1. це гарантує створення нового екземпляра DbContext для кожного запиту
            // 2. Підключення до бази даних — це обмежений і дорогий ресурс
            // 3. DbContext не є потокобезпечним, тому його не слід використовувати в багатопоточному середовищі
            // 4. Використання життєвого циклу Scoped допомагає уникнути потенційних витоків пам'яті
            // 5. Це дозволяє ефективно керувати транзакціями в межах одного запиту

            builder.Services.AddSqlite<GameStoreContext>(
                connString,
                optionsAction: options => options.UseSeeding((context, _) =>
                {
                    if (!context.Set<Genre>().Any())
                    {
                        context.Set<Genre>().AddRange(
                            new Genre { Name = "Fighting" },
                            new Genre { Name = "RPG" },
                            new Genre { Name = "Platformer" },
                            new Genre { Name = "Racing" },
                            new Genre { Name = "Sports" }
                        );
                        context.SaveChanges();
                    }
                })
            );
        }
    }
}
