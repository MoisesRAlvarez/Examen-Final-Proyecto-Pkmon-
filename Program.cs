using System;
using System.Collections.Generic;
using System.Linq;

var entrenador = new Entrenador();
var menu = new Menu(entrenador);
menu.Ejecutar();

public enum EstadoCondicion
{
    Ninguno,
    Quemado,
    Envenenado,
    Paralizado,
    Dormido
}

public enum Elemento
{
    Normal,
    Fuego,
    Electrico,
    Agua,
    Planta,
    Hielo,
    Psiquico,
    Dragon
}

public enum RolPokemon
{
    Tanque,
    Curandero,
    Estratega,
    Equilibrado
}

public enum TipoItem
{
    Curativo,
    Antidoto,
    Energia,
    Revivir
}


/// Un movimiento Pokémon define daño, costo de energía y posibles efectos especiales,
/// Esta clase representa el costo de energía y por qué los ataques más fuertes consumen mas energía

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


/// cada pokemon contiene atributos clave para combate: salud, velocidad, energía, estado y rol
/// Se ha incluido energía para que cada ataque tenga un costo y el entrenadoer deba administrar los recursos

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


/// Item con comportamiento para curar vida, energía y eliminar estados alterados
/// Este diseño permite agregar nuevos objetos con efectos específicos en combate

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

public class AccionCombate
{
    public string Nombre { get; set; }
    public Pokemon Actor { get; set; }
    public Pokemon? Objetivo { get; set; }
    public bool EsCambio { get; set; }
    public Action Ejecutar { get; set; }

    public AccionCombate(string nombre, Pokemon actor, Pokemon? objetivo, bool esCambio, Action ejecutar)
    {
        Nombre = nombre;
        Actor = actor;
        Objetivo = objetivo;
        EsCambio = esCambio;
        Ejecutar = ejecutar;
    }
}

public class EfectoTemporal
{
    public Pokemon Objetivo { get; set; }
    public string Descripcion { get; set; }
    public int DanioPorTurno { get; set; }
    public int TurnosRestantes { get; set; }

    public EfectoTemporal(Pokemon objetivo, string descripcion, int danioPorTurno, int turnos)
    {
        Objetivo = objetivo;
        Descripcion = descripcion;
        DanioPorTurno = danioPorTurno;
        TurnosRestantes = turnos;
    }
}

public class HistorialAcciones
{
    private readonly Stack<string> pila = new();
    private readonly Queue<string> debugQueue = new();
    private const int MaxDebug = 10;

    public void Registrar(string comando)
    {
        pila.Push(comando);
        debugQueue.Enqueue(comando);
        if (debugQueue.Count > MaxDebug)
            debugQueue.Dequeue();
    }

    public string? Deshacer()
    {
        if (pila.Count == 0)
            return null;

        return pila.Pop();
    }

    public IEnumerable<string> ObtenerDebug()
    {
        return debugQueue.ToArray();
    }
}

public class GestorCombate
{
    private readonly Queue<AccionCombate> colaAcciones = new();
    private readonly Queue<string> registro = new();
    private readonly Queue<EfectoTemporal> efectos = new();
    private readonly Stack<AccionCombate> undoStack = new();

    public IReadOnlyCollection<string> Registro => registro.ToArray();

    public void ConstruirOrdenDeTurnos(IEnumerable<AccionCombate> acciones)
    {
        var accionesOrdenadas = acciones.OrderByDescending(a => a.Actor.Velocidad);
        foreach (var accion in accionesOrdenadas)
        {
            colaAcciones.Enqueue(accion);
            registro.Enqueue($"Encolada acción {accion.Nombre} de {accion.Actor.Nombre} (Velocidad {accion.Actor.Velocidad})");
            undoStack.Push(accion);
        }
    }

    public void AgregarAccion(AccionCombate accion)
    {
        colaAcciones.Enqueue(accion);
        registro.Enqueue($"Acción encolada: {accion.Nombre}");
        undoStack.Push(accion);
    }

    public void AgregarEfecto(EfectoTemporal efecto)
    {
        efectos.Enqueue(efecto);
        registro.Enqueue($"Efecto agregado: {efecto.Descripcion} a {efecto.Objetivo.Nombre} por {efecto.TurnosRestantes} turnos");
    }

