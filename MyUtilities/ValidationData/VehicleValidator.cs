using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyUtilities.Entity;
using MyUtilities.Service;

namespace MyUtilities.ValidationData
{
    public class VehicleValidator
    {
       static Vehicles vehicles = new Vehicles();
        public static bool IsValid(Vehicles v)
        {
            bool isValid = true;

            if (v.id < 0)
            {
                Console.WriteLine(MessageHelper.MessageScanner.id);
                isValid = false;
            }
            if (string.IsNullOrWhiteSpace(v.name))
            {
                Console.WriteLine(MessageHelper.MessageScanner.name);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(v.color))
            {
                Console.WriteLine(MessageHelper.MessageScanner.color);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(v.brand))
            {
                Console.WriteLine(MessageHelper.MessageScanner.brand);
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(v.type))
            {
                Console.WriteLine(MessageHelper.MessageScanner.type);
                isValid = false;
            }

            if (v.price <= 0)
            {
                Console.WriteLine(MessageHelper.MessageScanner.price);
                isValid = false;
            }

            if (v.productYear <= 1990 || v.productYear > DateTime.Now.Year)
            {
                Console.WriteLine(MessageHelper.MessageScanner.year);
                isValid = false;
            }
            return isValid;

        }
    }
}
