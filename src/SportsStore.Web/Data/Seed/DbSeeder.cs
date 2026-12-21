using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsStore.Web.Models.Entities;
using SportsStore.Web.Models.Enums;

namespace SportsStore.Web.Data.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider, bool isDevelopment)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var env = services.GetRequiredService<IWebHostEnvironment>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await SeedRolesAsync(roleManager);
        await SeedAdminUserAsync(userManager, configuration, isDevelopment, logger);

        if (!await context.Categories.AnyAsync())
        {
            await SeedCatalogAsync(context, env.WebRootPath);
        }

        if (isDevelopment)
        {
            await SeedDemoCustomerAndOrdersAsync(context, userManager);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["Admin", "Customer"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        bool isDevelopment,
        ILogger logger)
    {
        var adminEmail = configuration["ADMIN_EMAIL"];
        var adminPassword = configuration["ADMIN_PASSWORD"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            if (!isDevelopment)
            {
                logger.LogWarning("ADMIN_EMAIL or ADMIN_PASSWORD is missing in Production; skipping admin user seeding.");
                return;
            }

            logger.LogWarning("ADMIN_EMAIL or ADMIN_PASSWORD is not configured; skipping admin user seeding.");
            return;
        }

        var existing = await userManager.FindByEmailAsync(adminEmail);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, "Admin"))
            {
                await userManager.AddToRoleAsync(existing, "Admin");
            }
            return;
        }

        var adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = "ArenaFit Administrator",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
            logger.LogInformation("Seeded Admin user {Email}.", adminEmail);
        }
        else
        {
            logger.LogError("Failed to seed Admin user: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task SeedCatalogAsync(AppDbContext context, string webRootPath)
    {
        var seedImagesDir = Path.Combine(webRootPath, "images", "seed");
        Directory.CreateDirectory(seedImagesDir);

        // 1. Brands
        var brands = new List<Brand>
        {
            new() { Name = "CA Sports", IsActive = true },
            new() { Name = "Forward Sports", IsActive = true },
            new() { Name = "Yonex", IsActive = true },
            new() { Name = "Nike", IsActive = true },
            new() { Name = "Adidas", IsActive = true },
            new() { Name = "ArenaFit Pro", IsActive = true }
        };
        context.Brands.AddRange(brands);
        await context.SaveChangesAsync();

        var brandByName = brands.ToDictionary(b => b.Name);

        // 2. Parent & Child Categories (8 parents + children)
        var categorySpecs = new (string Name, string Slug, string Color, (string Name, string Slug)[] Children)[]
        {
            ("Cricket", "cricket", "#1b4332", new[]
            {
                ("Cricket Bats", "cricket-bats"),
                ("Cricket Balls", "cricket-balls"),
                ("Protective Gear", "cricket-protective-gear")
            }),
            ("Football", "football", "#0b1b33", new[]
            {
                ("Footballs", "footballs"),
                ("Football Boots", "football-boots"),
                ("Training Cones & Nets", "football-training")
            }),
            ("Badminton & Racquets", "badminton-racquets", "#3a0ca3", new[]
            {
                ("Badminton Rackets", "badminton-rackets"),
                ("Shuttlecocks", "shuttlecocks"),
                ("Tennis & Squash", "tennis-squash")
            }),
            ("Gym & Fitness", "gym-fitness", "#9b2226", new[]
            {
                ("Dumbbells & Weights", "dumbbells-weights"),
                ("Barbells & Plates", "barbells-plates"),
                ("Resistance Bands", "resistance-bands")
            }),
            ("Home Fitness", "home-fitness", "#ca6702", new[]
            {
                ("Yoga & Mats", "yoga-mats"),
                ("Cardio & Steppers", "cardio-steppers"),
                ("Pull-Up & Push-Up Bars", "pullup-pushup-bars")
            }),
            ("Running & Apparel", "running-apparel", "#005f73", new[]
            {
                ("Running Shoes", "running-shoes"),
                ("Sports T-Shirts", "sports-tshirts"),
                ("Tracksuits & Shorts", "tracksuits-shorts")
            }),
            ("Outdoor & Camping", "outdoor-camping", "#2d6a4f", new[]
            {
                ("Camping Tents", "camping-tents"),
                ("Hydration & Bottles", "hydration-bottles"),
                ("Backpacks & Duffels", "backpacks-duffels")
            }),
            ("Accessories", "accessories", "#5c4d7d", new[]
            {
                ("Gym Gloves & Straps", "gym-gloves-straps"),
                ("Skipping Ropes", "skipping-ropes"),
                ("Grips & Tape", "grips-tape")
            })
        };

        var catBySlug = new Dictionary<string, Category>();
        var catColorBySlug = new Dictionary<string, string>();

        foreach (var spec in categorySpecs)
        {
            var parent = new Category
            {
                Name = spec.Name,
                Slug = spec.Slug,
                Description = $"{spec.Name} equipment and gear",
                IsActive = true
            };
            context.Categories.Add(parent);
            await context.SaveChangesAsync();
            catBySlug[parent.Slug] = parent;
            catColorBySlug[parent.Slug] = spec.Color;

            foreach (var child in spec.Children)
            {
                var sub = new Category
                {
                    Name = child.Name,
                    Slug = child.Slug,
                    ParentCategoryId = parent.Id,
                    Description = $"{child.Name} in {spec.Name}",
                    IsActive = true
                };
                context.Categories.Add(sub);
                catBySlug[sub.Slug] = sub;
                catColorBySlug[sub.Slug] = spec.Color;
            }
            await context.SaveChangesAsync();
        }

        // 3. 30 Realistic Products with 1 to 4 variants each
        var productSpecs = new List<(string Name, string Slug, string CatSlug, string BrandName, decimal BasePrice, GoalTag Goal, string Desc, (string Label, string Sku, decimal? PriceOverride, int Stock)[] Variants)>
        {
            ("CA Plus 15000 English Willow Bat", "ca-plus-15000-bat", "cricket-bats", "CA Sports", 28500m, GoalTag.TeamSport,
                "Grade-A English willow cricket bat crafted in Sialkot with thick edges and balanced pick-up.",
                new[] { ("SH / Light (1160g)", "CA-BAT-SHL", (decimal?)null, 8), ("SH / Medium (1200g)", "CA-BAT-SHM", (decimal?)null, 12), ("SH / Heavy (1250g)", "CA-BAT-SHH", (decimal?)29500m, 5) }),
            ("CA Gold Tape Ball Bat", "ca-gold-tape-ball-bat", "cricket-bats", "CA Sports", 4800m, GoalTag.TeamSport,
                "Lightweight coconut-wood tape ball bat built for street and night-tournament cricket.",
                new[] { ("Full Size / 850g", "CA-TB-850", (decimal?)null, 20), ("Full Size / 920g", "CA-TB-920", (decimal?)null, 15) }),
            ("CA Hard Leather Match Ball (Red)", "ca-leather-match-ball", "cricket-balls", "CA Sports", 1850m, GoalTag.TeamSport,
                "Four-piece alum-tanned leather cricket ball suitable for 40-over club matches.",
                new[] { ("Standard", "CA-BALL-RED", (decimal?)null, 40) }),
            ("ArenaFit Batting Pads Pro", "arenafit-batting-pads-pro", "cricket-protective-gear", "ArenaFit Pro", 6200m, GoalTag.TeamSport,
                "High-density foam leg guards with breathable mesh bolsters and wide Velcro straps.",
                new[] { ("Youth", "AF-PAD-YTH", (decimal?)5800m, 10), ("Adult", "AF-PAD-ADT", (decimal?)null, 14) }),
            ("CA Titanium Cricket Helmet", "ca-titanium-helmet", "cricket-protective-gear", "CA Sports", 7500m, GoalTag.TeamSport,
                "ABS outer shell with adjustable steel grille and sweat-absorbent inner padding.",
                new[] { ("Medium", "CA-HLM-M", (decimal?)null, 9), ("Large", "CA-HLM-L", (decimal?)null, 7) }),

            ("Forward FIFA Quality Match Football", "forward-fifa-match-football", "footballs", "Forward Sports", 5500m, GoalTag.TeamSport,
                "Thermo-bonded Sialkot match football with textured PU casing for accurate flight.",
                new[] { ("Size 4", "FWD-FB-S4", (decimal?)5100m, 15), ("Size 5", "FWD-FB-S5", (decimal?)null, 22) }),
            ("Adidas Al Rihla Training Football", "adidas-training-football", "footballs", "Adidas", 4200m, GoalTag.TeamSport,
                "Durable machine-stitched TPU football ideal for daily grass and turf sessions.",
                new[] { ("Size 5", "ADI-FB-S5", (decimal?)null, 18) }),
            ("Nike Mercurial Turf Boots", "nike-mercurial-turf-boots", "football-boots", "Nike", 13500m, GoalTag.TeamSport,
                "Lightweight synthetic upper with rubber turf studs for explosive acceleration on artificial grass.",
                new[] { ("UK 7", "NK-TB-7", (decimal?)null, 6), ("UK 8", "NK-TB-8", (decimal?)null, 10), ("UK 9", "NK-TB-9", (decimal?)null, 8), ("UK 10", "NK-TB-10", (decimal?)null, 4) }),
            ("ArenaFit Agility Cones (Set of 20)", "arenafit-agility-cones", "football-training", "ArenaFit Pro", 1450m, GoalTag.Cardio,
                "Flexible bright orange and neon training marker cones with carry holder.",
                new[] { ("Standard", "AF-CONE-20", (decimal?)null, 35) }),

            ("Yonex Astrox 77 Badminton Racket", "yonex-astrox-77-racket", "badminton-rackets", "Yonex", 14900m, GoalTag.Cardio,
                "Head-heavy graphite badminton racket engineered for steep smashes and fast recovery.",
                new[] { ("4U / G5", "YNX-AX77-4U", (decimal?)null, 10), ("3U / G4", "YNX-AX77-3U", (decimal?)15500m, 6) }),
            ("ArenaFit Carbon Dual Racket Set", "arenafit-carbon-racket-set", "badminton-rackets", "ArenaFit Pro", 3800m, GoalTag.Cardio,
                "Pair of lightweight carbon-alloy badminton rackets with full padded cover.",
                new[] { ("Standard", "AF-BAD-SET", (decimal?)null, 25) }),
            ("Yonex Mavis 350 Nylon Shuttles (Tube of 6)", "yonex-mavis-350-shuttles", "shuttlecocks", "Yonex", 2400m, GoalTag.Cardio,
                "Tournament-grade nylon shuttlecocks with consistent flight recovery.",
                new[] { ("Medium Speed (Blue)", "YNX-M350-BLU", (decimal?)null, 30), ("Slow Speed (Green)", "YNX-M350-GRN", (decimal?)null, 18) }),
            ("ArenaFit Graphite Tennis Racket", "arenafit-graphite-tennis-racket", "tennis-squash", "ArenaFit Pro", 8900m, GoalTag.Outdoor,
                "27-inch pre-strung graphite composite tennis racket with vibration dampener.",
                new[] { ("Grip L2", "AF-TEN-L2", (decimal?)null, 8), ("Grip L3", "AF-TEN-L3", (decimal?)null, 11) }),

            ("ArenaFit Hex Rubber Dumbbell (Pair)", "arenafit-hex-dumbbell-pair", "dumbbells-weights", "ArenaFit Pro", 4500m, GoalTag.Strength,
                "Anti-roll hexagonal rubber-coated cast iron dumbbells with knurled chrome handles.",
                new[] { ("5 kg Pair", "AF-DB-5KG", (decimal?)4500m, 16), ("10 kg Pair", "AF-DB-10KG", (decimal?)8800m, 12), ("15 kg Pair", "AF-DB-15KG", (decimal?)12900m, 8), ("20 kg Pair", "AF-DB-20KG", (decimal?)16800m, 4) }),
            ("ArenaFit Adjustable Dumbbell Set 20kg", "arenafit-adjustable-dumbbell-20kg", "dumbbells-weights", "ArenaFit Pro", 11500m, GoalTag.Strength,
                "Complete 20 kg spin-lock cast iron dumbbell set with connector rod and carry case.",
                new[] { ("20 kg Set", "AF-ADJ-20KG", (decimal?)null, 14) }),
            ("ArenaFit Olympic Barbell 7ft (20kg)", "arenafit-olympic-barbell-7ft", "barbells-plates", "ArenaFit Pro", 19500m, GoalTag.Strength,
                "Hard-chrome 220cm Olympic barbell with brass bushings and 50mm sleeves.",
                new[] { ("Standard", "AF-BAR-7FT", (decimal?)null, 7) }),
            ("ArenaFit Bumper Weight Plates (Pair)", "arenafit-bumper-plates-pair", "barbells-plates", "ArenaFit Pro", 6800m, GoalTag.Strength,
                "High-density virgin rubber Olympic bumper plates with steel centre ring.",
                new[] { ("5 kg Pair", "AF-PLT-5", (decimal?)6800m, 12), ("10 kg Pair", "AF-PLT-10", (decimal?)12800m, 10), ("20 kg Pair", "AF-PLT-20", (decimal?)24500m, 5) }),
            ("ArenaFit Fabric Resistance Bands (3-Pack)", "arenafit-fabric-resistance-bands", "resistance-bands", "ArenaFit Pro", 2200m, GoalTag.Strength,
                "Non-slip woven glute and leg resistance bands in Light, Medium, and Heavy tension.",
                new[] { ("Standard", "AF-BND-3PK", (decimal?)null, 30) }),

            ("ArenaFit TPE Yoga & Exercise Mat (8mm)", "arenafit-tpe-yoga-mat-8mm", "yoga-mats", "ArenaFit Pro", 2950m, GoalTag.Recovery,
                "Eco-friendly dual-layer non-slip TPE mat with alignment lines and carry strap.",
                new[] { ("Navy / Orange", "AF-MAT-NVY", (decimal?)null, 24), ("Charcoal / Black", "AF-MAT-BLK", (decimal?)null, 20) }),
            ("ArenaFit High-Density Foam Roller", "arenafit-foam-roller", "yoga-mats", "ArenaFit Pro", 1950m, GoalTag.Recovery,
                "Textured EVA myofascial release roller for post-workout muscle recovery.",
                new[] { ("33 cm", "AF-ROL-33", (decimal?)null, 22), ("45 cm", "AF-ROL-45", (decimal?)2450m, 12) }),
            ("ArenaFit Aerobic Stepper Deck", "arenafit-aerobic-stepper", "cardio-steppers", "ArenaFit Pro", 5400m, GoalTag.Cardio,
                "3-level height adjustable non-slip cardio stepper for home HIIT workouts.",
                new[] { ("Standard", "AF-STP-01", (decimal?)null, 10) }),
            ("ArenaFit Doorway Pull-Up Bar", "arenafit-doorway-pullup-bar", "pullup-pushup-bars", "ArenaFit Pro", 3600m, GoalTag.Strength,
                "Heavy-duty steel doorway chin-up bar with multi-grip foam padding, no drilling required.",
                new[] { ("Standard", "AF-PUB-01", (decimal?)null, 15) }),
            ("ArenaFit Rotating Push-Up Handles", "arenafit-pushup-handles", "pullup-pushup-bars", "ArenaFit Pro", 1750m, GoalTag.Strength,
                "Ergonomic wrist-friendly push-up bars with non-slip rubber base.",
                new[] { ("Standard", "AF-PSH-01", (decimal?)null, 25) }),

            ("Nike Pegasus 41 Running Shoes", "nike-pegasus-41-running-shoes", "running-shoes", "Nike", 24500m, GoalTag.Cardio,
                "Responsive Air Zoom cushioning and breathable engineered mesh for road running.",
                new[] { ("UK 7", "NK-PEG-7", (decimal?)null, 5), ("UK 8", "NK-PEG-8", (decimal?)null, 9), ("UK 9", "NK-PEG-9", (decimal?)null, 7), ("UK 10", "NK-PEG-10", (decimal?)null, 3) }),
            ("Adidas Runfalcon 5 Trainers", "adidas-runfalcon-5-trainers", "running-shoes", "Adidas", 14200m, GoalTag.Cardio,
                "Lightweight Cloudfoam midsole running shoes built for everyday treadmill and road miles.",
                new[] { ("UK 8", "ADI-RF5-8", (decimal?)null, 10), ("UK 9", "ADI-RF5-9", (decimal?)null, 11), ("UK 10", "ADI-RF5-10", (decimal?)null, 6) }),
            ("ArenaFit Dry-Fit Training Tee", "arenafit-dryfit-training-tee", "sports-tshirts", "ArenaFit Pro", 1650m, GoalTag.Cardio,
                "Moisture-wicking athletic jersey tee with flatlock seams for chafe-free training.",
                new[] { ("Size S / Navy", "AF-TEE-S", (decimal?)null, 18), ("Size M / Navy", "AF-TEE-M", (decimal?)null, 25), ("Size L / Black", "AF-TEE-L", (decimal?)null, 20), ("Size XL / Black", "AF-TEE-XL", (decimal?)null, 12) }),
            ("Adidas 3-Stripes Training Shorts", "adidas-3stripes-shorts", "tracksuits-shorts", "Adidas", 3200m, GoalTag.Cardio,
                "Breathable Aeroready woven shorts with zip pockets for gym and running.",
                new[] { ("Size M", "ADI-SH-M", (decimal?)null, 14), ("Size L", "ADI-SH-L", (decimal?)null, 16), ("Size XL", "ADI-SH-XL", (decimal?)null, 9) }),

            ("ArenaFit 4-Person Waterproof Tent", "arenafit-4person-tent", "camping-tents", "ArenaFit Pro", 16500m, GoalTag.Outdoor,
                "Double-layer UV-resistant dome tent built for northern Pakistan trekking and family camping.",
                new[] { ("4-Person", "AF-TNT-4P", (decimal?)null, 6) }),
            ("ArenaFit Insulated Steel Flask 1L", "arenafit-steel-flask-1l", "hydration-bottles", "ArenaFit Pro", 1800m, GoalTag.Outdoor,
                "Double-wall vacuum insulated stainless steel bottle keeping water cold for 24 hours.",
                new[] { ("Matte Black 1L", "AF-BTL-BLK", (decimal?)null, 30), ("Navy 1L", "AF-BTL-NVY", (decimal?)null, 25) }),
            ("ArenaFit Pro Gym Duffel Bag 45L", "arenafit-gym-duffel-45l", "backpacks-duffels", "ArenaFit Pro", 4400m, GoalTag.Outdoor,
                "Water-resistant sports duffel with ventilated shoe compartment and padded shoulder strap.",
                new[] { ("Standard", "AF-BAG-45L", (decimal?)null, 16) }),

            ("ArenaFit Padded Leather Gym Gloves", "arenafit-leather-gym-gloves", "gym-gloves-straps", "ArenaFit Pro", 1400m, GoalTag.Strength,
                "Wrist-wrap weightlifting gloves with reinforced palm padding.",
                new[] { ("Medium", "AF-GLV-M", (decimal?)null, 22), ("Large", "AF-GLV-L", (decimal?)null, 20) }),
            ("ArenaFit Speed Ball-Bearing Jump Rope", "arenafit-speed-jump-rope", "skipping-ropes", "ArenaFit Pro", 1150m, GoalTag.Cardio,
                "Adjustable steel-cable speed rope with 360-degree ball bearings for double-unders.",
                new[] { ("Standard", "AF-ROPE-01", (decimal?)null, 40) })
        };

        foreach (var spec in productSpecs)
        {
            var category = catBySlug[spec.CatSlug];
            var brand = brandByName[spec.BrandName];
            var color = catColorBySlug[spec.CatSlug];
            var svgPath = $"/images/seed/{spec.Slug}.svg";
            WriteSeedSvg(Path.Combine(seedImagesDir, $"{spec.Slug}.svg"), spec.Name, category.Name, color);

            var product = new Product
            {
                Name = spec.Name,
                Slug = spec.Slug,
                Description = spec.Desc,
                CategoryId = category.Id,
                BrandId = brand.Id,
                BasePrice = spec.BasePrice,
                PrimaryImagePath = svgPath,
                GoalTag = spec.Goal,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-Random.Shared.Next(1, 30))
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            foreach (var v in spec.Variants)
            {
                var variant = new ProductVariant
                {
                    ProductId = product.Id,
                    Sku = v.Sku,
                    VariantLabel = v.Label,
                    PriceOverride = v.PriceOverride,
                    StockQuantity = v.Stock,
                    IsActive = true
                };
                context.ProductVariants.Add(variant);
                await context.SaveChangesAsync();

                context.StockMovements.Add(new StockMovement
                {
                    ProductVariantId = variant.Id,
                    QuantityChange = v.Stock,
                    Reason = StockMovementReason.InitialStock,
                    CreatedAtUtc = product.CreatedAtUtc
                });
            }
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedDemoCustomerAndOrdersAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        const string demoEmail = "demo@example.com";
        var demoUser = await userManager.FindByEmailAsync(demoEmail);
        if (demoUser is null)
        {
            demoUser = new ApplicationUser
            {
                UserName = demoEmail,
                Email = demoEmail,
                EmailConfirmed = true,
                FullName = "Hamza Tariq",
                PhoneNumber = "0300-1234567",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow.AddDays(-14)
            };

            var result = await userManager.CreateAsync(demoUser, "Demo@1234");
            if (!result.Succeeded)
            {
                return;
            }
            await userManager.AddToRoleAsync(demoUser, "Customer");

            context.CustomerProfiles.Add(new CustomerProfile
            {
                UserId = demoUser.Id,
                PhoneNumber = "0300-1234567",
                Gender = Gender.Male,
                FavouriteSport = "Cricket"
            });

            context.Addresses.Add(new Address
            {
                UserId = demoUser.Id,
                Label = "Home",
                RecipientName = "Hamza Tariq",
                PhoneNumber = "0300-1234567",
                AddressLine1 = "House 42, Block B, Model Town",
                City = "Lahore",
                Province = Province.Punjab,
                PostalCode = "54700",
                IsDefault = true
            });

            await context.SaveChangesAsync();
        }

        if (await context.Orders.AnyAsync())
        {
            return;
        }

        var variants = await context.ProductVariants
            .Include(v => v.Product)
            .OrderBy(v => v.Id)
            .Take(6)
            .ToListAsync();

        if (variants.Count < 4)
        {
            return;
        }

        // Order 1: Delivered (eligible for reviews)
        await CreateSeedOrderAsync(context, demoUser.Id, "AF-20261210-DEMO01",
            OrderStatus.Delivered, DateTime.UtcNow.AddDays(-10),
            new[] { (variants[0], 1), (variants[2], 2) }, 0m, PaymentStatus.Paid);

        // Order 2: Shipped
        await CreateSeedOrderAsync(context, demoUser.Id, "AF-20261215-DEMO02",
            OrderStatus.Shipped, DateTime.UtcNow.AddDays(-4),
            new[] { (variants[1], 1) }, 250m, PaymentStatus.Pending);

        // Order 3: Pending
        await CreateSeedOrderAsync(context, demoUser.Id, "AF-20261220-DEMO03",
            OrderStatus.Pending, DateTime.UtcNow.AddDays(-1),
            new[] { (variants[3], 1) }, 250m, PaymentStatus.Pending);

        // Sample approved reviews for the delivered products
        var reviewedProductIds = new HashSet<int>();
        foreach (var v in new[] { variants[0], variants[2] })
        {
            if (reviewedProductIds.Add(v.ProductId))
            {
                context.Reviews.Add(new Review
                {
                    ProductId = v.ProductId,
                    UserId = demoUser.Id,
                    Rating = 5,
                    Title = "Top quality gear!",
                    Comment = "Delivered on time in Lahore with Cash on Delivery. Build quality is solid and exactly as described.",
                    CreatedAtUtc = DateTime.UtcNow.AddDays(-7),
                    IsApproved = true
                });
            }
        }
        await context.SaveChangesAsync();
    }

    private static async Task CreateSeedOrderAsync(
        AppDbContext context,
        string userId,
        string orderNumber,
        OrderStatus status,
        DateTime placedAtUtc,
        (ProductVariant Variant, int Qty)[] lines,
        decimal deliveryFee,
        PaymentStatus paymentStatus)
    {
        decimal subTotal = lines.Sum(l => (l.Variant.PriceOverride ?? l.Variant.Product.BasePrice) * l.Qty);
        decimal total = subTotal + deliveryFee;

        var order = new Order
        {
            OrderNumber = orderNumber,
            UserId = userId,
            Status = status,
            PlacedAtUtc = placedAtUtc,
            SubTotal = subTotal,
            DeliveryFee = deliveryFee,
            TotalAmount = total,
            RecipientName = "Hamza Tariq",
            Phone = "0300-1234567",
            Line1 = "House 42, Block B, Model Town",
            City = "Lahore",
            Province = Province.Punjab,
            PostalCode = "54700"
        };

        foreach (var (variant, qty) in lines)
        {
            var unitPrice = variant.PriceOverride ?? variant.Product.BasePrice;
            order.Items.Add(new OrderItem
            {
                ProductVariantId = variant.Id,
                ProductNameSnapshot = variant.Product.Name,
                VariantLabelSnapshot = variant.VariantLabel,
                UnitPrice = unitPrice,
                Quantity = qty,
                LineTotal = unitPrice * qty
            });
        }

        order.Payment = new Payment
        {
            Method = PaymentMethod.CashOnDelivery,
            Status = paymentStatus,
            Amount = total,
            PaidAtUtc = paymentStatus == PaymentStatus.Paid ? placedAtUtc.AddDays(3) : null
        };

        order.StatusHistory.Add(new OrderStatusHistory
        {
            FromStatus = OrderStatus.Pending,
            ToStatus = status,
            ChangedAtUtc = placedAtUtc,
            ChangedByUserId = userId,
            Note = "Seeded sample order"
        });

        context.Orders.Add(order);
        await context.SaveChangesAsync();
    }

    private static void WriteSeedSvg(string filePath, string productName, string categoryName, string bgColor)
    {
        if (File.Exists(filePath))
        {
            return;
        }

        var safeName = System.Security.SecurityElement.Escape(productName) ?? productName;
        var safeCat = System.Security.SecurityElement.Escape(categoryName) ?? categoryName;
        var svg = $"""
            <svg xmlns="http://www.w3.org/2000/svg" width="600" height="450" viewBox="0 0 600 450">
              <defs>
                <linearGradient id="g" x1="0" y1="0" x2="1" y2="1">
                  <stop offset="0%" stop-color="{bgColor}"/>
                  <stop offset="100%" stop-color="#0b1b33"/>
                </linearGradient>
              </defs>
              <rect width="600" height="450" fill="url(#g)"/>
              <circle cx="510" cy="80" r="90" fill="#ff6a1a" fill-opacity="0.16"/>
              <circle cx="80" cy="390" r="110" fill="#ffffff" fill-opacity="0.06"/>
              <rect x="40" y="40" width="140" height="34" rx="17" fill="#ff6a1a"/>
              <text x="110" y="62" font-family="Segoe UI, Arial, sans-serif" font-size="14" font-weight="700" fill="#ffffff" text-anchor="middle">ARENAFIT</text>
              <text x="300" y="210" font-family="Segoe UI, Arial, sans-serif" font-size="24" font-weight="700" fill="#ffffff" text-anchor="middle">{safeName}</text>
              <text x="300" y="250" font-family="Segoe UI, Arial, sans-serif" font-size="16" fill="#cbd5e1" text-anchor="middle">{safeCat}</text>
            </svg>
            """;
        File.WriteAllText(filePath, svg, Encoding.UTF8);
    }
}
