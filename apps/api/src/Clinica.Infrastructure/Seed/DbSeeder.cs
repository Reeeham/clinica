using Clinica.Domain.Entities;
using Clinica.Domain.Enums;
using Clinica.Infrastructure.Auth;
using Clinica.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Clinica.Infrastructure.Seed;

public static class DbSeeder
{
    // Always ensure super admin exists, even if clinics are already seeded.
    // Runs on every boot regardless of environment — not gated by SEED_DATA.
    public static async Task EnsureSuperAdminAsync(ClinicaDbContext db, IPasswordHasher hasher)
    {
        var superAdminEmail = "admin@clinica.app";
        if (await db.Employees.IgnoreQueryFilters().AnyAsync(e => e.Email == superAdminEmail)) return;

        db.Employees.Add(new Employee
        {
            Id = Guid.NewGuid(),
            ClinicId = null,
            NameEn = "Super Admin",
            NameAr = "مدير النظام",
            Role = EmployeeRole.SuperAdmin,
            TitleEn = "Platform Admin",
            TitleAr = "مدير المنصة",
            Phone = "00000000000",
            Email = superAdminEmail,
            Status = EmployeeStatus.Active,
            HiredAt = DateTime.UtcNow,
            Salary = 0,
            CommissionRate = 0,
            Specialties = [],
            Color = "#1a1a1a",
            Initials = "SA",
            Rating = 0,
            CanLogin = true,
            PasswordHash = hasher.HashPassword("superadmin1234"),
        });
        await db.SaveChangesAsync();
        Console.WriteLine("Super admin user created: admin@clinica.app / superadmin1234");
    }