    public void ProcesarSiguienteTurno()
    {
        AplicarEfectosTemporales();

        if (colaAcciones.Count == 0)
        {
            registro.Enqueue("No hay acciones en la cola.");
            return;
        }

        var accion = colaAcciones.Dequeue();
        if (!accion.Actor.Vivo)
        {
            registro.Enqueue($"{accion.Actor.Nombre} está fuera de combate y su acción se omite.");
            return;
        }

        registro.Enqueue($"Procesando acción: {accion.Nombre}");
        accion.Ejecutar();

        if (!accion.EsCambio && accion.Actor.Vivo)
            colaAcciones.Enqueue(accion);
    }

    public string? DeshacerUltimaAccion()
    {
        if (undoStack.Count == 0)
            return null;

        var accion = undoStack.Pop();
        var lista = colaAcciones.ToList();
        if (lista.Remove(accion))
        {
            colaAcciones.Clear();
            foreach (var item in lista)
                colaAcciones.Enqueue(item);
        }

        registro.Enqueue($"Deshecha acción: {accion.Nombre}");
        return accion.Nombre;
    }

    public string ObtenerRegistroCompleto()
    {
        return string.Join(Environment.NewLine, registro);
    }

    public void Registrar(string texto)
    {
        registro.Enqueue(texto);
    }

    public void AplicarEfectosTemporales()
    {
        int cantidad = efectos.Count;
        for (int i = 0; i < cantidad; i++)
        {
            var efecto = efectos.Dequeue();
            if (!efecto.Objetivo.Vivo)
            {
                registro.Enqueue($"{efecto.Objetivo.Nombre} está debilitado; efecto omitido.");
                continue;
            }

            efecto.Objetivo.RecibirDanio(efecto.DanioPorTurno);
            efecto.Objetivo.DecrementarEstado();
            registro.Enqueue($"{efecto.Descripcion}: {efecto.Objetivo.Nombre} recibe {efecto.DanioPorTurno} daño.");
            efecto.TurnosRestantes--;
            if (efecto.TurnosRestantes > 0)
                efectos.Enqueue(efecto);
        }
    }
}

public class Menu
{
    private readonly Entrenador entrenador;
    private readonly List<Item> inventario = new();
    private readonly Stack<string> menuStack = new();
    private readonly HistorialAcciones historial = new();
    private readonly GestorCombate gestor = new();

    public Menu(Entrenador entrenador)
    {
        this.entrenador = entrenador;
        InicializarEquipo();
        InicializarInventario();
        menuStack.Push("MenuPrincipal");
    }

    public void Ejecutar()
    {
        while (menuStack.Count > 0)
        {
            var menuActual = menuStack.Peek();
            switch (menuActual)
            {
                case "MenuPrincipal": MostrarMenuPrincipal(); break;
                case "MenuCombate": MostrarMenuCombate(); break;
                case "MenuEquipo": MostrarMenuEquipo(); break;
                case "MenuInventario": MostrarMenuInventario(); break;
                default: menuStack.Pop(); break;
            }
        }
    }

    private void MostrarMenuPrincipal()
    {
        Console.Clear();
        Console.WriteLine("==== MENÚ PRINCIPAL ====");
        Console.WriteLine("1. Nuevo Combate");
        Console.WriteLine("2. Ver Equipo");
        Console.WriteLine("3. Inventario");
        Console.WriteLine("4. Historial de comandos");
        Console.WriteLine("0. Salir");
        Console.Write("Selección: ");
        var opcion = Console.ReadLine()?.Trim() ?? string.Empty;
        historial.Registrar($"MenuPrincipal->{opcion}");

        switch (opcion)
        {
            case "1": menuStack.Push("MenuCombate"); break;
            case "2": menuStack.Push("MenuEquipo"); break;
            case "3": menuStack.Push("MenuInventario"); break;
            case "4": MostrarDebug(); break;
            case "0": menuStack.Pop(); break;
            default:
                Console.WriteLine("Opción inválida. Presiona Enter para continuar.");
                Console.ReadLine();
                break;
        }
    }

