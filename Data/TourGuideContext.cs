using Microsoft.EntityFrameworkCore;
using TourGuide.Models;

namespace TourGuide.Data;

public class TourGuideContext : DbContext
{
    public TourGuideContext(DbContextOptions<TourGuideContext> options) : base(options)
    {
    }

    public DbSet<City> Cities => Set<City>();
    public DbSet<Attraction> Attractions => Set<Attraction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<City>()
            .HasMany(city => city.Attractions)
            .WithOne(attraction => attraction.City)
            .HasForeignKey(attraction => attraction.CityId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<City>().HasData(
            new City
            {
                Id = 1,
                Name = "Москва",
                Region = "Центральный федеральный округ",
                Population = 13104177,
                History = "Москва - столица России и крупнейший культурный, научный и деловой центр страны. Первое летописное упоминание относится к 1147 году.",
                CoatOfArmsPath = "/images/coats/moscow.svg",
                PhotoPath = "/images/cities/moscow.jpg"
            },
            new City
            {
                Id = 2,
                Name = "Санкт-Петербург",
                Region = "Северо-Западный федеральный округ",
                Population = 5601911,
                History = "Санкт-Петербург основан Петром I в 1703 году. Город известен архитектурными ансамблями, каналами и крупнейшими музеями России.",
                CoatOfArmsPath = "/images/coats/saint-petersburg.svg",
                PhotoPath = "/images/cities/saint-petersburg.jpg"
            },
            new City
            {
                Id = 3,
                Name = "Казань",
                Region = "Республика Татарстан",
                Population = 1318604,
                History = "Казань - один из древнейших городов России, сочетающий татарские и русские культурные традиции, историческую архитектуру и современный ритм.",
                CoatOfArmsPath = "/images/coats/kazan.svg",
                PhotoPath = "/images/cities/kazan.jpg"
            });

        modelBuilder.Entity<Attraction>().HasData(
            new Attraction
            {
                Id = 1,
                Name = "Красная площадь",
                Description = "Главная площадь Москвы с символами российской истории.",
                History = "Красная площадь формировалась как центр городской жизни на протяжении веков. Здесь находятся Кремль, Собор Василия Блаженного и Исторический музей.",
                WorkingHours = "Открыта ежедневно, круглосуточно",
                PhotoPath = "/images/attractions/red-square.jpg",
                TicketPrice = "Бесплатно",
                CityId = 1
            },
            new Attraction
            {
                Id = 2,
                Name = "Третьяковская галерея",
                Description = "Один из главных музеев русского изобразительного искусства.",
                History = "Галерея основана Павлом Третьяковым. Сегодня в ней представлена одна из крупнейших коллекций русского искусства: от икон до авангарда.",
                WorkingHours = "Вт-Вс, 10:00-18:00",
                PhotoPath = "/images/attractions/tretyakov-gallery.jpg",
                TicketPrice = "От 700 ₽",
                CityId = 1
            },
            new Attraction
            {
                Id = 3,
                Name = "Эрмитаж",
                Description = "Всемирно известный музей в здании Зимнего дворца.",
                History = "Эрмитаж основан в 1764 году и сегодня хранит одну из крупнейших музейных коллекций мира.",
                WorkingHours = "Вт-Вс, 11:00-18:00",
                PhotoPath = "/images/attractions/hermitage-museum.jpg",
                TicketPrice = "От 500 ₽",
                CityId = 2
            },
            new Attraction
            {
                Id = 4,
                Name = "Петергоф",
                Description = "Дворцово-парковый ансамбль, знаменитый фонтанами.",
                History = "Петергоф создавался как парадная императорская резиденция и известен как «русский Версаль».",
                WorkingHours = "Ежедневно, 09:00-20:00",
                PhotoPath = "/images/attractions/peterhof.jpg",
                TicketPrice = "От 750 ₽",
                CityId = 2
            },
            new Attraction
            {
                Id = 5,
                Name = "Казанский кремль",
                Description = "Крепость ЮНЕСКО с мечетями и православными храмами.",
                History = "Казанский кремль отражает многослойную историю Поволжья; на его территории находятся мечеть Кул-Шариф и Благовещенский собор.",
                WorkingHours = "Ежедневно, 08:00-22:00",
                PhotoPath = "/images/attractions/kazan-kremlin.jpg",
                TicketPrice = "Бесплатно",
                CityId = 3
            },
            new Attraction
            {
                Id = 6,
                Name = "Улица Баумана",
                Description = "Популярная пешеходная улица с кафе и историческими зданиями.",
                History = "Улица Баумана - одна из старейших улиц Казани, сегодня это оживленный центр прогулок, культурных событий и туризма.",
                WorkingHours = "Открыта ежедневно, круглосуточно",
                PhotoPath = "/images/attractions/bauman-street-2.jpg",
                TicketPrice = "Бесплатно",
                CityId = 3
            });
    }
}
