using Market.Domain.Entities.Finance;

namespace Market.Infrastructure.Database.Seeders;

/// <summary>
/// Static (reference) data that every environment needs, including production.
/// It is written into the migration with <c>HasData</c>, so it needs fixed Ids and fixed dates
/// (a value such as <c>DateTime.UtcNow</c> would change the model and create a new migration every time).
/// Demo data for development belongs in <see cref="DynamicDataSeeder"/>.
/// </summary>
public static class StaticDataSeeder
{
    private static readonly DateTime SeedDateUtc = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedCurrencies(modelBuilder);
        SeedCities(modelBuilder);
    }

    /// <summary>
    /// Currencies and the fixed EUR rate. Rates of the other currencies change every day,
    /// so they are not reference data: in development they come from <see cref="DynamicDataSeeder"/>,
    /// otherwise the administrator enters them (or enables the exchange rate provider).
    /// </summary>
    private static void SeedCurrencies(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyEntity>().HasData(
            new CurrencyEntity { Id = 1, Code = "BAM", Name = "Konvertibilna marka", Symbol = "KM", DecimalPlaces = 2, IsBase = true, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 2, Code = "EUR", Name = "Euro", Symbol = "€", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 3, Code = "USD", Name = "Američki dolar", Symbol = "$", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 4, Code = "CHF", Name = "Švicarski franak", Symbol = "CHF", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 5, Code = "GBP", Name = "Britanska funta", Symbol = "£", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc },
            new CurrencyEntity { Id = 6, Code = "RSD", Name = "Srpski dinar", Symbol = "RSD", DecimalPlaces = 2, IsBase = false, IsEnabled = true, CreatedAtUtc = SeedDateUtc });

        // The KM has been pegged to the euro since 1999 (currency board): 1 EUR = 1.95583 KM.
        modelBuilder.Entity<ExchangeRateEntity>().HasData(
            new ExchangeRateEntity
            {
                Id = 1,
                CurrencyId = 2,
                RateToBase = ExchangeRateEntity.EurRateToBam,
                ValidFromUtc = new DateTime(1999, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Source = "CBBiH (fiksni kurs)",
                CreatedAtUtc = SeedDateUtc
            });
    }

    /// <summary>
    /// Cities for members and suppliers. There is no screen for cities:
    /// a new city is a new row here and a new migration.
    /// </summary>
    private static void SeedCities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CityEntity>().HasData(
            new CityEntity { Id = 1, Name = "Banja Luka", PostalCode = "78000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 2, Name = "Bihać", PostalCode = "77000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 3, Name = "Bijeljina", PostalCode = "76300", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 4, Name = "Bosanska Krupa", PostalCode = "77240", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 5, Name = "Brčko", PostalCode = "76100", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 6, Name = "Breza", PostalCode = "71370", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 7, Name = "Bugojno", PostalCode = "70230", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 8, Name = "Cazin", PostalCode = "77220", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 9, Name = "Čapljina", PostalCode = "88300", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 10, Name = "Doboj", PostalCode = "74000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 11, Name = "Goražde", PostalCode = "73101", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 12, Name = "Gračanica", PostalCode = "75320", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 13, Name = "Gradačac", PostalCode = "76250", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 14, Name = "Gradiška", PostalCode = "78400", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 15, Name = "Hadžići", PostalCode = "71240", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 16, Name = "Ilidža", PostalCode = "71210", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 17, Name = "Ilijaš", PostalCode = "71380", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 18, Name = "Jajce", PostalCode = "70101", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 19, Name = "Kakanj", PostalCode = "72240", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 20, Name = "Konjic", PostalCode = "88400", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 21, Name = "Livno", PostalCode = "80101", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 22, Name = "Lukavac", PostalCode = "75300", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 23, Name = "Mostar", PostalCode = "88000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 24, Name = "Prijedor", PostalCode = "79000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 25, Name = "Sanski Most", PostalCode = "79260", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 26, Name = "Sarajevo", PostalCode = "71000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 27, Name = "Široki Brijeg", PostalCode = "88220", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 28, Name = "Travnik", PostalCode = "72270", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 29, Name = "Trebinje", PostalCode = "89000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 30, Name = "Tuzla", PostalCode = "75000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 31, Name = "Velika Kladuša", PostalCode = "77230", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 32, Name = "Visoko", PostalCode = "71300", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 33, Name = "Vitez", PostalCode = "72250", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 34, Name = "Vogošća", PostalCode = "71320", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 35, Name = "Zavidovići", PostalCode = "72220", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 36, Name = "Zenica", PostalCode = "72000", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 37, Name = "Zvornik", PostalCode = "75400", CreatedAtUtc = SeedDateUtc },
            new CityEntity { Id = 38, Name = "Živinice", PostalCode = "75270", CreatedAtUtc = SeedDateUtc });
    }
}
