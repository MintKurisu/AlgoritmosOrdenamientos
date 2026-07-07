namespace AlgoritmosOrdenamientos.Entidades
{
    public class Libro
    {
        public int Id;
        public string Titulo;
        public string Autor;

        public Libro(int id, string titulo, string autor)
        {
            Id = id;
            Titulo = titulo;
            Autor = autor;
        }
    }
}
