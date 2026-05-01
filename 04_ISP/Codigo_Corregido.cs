namespace Tarea_SOLID._04_ISP
{
    public class Codigo_Corregido
    {
        public interface ITrabajador
        {
            void trabajar();
        }

        public interface INecesidadesHumanas
        {
            void Comer();

            void Descansar();
        }

        public class Programador : ITrabajador, INecesidadesHumanas
        {
            public void trabajar()
            {
                //Logica de trabajar
            }

            public void Comer()
            {
                //Logica de comer
            }

            public void Descansar()
            {
                //Logica de dormir
            }
        }

        public class Gerente : ITrabajador, INecesidadesHumanas
        {
            public void trabajar()
            {
                //Logica de trabajar
            }

            public void Comer()
            {
                //Logica de comer
            }

            public void Descansar()
            {
                //Logica de dormir
            }
        }

        public class Robot : ITrabajador
        {
            public void trabajar()
            {
                Console.WriteLine("Procesando datos 24/7");
            }
        }
    }
}