    public static async Task SeedAsync(ClinicaDbContext db, IPasswordHasher hasher)
    {
        await EnsureSuperAdminAsync(db, hasher);

        if (await db.Clinics.AnyAsync()) return;

        var clinicId = Guid.Parse("a1b2c3d4-0000-0000-0000-000000000001");
        var passwordHash = hasher.HashPassword("demo1234");

        // Clinic
        var clinic = new Clinic
        {
            Id = clinicId,
            Slug = "nour-aesthetics",
            NameEn = "Nour Aesthetics",
            NameAr = "نور لجمال البشرة",
            TaglineEn = "Advanced skin & laser clinic",
            TaglineAr = "عيادة متقدمة للبشرة والليزر",
            AboutEn = "Nour Aesthetics is a leading cosmetics clinic in New Cairo specializing in laser, skin, and injectable treatments.",
            AboutAr = "نور لجمال البشرة هي عيادة رائدة في التجمع الخامس متخصصة في الليزر والبشرة والحقن.",
            CityEn = "Cairo",
            CityAr = "القاهرة",
            AreaEn = "New Cairo",
            AreaAr = "التجمع الخامس",
            AddressEn = "Street 9, Building 42, New Cairo",
            AddressAr = "شارع ٩، مبنى ٤٢، التجمع الخامس",
            Lat = 30.0250,
            Lng = 31.4980,
            Phone = "0223030404",
            Whatsapp = "201003040506",
            Rating = 4.8f,
            ReviewCount = 312,
            Verified = true,
            Palette = ["#7A2F5F", "#2B5FA8"],
            AmenitiesEn = ["Free parking", "WiFi", "Refreshments", "Private rooms"],
            AmenitiesAr = ["موقف مجاني", "واي فاي", "مرطبات", "غرف خاصة"],
            Specialties = ["laser", "skin", "injectables", "body"],
            Plan = ClinicPlan.Growth,
        };
        db.Clinics.Add(clinic);
        await db.SaveChangesAsync();

        // Rooms
        var rooms = new[]
        {
            new Room { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Room 1 — Laser", NameAr = "غرفة ١ — ليزر", Supports = ["laser", "skin"] },
            new Room { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Room 2 — Laser", NameAr = "غرفة ٢ — ليزر", Supports = ["laser", "body"] },
            new Room { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Room 3 — Injectables", NameAr = "غرفة ٣ — حقن", Supports = ["injectables", "skin"] },
            new Room { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Room 4 — Consultation", NameAr = "غرفة ٤ — استشارة", Supports = ["consultation", "skin", "injectables"] },
        };
        db.Rooms.AddRange(rooms);
        await db.SaveChangesAsync();

        // Employees
        var ownerId = Guid.NewGuid();
        var employees = new[]
        {
            new Employee
            {
                Id = ownerId, ClinicId = clinicId,
                NameEn = "Dr. Nour Hassan", NameAr = "د. نور حسن",
                Role = EmployeeRole.Owner, TitleEn = "Medical Director", TitleAr = "المدير الطبي",
                Phone = "01001234567", Email = "owner@nour-aesthetics.com",
                Status = EmployeeStatus.Active, HiredAt = new DateTime(2024, 1, 1),
                Salary = 0, CommissionRate = 0,
                Specialties = ["laser", "skin", "injectables"],
                Color = "#7A2F5F", Initials = "NH", Rating = 4.9f,
                CanLogin = true, PasswordHash = passwordHash,
            },
            new Employee
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                NameEn = "Dr. Sara Mahmoud", NameAr = "د. سارة محمود",
                Role = EmployeeRole.Doctor, TitleEn = "Dermatologist", TitleAr = "طبيبة جلدية",
                Phone = "01002345678", Email = "sara@nour-aesthetics.com",
                Status = EmployeeStatus.Active, HiredAt = new DateTime(2024, 3, 1),
                Salary = 2500000, CommissionRate = 0.15,
                Specialties = ["skin", "injectables"],
                Color = "#2B5FA8", Initials = "SM", Rating = 4.8f,
                CanLogin = true, PasswordHash = passwordHash,
            },
            new Employee
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                NameEn = "Menna Allah", NameAr = "منة الله",
                Role = EmployeeRole.Therapist, TitleEn = "Laser Therapist", TitleAr = "أخصائية ليزر",
                Phone = "01003456789", Email = "menna@nour-aesthetics.com",
                Status = EmployeeStatus.Active, HiredAt = new DateTime(2024, 5, 1),
                Salary = 1200000, CommissionRate = 0.10,
                Specialties = ["laser", "body"],
                Color = "#1F7A5C", Initials = "MA", Rating = 4.7f,
                CanLogin = false, PasswordHash = null,
            },
            new Employee
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                NameEn = "Reem Khaled", NameAr = "ريم خالد",
                Role = EmployeeRole.Receptionist, TitleEn = "Front Desk", TitleAr = "الاستقبال",
                Phone = "01004567890", Email = "reem@nour-aesthetics.com",
                Status = EmployeeStatus.Active, HiredAt = new DateTime(2024, 6, 1),
                Salary = 800000, CommissionRate = 0,
                Specialties = [],
                Color = "#B5730B", Initials = "RK", Rating = 0,
                CanLogin = true, PasswordHash = passwordHash,
            },
        };
        db.Employees.AddRange(employees);
        await db.SaveChangesAsync();

        // Shifts for employees
        foreach (var emp in employees)
        {
            for (int day = 0; day < 7; day++)
            {
                if (day == 5) continue; // Friday closed
                db.Shifts.Add(new Shift
                {
                    EmployeeId = emp.Id,
                    Day = day,
                    From = "11:00",
                    To = "20:00",
                });
            }
        }
        await db.SaveChangesAsync();

        // Services
        var services = new[]
        {
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Underarm Laser", NameAr = "ليزر تحت الإبط", Category = ServiceCategory.Laser, DescriptionEn = "Diode laser hair removal for underarms.", DescriptionAr = "إزالة شعر تحت الإبط بالليزر الدايود.", DurationMin = 30, Price = 60000, RecommendedSessions = 6, Device = "Diode", RequiresDoctor = false, AftercareEn = "Avoid sun exposure for 48h.", AftercareAr = "تجنب التعرض للشمس لمدة ٤٨ ساعة.", Demand30d = 84 },
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Full Legs Laser", NameAr = "ليزر الساقين بالكامل", Category = ServiceCategory.Laser, DescriptionEn = "Diode laser hair removal for full legs.", DescriptionAr = "إزالة شعر الساقين بالكامل بالليزر.", DurationMin = 60, Price = 150000, RecommendedSessions = 6, Device = "Diode", RequiresDoctor = false, AftercareEn = "Avoid sun exposure for 48h.", AftercareAr = "تجنب التعرض للشمس لمدة ٤٨ ساعة.", Demand30d = 62 },
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Hydrafacial", NameAr = "هايدرا فيشل", Category = ServiceCategory.Skin, DescriptionEn = "Deep cleansing and hydration facial.", DescriptionAr = "تنظيف عميق وترطيب للبشرة.", DurationMin = 45, Price = 120000, RecommendedSessions = 1, Device = null, RequiresDoctor = false, AftercareEn = "Use SPF 50 daily.", AftercareAr = "استخدم واقي شمس ٥٠ يوميًا.", Demand30d = 48 },
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Botox — Glabella", NameAr = "بوتوكس — بين الحاجبين", Category = ServiceCategory.Injectables, DescriptionEn = "Botox injections for glabella lines.", DescriptionAr = "حقن البوتوكس لخطوط بين الحاجبين.", DurationMin = 20, Price = 250000, RecommendedSessions = 1, Device = null, RequiresDoctor = true, AftercareEn = "Do not lie down for 4h.", AftercareAr = "لا تستلقِ لمدة ٤ ساعات.", Demand30d = 22 },
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "CoolSculpting — Abdomen", NameAr = "كول سكالبتنج — البطن", Category = ServiceCategory.Body, DescriptionEn = "Fat freezing for abdomen area.", DescriptionAr = "تجميد الدهون لمنطقة البطن.", DurationMin = 60, Price = 350000, RecommendedSessions = 3, Device = "CoolSculpting", RequiresDoctor = true, AftercareEn = "Massage area gently for 5 min daily.", AftercareAr = "دلك المنطقة بلطف ٥ دقائق يوميًا.", Demand30d = 18 },
            new Service { Id = Guid.NewGuid(), ClinicId = clinicId, NameEn = "Consultation", NameAr = "استشارة", Category = ServiceCategory.Consultation, DescriptionEn = "Initial consultation with dermatologist.", DescriptionAr = "استشارة أولية مع طبيب الجلدية.", DurationMin = 30, Price = 30000, RecommendedSessions = 1, Device = null, RequiresDoctor = true, AftercareEn = "Follow prescribed treatment plan.", AftercareAr = "اتبع خطة العلاج الموصى بها.", Demand30d = 35 },
        };
        db.Services.AddRange(services);
        await db.SaveChangesAsync();

        // Packages
        var laserPkg = new Package
        {
            Id = Guid.NewGuid(), ClinicId = clinicId,
            NameEn = "Full Body Laser Course", NameAr = "كورس ليزر لكامل الجسم",
            DescriptionEn = "6 sessions of full body laser at a discounted rate.", DescriptionAr = "٦ جلسات ليزر لكامل الجسم بسعر مخفض.",
            Price = 800000, ListPrice = 1200000, ValidityDays = 180,
            Published = true, Featured = true, SoldCount = 42,
        };
        laserPkg.Items = new List<PackageItem>
        {
            new() { Package = laserPkg, ServiceId = services[0].Id, Sessions = 6 },
            new() { Package = laserPkg, ServiceId = services[1].Id, Sessions = 6 },
        };
        db.Packages.Add(laserPkg);

        var skinPkg = new Package
        {
            Id = Guid.NewGuid(), ClinicId = clinicId,
            NameEn = "Glow Bundle", NameAr = "باكدج النضارة",
            DescriptionEn = "4 Hydrafacial sessions + 1 consultation.", DescriptionAr = "٤ جلسات هايدرا فيشل + استشارة واحدة.",
            Price = 400000, ListPrice = 510000, ValidityDays = 90,
            Published = true, Featured = false, SoldCount = 28,
        };
        skinPkg.Items = new List<PackageItem>
        {
            new() { Package = skinPkg, ServiceId = services[2].Id, Sessions = 4 },
            new() { Package = skinPkg, ServiceId = services[5].Id, Sessions = 1 },
        };
        db.Packages.Add(skinPkg);
        await db.SaveChangesAsync();

        // Offers
        db.Offers.Add(new Offer
        {
            Id = Guid.NewGuid(), ClinicId = clinicId,
            TitleEn = "Summer Special — 15% off laser", TitleAr = "عرض الصيف — خصم ١٥٪ على الليزر",
            DescriptionEn = "15% off all laser services for new clients.", DescriptionAr = "خصم ١٥٪ على جميع خدمات الليزر للعملاء الجدد.",
            Kind = OfferKind.Percent, Value = 15, Code = "SUMMER15",
            ScopeKind = "services", ScopeIds = [services[0].Id.ToString(), services[1].Id.ToString()],
            StartsAt = new DateTime(2026, 6, 1), EndsAt = new DateTime(2026, 9, 30),
            UsageLimit = 100, UsedCount = 23, Published = true,
        });
        await db.SaveChangesAsync();

        // Branch for clinic 1
        var branch1 = new Branch
        {
            Id = Guid.NewGuid(), ClinicId = clinicId,
            NameEn = "Sheikh Zayed Branch", NameAr = "فرع الشيخ زايد",
            CityEn = "Giza", CityAr = "الجيزة",
            AreaEn = "Sheikh Zayed", AreaAr = "الشيخ زايد",
            AddressEn = "Beverly Hills, Sodic West, Sheikh Zayed", AddressAr = "بيفرلي هيلز، سوديك ويست، الشيخ زايد",
            Phone = "0238450101", Lat = 30.0410, Lng = 30.9750, Active = true,
            CreatedAt = DateTime.UtcNow.AddDays(-150),
        };
        db.Branches.Add(branch1);
        await db.SaveChangesAsync();

        // Rich demo customers
        var rng = new Random(42);
        var palette = new[] { "#7A2F5F", "#2B5FA8", "#1F7A5C", "#B5730B", "#9B3D77", "#5A4FB8", "#C0392B", "#2874A6" };
        var femaleFirst = new (string En, string Ar)[]
        {
            ("Farida","فريدة"),("Sara","سارة"),("Nadine","نادين"),("Menna","منة"),("Habiba","حبيبة"),
            ("Salma","سلمى"),("Mariam","مريم"),("Yasmin","ياسمين"),("Nourhan","نورهان"),("Rana","رنا"),
            ("Dina","دينا"),("Aya","آية"),("Hoda","هدى"),("Laila","ليلى"),("Mona","منى"),
            ("Heba","هبة"),("Rania","رانيا"),("Nesrine","نسرين"),("Dalia","داليا"),("Amina","أمينة"),
        };
        var maleFirst = new (string En, string Ar)[]
        {
            ("Karim","كريم"),("Omar","عمر"),("Ahmed","أحمد"),("Mohamed","محمد"),("Tarek","طارق"),
            ("Hassan","حسن"),("Mostafa","مصطفى"),("Khaled","خالد"),("Amr","عمرو"),("Mahmoud","محمود"),
        };
        var lastNames = new (string En, string Ar)[]
        {
            ("Hassan","حسن"),("Mahmoud","محمود"),("Adel","عادل"),("Tarek","طارق"),("Ibrahim","إبراهيم"),
            ("Saleh","صالح"),("Fahmy","فهمي"),("El-Sayed","السيد"),("Naguib","نجيب"),("Farouk","فاروق"),
            ("Aziz","عزيز"),("Samir","سمير"),("Kamel","كامل"),("Zaki","زكي"),("Amin","أمين"),
        };
        var sources = new[] { CustomerSource.App, CustomerSource.WalkIn, CustomerSource.Instagram, CustomerSource.Referral, CustomerSource.Phone };
        var sourceWeights = new[] { 40, 25, 20, 10, 5 };
        var tagPool = new[] { "VIP", "Laser course", "Bride", "Sensitive skin", "Regular", "Package holder", "Student", "New" };
        var skinTypes = new[] { "II", "III", "IV", "V" };
        var customers = new List<Customer>();
        for (int i = 0; i < 36; i++)
        {
            var isFemale = rng.Next(100) < 80;
            var first = isFemale ? femaleFirst[rng.Next(femaleFirst.Length)] : maleFirst[rng.Next(maleFirst.Length)];
            var last = lastNames[rng.Next(lastNames.Length)];
            var created = DateTime.UtcNow.AddDays(-rng.Next(5, 300));
            var hasEmail = rng.Next(100) < 70;
            var tags = new List<string>();
            if (rng.Next(100) < 45) tags.Add(tagPool[rng.Next(tagPool.Length)]);
            if (rng.Next(100) < 20) tags.Add(tagPool[rng.Next(tagPool.Length)]);
            var srcRoll = rng.Next(100); var src = CustomerSource.WalkIn; var acc = 0;
            for (int s = 0; s < sources.Length; s++) { acc += sourceWeights[s]; if (srcRoll < acc) { src = sources[s]; break; } }
            customers.Add(new Customer
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                BranchId = rng.Next(100) < 25 ? branch1.Id : null,
                NameEn = $"{first.En} {last.En}", NameAr = $"{first.Ar} {last.Ar}",
                Phone = $"01{(rng.Next(3) switch { 0 => "00", 1 => "10", _ => "11" })}{rng.Next(10000000, 99999999)}",
                Email = hasEmail ? $"{first.En.ToLower()}.{last.En.ToLower().Replace("-", "")}{rng.Next(1, 99)}@gmail.com" : null,
                Gender = isFemale ? "female" : "male",
                BirthDate = new DateTime(rng.Next(1975, 2004), rng.Next(1, 13), rng.Next(1, 28)),
                SkinType = rng.Next(100) < 70 ? skinTypes[rng.Next(skinTypes.Length)] : null,
                Allergies = rng.Next(100) < 12 ? ["Lidocaine"] : [],
                Conditions = rng.Next(100) < 15 ? ["Active acne"] : [],
                Notes = rng.Next(100) < 20 ? "Prefers evening appointments." : null,
                Tags = tags.ToArray(),
                Source = src, MarketingOptIn = rng.Next(100) < 75,
                Color = palette[rng.Next(palette.Length)],
                Initials = $"{first.En[0]}{last.En[0]}".ToUpper(),
                CreatedAt = created,
            });
        }
        db.Customers.AddRange(customers);
        await db.SaveChangesAsync();

