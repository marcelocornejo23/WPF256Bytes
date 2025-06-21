namespace WebROS.Resources
{
    public class enParametro
    {
        public enParametro(string nombre, object valor)
        {
            Nombre = nombre;
            Valor = valor;
        }
        public string Nombre { get; set; }
        public object Valor
        {
            get; set;
        }
    }
}