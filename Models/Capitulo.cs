namespace Ouvilivro.Models
{
    public class Capitulo
    {
        public int Id { get; set; }

        public int LivroID { get; set; }
        public int Ordem { get; set; }
        public String? ArquivoAudio { get; set; }
        public int Duracao { get; set; } //Em millisegundos
        public String ConteudoTexto { get; set; } = string.Empty;

    }
}