        // Bookings — dense history over ~120 days + next 14 days
        var doctors = new[] { employees[0], employees[1] };
        var today = DateTime.UtcNow.Date;
        var bookingRef = 1042;
        var orderRef = 5001;
        var paymentRef = 9001;
        var channels = new[] { BookingChannel.App, BookingChannel.WalkIn, BookingChannel.Phone, BookingChannel.Instagram };
        var channelWeights = new[] { 45, 25, 15, 15 };
        var methods = new[] { PaymentMethod.Cash, PaymentMethod.Card, PaymentMethod.Instapay, PaymentMethod.Wallet, PaymentMethod.AppOnline };
        var methodWeights = new[] { 40, 30, 15, 8, 7 };
        var completedBookings = new List<Booking>();
        var upcomingBookings = new List<Booking>();

        BookingChannel PickChannel()
        {
            var roll = rng.Next(100); var acc = 0;
            for (int c = 0; c < channels.Length; c++) { acc += channelWeights[c]; if (roll < acc) return channels[c]; }
            return channels[0];
        }
        PaymentMethod PickMethod()
        {
            var roll = rng.Next(100); var acc = 0;
            for (int m = 0; m < methods.Length; m++) { acc += methodWeights[m]; if (roll < acc) return methods[m]; }
            return methods[0];
        }

