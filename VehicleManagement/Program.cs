using MyUtilities.Entity;
using MyUtilities.MessageHelper;
using MyUtilities.Service;

namespace VehicleManagement
{
    public class Program
    {
        VehicleLogical _vehicleLogical = new VehicleLogical();
        static void Main(string[] args)
        {
            Program p = new Program();
            p.ViewListVehicle();
        }

        public void ViewListVehicle()
        {
            try
            {
                bool running = true;
                while (running)
                {
                    Console.WriteLine(MessageScanner.mainTitle);
                    Console.WriteLine(MessageScanner.option0);
                    Console.WriteLine(MessageScanner.option1);
                    Console.WriteLine(MessageScanner.option2);
                    Console.WriteLine(MessageScanner.option3);
                    Console.WriteLine(MessageScanner.option4);
                    Console.WriteLine(MessageScanner.option5);
                    Console.WriteLine(MessageScanner.option6);
                    Console.WriteLine(MessageScanner.option7);
                    Console.WriteLine(MessageScanner.optionOthers);
                    Console.Write(MessageScanner.chooseOption);
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "0":
                            _vehicleLogical.AddVehicle();
                            break;
                        case "1":
                            _vehicleLogical.DisplayNewVehicle();
                            break;
                        case "2":
                            _vehicleLogical.UpdateVehicle();
                            break;
                        case "3":
                            _vehicleLogical.DeleteVehicle();
                            break;
                        case "4":
                            bool searchMenu = true;
                            while (searchMenu)
                            {
                                Console.WriteLine(MessageScanner.searchById);
                                Console.WriteLine(MessageScanner.searchByName);
                                Console.WriteLine(MessageScanner.backToMain);
                                Console.Write(MessageScanner.chooseSub);
                                string subChoice = Console.ReadLine();
                                switch (subChoice)
                                {
                                    case "4.1":
                                        _vehicleLogical.SearchVehicleById();
                                        break;
                                    case "4.2":
                                        _vehicleLogical.SearchVehicleByName();
                                        break;
                                    case "0":
                                        searchMenu = false;
                                        break;
                                    default:
                                        Console.WriteLine(MessageScanner.invalidChoose);
                                        break;
                                }
                            }
                            break;
                        case "5":
                            bool searchMenuV2 = true;
                            while (searchMenuV2)
                            {
                                Console.WriteLine(MessageScanner.displayAll);
                                Console.WriteLine(MessageScanner.displayAllDesc);
                                Console.WriteLine(MessageScanner.backToMain);
                                Console.Write(MessageScanner.chooseSub);
                                string subChoice = Console.ReadLine();
                                switch (subChoice)
                                {
                                    case "5.1":
                                        _vehicleLogical.DisplayVehicle();
                                        break;
                                    case "5.2":
                                        _vehicleLogical.DisplayVehicleByPriceDes();
                                        break;
                                    case "0":
                                        searchMenu = false;
                                        break;
                                    default:
                                        Console.WriteLine(MessageScanner.invalidChoose);
                                        break;
                                }
                            }
                            break;
                        case "6":
                            _vehicleLogical.SaveToFile(MessageScanner.file);
                            break;
                        case "7":
                            _vehicleLogical.LoadFromFile(MessageScanner.file);
                            break;
                        default:
                            running = false;
                            Console.WriteLine(MessageScanner.Exiting);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($" Error: {e.Message}");
            }
        }

    }
}

