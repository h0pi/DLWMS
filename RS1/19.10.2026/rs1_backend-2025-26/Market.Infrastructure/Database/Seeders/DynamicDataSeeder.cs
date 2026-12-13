using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Market.Domain.Entities.Catalog;
using Market.Domain.Entities.Sales;
using Market.Domain.Entities.Identity;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Dynamic seeder koji se pokreće u runtime-u,
/// obično pri startu aplikacije (npr. u Program.cs).
/// Koristi se za unos demo/test podataka koji nisu dio migracije.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // Osiguraj da baza postoji (bez migracija)
        await context.Database.EnsureCreatedAsync();

        await SeedProductCategoriesAsync(context);
        await SeedUsersAsync(context);
        await PromotionSeederAsync(context);  // ✅ DODANO
        await SeedExamProductsAsync(context);
        await SeedProductSuppliesAsync(context);
    }

    private static async Task SeedExamProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        var category = await context.ProductCategories
            .Where(x => x.IsEnabled)
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync();

        if (category == null)
        {
            Console.WriteLine("No enabled category found. Skipping exam product seed.");
            return;
        }

        var products = new List<ProductEntity>
        {
            // Cijene su referenca za pravilo nabavne cijene (nabavna < prodajna).
            // Zalihe se u ispitnim modulima ne mijenjaju.
            CreateExamProduct("Tastatura", 20.00m, 10, category.Id),
            CreateExamProduct("Mis", 10.00m, 50, category.Id),
            CreateExamProduct("Monitor", 150.00m, 50, category.Id),
            CreateExamProduct("USB memorija", 12.50m, 15, category.Id),
            CreateExamProduct("Slusalice", 50.00m, 0, category.Id),
            CreateExamProduct("Web kamera", 40.00m, 6, category.Id),
            CreateExamProduct("USB kabl", 5.00m, 20, category.Id),
            CreateExamProduct("Adapter", 8.00m, 50, category.Id)
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        Console.WriteLine($"Dynamic seed: {products.Count} exam products added.");
    }

    private static ProductEntity CreateExamProduct(
        string name,
        decimal price,
        int stockQuantity,
        int categoryId)
    {
        return new ProductEntity
        {
            Name = name,
            Description = null,
            Price = price,
            StockQuantity = stockQuantity,
            CategoryId = categoryId,
            IsEnabled = true
        };
    }

    private static async Task SeedProductSuppliesAsync(DatabaseContext context)
    {
        if (await context.ProductSupplies.AnyAsync())
            return;

        var products = await context.Products.ToDictionaryAsync(x => x.Name);

        // Datumi su relativni na danasnji UTC datum, pa seed uvijek ima nabavke
        // na cekanju, nabavke koje kasne i primljene, bez obzira kada se pokrene.
        //
        // Otvorene (neprimljene) nabavke po proizvodu; dozvoljeno je najvise 3:
        //   Tastatura     3 otvorene + 1 primljena -> nova pada, izmjena postojece prolazi
        //   Mis           2 otvorene               -> jedna nova prolazi, druga pada
        //   Monitor       1 otvorena + 1 primljena -> NAB-0008: primljena s proslim datumom
        //   USB memorija  1 otvorena + 2 primljene -> ko broji primljene, odbija ispravnu
        //   USB kabl      2 otvorene, obje kasne   -> ko ne broji kasne, pusta previse
        //   Web kamera, Slusalice, Adapter: bez nabavki (slobodno testiranje)
        // Adapter (8,00): nabavna 8,00 se odbija, 7,99 prolazi.
        var supplies = new List<ProductSupplyEntity>
        {
            CreateSupply("NAB-0001", products["Tastatura"], 10, 14.00m, 10, false),     // na cekanju
            CreateSupply("NAB-0002", products["Tastatura"], 5, 15.00m, -5, false),      // kasni
            CreateSupply("NAB-0003", products["Tastatura"], 8, 14.50m, 3, false),       // na cekanju
            CreateSupply("NAB-0004", products["Tastatura"], 20, 13.00m, -30, true),     // primljena
            CreateSupply("NAB-0005", products["Mis"], 30, 6.50m, 0, false),             // na cekanju, granicni dan
            CreateSupply("NAB-0006", products["Mis"], 25, 6.80m, -1, false),            // kasni
            CreateSupply("NAB-0007", products["Monitor"], 4, 110.00m, 45, false),       // na cekanju
            CreateSupply("NAB-0008", products["Monitor"], 6, 105.00m, -20, true),       // primljena, prosli datum
            CreateSupply("NAB-0009", products["USB memorija"], 40, 8.00m, 14, false),   // na cekanju
            CreateSupply("NAB-0010", products["USB memorija"], 50, 7.90m, -10, true),   // primljena
            CreateSupply("NAB-0011", products["USB memorija"], 30, 8.10m, -3, true),    // primljena
            CreateSupply("NAB-0012", products["USB kabl"], 100, 2.50m, -7, false),      // kasni
            CreateSupply("NAB-0013", products["USB kabl"], 60, 2.60m, -2, false)        // kasni
        };

        // Svaka nabavka se snima zasebno, da CreatedAtUtc prati redoslijed oznaka
        // i da lista sortirana po CreatedAtUtc opadajuce ide od NAB-0013 do NAB-0001.
        foreach (var supply in supplies)
        {
            context.ProductSupplies.Add(supply);
            await context.SaveChangesAsync();
        }

        Console.WriteLine($"Dynamic seed: {supplies.Count} product supplies added.");
    }

    private static ProductSupplyEntity CreateSupply(
        string code,
        ProductEntity product,
        int quantity,
        decimal unitCost,
        int daysFromToday,
        bool isReceived)
    {
        return new ProductSupplyEntity
        {
            Code = code,
            ProductId = product.Id,
            Quantity = quantity,
            UnitCost = unitCost,
            ExpectedAtUtc = DateTime.UtcNow.Date.AddDays(daysFromToday),
            IsReceived = isReceived
        };
    }


    public static async Task PromotionSeederAsync(DatabaseContext context)
    {
        if (await context.Promotions.AnyAsync())
        {
            Console.WriteLine("⏭️  Promotions already exist. Skipping seed.");
            return;
        }

        var promotions = new List<PromotionEntity>
        {
            new PromotionEntity
            {
                Title = "Zimska rasprodaja - Do 50% popusta!",
                ImageUrl = "https://images.unsplash.com/photo-1491002052546-bf38f186af56?w=800&h=300&fit=crop",
                TargetUrl = "/products?category=zimska-oprema",
                SortOrder = 1,
                IsActive = true,
                StartsAtUtc = null,
                EndsAtUtc = null,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
            },
            new PromotionEntity
            {
                Title = "Novi proizvodi - Pogledajte kolekciju",
                ImageUrl = "https://images.unsplash.com/photo-1607082348824-0a96f2a4b9da?w=800&h=300&fit=crop",
                TargetUrl = "/products?sort=newest",
                SortOrder = 2,
                IsActive = true,
                StartsAtUtc = null,
                EndsAtUtc = null,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
            },
            new PromotionEntity
            {
                Title = "Besplatna dostava za narudžbe preko 50 BAM",
                ImageUrl = "https://images.unsplash.com/photo-1566576721346-d4a3b4eaeb55?w=800&h=300&fit=crop",
                TargetUrl = null,
                SortOrder = 3,
                IsActive = true,
                StartsAtUtc = null,
                EndsAtUtc = null,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
            },
            new PromotionEntity
            {
                Title = "Akcija - Brendirana oprema -30%",
                ImageUrl = "https://images.unsplash.com/photo-1441986300917-64674bd600d8?w=800&h=300&fit=crop",
                TargetUrl = "/products?brand=premium",
                SortOrder = 4,
                IsActive = true,
                StartsAtUtc = null,
                EndsAtUtc = null,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
            },
            new PromotionEntity
            {
                Title = "Loyalty program - Sakupljajte bodove",
                ImageUrl = "https://images.unsplash.com/photo-1556742393-d75f468bfcb0?w=800&h=300&fit=crop",
                TargetUrl = "/loyalty",
                SortOrder = 5,
                IsActive = true,
                StartsAtUtc = null,
                EndsAtUtc = null,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
            }
        };

        context.Promotions.AddRange(promotions);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {promotions.Count} promotions added with Unsplash images.");
    }

    private static async Task SeedProductCategoriesAsync(DatabaseContext context)
    {
        if (!await context.ProductCategories.AnyAsync())
        {
            context.ProductCategories.AddRange(
                new ProductCategoryEntity
                {
                    Name = "Računari",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Mobilni uređaji",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Periferija",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Komponente",
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductCategoryEntity
                {
                    Name = "Audio oprema",
                    IsEnabled = false,
                    CreatedAtUtc = DateTime.UtcNow
                }
            );
            await context.SaveChangesAsync();
            Console.WriteLine("✅ Dynamic seed: product categories added.");
        }
    }

    /// <summary>
    /// Kreira demo korisnike ako ih još nema u bazi.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<MarketUserEntity>();

        var admin = new MarketUserEntity
        {
            Email = "admin@market.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var manager = new MarketUserEntity
        {
            Email = "manager@market.local",
            PasswordHash = hasher.HashPassword(null!, "Manager123!"),
            IsManager = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var employee = new MarketUserEntity
        {
            Email = "employee@market.local",
            PasswordHash = hasher.HashPassword(null!, "Employee123!"),
            IsEmployee = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForSwagger = new MarketUserEntity
        {
            Email = "string",
            PasswordHash = hasher.HashPassword(null!, "string"),
            IsEmployee = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var dummyForTests = new MarketUserEntity
        {
            Email = "test",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            IsEmployee = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Demo customers for orders
        var customer1 = new MarketUserEntity
        {
            Email = "nina.bijedic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-30)
        };

        var customer2 = new MarketUserEntity
        {
            Email = "iris.memic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-25)
        };

        var customer3 = new MarketUserEntity
        {
            Email = "azra.smajic@email.com",
            PasswordHash = hasher.HashPassword(null!, "Customer123!"),
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
        };

        context.Users.AddRange(
            admin,
            manager,
            employee,
            dummyForSwagger,
            dummyForTests,
            customer1,
            customer2,
            customer3
        );

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }

    /// <summary>
    /// Kreira demo proizvode ako ih još nema u bazi.
    /// </summary>
    private static async Task SeedProductsAsync(DatabaseContext context)
    {
        if (await context.Products.AnyAsync())
            return;

        // Učitaj kategorije
        var categories = await context.ProductCategories
            .Where(c => c.IsEnabled)
            .ToListAsync();

        if (!categories.Any())
        {
            Console.WriteLine("⚠️  No categories found. Skipping product seed.");
            return;
        }

        var racunariCat = categories.FirstOrDefault(c => c.Name.Contains("Računari"));
        var mobilniCat = categories.FirstOrDefault(c => c.Name.Contains("Mobilni"));
        var periferijaCat = categories.FirstOrDefault(c => c.Name.Contains("Periferija"));
        var komponenteCat = categories.FirstOrDefault(c => c.Name.Contains("Komponente"));

        var products = new List<ProductEntity>();

        // Računari
        if (racunariCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Lenovo ThinkPad X1 Carbon Gen 11",
                    Description = "14\" FHD+ IPS, Intel i7-1365U, 16GB RAM, 512GB SSD, Windows 11 Pro",
                    Price = 2899.00m,
                    StockQuantity = 15,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-20)
                },
                new ProductEntity
                {
                    Name = "Dell XPS 15 9530",
                    Description = "15.6\" 4K OLED Touch, Intel i9-13900H, 32GB RAM, 1TB SSD, RTX 4070",
                    Price = 3499.00m,
                    StockQuantity = 8,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-18)
                },
                new ProductEntity
                {
                    Name = "HP Pavilion Gaming Desktop",
                    Description = "AMD Ryzen 7 5700G, 16GB RAM, 512GB SSD, RTX 3060 Ti, Windows 11",
                    Price = 1899.00m,
                    StockQuantity = 12,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-15)
                },
                new ProductEntity
                {
                    Name = "ASUS ROG Zephyrus G14",
                    Description = "14\" QHD 165Hz, AMD Ryzen 9 7940HS, 32GB RAM, 1TB SSD, RTX 4060",
                    Price = 2699.00m,
                    StockQuantity = 6,
                    CategoryId = racunariCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-12)
                }
            });
        }

        // Mobilni uređaji
        if (mobilniCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "6.8\" AMOLED 2X, 12GB RAM, 512GB, Snapdragon 8 Gen 3, S Pen",
                    Price = 1699.00m,
                    StockQuantity = 25,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-10)
                },
                new ProductEntity
                {
                    Name = "Apple iPhone 15 Pro Max",
                    Description = "6.7\" Super Retina XDR, A17 Pro, 256GB, Titanium Design",
                    Price = 1899.00m,
                    StockQuantity = 18,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-9)
                },
                new ProductEntity
                {
                    Name = "Google Pixel 8 Pro",
                    Description = "6.7\" LTPO OLED, Google Tensor G3, 12GB RAM, 256GB",
                    Price = 1299.00m,
                    StockQuantity = 20,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-8)
                },
                new ProductEntity
                {
                    Name = "Xiaomi 14 Pro",
                    Description = "6.73\" AMOLED, Snapdragon 8 Gen 3, 12GB RAM, 512GB, Leica Camera",
                    Price = 1099.00m,
                    StockQuantity = 30,
                    CategoryId = mobilniCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-7)
                }
            });
        }

        // Periferija
        if (periferijaCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "Logitech MX Master 3S",
                    Description = "Wireless Performance Mouse, 8K DPI, USB-C, Bluetooth",
                    Price = 149.00m,
                    StockQuantity = 50,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-6)
                },
                new ProductEntity
                {
                    Name = "Keychron K8 Pro Mechanical Keyboard",
                    Description = "Wireless TKL, Hot-swappable, RGB Backlight, Gateron Switch",
                    Price = 189.00m,
                    StockQuantity = 35,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-5)
                },
                new ProductEntity
                {
                    Name = "Dell UltraSharp U2723DE",
                    Description = "27\" QHD IPS Monitor, USB-C Hub, 90W Power Delivery",
                    Price = 749.00m,
                    StockQuantity = 22,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-4)
                },
                new ProductEntity
                {
                    Name = "Blue Yeti USB Microphone",
                    Description = "Professional USB Condenser Microphone, Multiple Patterns",
                    Price = 169.00m,
                    StockQuantity = 40,
                    CategoryId = periferijaCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-3)
                }
            });
        }

        // Komponente
        if (komponenteCat != null)
        {
            products.AddRange(new[]
            {
                new ProductEntity
                {
                    Name = "AMD Ryzen 9 7950X",
                    Description = "16-Core, 32-Thread Desktop Processor, 5.7 GHz Max Boost",
                    Price = 899.00m,
                    StockQuantity = 15,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-2)
                },
                new ProductEntity
                {
                    Name = "NVIDIA GeForce RTX 4080",
                    Description = "16GB GDDR6X, Ray Tracing, DLSS 3, Ada Lovelace Architecture",
                    Price = 1899.00m,
                    StockQuantity = 10,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-1)
                },
                new ProductEntity
                {
                    Name = "Corsair Vengeance DDR5 32GB",
                    Description = "2x16GB DDR5-6000 CL30, Intel XMP 3.0, AMD EXPO",
                    Price = 249.00m,
                    StockQuantity = 45,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                },
                new ProductEntity
                {
                    Name = "Samsung 990 PRO NVMe SSD 2TB",
                    Description = "PCIe 4.0, 7450/6900 MB/s Read/Write, V-NAND Technology",
                    Price = 299.00m,
                    StockQuantity = 38,
                    CategoryId = komponenteCat.Id,
                    IsEnabled = true,
                    CreatedAtUtc = DateTime.UtcNow
                }
            });
        }

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {products.Count} products added.");
    }

    /// <summary>
    /// Kreira demo narudžbe (orders) sa order items.
    /// </summary>
    private static async Task SeedOrdersAsync(DatabaseContext context)
    {
        if (await context.Orders.AnyAsync())
            return;

        // Učitaj korisnike i proizvode
        var customers = await context.Users
            .ToListAsync();

        var products = await context.Products
            .Where(p => p.IsEnabled)
            .ToListAsync();

        if (!customers.Any() || !products.Any())
        {
            Console.WriteLine("⚠️  No customers or products found. Skipping orders seed.");
            return;
        }

        var orders = new List<OrderEntity>();
        var orderCounter = 1;

        // Order 1 - Completed (customer1, 15 dana prije)
        var customer1 = customers[0];
        var order1Date = DateTime.UtcNow.AddDays(-15);
        var order1Products = products.Take(3).ToList();

        var order1Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order1Products[0], 1, 0m), // Laptop
            CreateOrderItem(order1Products[1], 1, 10m), // Desktop sa 10% popustom
            CreateOrderItem(order1Products[2], 2, 0m)  // 2x monitor
        };

        var order1 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer1.Id,
            OrderedAtUtc = order1Date,
            PaidAtUtc = order1Date.AddHours(2),
            Status = OrderStatusType.Completed,
            TotalAmount = order1Items.Sum(i => i.Total),
            Note = "Brza dostava molim.",
            Items = order1Items,
            CreatedAtUtc = order1Date
        };

        orders.Add(order1);

        // Order 2 - Paid (customer2, 10 dana prije)
        var customer2 = customers[1];
        var order2Date = DateTime.UtcNow.AddDays(-10);
        var order2Products = products.Skip(4).Take(2).ToList(); // Phone + accessories

        var order2Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order2Products[0], 1, 5m), // Phone sa 5% popustom
            CreateOrderItem(order2Products[1], 1, 0m)  // Accessories
        };

        var order2 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer2.Id,
            OrderedAtUtc = order2Date,
            PaidAtUtc = order2Date.AddMinutes(30),
            Status = OrderStatusType.Paid,
            TotalAmount = order2Items.Sum(i => i.Total),
            Note = null,
            Items = order2Items,
            CreatedAtUtc = order2Date
        };

        orders.Add(order2);

        // Order 3 - Confirmed (customer3, 5 dana prije)
        var customer3 = customers[2];
        var order3Date = DateTime.UtcNow.AddDays(-5);
        var order3Products = products.Skip(8).Take(4).ToList(); // PC components

        var order3Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order3Products[0], 1, 0m), // CPU
            CreateOrderItem(order3Products[1], 1, 0m), // GPU
            CreateOrderItem(order3Products[2], 2, 15m), // 2x RAM sa 15% popustom
            CreateOrderItem(order3Products[3], 1, 0m)  // SSD
        };

        var order3 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer3.Id,
            OrderedAtUtc = order3Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Confirmed,
            TotalAmount = order3Items.Sum(i => i.Total),
            Note = "Kontaktirajte me prije dostave.",
            Items = order3Items,
            CreatedAtUtc = order3Date
        };

        orders.Add(order3);

        // Order 4 - Draft (customer1, 2 dana prije)
        var order4Date = DateTime.UtcNow.AddDays(-2);
        var order4Products = products.Skip(6).Take(2).ToList();

        var order4Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order4Products[0], 1, 0m),
            CreateOrderItem(order4Products[1], 3, 20m) // 3x keyboards sa 20% popustom
        };

        var order4 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer1.Id,
            OrderedAtUtc = order4Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Draft,
            TotalAmount = order4Items.Sum(i => i.Total),
            Note = "Još razmišljam o boji...",
            Items = order4Items,
            CreatedAtUtc = order4Date
        };

        orders.Add(order4);

        // Order 5 - Cancelled (customer2, 7 dana prije)
        var order5Date = DateTime.UtcNow.AddDays(-7);
        var order5Products = products.Skip(3).Take(1).ToList();

        var order5Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order5Products[0], 1, 0m)
        };

        var order5 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer2.Id,
            OrderedAtUtc = order5Date,
            PaidAtUtc = null,
            Status = OrderStatusType.Cancelled,
            TotalAmount = order5Items.Sum(i => i.Total),
            Note = "Otkazan na zahtjev korisnika.",
            Items = order5Items,
            CreatedAtUtc = order5Date
        };

        orders.Add(order5);

        // Order 6 - Recent Paid (customer3, 1 dan prije)
        var order6Date = DateTime.UtcNow.AddDays(-1);
        var order6Products = products.Skip(10).Take(2).ToList();

        var order6Items = new List<OrderItemEntity>
        {
            CreateOrderItem(order6Products[0], 2, 0m),
            CreateOrderItem(order6Products[1], 1, 5m)
        };

        var order6 = new OrderEntity
        {
            ReferenceNumber = $"ORD-{orderCounter++:D4}",
            MarketUserId = customer3.Id,
            OrderedAtUtc = order6Date,
            PaidAtUtc = order6Date.AddHours(1),
            Status = OrderStatusType.Paid,
            TotalAmount = order6Items.Sum(i => i.Total),
            Note = "Express dostava.",
            Items = order6Items,
            CreatedAtUtc = order6Date
        };

        orders.Add(order6);

        context.Orders.AddRange(orders);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {orders.Count} orders added with {orders.Sum(o => o.Items.Count)} total items.");
    }

    /// <summary>
    /// Helper metoda za kreiranje order itema sa kalkulacijama.
    /// </summary>
    private static OrderItemEntity CreateOrderItem(
        ProductEntity product,
        decimal quantity,
        decimal discountPercent)
    {
        var unitPrice = product.Price;
        var subtotal = quantity * unitPrice;
        var discountAmount = discountPercent > 0
            ? Math.Round(subtotal * (discountPercent / 100), 2)
            : 0m;
        var total = subtotal - discountAmount;

        return new OrderItemEntity
        {
            ProductId = product.Id,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Subtotal = subtotal,
            DiscountPercent = discountPercent > 0 ? discountPercent : null,
            DiscountAmount = discountAmount > 0 ? discountAmount : null,
            Total = total,
            Order = null!,
            CreatedAtUtc = DateTime.UtcNow
        };
    }

}