        for (int dayOffset = -120; dayOffset <= 14; dayOffset++)
        {
            var day = today.AddDays(dayOffset);
            if (day.DayOfWeek == DayOfWeek.Friday) continue;

            var count = dayOffset < 0 ? rng.Next(0, 4) : rng.Next(0, 5);
            for (int b = 0; b < count; b++)
            {
                var svc = services[rng.Next(services.Length)];
                var emp = svc.RequiresDoctor ? doctors[rng.Next(doctors.Length)] : employees[rng.Next(employees.Length)];
                var cust = customers[rng.Next(customers.Count)];
                var start = day.AddHours(rng.Next(11, 19)).AddMinutes(rng.Next(0, 2) * 30);
                BookingStatus status;
                if (dayOffset < 0)
                {
                    var roll = rng.Next(100);
                    status = roll < 82 ? BookingStatus.Completed : roll < 91 ? BookingStatus.NoShow : BookingStatus.Cancelled;
                }
                else if (dayOffset == 0)
                {
                    var roll = rng.Next(100);
                    status = roll < 40 ? BookingStatus.Completed : roll < 60 ? BookingStatus.CheckedIn : roll < 80 ? BookingStatus.Confirmed : BookingStatus.Pending;
                }
                else
                {
                    status = rng.Next(100) < 65 ? BookingStatus.Confirmed : BookingStatus.Pending;
                }

                var booking = new Booking
                {
                    Id = Guid.NewGuid(),
                    Ref = $"NA-{bookingRef++}",
                    ClinicId = clinicId,
                    BranchId = cust.BranchId,
                    CustomerId = cust.Id,
                    EmployeeId = emp.Id,
                    RoomId = rooms[rng.Next(rooms.Length)].Id,
                    ServiceId = svc.Id,
                    StartsAt = start,
                    EndsAt = start.AddMinutes(svc.DurationMin),
                    Status = status,
                    Channel = PickChannel(),
                    Price = svc.Price,
                    CreatedAt = start.AddDays(-rng.Next(1, 10)),
                };
                db.Bookings.Add(booking);
                if (status == BookingStatus.Completed) completedBookings.Add(booking);
                if (dayOffset >= 0 && (status == BookingStatus.Confirmed || status == BookingStatus.Pending)) upcomingBookings.Add(booking);

                // Most completed bookings get a paid order + payment
                if (status == BookingStatus.Completed && rng.Next(100) < 80)
                {
                    var hasDiscount = rng.Next(100) < 20;
                    var discount = hasDiscount ? (long)(svc.Price * 0.15) : 0;
                    var order = new Order
                    {
                        Id = Guid.NewGuid(),
                        Ref = $"O-{orderRef++}",
                        ClinicId = clinicId,
                        CustomerId = cust.Id,
                        BookingId = booking.Id,
                        LinesJson = System.Text.Json.JsonSerializer.Serialize(new[]
                        {
                            new { kind = "service", nameEn = svc.NameEn, nameAr = svc.NameAr, qty = 1, unitPrice = svc.Price, total = svc.Price },
                        }),
                        Discount = discount,
                        OfferCode = hasDiscount ? "SUMMER15" : null,
                        Status = OrderStatus.Paid,
                        CreatedBy = "reem@nour-aesthetics.com",
                        CreatedAt = booking.StartsAt,
                    };
                    db.Orders.Add(order);

                    var amount = svc.Price - discount;
                    var method = PickMethod();
                    var fee = method == PaymentMethod.AppOnline ? (long)(amount * 0.025) : 0;
                    db.Payments.Add(new Payment
                    {
                        Id = Guid.NewGuid(),
                        Ref = $"P-{paymentRef++}",
                        ClinicId = clinicId,
                        OrderId = order.Id,
                        CustomerId = cust.Id,
                        Amount = amount,
                        Method = method,
                        Status = PaymentStatus.Succeeded,
                        PlatformFee = fee,
                        NetToClinic = amount - fee,
                        PaidAt = booking.StartsAt.AddMinutes(rng.Next(-30, 60)),
                        GatewayRef = method == PaymentMethod.AppOnline ? $"paymob_{rng.Next(10000000, 99999999)}" : null,
                        CreatedAt = booking.StartsAt,
                    });
                }
                else if (status == BookingStatus.Completed && rng.Next(100) < 50)
                {
                    // Unpaid / partially-paid order — shows up in outstanding
                    var paidPart = (long)(svc.Price * 0.5);
                    var order = new Order
                    {
                        Id = Guid.NewGuid(),
                        Ref = $"O-{orderRef++}",
                        ClinicId = clinicId,
                        CustomerId = cust.Id,
                        BookingId = booking.Id,
                        LinesJson = System.Text.Json.JsonSerializer.Serialize(new[]
                        {
                            new { kind = "service", nameEn = svc.NameEn, nameAr = svc.NameAr, qty = 1, unitPrice = svc.Price, total = svc.Price },
                        }),
                        Discount = 0,
                        Status = OrderStatus.PartiallyPaid,
                        CreatedBy = "reem@nour-aesthetics.com",
                        CreatedAt = booking.StartsAt,
                    };
                    db.Orders.Add(order);
                    db.Payments.Add(new Payment
                    {
                        Id = Guid.NewGuid(),
                        Ref = $"P-{paymentRef++}",
                        ClinicId = clinicId,
                        OrderId = order.Id,
                        CustomerId = cust.Id,
                        Amount = paidPart,
                        Method = PaymentMethod.Cash,
                        Status = PaymentStatus.Succeeded,
                        PlatformFee = 0,
                        NetToClinic = paidPart,
                        PaidAt = booking.StartsAt,
                        CreatedAt = booking.StartsAt,
                    });
                }
            }
        }
        await db.SaveChangesAsync();

