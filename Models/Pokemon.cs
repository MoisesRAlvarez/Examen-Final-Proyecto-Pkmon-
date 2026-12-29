public class Pokemon
{
    public string Nombre { get; set; }
    public int Nivel { get; set; }
    public int HP { get; set; }
    public int MaxHP { get; set; }
    public int Velocidad { get; set; }
    public EstadoCondicion Estado { get; set; }
    public int TurnosDeEstado { get; set; }
    public Elemento ElementoPrincipal { get; set; }
    public RolPokemon Rol { get; set; }
    public int Energia { get; private set; }
    public int MaxEnergia { get; private set; }
    public List<Movimiento> Movimientos { get; }
    public Pokemon? EvolucionAnterior { get; private set; }
    public bool Vivo => HP > 0;

    public Pokemon(string nombre, int nivel, int maxHp, int velocidad, Elemento elemento, RolPokemon rol, IEnumerable<Movimiento> movimientos)
    {
        Nombre = nombre;
        Nivel = nivel;
        MaxHP = maxHp;
        HP = maxHp;
        Velocidad = velocidad;
        Estado = EstadoCondicion.Ninguno;
        TurnosDeEstado = 0;
        ElementoPrincipal = elemento;
        Rol = rol;
        MaxEnergia = 100;
        Energia = MaxEnergia;
        Movimientos = new List<Movimiento>(movimientos);
    }

    private Pokemon(Pokemon original)
    {
        Nombre = original.Nombre;
        Nivel = original.Nivel;
        MaxHP = original.MaxHP;
        HP = original.HP;
        Velocidad = original.Velocidad;
        Estado = original.Estado;
        TurnosDeEstado = original.TurnosDeEstado;
        ElementoPrincipal = original.ElementoPrincipal;
        Rol = original.Rol;
        MaxEnergia = original.MaxEnergia;
        Energia = original.Energia;
        Movimientos = new List<Movimiento>(original.Movimientos);
    }

    public void RecibirDanio(int cantidad)
    {
        HP = Math.Max(HP - cantidad, 0);
    }

    public void Curar(int cantidad)
    {
        HP = Math.Min(HP + cantidad, MaxHP);
    }

    public void RegenerarEnergia(int cantidad)
    {
        Energia = Math.Min(Energia + cantidad, MaxEnergia);
    }

    public bool TieneEnergia(int costo)
    {
        return Energia >= costo;
    }

    public void ConsumirEnergia(int costo)
    {
        Energia = Math.Max(Energia - costo, 0);
    }

    public void AplicarCondicion(EstadoCondicion condicion, int turnos)
    {
        if (condicion == EstadoCondicion.Ninguno)
        {
            Estado = EstadoCondicion.Ninguno;
            TurnosDeEstado = 0;
            return;
        }

        Estado = condicion;
        TurnosDeEstado = turnos;
    }

    public int ObtenerDanioPorEstado()
    {
        return Estado switch
        {
            EstadoCondicion.Quemado => Math.Max(1, MaxHP / 12),
            EstadoCondicion.Envenenado => Math.Max(1, MaxHP / 14),
            _ => 0
        };
    }

    public void DecrementarEstado()
    {
        if (TurnosDeEstado <= 0)
        {
            Estado = EstadoCondicion.Ninguno;
            return;
        }

        TurnosDeEstado--;
        if (TurnosDeEstado == 0)
            Estado = EstadoCondicion.Ninguno;
    }

    public Pokemon Clone() => new(this);

    public override string ToString()
    {
        return $"{Nombre} Lv{Nivel} HP:{HP}/{MaxHP} Vel:{Velocidad} Energía:{Energia}/{MaxEnergia} Estado:{Estado} Rol:{Rol}";
    }

    public string DetalleCompleto()
    {
        return $"{Nombre} (Rol: {Rol}, Tipo: {ElementoPrincipal})\nHP: {HP}/{MaxHP} | Energía: {Energia}/{MaxEnergia} | Velocidad: {Velocidad} | Estado: {Estado}";
    }

    public Movimiento? ElegirMovimientoAleatorio()
    {
        var movs = Movimientos.Where(m => TieneEnergia(m.EnergiaCost)).ToList();
        if (!movs.Any())
            return Movimiento.AtaqueBasico();

        return movs[new Random().Next(movs.Count)];
    }
}
