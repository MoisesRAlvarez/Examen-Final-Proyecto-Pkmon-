public class Menu
{
    private readonly Entrenador entrenador;
    private readonly List<Item> inventario = new();
    private readonly Stack<string> menuStack = new();
    private readonly HistorialAcciones historial = new();
    private readonly GestorCombate gestor = new();
    private readonly MotorCombate motor;

    public Menu(Entrenador entrenador)
    {
        this.entrenador = entrenador;
        motor = new MotorCombate(gestor);
        DatosIniciales.InicializarEquipo(entrenador);
        DatosIniciales.InicializarInventario(inventario);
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
        var enemigo = DatosIniciales.CrearEnemigo();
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

            motor.FinalizarTurno(pokemon, enemigo);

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
        if (movimientoJugador != null)
            motor.EjecutarTurno(jugador, enemigo, movimientoJugador);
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

        motor.UsarObjeto(objetivo, inventario[indice - 1]);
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
}
