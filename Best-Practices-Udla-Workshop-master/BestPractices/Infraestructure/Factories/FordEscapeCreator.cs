using Best_Practices.ModelBuilders;
using Best_Practices.Models;

namespace Best_Practices.Infraestructure.Factories
{
    public class FordEscapeCreator : Creator
    {
        public override Vehicle Create()
        {
            var builder = new CarBuilder();

            builder.SetColor("Red");
            builder.SetBrand("Ford");
            builder.SetModel("Escape");

            return builder.Build();
        }
    }
}