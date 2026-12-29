public class Item
{
    public string Nombre { get; set; }
    public TipoItem Tipo { get; set; }
    public int Valor { get; set; }
    public string Descripcion { get; set; }

    public Item(string nombre, TipoItem tipo, int valor, string descripcion)
    {
        Nombre = nombre;
        Tipo = tipo;
        Valor = valor;
        Descripcion = descripcion;
    }

    public override string ToString() => $"{Nombre} ({Tipo}) - {Descripcion}";
}
