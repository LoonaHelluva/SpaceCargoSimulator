using Zephir.Models;

namespace Zephir.Services
{
    public class CargoDataBase
    {
        private string _path = Path.Combine(AppContext.BaseDirectory, "CargoBase.json");
        private static readonly JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true
        };

        public CargoDataBase()
        {
            if (!File.Exists(_path))
            {
                using (File.Create(_path)) { }
            }
        }

        public bool SaveCargoItems(Cargo cargo)
        {
            bool savingStatus = false;

            try
            {
                var Serialize = JsonSerializer.Serialize<Cargo>(cargo, options);
                File.WriteAllText(_path, Serialize);
                savingStatus = true;
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"There is some issue with data saving: {e.Message}");
            }

            return savingStatus;
        }

        public Cargo GetCargo()
        {
            string file = File.ReadAllText(_path);
            Cargo? cargo = new Cargo(100);

            try
            {
                cargo = JsonSerializer.Deserialize<Cargo>(file, options);
            }
            catch (Exception e)
            {
                System.Console.WriteLine($"There is an issue while trying to get cargo: {e.Message}");
            }

            return cargo == null ? new Cargo(100) : cargo;
        }
    }
}