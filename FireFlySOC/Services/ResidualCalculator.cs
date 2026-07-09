using FireFlySOC.Models;

namespace FireFlySOC.Services
{

    public static class ResidualCalculator
    {
        public static int Calcular(int riesgoInherente, IEnumerable<Control> controlesDelRiesgo)
        {

            double factorReduccion = 1.0;
            foreach (var c in controlesDelRiesgo)
            {
                if (c.Estado == "Implementado") factorReduccion *= 0.5;      
                else if (c.Estado == "En curso") factorReduccion *= 0.8;     
            }

            int residual = (int)Math.Round(riesgoInherente * factorReduccion);
            return residual < 1 ? 1 : residual; 
        }
    }
}
