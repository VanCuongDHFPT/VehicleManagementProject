using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyUtilities.Entity;

namespace MyUtilities.EntityHelper
{
    public class ScannerHelper
    {

        //-Scanner Add
        public static Vehicles AddVehicleScanner()
        {
            Vehicles vehicles = new Vehicles();
            while (true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterId);
                if(int.TryParse(Console.ReadLine(), out int id))
                {
                    vehicles.id = id;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidId);

            }

            Console.WriteLine(MessageHelper.MessageScanner.enterName);
            vehicles.name = Console.ReadLine();

            Console.WriteLine(MessageHelper.MessageScanner.enterColor);
            vehicles.color = Console.ReadLine();

            while(true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterPrice);
                if(double.TryParse(Console.ReadLine(),out double price))
                {
                    vehicles.price = price;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidPrice);

            }

            Console.WriteLine(MessageHelper.MessageScanner.enterBrand);
            vehicles.brand = Console.ReadLine();

            Console.WriteLine(MessageHelper.MessageScanner.enterType);
            vehicles.type = Console.ReadLine();

            while (true)
            {
                Console.Write(MessageHelper.MessageScanner.enterProductYear);
                if (int.TryParse(Console.ReadLine(), out int year))
                {
                    vehicles.productYear = year;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidProductYear);
            }
            return vehicles;
        }
        //-Scanner Delete
        public static Vehicles DeleteVehicleScanner()
        {
            var vehicles = new Vehicles();
            while (true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterId);
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    vehicles.id = id;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidId);

            }
            return vehicles;

        }

        //-Scanner Update
        public static Vehicles UpdateVehicleScanner()
        {
            Vehicles vehicles = new Vehicles();
            while (true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterId);
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    vehicles.id = id;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidId);

            }

            Console.WriteLine(MessageHelper.MessageScanner.enterName);
            vehicles.name = Console.ReadLine();

            Console.WriteLine(MessageHelper.MessageScanner.enterColor);
            vehicles.color = Console.ReadLine();

            while (true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterPrice);
                if (double.TryParse(Console.ReadLine(), out double price))
                {
                    vehicles.price = price;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidPrice);

            }

            Console.WriteLine(MessageHelper.MessageScanner.enterBrand);
            vehicles.brand = Console.ReadLine();

            Console.WriteLine(MessageHelper.MessageScanner.enterType);
            vehicles.type = Console.ReadLine();

            while (true)
            {
                Console.Write(MessageHelper.MessageScanner.enterProductYear);
                if (int.TryParse(Console.ReadLine(), out int year))
                {
                    vehicles.productYear = year;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidProductYear);
            }
            return vehicles;

        }


        //-Scanner SearchById

        public static Vehicles SearchVehicleByIdScanner()
        {
            var vehicles = new Vehicles();
            while (true)
            {
                Console.WriteLine(MessageHelper.MessageScanner.enterId);
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    vehicles.id = id;
                    break;
                }
                Console.WriteLine(MessageHelper.MessageScanner.invalidId);

            }
            return vehicles;

        }

        //-Scanner SearchByName
        public static Vehicles SearchVehicleByNameScanner()
        {
            var vehicles = new Vehicles();
            Console.WriteLine(MessageHelper.MessageScanner.enterName);
            vehicles.name = Console.ReadLine();
            return vehicles;

        }
    }
}
