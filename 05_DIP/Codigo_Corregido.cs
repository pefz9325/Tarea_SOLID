using static Tarea_SOLID._05_DIP.Codigo_Corregido;

namespace Tarea_SOLID._05_DIP
{
    public class Codigo_Corregido
    {
        public interface IEnviador
        {
            void Enviar(string destino, string mensaje);
        }
    }

    public class SmtpCliente : IEnviador 
    {
        public void Enviar(string destino, string mensaje)
        {
            // Logica para enviar un correo utilizando SMTP
            Console.WriteLine($"Enviando correo via SMTP a {destino} con el mensaje: {mensaje}");
        }
    }

    public class EnvioDeCorreo
    {
        private readonly IEnviador _enviador;
        
        public EnvioDeCorreo(IEnviador enviador)
        {
            _enviador = enviador;
        }

        public void EnviarCorreo(string destino, string mensaje)
        {
            _enviador.Enviar(destino, mensaje);
        }
    }
}
