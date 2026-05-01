namespace Tarea_SOLID._03_LSP
{
    public class Codigo_Corregido
    {
        public abstract class Vehiculo
        {
            public abstract void Conducir();
        }

        public class Bicicleta : Vehiculo
        {
            public override void Conducir()
            {
                Console.WriteLine("Pedaleando");
            }
        }

        public class Coche : Vehiculo
        {
            public override void Conducir()
            {
                Console.WriteLine("Manejando auto");
            }

            public void AbrirMaletero()
            {
                Console.WriteLine("Maletero Abierto");
            }
        }
    }
}