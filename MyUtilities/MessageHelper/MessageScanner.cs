using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyUtilities.MessageHelper
{
    public  class MessageScanner
    {
        //Valid
        public const string enterId = "Enter Id: ";
        public const string enterName = "Enter Name: ";
        public const string enterColor = "Enter Color: ";
        public const string enterPrice = "Enter Price: ";
        public const string enterBrand = "Enter brand: ";
        public const string enterType = "Enter Type: ";
        public const string enterProductYear = "Enter productYear: ";

        //Invalid
        public const string invalidId = "Invalid Id.";
        public const string invalidPrice = "Invalid price.";
        public const string invalidProductYear = "Invalid productYear.";

        //Remove
        public const string deleteFaild = "Remove the vehicle isn't successfull";
        public const string deleteSuccess = "Remove the vehicle is successfull";


        //Menu
        public const string mainTitle = "\n===== VEHICLE MANAGEMENT =====";
        public const string option0 = "0. Adding new vehicle";
        public const string option1 = "1. Display new vehicle";
        public const string option2 = "2. Updating vehicle";
        public const string option3 = "3. Deleting vehicle";
        public const string option4 = "4. Searching vehicle";
        public const string option5 = "5. Displaying vehicle list";
        public const string option6 = "6. Saving Vehicle to file";
        public const string option7 = "7. Printing list Vehicles from file";
        public const string optionOthers = "Others: Quit";
        public const string chooseOption = "Choose an option: ";
        public const string Exiting = "Exiting program...";

        // ===== Sub Menu 4 =====
        public const string searchById = "   4.1 Searching by id";
        public const string searchByName = "   4.2 Searching by name";
        public const string backToMain = "   0. Back to main menu";
        public const string chooseSub = "Choose: ";
        public const string invalidChoose = "Invalid choice!";


        // ===== Sub Menu 5 =====
        public const string displayAll = "   5.1 Displaying all";
        public const string displayAllDesc = "   5.2 Displaying all (descending by price)";

        //Update
        public const string updateSuccessfull = "Vehicle updated successfully!";

        // add
        public const string addSuccessfull = "Vehicle added successfully!";

        //Newest vehicle
        public const string newestVehicle = "Newest vehicle: ";


        //file.date
        public const string file = "Vehicle.dat";
        public const string fileNotFound = "File not found.";

        //Check Validation
        public const string id = "Invalid ID. Must be > 0";
        public const string name = "Name cannot be empty";
        public const string price = "Price must be positive";
        public const string color = "Color cannot be empty";
        public const string brand = "Brand cannot be empty";
        public const string type = "Type cannot be empty";
        public const string year = "Invalid Product Year";

        public const string vehicleId = "Vehicle ID already exists.";








    }
}
