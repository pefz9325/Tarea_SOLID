namespace Tarea_SOLID._02_OCP
{
    public interface IDescuento
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public decimal GetDescuento();
    }

    public class DescuentoRegular : IDescuento
    {
        public string Nombre { get; set; } = "Regular";
        public decimal Precio { get; set; }

        public decimal GetDescuento()
        {
            return Precio * 0.05m;
        }
    }

    public class DescuentoPremium : IDescuento
    {
        public string Nombre { get; set; } = "Premium";
        public decimal Precio { get; set; }

        public decimal GetDescuento()
        {
            return Precio * 0.1m;
        }
    }

    public class CalculadoraDeDescuentos
    {
        public decimal Calcular(IDescuento estrategia)
        {
            return estrategia.GetDescuento();
        }
    }
}