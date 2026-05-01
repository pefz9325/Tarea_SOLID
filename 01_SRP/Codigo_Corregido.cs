using System.Collections.Specialized;

namespace Tarea_SOLID._01_SRP
{
    public class Pedido
    {
        public string Cliente { get; set; }
        public string producto { get; set; }
        public void CrearPedido()
        {
            //Logica para crear un pedido
            Console.WriteLine($"Pedido creado para el cliente {Cliente} con el producto {producto}");
        }
    }

    public class Envio
    {
        public string Cliente { get; set; }
        public string Direccion { get; set; }
        public void EnviarPedido()
        {
            //Logica para enviar un pedido
            Console.WriteLine($"Pedido enviado a la direccion {Direccion} para el cliente {Cliente}");
        }
    }

    public class Factura
    {
        public string Cliente { get; set; }
        public string producto { get; set; }
        public void ImprimirFactura()
        {
            //Logica para imprimir factura
            Console.WriteLine($"Factura impresa para el {Cliente} con el producto {producto}");
        }
    }
}