        // Session records for ~60% of completed bookings
        var outcomes = new (string En, string Ar)[]
        {
            ("Session completed successfully, skin tolerated well.", "تمت الجلسة بنجاح، البشرة تحملت بشكل جيد."),
            ("Good response, mild redness resolved within hours.", "استجابة جيدة، احمرار خفيف زال خلال ساعات."),
            ("Treatment done, recommended follow-up in 4 weeks.", "تم العلاج، يوصى بمتابعة بعد ٤ أسابيع."),
            ("Patch test clear, full session performed.", "اختبار الحساسية سليم، تمت الجلسة كاملة."),
        };
        var laserAreas = new[] { "underarms", "full legs", "face", "arms", "bikini", "back" };
        foreach (var booking in completedBookings)
        {
            if (rng.Next(100) >= 60) continue;
            var oc = outcomes[rng.Next(outcomes.Length)];
            db.SessionRecords.Add(new SessionRecord
            {
                Id = Guid.NewGuid(),
                ClinicId = clinicId,
                BookingId = booking.Id,
                CustomerId = booking.CustomerId,
                ServiceId = booking.ServiceId,
                EmployeeId = booking.EmployeeId,
                PerformedAt = booking.StartsAt.AddMinutes(5),
                Areas = booking.Service.Category == ServiceCategory.Laser
                    ? [laserAreas[rng.Next(laserAreas.Length)]]
                    : [],
                ParametersJson = booking.Service.Category == ServiceCategory.Laser
                    ? "{\"fluenceJcm2\":18,\"pulseMs\":20,\"spotMm\":15}"
                    : "{}",
                OutcomeEn = oc.En,
                OutcomeAr = oc.Ar,
                Reaction = rng.Next(100) < 12 ? "mild redness" : "none",
                Satisfaction = rng.Next(3, 6),
                NextDueAt = booking.StartsAt.AddDays(28),
                Notes = rng.Next(100) < 15 ? "Client requested lower energy next session." : null,
                CreatedAt = booking.StartsAt,
            });
        }
        await db.SaveChangesAsync();

