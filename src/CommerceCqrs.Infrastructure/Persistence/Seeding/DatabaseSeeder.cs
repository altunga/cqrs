using Bogus;
using CommerceCqrs.Domain.Entities;
using CommerceCqrs.Domain.Enums;
using CommerceCqrs.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommerceCqrs.Infrastructure.Persistence.Seeding;

/// <summary>
/// Deterministic relational seeder generating 12 categories, 120 products, 60 customers,
/// and 150 orders (~450+ order items) for realistic CQRS querying and analytics.
/// </summary>
public sealed partial class DatabaseSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DatabaseSeeder> _logger;

    private static readonly (string Name, string Slug, string Prefix, string Description, decimal MinPrice, decimal MaxPrice)[] CategorySeeds =
    [
        ("Electronics", "electronics", "ELC", "Core consumer electronics, chargers, hubs, and everyday tech essentials.", 24.99m, 599.99m),
        ("Computers & Laptops", "computers-laptops", "CMP", "High-performance laptops, mini PCs, workstations, and docking stations.", 299.99m, 2499.99m),
        ("Audio & Headphones", "audio-headphones", "AUD", "Studio monitors, noise-canceling headphones, DACs, and wireless earbuds.", 39.99m, 649.99m),
        ("Smart Home", "smart-home", "SMH", "Connected lighting, thermostats, security cameras, and Matter automation hubs.", 19.99m, 349.99m),
        ("Wearables", "wearables", "WRB", "Fitness trackers, smartwatches, and biometric health rings.", 49.99m, 799.99m),
        ("Gaming", "gaming", "GAM", "Mechanical keyboards, precision mice, controllers, and high-refresh monitors.", 29.99m, 899.99m),
        ("Home & Kitchen", "home-kitchen", "HMK", "Smart espresso brewers, air purifiers, and precision kitchen appliances.", 29.99m, 549.99m),
        ("Office & Ergonomics", "office-ergonomics", "OFC", "Standing desk converters, monitor arms, task lighting, and lumbar seating.", 24.99m, 699.99m),
        ("Photography", "photography", "PHT", "Mirrorless lenses, carbon tripods, LED studio panels, and capture cards.", 34.99m, 1499.99m),
        ("Networking", "networking", "NET", "Wi-Fi 7 mesh routers, managed 2.5G switches, and fiber transceivers.", 29.99m, 499.99m),
        ("Accessories", "accessories", "ACC", "Braided USB4 cables, GaN travel adapters, sleeves, and magnetic mounts.", 14.99m, 129.99m),
        ("Outdoor Tech", "outdoor-tech", "OUT", "Solar power stations, rugged GPS units, action cameras, and camp lanterns.", 34.99m, 1199.99m)
    ];

    private static readonly string[][] ProductNamesByCategory =
    [
        ["GaN 140W Charger", "Thunderbolt 4 Dock", "MagSafe Power Bank", "OLED Portable Monitor", "USB-C NVMe Enclosure", "Universal Travel Adapter", "4K HDMI 2.1 Switch", "Smart Surge Strip", "Digital Multimeter", "Wireless Charging Pad"],
        ["ProBook 16 Workstation", "AirLite 14 Ultrabook", "Studio Mini PC", "Developer Tower X1", "Dual-Bay NAS Box", "34-Inch Ultrawide Display", "PCIe 5.0 2TB SSD", "64GB DDR5 Kit", "Thunderbolt eGPU Dock", "Vertical Laptop Stand"],
        ["Studio ANC Headphones", "Hi-Fi Open-Back Cans", "Pro Wireless Earbuds", "USB-C Reference DAC", "Podcast Condenser Mic", "Desktop Monitor Pair", "Lossless Streamer", "Boom Arm Kit", "Soundbar Dolby Atmos", "Field Recorder Pro"],
        ["Matter Hub Controller", "Smart Color Bulb 4-Pack", "4K PoE Doorbell Cam", "Adaptive Thermostat", "Zigbee Motion Sensor", "Smart Water Leak Detector", "Motorized Blinds Kit", "Smart Garage Opener", "Air Quality Monitor", "Keypad Smart Lock"],
        ["Titan GPS Smartwatch", "Pulse Fitness Band", "BioRing Titanium", "Runner Pro Watch", "Smart Sleep Tracker", "Cycling HUD Glasses", "ECG Chest Strap", "Dive Computer Watch", "Kids Safety Watch", "Solar Trail Watch"],
        ["Hall-Effect 75% Keyboard", "49g Wireless Mouse", "240Hz OLED Gaming Monitor", "Pro Hall Controller", "Racing Wheel Direct Drive", "Low-Latency Headset", "Capture Card 4K60", "Glass Mousepad XL", "Stream Deck 15-Key", "RGB Light Bar"],
        ["Precision Espresso Machine", "HEPA H13 Air Purifier", "Smart Pour-Over Kettle", "Induction Cooktop Pro", "Robotic Vacuum LiDAR", "Sous Vide Circulator", "Smart Digital Scale", "Cold Brew Maker", "UV Counter Sterilizer", "Quiet Tower Fan"],
        ["Dual-Motor Standing Desk", "Heavy-Duty Monitor Arm", "Ergonomic Mesh Chair", "Asymmetric Desk Lamp", "Under-Desk Cable Tray", "Split Ergonomic Keyboard", "Vertical Trackball Mouse", "Acoustic Desk Divider", "Footrest Rocker", "Document Camera 4K"],
        ["50mm f/1.4 Prime Lens", "Carbon Travel Tripod", "Bi-Color LED Panel", "CFexpress Type-B 512GB", "Wireless Lav Mic Dual", "Gimbal Stabilizer 3-Axis", "Camera Sling 10L", "ND Variable Filter 77mm", "Tethered USB-C Cable", "Color Calibration Card"],
        ["Wi-Fi 7 Tri-Band Mesh", "8-Port 2.5G PoE Switch", "10G SFP+ PCIe NIC", "Dual-WAN VPN Router", "Cat8 Shielded Patch 6pk", "PoE+ Injector 60W", "Outdoor Weatherproof AP", "Rackmount 16-Port Switch", "USB-C 5GbE Adapter", "Network Cable Tester"],
        ["USB4 240W Braided Cable", "Aluminum Phone Stand", "Tech Organizer Pouch", "Laptop Sleeve 16-Inch", "Microfiber Cleaning Kit", "Magnetic Cable Clips", "SSD Protective Case", "Screen Privacy Filter", "AirTag Titanium Holder", "Precision Screwdriver Set"],
        ["1024Wh LiFePO4 Power Station", "120W Foldable Solar Panel", "Rugged Satellite Messenger", "4K Action Camera Pro", "Rechargeable Camp Lantern", "Waterproof Bluetooth Speaker", "Handheld Trail GPS", "Insulated Smart Flask", "Portable Water Purifier", "Bike Radar Tail Light"]
    ];

    public DatabaseSeeder(AppDbContext dbContext, TimeProvider timeProvider, ILogger<DatabaseSeeder> logger)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await _dbContext.Categories.IgnoreQueryFilters().AnyAsync(cancellationToken))
        {
            return;
        }

        Randomizer.Seed = new Random(1102026);
        var faker = new Faker("en");
        var now = _timeProvider.GetUtcNow();

        // 1. Seed 12 Categories
        List<Category> categories = [with(capacity: CategorySeeds.Length)];
        for (var i = 0; i < CategorySeeds.Length; i++)
        {
            var seed = CategorySeeds[i];
            categories.Add(new Category
            {
                Name = seed.Name,
                Slug = seed.Slug,
                Description = seed.Description,
                DisplayOrder = i + 1,
                IsActive = true,
                CreatedAtUtc = now.AddDays(-240)
            });
        }

        await _dbContext.Categories.AddRangeAsync(categories, cancellationToken);

        // 2. Seed 120 Products (10 per category, with intentional low-stock & featured items)
        List<Product> products = [with(capacity: 120)];
        for (var cIdx = 0; cIdx < categories.Count; cIdx++)
        {
            var category = categories[cIdx];
            var seed = CategorySeeds[cIdx];
            var names = ProductNamesByCategory[cIdx];

            for (var pIdx = 0; pIdx < names.Length; pIdx++)
            {
                var sku = $"{seed.Prefix}-{pIdx + 1:D4}";
                var price = decimal.Round(faker.Random.Decimal(seed.MinPrice, seed.MaxPrice), 2);
                var reorderLevel = faker.Random.Int(8, 20);
                // Ensure ~15 products across the catalog start at/below reorder level for low-stock queries
                var isIntentionalLowStock = (cIdx * 10 + pIdx) % 8 == 0;
                var stockQuantity = isIntentionalLowStock
                    ? faker.Random.Int(1, reorderLevel)
                    : faker.Random.Int(reorderLevel + 10, 180);

                products.Add(new Product
                {
                    Sku = sku,
                    Name = names[pIdx],
                    Description = $"{names[pIdx]} — {faker.Commerce.ProductAdjective()} {faker.Commerce.ProductMaterial()} edition built for reliability and daily performance.",
                    Price = price,
                    Currency = "USD",
                    StockQuantity = stockQuantity,
                    ReorderLevel = reorderLevel,
                    WeightKg = decimal.Round(faker.Random.Decimal(0.12m, 8.50m), 3),
                    IsActive = true,
                    IsFeatured = pIdx is 0 or 1,
                    CategoryId = category.Id,
                    CreatedAtUtc = now.AddDays(-faker.Random.Int(60, 220))
                });
            }
        }

        await _dbContext.Products.AddRangeAsync(products, cancellationToken);

        // 3. Seed 60 Customers across all loyalty tiers
        List<Customer> customers = [with(capacity: 60)];
        HashSet<string> usedEmails = [with(StringComparer.OrdinalIgnoreCase)];

        for (var i = 0; i < 60; i++)
        {
            var firstName = faker.Name.FirstName();
            var lastName = faker.Name.LastName();
            var emailBase = $"{firstName}.{lastName}".ToLowerInvariant().Replace("'", string.Empty).Replace(" ", string.Empty);
            var email = $"{emailBase}.{i + 1}@example.com";
            usedEmails.Add(email);

            var tier = i switch
            {
                < 27 => CustomerTier.Standard,
                < 42 => CustomerTier.Silver,
                < 54 => CustomerTier.Gold,
                _ => CustomerTier.Platinum
            };

            customers.Add(new Customer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = faker.Phone.PhoneNumber("+1-###-###-####"),
                Tier = tier,
                IsActive = true,
                ShippingAddress = new Address(
                    faker.Address.StreetAddress(),
                    faker.Address.City(),
                    faker.Address.StateAbbr(),
                    faker.Address.ZipCode("#####"),
                    "USA"),
                CreatedAtUtc = now.AddDays(-faker.Random.Int(30, 220))
            });
        }

        await _dbContext.Customers.AddRangeAsync(customers, cancellationToken);

        // 4. Seed 150 Orders with 1..5 OrderItems each (~450+ OrderItems)
        List<Order> orders = [with(capacity: 150)];
        for (var i = 0; i < 150; i++)
        {
            var customer = customers[faker.Random.Int(0, customers.Count - 1)];
            var orderedAt = now.AddDays(-faker.Random.Int(1, 180)).AddMinutes(-faker.Random.Int(0, 1400));

            var status = faker.Random.Int(1, 100) switch
            {
                <= 55 => OrderStatus.Delivered,
                <= 75 => OrderStatus.Shipped,
                <= 86 => OrderStatus.Confirmed,
                <= 94 => OrderStatus.Pending,
                _ => OrderStatus.Cancelled
            };

            var order = new Order
            {
                OrderNumber = $"ORD-{orderedAt:yyyyMMdd}-{i + 1:D4}",
                CustomerId = customer.Id,
                Status = status,
                Currency = "USD",
                Notes = i % 5 == 0 ? faker.Lorem.Sentence(6) : null,
                ShippingAddress = customer.ShippingAddress.Clone(),
                OrderedAtUtc = orderedAt,
                CreatedAtUtc = orderedAt,
                ShippedAtUtc = status is OrderStatus.Shipped or OrderStatus.Delivered
                    ? orderedAt.AddDays(1)
                    : null,
                DeliveredAtUtc = status is OrderStatus.Delivered
                    ? orderedAt.AddDays(faker.Random.Int(3, 6))
                    : null
            };

            var itemCount = faker.Random.Int(1, 5);
            var selectedProducts = faker.PickRandom(products, itemCount).ToList();

            foreach (var prod in selectedProducts)
            {
                var qty = faker.Random.Int(1, 3);
                order.Items.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = prod.Id,
                    ProductSku = prod.Sku,
                    ProductName = prod.Name,
                    UnitPrice = prod.Price,
                    Quantity = qty,
                    LineTotal = decimal.Round(prod.Price * qty, 2, MidpointRounding.AwayFromZero)
                });
            }

            order.RecalculateTotals(customer.GetDiscountRate());
            orders.Add(order);
        }

        await _dbContext.Orders.AddRangeAsync(orders, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var totalOrderItems = orders.Sum(o => o.Items.Count);
        LogSeedCompleted(_logger, categories.Count, products.Count, customers.Count, orders.Count, totalOrderItems);
    }

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Seeded database with {CategoryCount} categories, {ProductCount} products, {CustomerCount} customers, {OrderCount} orders, and {OrderItemCount} order items")]
    private static partial void LogSeedCompleted(
        ILogger logger,
        int categoryCount,
        int productCount,
        int customerCount,
        int orderCount,
        int orderItemCount);
}
