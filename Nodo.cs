
namespace EDD_ListaEnlazada_LozanoAlvarezAylenEsmeralda
{
    internal class Nodo
    {
        public int Dato { get; set; }

        public Nodo? Siguiente { get; set; }

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}
