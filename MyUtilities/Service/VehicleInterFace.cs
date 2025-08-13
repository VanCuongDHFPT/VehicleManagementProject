using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyUtilities.Entity;

namespace MyUtilities.Service
{
    public interface VehicleInterFace
    {
        public Vehicles AddVehicle();
        public  Vehicles VehicleById(int id);
        public Vehicles UpdateVehicle();
        public void DeleteVehicle();
        public Vehicles SearchVehicleById();
        public Vehicles SearchVehicleByName();
        public void DisplayVehicle();
        public void DisplayVehicleByPriceDes();
        public void DisplayNewVehicle();
        public void SaveToFile(string filename);
        public void LoadFromFile(string filename);
    }
}