        // Package entitlements — some active with partial use, a couple completed/expired
        var pkgs = new[] { laserPkg, skinPkg };
        for (int i = 0; i < 14; i++)
        {
            var pkg = pkgs[rng.Next(pkgs.Length)];
            var cust = customers[rng.Next(customers.Count)];
            var purchased = DateTime.UtcNow.AddDays(-rng.Next(10, 160));
            var roll = rng.Next(100);
            var status = roll < 70 ? EntitlementStatus.Active : roll < 85 ? EntitlementStatus.Completed : EntitlementStatus.Expired;
            var balance = pkg.Items.Select(item =>
            {
                var total = item.Sessions;
                var remaining = status switch
                {
                    EntitlementStatus.Completed => 0,
                    EntitlementStatus.Expired => rng.Next(0, total + 1),
                    _ => rng.Next(0, total + 1),
                };
                return new { serviceId = item.ServiceId, remaining };
            }).ToList();
            db.Entitlements.Add(new Entitlement
            {
                Id = Guid.NewGuid(),
                ClinicId = clinicId,
                CustomerId = cust.Id,
                PackageId = pkg.Id,
                PurchasedAt = purchased,
                ExpiresAt = purchased.AddDays(pkg.ValidityDays),
                Status = status,
                BalanceJson = System.Text.Json.JsonSerializer.Serialize(balance),
            });
            pkg.SoldCount++;
        }
        await db.SaveChangesAsync();

        // Reminders for upcoming bookings
        foreach (var booking in upcomingBookings.Take(18))
        {
            var cust = customers.First(c => c.Id == booking.CustomerId);
            var daysAhead = (booking.StartsAt.Date - today).Days;
            ReminderStatus rStatus;
            DateTime? sentAt = null, respondedAt = null;
            if (daysAhead <= 1)
            {
                var roll = rng.Next(100);
                rStatus = roll < 60 ? ReminderStatus.Confirmed : roll < 80 ? ReminderStatus.Sent : ReminderStatus.Cancelled;
                sentAt = booking.StartsAt.AddDays(-1);
                respondedAt = rStatus == ReminderStatus.Confirmed ? sentAt.Value.AddHours(2) : null;
            }
            else
            {
                rStatus = ReminderStatus.Pending;
            }
            db.Reminders.Add(new Reminder
            {
                Id = Guid.NewGuid(),
                ClinicId = clinicId,
                BookingId = booking.Id,
                CustomerId = cust.Id,
                Phone = cust.Phone,
                SentMessage = rStatus == ReminderStatus.Pending ? null : $"Reminder: your appointment at Nour Aesthetics on {booking.StartsAt:MMM d} at {booking.StartsAt:h:mm tt}. Reply YES to confirm.",
                SentAt = sentAt,
                Status = rStatus,
                ResponseAt = respondedAt,
                CreatedAt = booking.CreatedAt,
            });
            booking.ReminderStatus = rStatus;
            booking.ReminderSentAt = sentAt;
        }
        await db.SaveChangesAsync();

        // Opening hours
        for (int day = 0; day < 7; day++)
        {
            if (day == 5) continue;
            db.OpeningHours.Add(new OpeningHours
            {
                ClinicId = clinicId,
                Day = day,
                Open = "11:00",
                Close = "20:00",
            });
        }
        await db.SaveChangesAsync();

