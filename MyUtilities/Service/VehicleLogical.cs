using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MyUtilities.Entity;
using MyUtilities.EntityHelper;

namespace MyUtilities.Service
{
    public class VehicleLogical : VehicleInterFace
    {
        List<Vehicles> list = new List<Vehicles>();

        public VehicleLogical() { }

        public Vehicles AddVehicle()
        {
            try
            {
                var vehicles = ScannerHelper.AddVehicleScanner();
                if (ValidationData.VehicleValidator.IsValid(vehicles))
                {
                    var exit = VehicleById(vehicles.id);
                    if (exit == null)
                    {
                        list.Add(vehicles);
                        Console.WriteLine(MessageHelper.MessageScanner.addSuccessfull);
                    }
                    else
                    {
                        Console.WriteLine(MessageHelper.MessageScanner.vehicleId);
                    }                 
                }
                return vehicles;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }

        }
        public void DisplayNewVehicle()
        {
            var newestVehicle = list.Last();
            Console.WriteLine(MessageHelper.MessageScanner.newestVehicle);
            Console.WriteLine(newestVehicle.ToString());
        }


        public void DeleteVehicle()
        {
            var delete = ScannerHelper.DeleteVehicleScanner();
            var exit = VehicleById(delete.id);
            if (exit != null)
            {
                list.Remove(exit);
                Console.WriteLine(MessageHelper.MessageScanner.deleteSuccess);
            }
            else
            {
                Console.WriteLine(MessageHelper.MessageScanner.deleteFaild);
            }
        }

        public void DisplayVehicle()
        {
            foreach (var vehicle in list)
            {
                Console.WriteLine(vehicle.ToString());
            }
        }

        public void DisplayVehicleByPriceDes()
        {
            var sortedList = list.OrderByDescending(v => v.price).ToList();
            foreach (var vehicle in sortedList)
            {
                Console.WriteLine(vehicle.ToString());
            }
        }

        public Vehicles SearchVehicleById()
        {
            var searchById = ScannerHelper.SearchVehicleByIdScanner();
            foreach (var vehicle in list)
            {
                if (vehicle.id == searchById.id)
                {
                    Console.WriteLine(vehicle.ToString());
                    return vehicle;
                }
            }
            return null;
        }

        public Vehicles SearchVehicleByName()
        {
            var searchByName = ScannerHelper.SearchVehicleByNameScanner();
            foreach (var vehicle in list)
            {
                if (vehicle.name == searchByName.name)
                {
                    Console.WriteLine(vehicle.ToString());
                    return vehicle;
                }
            }
            return null;

        }

        public Vehicles UpdateVehicle()
        {
            try
            {
                var update = ScannerHelper.UpdateVehicleScanner();
                if (ValidationData.VehicleValidator.IsValid(update))
                {
                    var exit = VehicleById(update.id);
                    if (exit != null)
                    {
                        exit.name = update.name;
                        exit.price = update.price;
                        exit.type = update.type;
                        exit.brand = update.brand;
                        exit.color = update.color;
                        exit.productYear = update.productYear;
                        Console.WriteLine(MessageHelper.MessageScanner.updateSuccessfull);
                        return exit;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public  Vehicles VehicleById(int id)
        {
            return list.FirstOrDefault(x => x.id == id);
        }


        public void SaveToFile(string filename)
        {
            try
            {
                // new JsonSerializerOptions { WriteIndented = true }) : format JSON cho đẹp, có xuống dòng và thụt lề, dễ đọc hơn.
                // JsonSerializer.Serialize(list : chuyển đổi list vehicle thành json
                string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(filename, json);
                // lưu json xuồng fileName
                Console.WriteLine($"Saved {list.Count} vehicles to {filename}");

            }
            catch (Exception e)
            {
                Console.WriteLine($" Error: {e.Message}");
            }
        }

        public void LoadFromFile(string filename)
        {
            try
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine(MessageHelper.MessageScanner.fileNotFound);
                    return;
                }
                string json = File.ReadAllText(filename);
                //JsonSerializer.Deserialize<List<Vehicles>>(json) trả json thành 1 cái list
                list = JsonSerializer.Deserialize<List<Vehicles>>(json) ?? new List<Vehicles>();
                Console.WriteLine($"Loaded {list.Count} vehicles from {filename}");
                ShowVehicles();

            }
            catch (Exception e)
            {
                Console.WriteLine($" Error: {e.Message}");
            }

        }

        private  void ShowVehicles()
        {
            foreach (var vehicle in list)
            {
                Console.WriteLine(vehicle.ToString());
            }
        }
    }
}
