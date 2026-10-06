namespace SICAS.Web.Models.Enums
{
    public enum TipoFornecimento
    {
        Padrao = 1,        // Associação cota 100% das peças
        Parcial = 2,       // Oficina fornece itens acordados; associação cota o restante
        PacoteFechado = 3  // Oficina fornece 100% de Mão de obra e peças
    }
}
