using Microsoft.EntityFrameworkCore;
using TourGuide.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<TourGuideContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TourGuideContext>();
    db.Database.EnsureCreated();

    var cityUpdates = new Dictionary<int, (string Name, string Region, string History, string PhotoPath, string CoatOfArmsPath)>
    {
        [1] = ("Москва", "Центральный федеральный округ", "Москва - столица России и крупнейший культурный, научный и деловой центр страны. Первое летописное упоминание относится к 1147 году.", "/images/cities/moscow.jpg", "/images/coats/moscow.svg"),
        [2] = ("Санкт-Петербург", "Северо-Западный федеральный округ", "Санкт-Петербург основан Петром I в 1703 году. Город известен архитектурными ансамблями, каналами и крупнейшими музеями России.", "/images/cities/saint-petersburg.jpg", "/images/coats/saint-petersburg.svg"),
        [3] = ("Казань", "Республика Татарстан", "Казань - один из древнейших городов России, сочетающий татарские и русские культурные традиции, историческую архитектуру и современный ритм.", "/images/cities/kazan.jpg", "/images/coats/kazan.svg")
    };

    var attractionUpdates = new Dictionary<int, (string Name, string Description, string History, string WorkingHours, string TicketPrice, string PhotoPath)>
    {
        [1] = ("Красная площадь", "Главная площадь Москвы с символами российской истории.", "Красная площадь формировалась как центр городской жизни на протяжении веков. Здесь находятся Кремль, Собор Василия Блаженного и Исторический музей.", "Открыта ежедневно, круглосуточно", "Бесплатно", "/images/attractions/red-square.jpg"),
        [2] = ("Третьяковская галерея", "Один из главных музеев русского изобразительного искусства.", "Галерея основана Павлом Третьяковым. Сегодня в ней представлена одна из крупнейших коллекций русского искусства: от икон до авангарда.", "Вт-Вс, 10:00-18:00", "От 700 ₽", "/images/attractions/tretyakov-gallery.jpg"),
        [3] = ("Эрмитаж", "Всемирно известный музей в здании Зимнего дворца.", "Эрмитаж основан в 1764 году и сегодня хранит одну из крупнейших музейных коллекций мира.", "Вт-Вс, 11:00-18:00", "От 500 ₽", "/images/attractions/hermitage-museum.jpg"),
        [4] = ("Петергоф", "Дворцово-парковый ансамбль, знаменитый фонтанами.", "Петергоф создавался как парадная императорская резиденция и известен как «русский Версаль».", "Ежедневно, 09:00-20:00", "От 750 ₽", "/images/attractions/peterhof.jpg"),
        [5] = ("Казанский кремль", "Крепость ЮНЕСКО с мечетями и православными храмами.", "Казанский кремль отражает многослойную историю Поволжья; на его территории находятся мечеть Кул-Шариф и Благовещенский собор.", "Ежедневно, 08:00-22:00", "Бесплатно", "/images/attractions/kazan-kremlin.jpg"),
        [6] = ("Улица Баумана", "Популярная пешеходная улица с кафе и историческими зданиями.", "Улица Баумана - одна из старейших улиц Казани, сегодня это оживленный центр прогулок, культурных событий и туризма.", "Открыта ежедневно, круглосуточно", "Бесплатно", "/images/attractions/bauman-street-2.jpg")
    };

    var hasChanges = false;

    foreach (var city in db.Cities)
    {
        if (!cityUpdates.TryGetValue(city.Id, out var update))
        {
            continue;
        }

        if (city.Name != update.Name ||
            city.Region != update.Region ||
            city.History != update.History ||
            city.PhotoPath != update.PhotoPath ||
            city.CoatOfArmsPath != update.CoatOfArmsPath)
        {
            city.Name = update.Name;
            city.Region = update.Region;
            city.History = update.History;
            city.PhotoPath = update.PhotoPath;
            city.CoatOfArmsPath = update.CoatOfArmsPath;
            hasChanges = true;
        }
    }

    foreach (var attraction in db.Attractions)
    {
        if (!attractionUpdates.TryGetValue(attraction.Id, out var update))
        {
            continue;
        }

        if (attraction.Name != update.Name ||
            attraction.Description != update.Description ||
            attraction.History != update.History ||
            attraction.WorkingHours != update.WorkingHours ||
            attraction.TicketPrice != update.TicketPrice ||
            attraction.PhotoPath != update.PhotoPath)
        {
            attraction.Name = update.Name;
            attraction.Description = update.Description;
            attraction.History = update.History;
            attraction.WorkingHours = update.WorkingHours;
            attraction.TicketPrice = update.TicketPrice;
            attraction.PhotoPath = update.PhotoPath;
            hasChanges = true;
        }
    }

    if (hasChanges) db.SaveChanges();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Cities");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cities}/{action=Index}/{id?}");

app.Run();

