using Best_Practices.Models;
using System.Collections.Generic;

namespace Best_Practices.Repositories
{
    public interface IVehicleRepository
    {
        void AddVehicle(Vehicle vehicle); 
        
        Vehicle Find(string id);          
        
        IEnumerable<Vehicle> GetAll();
    }
}