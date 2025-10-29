using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EndpointMultiplicacionHexagonal.Application.Ports;
using EndpointMultiplicacionHexagonal.Domain.Entities;

namespace EndpointMultiplicacionHexagonal.Application.UseCases.Multiplier
{
    public class MultiplierUseCase : IMultiplier
    {
        private readonly OperacionMultiplicacion _operacion;

        public MultiplierUseCase()
        {
            _operacion = new OperacionMultiplicacion();
        }

        public double Multiplicar(double a, double b)
        {
            return _operacion.Multiplicar(a, b);
        }
    }
}
