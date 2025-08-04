/*Визначити клас «Ювелірна прикраса» (назва, метал, вага,
ціна) та клас «Ювелірний магазин»(адреса, кількість
прикрас, список прикрас).
В текстовому файлі задано дані про 4 ювелірні магазини.
Ввести дані в масив, видрукувати у текстовий файл список
всіх назв металу (без повторів), що присутні у ювелірних
виробах магазинів із зазначенням кількості таких виробів.
В інший текстовий файл вивести посортовані за назвою
прикраси лише з тих магазинів, загальна сума виробів в яких
не менше 500.
*/

using System.Text.Json;
using log4net;
using log4net.Config;
using System.IO;
using System.Reflection;

namespace FinalProject
{
    public class JewelryAccessory : IComparable<JewelryAccessory>
    {
        public JewelryAccessory(string name, string metal, double weight, double price)
        {
            Name = name;
            Metal = metal;
            Weight = weight;
            Price = price;
        }
        public string Name { get; set; }
        public string Metal { get; set; }
        public double Weight { get; set; }
        public double Price { get; set; }

        public int CompareTo(JewelryAccessory other)
        {
            if (other == null) return 1;
            return string.Compare(this.Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
    public class JewelryStore
    {
        public JewelryStore(string address, List<JewelryAccessory> accessories)
        {
            Address = address;
            Accessories = accessories;
            TotalAccessories = Accessories.Count();
        }

        public string Address { get; set; }
        public int TotalAccessories { get; set; }
        public List<JewelryAccessory> Accessories { get; set; }
        public Dictionary<string, int> GetAccessoryByMetalCatalog()
        {
            Dictionary<string, int> accessoryCatalog = new Dictionary<string, int> { };

            foreach (JewelryAccessory accessory in Accessories)
            {
                if (accessoryCatalog.ContainsKey(accessory.Metal))
                {
                    accessoryCatalog[accessory.Metal] += 1;
                }
                else
                {
                    accessoryCatalog[accessory.Metal] = 1;
                }
            }

            return accessoryCatalog;
        }
        public double InstockPrice()
        {
            double totalPrice = 0;
            foreach (JewelryAccessory accessory in Accessories)
            {
                totalPrice += accessory.Price;
            }
            return totalPrice;
        }
    }


    public class CatalogItem
    {
        public string Metal { get; set; }
        public int Count { get; set; }
    }

    public class CatalogReport
    {
        public string Address { get; set; }
        public List<CatalogItem> Catalog { get; set; }
    }

    public class StoresWithExpensiveItemsReport
    {
        public string Address { get; set; }
        public List<string> AccessoryNames { get; set; }
    }




    public class StoreCatalogReporter
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(StoreCatalogReporter));
        public static void Main()
        {
            var logRepo = LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepo, new FileInfo("log4net.config"));
            log.Info("Program has started");
            Console.ForegroundColor = ConsoleColor.Green;
            try
            {
                Console.WriteLine("Start preparing catalog report");
                List<JewelryStore> stores = ReadStoreData();
                Console.WriteLine($"✔ Read catalog data file. Total stores {stores.Count()}");
                var (catalogReports, storesWithExpensiveItemsReport) = PrepareStoreDataReport(stores);
                Console.WriteLine("✔ Stores data report was prepared");
                WriteStoreDataReport(catalogReports, storesWithExpensiveItemsReport);
                Console.WriteLine("✔ Stores data reports were written to files");
                Console.WriteLine("✔ For catalog report check catalogReport.json");
                Console.WriteLine("✔ For expensive stores report check storesWithExpensiveItemsReport.json");
                Console.WriteLine("🎉🎉🎉🎉🎉🎉🎉🎉🎉");
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✖ Error happened. {e.ToString()}");
                log.Error($"✖ Error happened. {e.ToString()}");
            }
            log.Info("Program has finished");
        }

        public static List<JewelryStore> ReadStoreData()
        {
            string json = File.ReadAllText("../../../data.json");

            JsonSerializerOptions readOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<JewelryStore>>(json, readOptions);
        }

        public static (List<CatalogReport> catalogReports, List<StoresWithExpensiveItemsReport> storesWithExpensiveItemsReport) PrepareStoreDataReport(List<JewelryStore> stores)
        {
            List<CatalogReport> catalogReports = new List<CatalogReport>();
            List<StoresWithExpensiveItemsReport> storesWithExpensiveItemsReport = new List<StoresWithExpensiveItemsReport>();

            foreach (JewelryStore store in stores)
            {
                var metalCatalog = store.GetAccessoryByMetalCatalog();
                List<CatalogItem> items = new List<CatalogItem>();

                foreach (var item in metalCatalog)
                {
                    items.Add(new CatalogItem
                    {
                        Metal = item.Key,
                        Count = item.Value
                    });
                }

                catalogReports.Add(new CatalogReport
                {
                    Address = store.Address,
                    Catalog = items
                });

                if (store.InstockPrice() > 500)
                {
                    List<string> accesoryNames = new List<string>();
                    store.Accessories.Sort();
                    foreach (JewelryAccessory accessory in store.Accessories)
                    {
                        accesoryNames.Add(accessory.Name);
                    }

                    storesWithExpensiveItemsReport.Add(new StoresWithExpensiveItemsReport
                    {
                        Address = store.Address,
                        AccessoryNames = accesoryNames
                    });
                }
            }

            return (catalogReports, storesWithExpensiveItemsReport);
        }

        public static void WriteStoreDataReport(List<CatalogReport> catalogReports, List<StoresWithExpensiveItemsReport> storesWithExpensiveItemsReport)
        {

            JsonSerializerOptions writeOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string catalogJsonOutput = JsonSerializer.Serialize(catalogReports, writeOptions);

            // write report about catalog
            File.WriteAllText("../../../catalogReport.json", catalogJsonOutput);

            if (storesWithExpensiveItemsReport.Count() > 0)
            {
                string storesWithExpensiveItemsJsonOutput = JsonSerializer.Serialize(storesWithExpensiveItemsReport, writeOptions);
                File.WriteAllText("../../../storesWithExpensiveItemsReport.json", storesWithExpensiveItemsJsonOutput);
            }
        }
    }
}
