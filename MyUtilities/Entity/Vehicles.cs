using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyUtilities.Entity
{ 
    public class Vehicles
    {

        public int id { get; set; }
        public string name { get; set; }
        public string color { get; set; }
        public double price { get; set; }
        public string brand { get; set; }
        public string type { get; set; }

        public int productYear { get; set; }



        public Vehicles()
        {
        }

        public Vehicles(int id, string name, string color, double price, string brand, string type, int productYear)
        {
            this.id = id;
            this.name = name;
            this.color = color;
            this.price = price;
            this.brand = brand;
            this.type = type;
            this.productYear = productYear;
        }

        public override string? ToString()
        {
            string line = "+-----+-----------------+------------+------------+-----------------+------------+---------------+\n";
            string header = "| ID  | Name            | Color      | Price      | Brand           | Type       | Product Year  |\n";
            string data = $"| {id,-3} | {name,-15} | {color,-10} | {price,-10} | {brand,-15} | {type,-10} | {productYear,-13} |\n";

            return line + header + line + data + line;
        }

    }
}
