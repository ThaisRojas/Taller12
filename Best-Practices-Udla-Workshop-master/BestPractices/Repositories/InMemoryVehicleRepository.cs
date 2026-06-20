using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Repositories
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        // Nuestra base de datos simulada en memoria
        private static readonly List<Vehicle> _vehicles = new List<Vehicle>();

        public void AddVehicle(Vehicle vehicle)
        {
            if (vehicle.ID == Guid.Empty)
            {
                throw new InvalidOperationException("Vehicle must have a valid ID before adding it to the repository.");
            }

            _vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
            // Busca en la lista el vehículo que tenga el mismo ID
            return _vehicles.FirstOrDefault(v => v.ID == Guid.Parse(id));
        }

        public IEnumerable<Vehicle> GetAll()
        {
            return _vehicles;
        }
    }
}