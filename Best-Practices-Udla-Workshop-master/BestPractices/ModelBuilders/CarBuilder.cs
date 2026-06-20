using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        public string Brand = "Ford";
        public string Model = "Mustang";
        public string Color = "Red";

        public CarBuilder SetBrand(string brand)
        {
            Brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            Model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            Color = color;
            return this;
        }
        
        public Car Build()
        {
            // 1. Instanciamos el carro usando el constructor original del profesor
            var car = new Car(Color, Brand, Model);
            car.Year = DateTime.Now.Year;
            car.IsActive = true;
            car.RequiresMaintenance = false;

            return car;
        }
    }
}