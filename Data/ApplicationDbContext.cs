using Microsoft.EntityFrameworkCore;
using ZooAPI.Data.Configurations;
using ZooAPI.Models;
using ZooAPI.Models.Entities;

namespace ZooAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        private readonly bool _useSqlite;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IConfiguration configuration)
            : base(options)
        {
            _useSqlite = configuration
                .GetValue<string>("Database:Provider")
                ?.Equals("Sqlite", StringComparison.OrdinalIgnoreCase) == true;
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Farm> Farms { get; set; }
        public DbSet<Parcel> Parcels { get; set; }
        public DbSet<FarmParcel> FarmParcels { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new FarmConfiguration());
            modelBuilder.ApplyConfiguration(new ParcelConfiguration());
            modelBuilder.ApplyConfiguration(new FarmParcelConfiguration());

            if (!_useSqlite)
            {
                modelBuilder.Entity<Parcel>()
                    .Property(p => p.Geometry)
                    .HasColumnType("geometry(Polygon,4326)");
            }

            modelBuilder.Entity<Farm>().HasData(
                new Farm { Id = 1, Name = "Gospodarstwo Kowalskich" },
                new Farm { Id = 2, Name = "Gospodarstwo Nowaków" }
            );
            
            // Hasła uzupełnia UserSeedData przy starcie (stałe hasła testowe)
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", PasswordHash = "!", Role = "Wlasciciel" },
                new User { Id = 2, Username = "doktor", PasswordHash = "!", Role = "Lekarz" },
                new User { Id = 3, Username = "pracownik", PasswordHash = "!", Role = "Pracownik" }
            );

            // Seed farm inventory items
            modelBuilder.Entity<Animal>().HasData(
                // Bydło
                new Animal { Id = 1,  Name = "Krowa mleczna",        Category = "Bydło",            Mass = 620,  Quantity = 14,   Unit = "szt.", Notes = "Rasa holsztyńska, średnia produkcja 28 l/dzień" },
                new Animal { Id = 2,  Name = "Byk rozpłodowy",        Category = "Bydło",            Mass = 900,  Quantity = 1,    Unit = "szt.", Notes = "Limousin, 3 lata" },
                new Animal { Id = 3,  Name = "Cielę",                 Category = "Bydło",            Mass = 85,   Quantity = 6,    Unit = "szt.", Notes = "Urodziny wiosna 2025" },

                // Trzoda chlewna
                new Animal { Id = 4,  Name = "Locha hodowlana",       Category = "Trzoda chlewna",   Mass = 230,  Quantity = 8,    Unit = "szt.", Notes = "Rasa wielka biała" },
                new Animal { Id = 5,  Name = "Knur",                  Category = "Trzoda chlewna",   Mass = 310,  Quantity = 1,    Unit = "szt.", Notes = "Pietrain" },
                new Animal { Id = 6,  Name = "Prosię",                Category = "Trzoda chlewna",   Mass = 12,   Quantity = 42,   Unit = "szt.", Notes = "Odchów wiosenny" },

                // Drób
                new Animal { Id = 7,  Name = "Kura niośka",           Category = "Drób",             Mass = 2.5,  Quantity = 350,  Unit = "szt.", Notes = "Rasa Isa Brown, produkcja jaj" },
                new Animal { Id = 8,  Name = "Kogut",                 Category = "Drób",             Mass = 3.2,  Quantity = 5,    Unit = "szt.", Notes = "Stado reprodukcyjne" },
                new Animal { Id = 9,  Name = "Indyk",                 Category = "Drób",             Mass = 12,   Quantity = 40,   Unit = "szt.", Notes = "Na ubój jesień 2025" },
                new Animal { Id = 10, Name = "Kaczka",                Category = "Drób",             Mass = 3.8,  Quantity = 25,   Unit = "szt.", Notes = "Rasa Pekin" },

                // Sprzęt
                new Animal { Id = 11, Name = "Ciągnik John Deere",    Category = "Sprzęt",           Mass = 5200, Quantity = 2,    Unit = "szt.", Notes = "6130R, rok 2021, przegląd IV 2025" },
                new Animal { Id = 12, Name = "Kombajn zbożowy",       Category = "Sprzęt",           Mass = 14000,Quantity = 1,    Unit = "szt.", Notes = "Claas Lexion 6700, rok 2020" },
                new Animal { Id = 13, Name = "Przyczepa rolnicza",    Category = "Sprzęt",           Mass = 2800, Quantity = 3,    Unit = "szt.", Notes = "Ładowność 12 t" },
                new Animal { Id = 14, Name = "Pług 5-skibowy",        Category = "Sprzęt",           Mass = 1100, Quantity = 1,    Unit = "szt.", Notes = "Lemken Europal 8" },
                new Animal { Id = 15, Name = "Opryskiwacz polowy",    Category = "Sprzęt",           Mass = 850,  Quantity = 1,    Unit = "szt.", Notes = "Bellon 2400 l, szerokość 18 m" },
                new Animal { Id = 16, Name = "Agregat uprawowy",      Category = "Sprzęt",           Mass = 950,  Quantity = 1,    Unit = "szt.", Notes = "Szerokość robocza 4 m" },

                // Uprawy
                new Animal { Id = 17, Name = "Pszenica ozima",        Category = "Uprawy",           Mass = 0,    Quantity = 8500, Unit = "kg",   Notes = "Zbiory 2024, wilgotność 14%" },
                new Animal { Id = 18, Name = "Kukurydza",             Category = "Uprawy",           Mass = 0,    Quantity = 12000,Unit = "kg",   Notes = "Na kiszonkę i ziarno" },
                new Animal { Id = 19, Name = "Rzepak ozimy",          Category = "Uprawy",           Mass = 0,    Quantity = 3200, Unit = "kg",   Notes = "Odmiana Hybrirock" },
                new Animal { Id = 20, Name = "Buraki cukrowe",        Category = "Uprawy",           Mass = 0,    Quantity = 45,   Unit = "t",    Notes = "Kontrakt z cukrownią" },
                new Animal { Id = 21, Name = "Ziemniaki jadalne",     Category = "Uprawy",           Mass = 0,    Quantity = 6000, Unit = "kg",   Notes = "Odmiana Denar" },

                // Pasza
                new Animal { Id = 22, Name = "Pasza treściwa bydło",  Category = "Pasza",            Mass = 0,    Quantity = 3500, Unit = "kg",   Notes = "18% białka" },
                new Animal { Id = 23, Name = "Siano łąkowe",          Category = "Pasza",            Mass = 0,    Quantity = 120,  Unit = "bele", Notes = "Bele okrągłe, zbiory 2024" },
                new Animal { Id = 24, Name = "Kiszonka kukurydziana", Category = "Pasza",            Mass = 0,    Quantity = 80,   Unit = "t",    Notes = "Pryzma zakiszona IX 2024" },
                new Animal { Id = 25, Name = "Otręby pszenne",        Category = "Pasza",            Mass = 0,    Quantity = 1200, Unit = "kg",   Notes = "Dla loch i prosiąt" },
                new Animal { Id = 26, Name = "Mieszanka mineralna",   Category = "Pasza",            Mass = 0,    Quantity = 500,  Unit = "kg",   Notes = "Dla krów mlecznych" },

                // Nawóz
                new Animal { Id = 27, Name = "Nawóz NPK 15-15-15",   Category = "Nawóz",            Mass = 0,    Quantity = 5000, Unit = "kg",   Notes = "Wiosenne nawożenie zbóż" },
                new Animal { Id = 28, Name = "Mocznik 46%",           Category = "Nawóz",            Mass = 0,    Quantity = 2000, Unit = "kg",   Notes = "Nawożenie azotowe" },
                new Animal { Id = 29, Name = "Siarczan amonu",        Category = "Nawóz",            Mass = 0,    Quantity = 1500, Unit = "kg",   Notes = "Rzepak ozimy" },
                new Animal { Id = 30, Name = "Wapno nawozowe",        Category = "Nawóz",            Mass = 0,    Quantity = 8,    Unit = "t",    Notes = "Odkwaszanie gleby, pH 5.8" },

                // Środki ochrony
                new Animal { Id = 31, Name = "Herbicyd Mustang",      Category = "Środki ochrony",   Mass = 0,    Quantity = 30,   Unit = "l",    Notes = "Zwalczanie chwastów dwuliściennych" },
                new Animal { Id = 32, Name = "Fungicyd Tilt 250 EC",  Category = "Środki ochrony",   Mass = 0,    Quantity = 15,   Unit = "l",    Notes = "Ochrona pszenicy przed chorobami" },
                new Animal { Id = 33, Name = "Insektycyd Decis",      Category = "Środki ochrony",   Mass = 0,    Quantity = 8,    Unit = "l",    Notes = "Zwalczanie mszyc i szkodników" },
                new Animal { Id = 34, Name = "Zaprawiacz nasienny",   Category = "Środki ochrony",   Mass = 0,    Quantity = 12,   Unit = "l",    Notes = "Ochrona przed zgorzelą" },

                // Produkty zwierzęce
                new Animal { Id = 35, Name = "Mleko surowe",          Category = "Produkty zwierzęce",Mass = 0,   Quantity = 4200, Unit = "l",    Notes = "Dzienny skup, sprzedaż do mleczarni" },
                new Animal { Id = 36, Name = "Jaja konsumpcyjne",     Category = "Produkty zwierzęce",Mass = 0,   Quantity = 2100, Unit = "szt.", Notes = "Klasa A, tygodniowy zapas" },
                new Animal { Id = 37, Name = "Obornik",               Category = "Produkty zwierzęce",Mass = 0,   Quantity = 25,   Unit = "t",    Notes = "Do nawożenia pól, kompostowanie" }
            );
        }
    }
}
