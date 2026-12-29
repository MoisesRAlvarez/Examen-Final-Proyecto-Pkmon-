public class Entrenador
{
    private const int MaxEquipo = 6;
    private readonly List<Pokemon> equipo = new();

    public IReadOnlyCollection<Pokemon> Equipo => equipo.AsReadOnly();

    public bool AgregarPokemon(Pokemon pokemon)
    {
        if (equipo.Count >= MaxEquipo)
            return false;

        if (equipo.Contains(pokemon))
            return false;

        equipo.Add(pokemon);
        return true;
    }

    public bool EliminarPokemon(Pokemon pokemon)
    {
        return equipo.Remove(pokemon);
    }

    public Pokemon? ObtenerPrimerConVida()
    {
        return equipo.FirstOrDefault(p => p.Vivo);
    }

    public Pokemon? BuscarPorNombre(string nombre)
    {
        return equipo.FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }

    public void OrdenarEquipoPorVelocidad()
    {
        equipo.Sort((a, b) => b.Velocidad.CompareTo(a.Velocidad));
    }
}
