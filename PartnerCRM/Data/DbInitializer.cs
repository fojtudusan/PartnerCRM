
using Microsoft.EntityFrameworkCore;
using PartnerCRM.Models;

namespace PartnerCRM.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(
            ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            // ==========================================
            // STÁTY
            // ==========================================


            var countries = new List<Country>
{
    // ==========================================
    // EVROPSKÁ UNIE – 27 ČLENSKÝCH STÁTŮ
    // ==========================================

    new Country { Name = "Belgie", Code2 = "BE", Code3 = "BEL" },
    new Country { Name = "Bulharsko", Code2 = "BG", Code3 = "BGR" },
    new Country { Name = "Česká republika", Code2 = "CZ", Code3 = "CZE" },
    new Country { Name = "Dánsko", Code2 = "DK", Code3 = "DNK" },
    new Country { Name = "Estonsko", Code2 = "EE", Code3 = "EST" },
    new Country { Name = "Finsko", Code2 = "FI", Code3 = "FIN" },
    new Country { Name = "Francie", Code2 = "FR", Code3 = "FRA" },
    new Country { Name = "Chorvatsko", Code2 = "HR", Code3 = "HRV" },
    new Country { Name = "Irsko", Code2 = "IE", Code3 = "IRL" },
    new Country { Name = "Itálie", Code2 = "IT", Code3 = "ITA" },
    new Country { Name = "Kypr", Code2 = "CY", Code3 = "CYP" },
    new Country { Name = "Litva", Code2 = "LT", Code3 = "LTU" },
    new Country { Name = "Lotyšsko", Code2 = "LV", Code3 = "LVA" },
    new Country { Name = "Lucembursko", Code2 = "LU", Code3 = "LUX" },
    new Country { Name = "Maďarsko", Code2 = "HU", Code3 = "HUN" },
    new Country { Name = "Malta", Code2 = "MT", Code3 = "MLT" },
    new Country { Name = "Německo", Code2 = "DE", Code3 = "DEU" },
    new Country { Name = "Nizozemsko", Code2 = "NL", Code3 = "NLD" },
    new Country { Name = "Polsko", Code2 = "PL", Code3 = "POL" },
    new Country { Name = "Portugalsko", Code2 = "PT", Code3 = "PRT" },
    new Country { Name = "Rakousko", Code2 = "AT", Code3 = "AUT" },
    new Country { Name = "Rumunsko", Code2 = "RO", Code3 = "ROU" },
    new Country { Name = "Řecko", Code2 = "GR", Code3 = "GRC" },
    new Country { Name = "Slovensko", Code2 = "SK", Code3 = "SVK" },
    new Country { Name = "Slovinsko", Code2 = "SI", Code3 = "SVN" },
    new Country { Name = "Španělsko", Code2 = "ES", Code3 = "ESP" },
    new Country { Name = "Švédsko", Code2 = "SE", Code3 = "SWE" },

    // ==========================================
    // DALŠÍ ZEMĚ
    // ==========================================

    new Country { Name = "Čína", Code2 = "CN", Code3 = "CHN" },
    new Country { Name = "Kanada", Code2 = "CA", Code3 = "CAN" },
    new Country { Name = "Japonsko", Code2 = "JP", Code3 = "JPN" },
    new Country { Name = "USA", Code2 = "US", Code3 = "USA" }
};


            var existingCountries =
                await context.Countries.ToListAsync();

            foreach (var country in existingCountries)
            {
                country.IsDefault = false;
            }

            foreach (var country in countries)
            {
                if (!existingCountries.Any(c =>
                    c.Code2 == country.Code2))
                {
                    context.Countries.Add(country);
                }
            }

            await context.SaveChangesAsync();

            var defaultCountry =
                await context.Countries.FirstOrDefaultAsync(
                    c => c.Code2 == "CZ");

            if (defaultCountry != null)
            {
                defaultCountry.IsDefault = true;
            }

            // ==========================================
            // BANKY ČESKÉ REPUBLIKY
            // Zdroj: ČNB, číselník č. 255
            // Platnost od 1. 10. 2026
            // ==========================================

            var banks = new List<(string Name, string BankCode)>
            {
                ("Komerční banka, a.s.", "0100"),
                ("Československá obchodní banka, a. s.", "0300"),
                ("MONETA Money Bank, a.s.", "0600"),
                ("Česká národní banka", "0710"),
                ("Česká spořitelna, a.s.", "0800"),
                ("Fio banka, a.s.", "2010"),
                ("Citfin, spořitelní družstvo", "2060"),
                ("TRINITY BANK a.s.", "2070"),
                ("ČSOB Hypoteční banka, a.s.", "2100"),
                ("Peněžní dům, spořitelní družstvo", "2200"),
                ("Artesa, spořitelní družstvo", "2220"),
                ("Banka CREDITAS a.s.", "2250"),
                ("Citibank Europe plc, organizační složka", "2600"),
                ("UniCredit Bank Czech Republic and Slovakia, a.s.", "2700"),
                ("Air Bank a.s.", "3030"),
                ("PKO BP S.A., Czech Branch", "3060"),
                ("ING Bank N.V.", "3500"),
                ("Národní rozvojová banka, a.s.", "4300"),
                ("Raiffeisenbank a.s.", "5500"),
                ("J&T BANKA, a.s.", "5800"),
                ("PPF banka a.s.", "6000"),
                ("COMMERZBANK Aktiengesellschaft, pobočka Praha", "6200"),
                ("mBank S.A., organizační složka", "6210"),
                ("BNP Paribas S.A., pobočka Česká republika", "6300"),
                ("Partners Banka, a.s.", "6363"),
                ("Banking Circle S.A., Czech Republic", "6600"),
                ("Všeobecná úverová banka a.s., pobočka Praha", "6700"),
                ("Sberbank CZ, a.s. v likvidaci", "6800"),
                ("Deutsche Bank Aktiengesellschaft Filiale Prag, organizační složka", "7910"),
                ("Raiffeisen stavební spořitelna a.s.", "7950"),
                ("ČSOB Stavební spořitelna, a.s.", "7960"),
                ("MONETA Stavební Spořitelna, a.s.", "7970"),
                ("Modrá pyramida stavební spořitelna, a.s.", "7990"),
                ("Volksbank Raiffeisenbank Nordoberpfalz eG pobočka Cheb", "8030"),
                ("Oberbank AG pobočka Česká republika", "8040"),
                ("Stavební spořitelna České spořitelny, a.s.", "8060"),
                ("Česká exportní banka, a.s.", "8090"),
                ("HSBC Continental Europe, Czech Republic", "8150"),
                ("FAS finance company s.r.o.", "8198"),
                ("Payment execution s.r.o.", "8220"),
                ("Bank of China (CEE) Ltd. Prague Branch", "8250"),
                ("Bank of Communications Co., Ltd., Prague Branch", "8255"),
                ("Industrial and Commercial Bank of China Limited, Prague Branch", "8265"),
                ("Multitude Bank p.l.c.", "8500"),
                ("Devizová burza a.s.", "8610"),
                ("Comgate a.s.", "8620"),
                ("PAYMONT, UAB", "8660")
            };

            // Načtení již existujících bankovních kódů
            var existingBankCodes = await context.Banks
                .Select(b => b.BankCode)
                .ToListAsync();

            // Doplnění pouze chybějících bank
            foreach (var bank in banks)
            {
                if (!existingBankCodes.Contains(bank.BankCode))
                {
                    context.Banks.Add(new Bank
                    {
                        Name = bank.Name,
                        BankCode = bank.BankCode,

                        // Sberbank je v likvidaci
                        IsActive = bank.BankCode != "6800"
                    });
                }
            }

            // ==========================================
            // TYPY FIREM
            // ==========================================

            var companyTypes = new List<string>
            {
                "Zákazník",
                "Dodavatel",
                "Vývojový partner",
                "Průmyslový partner",
                "Integrátor",
                "Investor",
                "Konkurence",
                "Škola",
                "Instituce"
            };

            foreach (var typeName in companyTypes)
            {
                if (!await context.CompanyTypes.AnyAsync(
                    t => t.Name == typeName))
                {
                    context.CompanyTypes.Add(new CompanyType
                    {
                        Name = typeName
                    });
                }
            }
            // ==========================================
            // PRACOVNÍ POZICE KONTAKTŮ
            // ==========================================

            var contactPositions = new List<string>
{
    "Jednatel",
    "Generální ředitel",
    "Obchodní ředitel",
    "Obchodní manažer",
    "Technický ředitel",
    "Technický manažer",
    "Výrobní ředitel",
    "Vedoucí provozu",
    "Vedoucí výroby",
    "Vedoucí nákupu",
    "Vedoucí logistiky",
    "Finanční ředitel",
    "HR manažer",
    "IT manažer",
    "Projektový manažer",
    "Vedoucí kvality",
    "Specialista",
    "Ostatní"
};

            foreach (var positionName in contactPositions)
            {
                if (!await context.ContactPositions.AnyAsync(
                    p => p.Name == positionName))
                {
                    context.ContactPositions.Add(new ContactPosition
                    {
                        Name = positionName,
                        IsActive = true
                    });
                }
            }
            // ==========================================
            // STAVY MARKETINGOVÝCH KAMPANÍ
            // ==========================================

            var marketingCampaignStatuses = new List<string>
            {
                "V přípravě",
                "Odesláno",
                "Uzavřená",
                "Ukončeno"
            };

            foreach (var statusName in marketingCampaignStatuses)
            {
                if (!await context.MarketingCampaignStatuses.AnyAsync(
                    s => s.Name == statusName))
                {
                    context.MarketingCampaignStatuses.Add(
                        new MarketingCampaignStatus
                        {
                            Name = statusName,
                            IsActive = true
                        });
                }
            }
            // ==========================================
            // DETAILNÍ ZAMĚŘENÍ FIREM
            // ==========================================

            await SeedCompanyDetailedFocusesAsync(context);

            // ==========================================
            // TYPY PROVOZU
            // ==========================================

            await SeedCompanyOperationTypesAsync(context);

            // ==========================================
            // KRAJSKÁ MĚSTA ČESKÉ REPUBLIKY
            // ==========================================

            var czechRepublic = await context.Countries
                .FirstOrDefaultAsync(c => c.Code2 == "CZ");

            if (czechRepublic != null)
            {
                var cities = new List<(string Name, string PostalCode)>
                {
                    ("Praha", "11000"),
                    ("České Budějovice", "37001"),
                    ("Plzeň", "30100"),
                    ("Karlovy Vary", "36001"),
                    ("Ústí nad Labem", "40001"),
                    ("Liberec", "46001"),
                    ("Hradec Králové", "50002"),
                    ("Pardubice", "53002"),
                    ("Jihlava", "58601"),
                    ("Brno", "60200"),
                    ("Olomouc", "77900"),
                    ("Ostrava", "70200"),
                    ("Zlín", "76001")
                };

                foreach (var city in cities)
                {
                    if (!await context.Cities.AnyAsync(c =>
                        c.Name == city.Name &&
                        c.PostalCode == city.PostalCode &&
                        c.CountryId == czechRepublic.Id))
                    {
                        context.Cities.Add(new City
                        {
                            Name = city.Name,
                            PostalCode = city.PostalCode,
                            CountryId = czechRepublic.Id
                        });
                    }
                }
            }

            await context.SaveChangesAsync();
        }

        // ==========================================
        // INICIALIZACE DETAILNÍHO ZAMĚŘENÍ
        // ==========================================

        private static async Task SeedCompanyDetailedFocusesAsync(
            ApplicationDbContext context)
        {
            if (await context.CompanyDetailedFocuses.AnyAsync())
                return;

            string[] names =
            {
                "Pneumatiky",
                "Umělá střeva / potravinářské obaly",
                "Plastové obaly a technické díly",
                "Kovoobrábění a kovové díly",
                "Průmyslová výroba obědů, distribuce jídel, vývoj vlastní gastro techniky",
                "Tlakové lití hliníku",
                "Světlomety, světelná technika a elektronika",
                "Distribuční centra a fulfillment",
                "Lisování a tváření kovů pro automotive",
                "Antivibrační pryžové a plastové díly",
                "Chlazené bagety, sendviče a pizza",
                "Chlazená a mražená pizza",
                "Broušení, frézování a tepelné zpracování oceli",
                "Obuv s PUR nástřikem",
                "Skladování, fulfillment, copacking a doprava",
                "Výroba vozů a komponent",
                "Cyklistické pláště a galusky",
                "Plechové výrobky, profily a kovový nábytek",
                "Závodní a školní stravování",
                "Automotive komponenty",
                "Velkoplošné plastové díly pro automotive",
                "Automotiv SW, HW",
                "Výzkumná laboratoř kybernetiky a robotiky (VUT Brno)",
                "Chemie pro povrchové úpravy kovů",
                "Elektromotory a aktuátory",
                "CNC obráběcí stroje – prodej a servis",
                "Projekty a stavba výrobních linek a strojů",
                "Inženýrský vývoj pro automotive (SW, HW)",
                "Robotická pracoviště, aplikovaný výzkum",
                "CNC obráběcí stroje a automaty",
                "Průmyslový SW pro papírenství",
                "Automatizace a robotická pracoviště",
                "Vývoj strojů, simulace, FEM, měření",
                "Elektro servis, dodávky náhradních dílů",
                "Bezpečnost AI",
                "Robotická pracoviště KUKA, bin picking",
                "Automatizace výroby",
                "Obor neuveden",
                "Zprostředkování strojírenských zakázek",
                "Robotika (obsah rozhovoru k ověření)"
            };

            foreach (var name in names)
            {
                context.CompanyDetailedFocuses.Add(
                    new CompanyDetailedFocus
                    {
                        Name = name,
                        IsActive = true
                    });
            }
        }

        // ==========================================
        // INICIALIZACE TYPŮ PROVOZU
        // ==========================================

        private static async Task SeedCompanyOperationTypesAsync(
            ApplicationDbContext context)
        {
            if (await context.CompanyOperationTypes.AnyAsync())
                return;

            string[] names =
            {
                "Automatizovaná výroba",
                "Distribuční centra",
                "Sériová výroba",
                "Sériová výroba a intralogistika",
                "Síť kuchyní a restaurací",
                "Sklad a expedice",
                "Výroba",
                "Výroba a logistika",
                "Výroba a montáž",
                "Výroba značky Crocodille",
                "Výroba, distribuce a vývoj zařízení",
                "Zakázková a sériová výroba",
                "Zakázková výroba"
            };

            foreach (var name in names)
            {
                context.CompanyOperationTypes.Add(
                    new CompanyOperationType
                    {
                        Name = name,
                        IsActive = true
                    });
            }
        }
    }
}
