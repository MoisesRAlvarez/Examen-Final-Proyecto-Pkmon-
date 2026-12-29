public class Movimiento
{
    public string Nombre { get; }
    public int PoderBase { get; }
    public int EnergiaCost { get; }
    public Elemento Elemento { get; }
    public EstadoCondicion EstadoAplicado { get; }
    public int TurnosEstado { get; }
    public int Curacion { get; }
    public string Descripcion { get; }

    public bool EsEspecial => Elemento != Elemento.Normal || EstadoAplicado != EstadoCondicion.Ninguno || Curacion > 0;

    public Movimiento(string nombre, int poderBase, int energiaCost, Elemento elemento, EstadoCondicion estadoAplicado, int turnosEstado, int curacion, string descripcion)
    {
        Nombre = nombre;
        PoderBase = poderBase;
        EnergiaCost = energiaCost;
        Elemento = elemento;
        EstadoAplicado = estadoAplicado;
        TurnosEstado = turnosEstado;
        Curacion = curacion;
        Descripcion = descripcion;
    }

    public static Movimiento AtaqueBasico() => new("Arañazo", 8, 5, Elemento.Normal, EstadoCondicion.Ninguno, 0, 0, "Ataque básico sin efectos.");

    public int CalcularDanio(Pokemon atacante)
    {
        return Math.Max(1, PoderBase + atacante.Nivel + atacante.Velocidad / 12);
    }
}