        // Reviews — ~16 across services and customers
        var reviewTexts = new (string En, string Ar, int Rating)[]
        {
            ("Amazing results after just 3 sessions! The staff is professional and the clinic is spotless.", "نتائج مذهلة بعد ٣ جلسات فقط! الفريق محترف والعيادة نظيفة جدًا.", 5),
            ("Best hydrafacial in Cairo. My skin has never looked better.", "أفضل هايدرا فيشل في القاهرة. بشرتي لم تبدو أفضل من ذلك.", 5),
            ("Very happy with the botox results. Dr. Sara is highly skilled.", "سعيد جدًا بنتائج البوتوكس. د. سارة ماهرة جدًا.", 4),
            ("The laser sessions are quick and almost painless. Highly recommend.", "جلسات الليزر سريعة وشبه غير مؤلمة. أنصح بها بشدة.", 5),
            ("Good service but I had to wait 20 minutes past my appointment time.", "خدمة جيدة لكن انتظرت ٢٠ دقيقة بعد موعدي.", 4),
            ("Dr. Nour explained everything clearly before starting. Very professional.", "د. نور شرحت كل شيء بوضوح قبل البدء. محترفة جدًا.", 5),
            ("The Glow Bundle package is great value. Booking through the app is easy.", "باكدج النضارة قيمة ممتازة. الحجز عبر التطبيق سهل.", 5),
            ("Clean clinic, friendly receptionist, and real results.", "عيادة نظيفة، موظفة استقبال ودودة، ونتائج حقيقية.", 5),
            ("Decent results but the prices are a bit high compared to other clinics.", "نتائج مقبولة لكن الأسعار مرتفعة قليلاً مقارنة بعيادات أخرى.", 3),
            ("My acne scars have faded noticeably after microneedling sessions.", "آثار حب الشباب خفت بشكل ملحوظ بعد جلسات الإبر الدقيقة.", 5),
            ("The Zayed branch is very convenient and never crowded.", "فرع زايد مريح جدًا وغير مزدحم أبدًا.", 5),
            ("WhatsApp reminders are a nice touch — I never forget my appointments.", "تذكيرات الواتساب لمسة جميلة — لا أنسى مواعيدي أبدًا.", 5),
            ("Menna is wonderful with laser sessions, very gentle and careful.", "منة رائعة في جلسات الليزر، لطيفة وحريصة جدًا.", 5),
            ("Good overall experience. Parking can be difficult in the evenings.", "تجربة جيدة بشكل عام. صعوبة في ركن السيارة في المساء.", 4),
            ("Visible difference in my skin after 4 hydrafacials.", "فرق واضح في بشرتي بعد ٤ جلسات هايدرا فيشل.", 5),
            ("Consultation was thorough and the doctor answered all my questions.", "الاستشارة كانت شاملة والطبيبة أجابت على كل أسئلتي.", 5),
        };
        var replies = new (string En, string Ar)[]
        {
            ("Thank you for your kind words! See you soon.", "شكرًا لكلماتك اللطيفة! نراك قريبًا."),
            ("We're so glad you loved your results!", "سعداء جدًا أن النتائج أعجبتك!"),
        };
        var usedReviewers = new HashSet<int>();
        for (int i = 0; i < reviewTexts.Length; i++)
        {
            var custIdx = rng.Next(customers.Count);
            if (!usedReviewers.Add(custIdx)) custIdx = (custIdx + 1) % customers.Count;
            var rt = reviewTexts[i];
            var reply = rng.Next(100) < 55 ? replies[rng.Next(replies.Length)] : (null, null);
            db.Reviews.Add(new Review
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                CustomerId = customers[custIdx].Id,
                ServiceId = services[rng.Next(services.Length)].Id,
                Rating = rt.Rating,
                BodyEn = rt.En, BodyAr = rt.Ar,
                ReplyEn = reply.Item1, ReplyAr = reply.Item2,
                CreatedAt = DateTime.UtcNow.AddDays(-rng.Next(2, 150)),
            });
        }
        await db.SaveChangesAsync();

        // Payouts — 2 paid past months + 1 scheduled current month
        var monthStart = new DateTime(today.Year, today.Month, 1);
        for (int m = 2; m >= 0; m--)
        {
            var periodStart = monthStart.AddMonths(-m);
            var periodEnd = periodStart.AddMonths(1).AddDays(-1);
            var gross = (long)rng.Next(1800000, 3500000) * 100;
            var fees = (long)(gross * 0.025);
            db.Payouts.Add(new Payout
            {
                Id = Guid.NewGuid(), ClinicId = clinicId,
                PeriodStart = periodStart, PeriodEnd = periodEnd,
                Gross = gross, Fees = fees, Net = gross - fees,
                Status = m == 0 ? PayoutStatus.Scheduled : PayoutStatus.Paid,
                ExpectedAt = periodEnd.AddDays(3),
                CreatedAt = periodEnd,
            });
        }
        await db.SaveChangesAsync();

        // Second clinic — for discovery
        var clinic2Id = Guid.Parse("a1b2c3d4-0000-0000-0000-000000000002");
        var clinic2 = new Clinic
        {
            Id = clinic2Id,
            Slug = "glow-skin-clinic",
            NameEn = "Glow Skin Clinic",
            NameAr = "عيادة جلو للبشرة",
            TaglineEn = "Your skin, our passion",
            TaglineAr = "بشرتك، شغفنا",
            AboutEn = "Glow Skin Clinic is a boutique aesthetics clinic in Zamalek offering personalized skin treatments, facials, and anti-aging solutions.",
            AboutAr = "عيادة جلو للبشرة هي عيادة تجميل في الزمالك تقدم علاجات شخصية للبشرة والوجه ومضادات الشيخوخة.",
            CityEn = "Cairo",
            CityAr = "القاهرة",
            AreaEn = "Zamalek",
            AreaAr = "الزمالك",
            AddressEn = "26th of July St, Zamalek, Cairo",
            AddressAr = "شارع ٢٦ يوليو، الزمالك، القاهرة",
            Lat = 30.0626,
            Lng = 31.2197,
            Phone = "0227350606",
            Whatsapp = "201006070809",
            Rating = 4.6f,
            ReviewCount = 187,
            Verified = true,
            Palette = ["#1F7A5C", "#D4A574"],
            AmenitiesEn = ["WiFi", "Refreshments", "Private rooms"],
            AmenitiesAr = ["واي فاي", "مرطبات", "غرف خاصة"],
            Specialties = ["skin", "injectables", "facials"],
            Plan = ClinicPlan.Starter,
        };
        db.Clinics.Add(clinic2);
        await db.SaveChangesAsync();

        // Clinic 2 rooms
        var room2 = new Room { Id = Guid.NewGuid(), ClinicId = clinic2Id, NameEn = "Treatment Room 1", NameAr = "غرفة علاج ١", Supports = ["skin", "injectables", "consultation"] };
        db.Rooms.Add(room2);
        await db.SaveChangesAsync();

        // Clinic 2 employees
        var emp2Id = Guid.NewGuid();
        db.Employees.Add(new Employee
        {
            Id = emp2Id, ClinicId = clinic2Id,
            NameEn = "Dr. Laila Farouk", NameAr = "د. ليلى فاروق",
            Role = EmployeeRole.Owner, TitleEn = "Dermatologist", TitleAr = "طبيبة جلدية",
            Phone = "01005556677", Email = "laila@glowskin.com",
            Status = EmployeeStatus.Active, HiredAt = new DateTime(2024, 2, 1),
            Salary = 0, CommissionRate = 0,
            Specialties = ["skin", "injectables"],
            Color = "#1F7A5C", Initials = "LF", Rating = 4.7f,
            CanLogin = true, PasswordHash = passwordHash,
        });
        await db.SaveChangesAsync();

        // Clinic 2 services
        var svc2_1 = new Service { Id = Guid.NewGuid(), ClinicId = clinic2Id, NameEn = "Chemical Peel", NameAr = "تقشير كيميائي", Category = ServiceCategory.Skin, DescriptionEn = "Medium-depth chemical peel for skin renewal.", DescriptionAr = "تقشير كيميائي متوسط العمق لتجديد البشرة.", DurationMin = 45, Price = 90000, RecommendedSessions = 3, Device = null, RequiresDoctor = true, AftercareEn = "Avoid sun and use SPF 50.", AftercareAr = "تجنب الشمس واستخدم واقي ٥٠.", Demand30d = 30, Published = true };
        var svc2_2 = new Service { Id = Guid.NewGuid(), ClinicId = clinic2Id, NameEn = "Dermal Fillers — Lips", NameAr = "فيلر — الشفاه", Category = ServiceCategory.Injectables, DescriptionEn = "Hyaluronic acid lip fillers for natural volume.", DescriptionAr = "فيلر حمض الهيالورونيك للشفاه لمظهر طبيعي.", DurationMin = 30, Price = 300000, RecommendedSessions = 1, Device = null, RequiresDoctor = true, AftercareEn = "Avoid pressure on lips for 24h.", AftercareAr = "تجنب الضغط على الشفاه لمدة ٢٤ ساعة.", Demand30d = 15, Published = true };
        var svc2_3 = new Service { Id = Guid.NewGuid(), ClinicId = clinic2Id, NameEn = "Microneedling", NameAr = "الإبر الدقيقة", Category = ServiceCategory.Skin, DescriptionEn = "Collagen induction therapy for acne scars and fine lines.", DescriptionAr = "علاج تحفيز الكولاجين لحب الشباب والخطوط الدقيقة.", DurationMin = 60, Price = 100000, RecommendedSessions = 4, Device = "Dermapen", RequiresDoctor = false, AftercareEn = "Keep skin hydrated and avoid makeup for 24h.", AftercareAr = "حافظ على ترطيب البشرة وتجنب المكياج لمدة ٢٤ ساعة.", Demand30d = 25, Published = true };
        db.Services.AddRange(svc2_1, svc2_2, svc2_3);
        await db.SaveChangesAsync();

        // Clinic 2 opening hours
        for (int day = 0; day < 7; day++)
        {
            if (day == 5) continue; // Friday closed
            db.OpeningHours.Add(new OpeningHours { ClinicId = clinic2Id, Day = day, Open = "12:00", Close = "21:00" });
        }
        await db.SaveChangesAsync();

        Console.WriteLine("Seed data inserted successfully.");
    }
}