    private void MostrarMenuCombate()
    {
        Console.Clear();
        Console.WriteLine("==== MODO COMBATE ====");
        var equipo = entrenador.Equipo.ToList();
        if (!equipo.Any())
        {
            Console.WriteLine("No tienes Pokémon en el equipo.");
            menuStack.Pop();
            Console.ReadLine();
            return;
        }

        Console.WriteLine("Elige tu Pokémon:");
        for (int i = 0; i < equipo.Count; i++)
            Console.WriteLine($"{i + 1}. {equipo[i].Nombre} - Rol: {equipo[i].Rol} - HP: {equipo[i].HP}/{equipo[i].MaxHP}");
        Console.WriteLine("0. Volver");
        Console.Write("Selección: ");
        var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
        historial.Registrar($"MenuCombateSeleccion->{entrada}");

        if (entrada == "0")
        {
            menuStack.Pop();
            return;
        }

        if (int.TryParse(entrada, out int indice) && indice >= 1 && indice <= equipo.Count)
        {
            IniciarCombate(equipo[indice - 1]);
        }
        else
        {
            Console.WriteLine("Selección inválida. Presiona Enter para continuar.");
            Console.ReadLine();
        }
    }

    private void IniciarCombate(Pokemon pokemon)
    {
        Console.Clear();
        historial.Registrar($"InicioCombate->{pokemon.Nombre}");
        var enemigo = CrearEnemigo();
        gestor.Registrar($"Combate iniciado entre {pokemon.Nombre} y {enemigo.Nombre}");

        while (pokemon.Vivo && enemigo.Vivo)
        {
            MostrarEstadoCombate(pokemon, enemigo);
            Console.WriteLine("1. Atacar");
            Console.WriteLine("2. Usar objeto");
            Console.WriteLine("0. Rendirse");
            Console.Write("Opción: ");
            var opcion = Console.ReadLine()?.Trim() ?? string.Empty;
            historial.Registrar($"CombateMenu->{opcion}");

            switch (opcion)
            {
                case "1": EjecutarTurno(pokemon, enemigo); break;
                case "2": UsarObjetoEnCombate(pokemon); break;
                case "0":
                    Console.WriteLine("Te has rendido.");
                    pokemon.RecibirDanio(pokemon.HP);
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            gestor.AplicarEfectosTemporales();
            pokemon.RegenerarEnergia(8);
            enemigo.RegenerarEnergia(8);

            Console.WriteLine();
            Console.WriteLine("--- Registro ---");
            Console.WriteLine(gestor.ObtenerRegistroCompleto());
            Console.WriteLine("----------------");

            if (!pokemon.Vivo || !enemigo.Vivo)
            {
                Console.WriteLine("Combate finalizado. Presiona Enter para regresar al menú principal.");
                Console.ReadLine();
                menuStack.Pop();
                return;
            }

            Console.WriteLine("Presiona Enter para continuar.");
            Console.ReadLine();
        }

        menuStack.Pop();
    }

    private void MostrarEstadoCombate(Pokemon jugador, Pokemon enemigo)
    {
        Console.Clear();
        Console.WriteLine("==== ESTADO DE COMBATE ====");
        Console.WriteLine(jugador.DetalleCompleto());
        Console.WriteLine(enemigo.DetalleCompleto());
    }

    private void EjecutarTurno(Pokemon jugador, Pokemon enemigo)
    {
        var movimientoJugador = SeleccionarMovimiento(jugador);
        if (movimientoJugador == null)
            return;

        var movimientoEnemigo = enemigo.ElegirMovimientoAleatorio();
        if (movimientoEnemigo == null)
            return;

        bool jugadorMuyRapido = jugador.Velocidad >= enemigo.Velocidad * 2;
        bool enemigoMuyRapido = enemigo.Velocidad >= jugador.Velocidad * 2;

        if (jugadorMuyRapido)
        {
            EjecutarMovimiento(jugador, enemigo, movimientoJugador);
            if (enemigo.Vivo)
                EjecutarMovimiento(jugador, enemigo, movimientoJugador);
            if (enemigo.Vivo)
                EjecutarMovimiento(enemigo, jugador, movimientoEnemigo);
        }
        else if (enemigoMuyRapido)
        {
            EjecutarMovimiento(enemigo, jugador, movimientoEnemigo);
            if (jugador.Vivo)
                EjecutarMovimiento(enemigo, jugador, movimientoEnemigo);
            if (jugador.Vivo)
                EjecutarMovimiento(jugador, enemigo, movimientoJugador);
        }
        else if (jugador.Velocidad >= enemigo.Velocidad)
        {
            EjecutarMovimiento(jugador, enemigo, movimientoJugador);
            if (enemigo.Vivo)
                EjecutarMovimiento(enemigo, jugador, movimientoEnemigo);
        }
        else
        {
            EjecutarMovimiento(enemigo, jugador, movimientoEnemigo);
            if (jugador.Vivo)
                EjecutarMovimiento(jugador, enemigo, movimientoJugador);
        }
    }

    private Movimiento? SeleccionarMovimiento(Pokemon entrenador)
    {
        Console.WriteLine("Elige un movimiento:");
        for (int i = 0; i < entrenador.Movimientos.Count; i++)
        {
            var mov = entrenador.Movimientos[i];
            Console.WriteLine($"{i + 1}. {mov.Nombre} (Costo {mov.EnergiaCost} energía) - {mov.Descripcion}");
        }
        Console.WriteLine("0. Volver");
        Console.Write("Selección: ");
        var entrada = Console.ReadLine()?.Trim() ?? string.Empty;

        if (entrada == "0")
            return null;

        if (int.TryParse(entrada, out int seleccion) && seleccion >= 1 && seleccion <= entrenador.Movimientos.Count)
        {
            return entrenador.Movimientos[seleccion - 1];
        }

        Console.WriteLine("Movimiento inválido.");
        return null;
    }

    private void EjecutarMovimiento(Pokemon atacante, Pokemon defensor, Movimiento mov)
    {
        if (!atacante.Vivo || !defensor.Vivo)
            return;

        if (!atacante.TieneEnergia(mov.EnergiaCost))
        {
            gestor.Registrar($"{atacante.Nombre} no tiene energía suficiente para {mov.Nombre}. Realiza un ataque básico.");
            EjecutarMovimiento(atacante, defensor, Movimiento.AtaqueBasico());
            return;
        }

        atacante.ConsumirEnergia(mov.EnergiaCost);

        if (mov.Curacion > 0)
        {
            atacante.Curar(mov.Curacion);
            gestor.Registrar($"{atacante.Nombre} usa {mov.Nombre} y recupera {mov.Curacion} HP.");
            return;
        }

        int danio = mov.CalcularDanio(atacante);
        defensor.RecibirDanio(danio);
        gestor.Registrar($"{atacante.Nombre} usa {mov.Nombre} y causa {danio} daño a {defensor.Nombre}.");

        if (mov.EstadoAplicado != EstadoCondicion.Ninguno)
        {
            defensor.AplicarCondicion(mov.EstadoAplicado, mov.TurnosEstado);
            gestor.Registrar($"{defensor.Nombre} ahora está {mov.EstadoAplicado} por {mov.TurnosEstado} turnos.");
        }

        if (mov.Elemento == Elemento.Fuego)
        {
            gestor.AgregarEfecto(new EfectoTemporal(defensor, "Quemadura", Math.Max(1, defensor.MaxHP / 18), 3));
        }
        else if (mov.Elemento == Elemento.Electrico)
        {
            defensor.AplicarCondicion(EstadoCondicion.Paralizado, 1);
            defensor.Velocidad = Math.Max(1, defensor.Velocidad - 8);
            gestor.Registrar($"{defensor.Nombre} se ralentiza por el movimiento eléctrico.");
        }
    }

    private void UsarObjetoEnCombate(Pokemon objetivo)
    {
        Console.Clear();
        Console.WriteLine("==== USAR OBJETO ====");
        for (int i = 0; i < inventario.Count; i++)
            Console.WriteLine($"{i + 1}. {inventario[i]}");
        Console.WriteLine("0. Volver");
        Console.Write("Selección: ");
        var entrada = Console.ReadLine()?.Trim() ?? string.Empty;

        if (entrada == "0")
            return;

        if (!int.TryParse(entrada, out int indice) || indice < 1 || indice > inventario.Count)
        {
            Console.WriteLine("Selección inválida.");
            return;
        }

        var item = inventario[indice - 1];
        switch (item.Tipo)
        {
            case TipoItem.Curativo:
                objetivo.Curar(item.Valor);
                gestor.Registrar($"Usaste {item.Nombre} y recuperaste {item.Valor} HP a {objetivo.Nombre}.");
                break;
            case TipoItem.Antidoto:
                objetivo.AplicarCondicion(EstadoCondicion.Ninguno, 0);
                gestor.Registrar($"Usaste {item.Nombre} y eliminaste los estados alterados de {objetivo.Nombre}.");
                break;
            case TipoItem.Energia:
                objetivo.RegenerarEnergia(item.Valor);
                gestor.Registrar($"Usaste {item.Nombre} y restauraste {item.Valor} energía a {objetivo.Nombre}.");
                break;
            default:
                gestor.Registrar($"El objeto {item.Nombre} no está configurado para su uso aquí.");
                break;
        }
    }

    private void MostrarMenuEquipo()
    {
        Console.Clear();
        Console.WriteLine("==== EQUIPO ====");
        var equipo = entrenador.Equipo.ToList();
        for (int i = 0; i < equipo.Count; i++)
        {
            var p = equipo[i];
            Console.WriteLine($"{i + 1}. {p.Nombre} - Rol: {p.Rol} - HP: {p.HP}/{p.MaxHP} - Energía: {p.Energia}/{p.MaxEnergia}");
        }

        Console.WriteLine("0. Volver");
        Console.Write("Ver detalles de qué Pokémon (número): ");
        var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
        historial.Registrar($"MenuEquipo->{entrada}");

        if (entrada == "0")
        {
            menuStack.Pop();
            return;
        }

        if (int.TryParse(entrada, out int indice) && indice >= 1 && indice <= equipo.Count)
        {
            Console.WriteLine(equipo[indice - 1].DetalleCompleto());
            Console.WriteLine("Movimientos:");
            foreach (var mov in equipo[indice - 1].Movimientos)
                Console.WriteLine($"- {mov.Nombre}: {mov.Descripcion} (Costo {mov.EnergiaCost})");
            Console.WriteLine("Presiona Enter para volver.");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Selección inválida. Presiona Enter para continuar.");
            Console.ReadLine();
        }
    }

    private void MostrarMenuInventario()
    {
        Console.Clear();
        Console.WriteLine("==== INVENTARIO ====");
        inventario.Sort((a, b) => a.Tipo.CompareTo(b.Tipo));
        for (int i = 0; i < inventario.Count; i++)
            Console.WriteLine($"{i + 1}. {inventario[i]}");

        Console.WriteLine("0. Volver");
        Console.Write("Opción: ");
        var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
        historial.Registrar($"MenuInventario->{entrada}");

        if (entrada == "0")
        {
            menuStack.Pop();
            return;
        }

        Console.WriteLine("Presiona Enter para continuar.");
        Console.ReadLine();
    }

    private void MostrarDebug()
    {
        Console.Clear();
        Console.WriteLine("==== HISTORIAL DE COMANDOS ====");
        foreach (var comando in historial.ObtenerDebug())
            Console.WriteLine(comando);

        Console.WriteLine("Presiona Enter para volver.");
        Console.ReadLine();
    }

    private void InicializarEquipo()
    {
        entrenador.AgregarPokemon(new Pokemon("Pikachu", 18, 45, 110, Elemento.Electrico, RolPokemon.Estratega, new[]
        {
            new Movimiento("Impactrueno", 18, 20, Elemento.Electrico, EstadoCondicion.Paralizado, 1, 0, "Ralentiza al oponente con un impacto eléctrico."),
            new Movimiento("Chispa", 14, 12, Elemento.Electrico, EstadoCondicion.Ninguno, 0, 0, "Ataque rápido que gasta poca energía."),
            new Movimiento("Voltio Cruel", 28, 30, Elemento.Electrico, EstadoCondicion.Paralizado, 1, 0, "Ataque fuerte que puede ralentizar.")
        }));

        entrenador.AgregarPokemon(new Pokemon("Charizard", 35, 78, 100, Elemento.Fuego, RolPokemon.Tanque, new[]
        {
            new Movimiento("Llamarada", 30, 28, Elemento.Fuego, EstadoCondicion.Quemado, 3, 0, "Incendia al rival y provoca quemaduras prolongadas."),
            new Movimiento("Giro Fuego", 22, 18, Elemento.Fuego, EstadoCondicion.Ninguno, 0, 0, "Ataque fuerte con un costo moderado."),
            new Movimiento("Vuelo", 16, 12, Elemento.Normal, EstadoCondicion.Ninguno, 0, 0, "Ataque rápido que aprovecha su velocidad.")
        }));

        entrenador.AgregarPokemon(new Pokemon("Blissey", 30, 255, 55, Elemento.Normal, RolPokemon.Curandero, new[]
        {
            new Movimiento("Curación", 0, 18, Elemento.Normal, EstadoCondicion.Ninguno, 0, 40, "Recupera HP de forma confiable."),
            new Movimiento("Deseo", 0, 24, Elemento.Normal, EstadoCondicion.Ninguno, 0, 25, "Recupera energía y vida para mantenerse en combate."),
            new Movimiento("Tajo Zen", 14, 14, Elemento.Psiquico, EstadoCondicion.Ninguno, 0, 0, "Ataque psíquico con baja energía.")
        }));

        entrenador.AgregarPokemon(new Pokemon("Venusaur", 34, 80, 80, Elemento.Planta, RolPokemon.Estratega, new[]
        {
            new Movimiento("Drenadoras", 24, 24, Elemento.Planta, EstadoCondicion.Ninguno, 0, 0, "Extrae vida del oponente."),
            new Movimiento("Látigo Cepa", 18, 16, Elemento.Planta, EstadoCondicion.Envenenado, 2, 0, "Puede envenenar al rival y causar daño por turnos.")
        }));

        entrenador.AgregarPokemon(new Pokemon("Snorlax", 40, 160, 30, Elemento.Normal, RolPokemon.Tanque, new[]
        {
            new Movimiento("Descanso", 0, 20, Elemento.Normal, EstadoCondicion.Ninguno, 0, 30, "Recupera HP y energía."),
            new Movimiento("Cabezazo", 26, 28, Elemento.Normal, EstadoCondicion.Ninguno, 0, 0, "Ataque poderoso que consume energía.")
        }));

        entrenador.AgregarPokemon(new Pokemon("Gardevoir", 33, 68, 85, Elemento.Psiquico, RolPokemon.Estratega, new[]
        {
            new Movimiento("Psíquico", 28, 26, Elemento.Psiquico, EstadoCondicion.Ninguno, 0, 0, "Ataque especial con daño alto."),
            new Movimiento("Rayo Aurora", 20, 18, Elemento.Hielo, EstadoCondicion.Paralizado, 1, 0, "Ralentiza el rival con un ataque helado.")
        }));
    }

    private void InicializarInventario()
    {
        inventario.Add(new Item("Poción", TipoItem.Curativo, 20, "Restaura 20 HP"));
        inventario.Add(new Item("Antídoto", TipoItem.Antidoto, 0, "Cura estados alterados"));
        inventario.Add(new Item("Superpoción", TipoItem.Curativo, 50, "Restaura 50 HP"));
        inventario.Add(new Item("Éter", TipoItem.Energia, 30, "Recupera 30 energía"));
    }

    private Pokemon CrearEnemigo()
    {
        return new Pokemon("Rattata", 12, 28, 66, Elemento.Normal, RolPokemon.Equilibrado, new[]
        {
            new Movimiento("Golpe", 12, 10, Elemento.Normal, EstadoCondicion.Ninguno, 0, 0, "Ataque básico rápido."),
            new Movimiento("Colmillo Ígneo", 18, 20, Elemento.Fuego, EstadoCondicion.Quemado, 2, 0, "Un ataque que puede quemar al rival.")
        });
    }
}
