using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pharmacy_chain.Models;

namespace Pharmacy_chain.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var um = services.GetRequiredService<UserManager<ApplicationUser>>();
        var rm = services.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.EnsureCreatedAsync();

        // ── Роли ──────────────────────────────────────────────────────────
        foreach (var role in new[] { "Admin", "Pharmacist", "Client" })
            if (!await rm.RoleExistsAsync(role))
                await rm.CreateAsync(new IdentityRole(role));

        // ── Admin ──────────────────────────────────────────────────────────
        if (await um.FindByEmailAsync("admin@pharmacy.com") is null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@pharmacy.com",
                Email = "admin@pharmacy.com",
                FullName = "Администратор",
                EmailConfirmed = true
            };
            await um.CreateAsync(admin, "Admin123!");
            await um.AddToRoleAsync(admin, "Admin");
        }

        // ── Pharmacist ────────────────────────────────────────────────────
        if (await um.FindByEmailAsync("pharmacist@pharmacy.com") is null)
        {
            var pharmacist = new ApplicationUser
            {
                UserName = "pharmacist@pharmacy.com",
                Email = "pharmacist@pharmacy.com",
                FullName = "Иванова Мария Сергеевна",
                EmailConfirmed = true
            };
            await um.CreateAsync(pharmacist, "Admin123!");
            await um.AddToRoleAsync(pharmacist, "Pharmacist");
        }

        // ── Категории ─────────────────────────────────────────────────────
        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Обезболивающие", Description = "Анальгетики и нестероидные противовоспалительные препараты" },
                new Category { Name = "Витамины и БАД", Description = "Витаминные комплексы и биологически активные добавки" },
                new Category { Name = "Антибиотики", Description = "Антибактериальные препараты (только по рецепту)" },
                new Category { Name = "Противовирусные", Description = "Препараты от ОРВИ и гриппа" },
                new Category { Name = "Сердечно-сосудистые", Description = "Препараты для сердца и сосудов" },
                new Category { Name = "Желудочно-кишечные", Description = "Препараты для ЖКТ" }
            );
            await db.SaveChangesAsync();
        }

        // ── Производители ─────────────────────────────────────────────────
        if (!await db.Manufacturers.AnyAsync())
        {
            db.Manufacturers.AddRange(
                new Manufacturer { Name = "Байер", Country = "Германия" },
                new Manufacturer { Name = "Фармстандарт", Country = "Россия" },
                new Manufacturer { Name = "Новартис", Country = "Швейцария" },
                new Manufacturer { Name = "Валента Фарм", Country = "Россия" }
            );
            await db.SaveChangesAsync();
        }

        // ── Аптеки ────────────────────────────────────────────────────────
        if (!await db.Pharmacies.AnyAsync())
        {
            db.Pharmacies.AddRange(
                new Pharmacy
                {
                    Name = "Аптека №1 Центральная",
                    Address = "ул. Ленина, д. 1",
                    Phone = "+7 (495) 111-11-11",
                    WorkingHours = "Пн-Пт: 08:00–21:00, Сб-Вс: 09:00–20:00",
                    Latitude = 55.7558,
                    Longitude = 37.6176,
                    IsActive = true
                },
                new Pharmacy
                {
                    Name = "Аптека №2 Северная",
                    Address = "пр. Мира, д. 45",
                    Phone = "+7 (495) 222-22-22",
                    WorkingHours = "Пн-Вс: 09:00–22:00",
                    Latitude = 55.7890,
                    Longitude = 37.6314,
                    IsActive = true
                },
                new Pharmacy
                {
                    Name = "Аптека №3 Южная",
                    Address = "ул. Садовая, д. 12",
                    Phone = "+7 (495) 333-33-33",
                    WorkingHours = "Пн-Пт: 08:00–20:00, Сб: 10:00–18:00",
                    Latitude = 55.7245,
                    Longitude = 37.6073,
                    IsActive = true
                }
            );
            await db.SaveChangesAsync();
        }

        // ── Товары ────────────────────────────────────────────────────────
        if (!await db.Products.AnyAsync())
        {
            var catPain   = await db.Categories.FirstAsync(c => c.Name == "Обезболивающие");
            var catVit    = await db.Categories.FirstAsync(c => c.Name == "Витамины и БАД");
            var catAnti   = await db.Categories.FirstAsync(c => c.Name == "Антибиотики");
            var catVirus  = await db.Categories.FirstAsync(c => c.Name == "Противовирусные");
            var catHeart  = await db.Categories.FirstAsync(c => c.Name == "Сердечно-сосудистые");
            var catGi     = await db.Categories.FirstAsync(c => c.Name == "Желудочно-кишечные");

            var bayer     = await db.Manufacturers.FirstAsync(m => m.Name == "Байер");
            var pharmst   = await db.Manufacturers.FirstAsync(m => m.Name == "Фармстандарт");
            var novartis  = await db.Manufacturers.FirstAsync(m => m.Name == "Новартис");
            var valenta   = await db.Manufacturers.FirstAsync(m => m.Name == "Валента Фарм");

            db.Products.AddRange(
                new Product
                {
                    Name = "Аспирин 500 мг №10",
                    ActiveIngredient = "Ацетилсалициловая кислота",
                    Dosage = "500 мг",
                    Price = 89.50m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = bayer.Id
                },
                new Product
                {
                    Name = "Нурофен 200 мг №8",
                    ActiveIngredient = "Ибупрофен",
                    Dosage = "200 мг",
                    Price = 185.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = bayer.Id
                },
                new Product
                {
                    Name = "Парацетамол 500 мг №20",
                    ActiveIngredient = "Парацетамол",
                    Dosage = "500 мг",
                    Price = 55.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = pharmst.Id
                },
                new Product
                {
                    Name = "Компливит №60",
                    ActiveIngredient = "Витаминно-минеральный комплекс",
                    Dosage = "1 таблетка в день",
                    Price = 320.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = pharmst.Id
                },
                new Product
                {
                    Name = "Витамин D3 1000 МЕ №60",
                    ActiveIngredient = "Колекальциферол",
                    Dosage = "1000 МЕ",
                    Price = 490.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = novartis.Id
                },
                new Product
                {
                    Name = "Амоксициллин 500 мг №16",
                    ActiveIngredient = "Амоксициллин",
                    Dosage = "500 мг",
                    Price = 145.00m,
                    RequiresPrescription = true,
                    CategoryId = catAnti.Id,
                    ManufacturerId = pharmst.Id
                },
                new Product
                {
                    Name = "Арбидол 100 мг №10",
                    ActiveIngredient = "Умифеновир",
                    Dosage = "100 мг",
                    Price = 395.00m,
                    RequiresPrescription = false,
                    CategoryId = catVirus.Id,
                    ManufacturerId = pharmst.Id
                },
                new Product
                {
                    Name = "Кагоцел 12 мг №10",
                    ActiveIngredient = "Кагоцел",
                    Dosage = "12 мг",
                    Price = 315.00m,
                    RequiresPrescription = false,
                    CategoryId = catVirus.Id,
                    ManufacturerId = valenta.Id
                },
                new Product
                {
                    Name = "Конкор 5 мг №30",
                    ActiveIngredient = "Бисопролол",
                    Dosage = "5 мг",
                    Price = 560.00m,
                    RequiresPrescription = true,
                    CategoryId = catHeart.Id,
                    ManufacturerId = bayer.Id
                },
                new Product
                {
                    Name = "Омепразол 20 мг №30",
                    ActiveIngredient = "Омепразол",
                    Dosage = "20 мг",
                    Price = 210.00m,
                    RequiresPrescription = false,
                    CategoryId = catGi.Id,
                    ManufacturerId = pharmst.Id
                },
                new Product
                {
                    Name = "Ибупрофен 400 мг №20",
                    ActiveIngredient = "Ибупрофен",
                    Dosage = "400 мг",
                    Price = 125.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Обезболивающее и жаропонижающее средство"
                },
                new Product
                {
                    Name = "МИГ 400 мг №10",
                    ActiveIngredient = "Ибупрофен",
                    Dosage = "400 мг",
                    Price = 195.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Быстро устраняет боль и воспаление"
                },
                new Product
                {
                    Name = "Панадол 500 мг №12",
                    ActiveIngredient = "Парацетамол",
                    Dosage = "500 мг",
                    Price = 95.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Проверенное средство от боли и жара"
                },
                new Product
                {
                    Name = "Эффералган 500 мг №16",
                    ActiveIngredient = "Парацетамол",
                    Dosage = "500 мг",
                    Price = 145.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Шипучие таблетки для быстрого эффекта"
                },
                new Product
                {
                    Name = "Биопролол 5 мг №30",
                    ActiveIngredient = "Бисопролол",
                    Dosage = "5 мг",
                    Price = 185.00m,
                    RequiresPrescription = true,
                    CategoryId = catHeart.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Для лечения гипертонии и стенокардии"
                },
                new Product
                {
                    Name = "Бисопролол-Тева 5 мг №30",
                    ActiveIngredient = "Бисопролол",
                    Dosage = "5 мг",
                    Price = 220.00m,
                    RequiresPrescription = true,
                    CategoryId = catHeart.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Бета-блокатор для сердца"
                },
                new Product
                {
                    Name = "Омез 20 мг №30",
                    ActiveIngredient = "Омепразол",
                    Dosage = "20 мг",
                    Price = 275.00m,
                    RequiresPrescription = false,
                    CategoryId = catGi.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Для лечения язвы и гастрита"
                },
                // ────────── Дополнительные аналоги ──────────
                // Аналоги Ибупрофена
                new Product
                {
                    Name = "Ибуклин 400 мг №10",
                    ActiveIngredient = "Ибупрофен",
                    Dosage = "400 мг",
                    Price = 165.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Комбинированный анальгетик"
                },
                new Product
                {
                    Name = "Адвил 200 мг №20",
                    ActiveIngredient = "Ибупрофен",
                    Dosage = "200 мг",
                    Price = 210.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Быстрое облегчение боли"
                },
                // Аналоги Парацетамола
                new Product
                {
                    Name = "Тайленол 500 мг №10",
                    ActiveIngredient = "Парацетамол",
                    Dosage = "500 мг",
                    Price = 120.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Жаропонижающее и обезболивающее"
                },
                new Product
                {
                    Name = "Цефекон 500 мг №10",
                    ActiveIngredient = "Парацетамол",
                    Dosage = "500 мг",
                    Price = 75.00m,
                    RequiresPrescription = false,
                    CategoryId = catPain.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Эффективное жаропонижающее"
                },
                // Аналоги Ацетилсалициловой кислоты
                new Product
                {
                    Name = "Аспирин Кардио 100 мг №30",
                    ActiveIngredient = "Ацетилсалициловая кислота",
                    Dosage = "100 мг",
                    Price = 125.00m,
                    RequiresPrescription = false,
                    CategoryId = catHeart.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Для профилактики тромбозов"
                },
                new Product
                {
                    Name = "Тромбо АСС 100 мг №28",
                    ActiveIngredient = "Ацетилсалициловая кислота",
                    Dosage = "100 мг",
                    Price = 95.00m,
                    RequiresPrescription = false,
                    CategoryId = catHeart.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Антиагрегант для сердца"
                },
                new Product
                {
                    Name = "Кардиомагнил 75 мг №30",
                    ActiveIngredient = "Ацетилсалициловая кислота",
                    Dosage = "75 мг",
                    Price = 155.00m,
                    RequiresPrescription = false,
                    CategoryId = catHeart.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Защита сердца и сосудов"
                },
                // Аналоги Омепразола
                new Product
                {
                    Name = "Ультоп 20 мг №28",
                    ActiveIngredient = "Омепразол",
                    Dosage = "20 мг",
                    Price = 245.00m,
                    RequiresPrescription = false,
                    CategoryId = catGi.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Ингибитор протонной помпы"
                },
                new Product
                {
                    Name = "Лосек 20 мг №14",
                    ActiveIngredient = "Омепразол",
                    Dosage = "20 мг",
                    Price = 320.00m,
                    RequiresPrescription = false,
                    CategoryId = catGi.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Оригинальный препарат"
                },
                // Аналоги Бисопролола
                new Product
                {
                    Name = "Бисогамма 5 мг №30",
                    ActiveIngredient = "Бисопролол",
                    Dosage = "5 мг",
                    Price = 195.00m,
                    RequiresPrescription = true,
                    CategoryId = catHeart.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Селективный бета-блокатор"
                },
                // Аналоги Амоксициллина
                new Product
                {
                    Name = "Флемоксин Солютаб 500 мг №20",
                    ActiveIngredient = "Амоксициллин",
                    Dosage = "500 мг",
                    Price = 285.00m,
                    RequiresPrescription = true,
                    CategoryId = catAnti.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Растворимые таблетки"
                },
                new Product
                {
                    Name = "Амоксиклав 500 мг №15",
                    ActiveIngredient = "Амоксициллин",
                    Dosage = "500 мг",
                    Price = 325.00m,
                    RequiresPrescription = true,
                    CategoryId = catAnti.Id,
                    ManufacturerId = valenta.Id,
                    Description = "С клавулановой кислотой"
                },
                new Product
                {
                    Name = "Оспамокс 500 мг №12",
                    ActiveIngredient = "Амоксициллин",
                    Dosage = "500 мг",
                    Price = 165.00m,
                    RequiresPrescription = true,
                    CategoryId = catAnti.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Антибиотик широкого спектра"
                },
                // Аналоги Умифеновира (Арбидол)
                new Product
                {
                    Name = "Арбидол Максимум 200 мг №10",
                    ActiveIngredient = "Умифеновир",
                    Dosage = "200 мг",
                    Price = 485.00m,
                    RequiresPrescription = false,
                    CategoryId = catVirus.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Усиленная дозировка"
                },
                new Product
                {
                    Name = "Умифеновир 100 мг №20",
                    ActiveIngredient = "Умифеновир",
                    Dosage = "100 мг",
                    Price = 355.00m,
                    RequiresPrescription = false,
                    CategoryId = catVirus.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Противовирусное средство"
                },
                // Аналоги Кагоцела
                new Product
                {
                    Name = "Кагоцел форте 12 мг №20",
                    ActiveIngredient = "Кагоцел",
                    Dosage = "12 мг",
                    Price = 455.00m,
                    RequiresPrescription = false,
                    CategoryId = catVirus.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Индуктор интерферона"
                },
                // Аналоги Витамина D3
                new Product
                {
                    Name = "Аквадетрим 15000 МЕ/мл",
                    ActiveIngredient = "Колекальциферол",
                    Dosage = "15000 МЕ",
                    Price = 210.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Водный раствор витамина D3"
                },
                new Product
                {
                    Name = "Вигантол 500 МЕ №100",
                    ActiveIngredient = "Колекальциферол",
                    Dosage = "500 МЕ",
                    Price = 185.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Масляный раствор"
                },
                new Product
                {
                    Name = "Детримакс 1000 МЕ №60",
                    ActiveIngredient = "Колекальциферол",
                    Dosage = "1000 МЕ",
                    Price = 525.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = valenta.Id,
                    Description = "Витамин D3 премиум"
                },
                // Аналоги Компливита
                new Product
                {
                    Name = "Алфавит Классик №60",
                    ActiveIngredient = "Витаминно-минеральный комплекс",
                    Dosage = "3 таблетки в день",
                    Price = 285.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = pharmst.Id,
                    Description = "Раздельный приём витаминов"
                },
                new Product
                {
                    Name = "Супрадин №30",
                    ActiveIngredient = "Витаминно-минеральный комплекс",
                    Dosage = "1 таблетка в день",
                    Price = 445.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = bayer.Id,
                    Description = "Швейцарское качество"
                },
                new Product
                {
                    Name = "Мультитабс Классик №30",
                    ActiveIngredient = "Витаминно-минеральный комплекс",
                    Dosage = "1 таблетка в день",
                    Price = 395.00m,
                    RequiresPrescription = false,
                    CategoryId = catVit.Id,
                    ManufacturerId = novartis.Id,
                    Description = "Полный набор витаминов"
                }
            );
            await db.SaveChangesAsync();

            // ── Инвентарь: 50 ед. каждого товара в каждой аптеке ──────────
            var pharmacies = await db.Pharmacies.ToListAsync();
            var products   = await db.Products.ToListAsync();

            foreach (var pharmacy in pharmacies)
                foreach (var product in products)
                    db.Inventories.Add(new Inventory
                    {
                        PharmacyId = pharmacy.Id,
                        ProductId  = product.Id,
                        Quantity   = 50
                    });

            await db.SaveChangesAsync();
        }
    }
}
