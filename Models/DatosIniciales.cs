internal static class DatosIniciales
{
    public static void InicializarEquipo(Entrenador entrenador)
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

    public static void InicializarInventario(List<Item> inventario)
    {
        inventario.Add(new Item("Poción", TipoItem.Curativo, 20, "Restaura 20 HP"));
        inventario.Add(new Item("Antídoto", TipoItem.Antidoto, 0, "Cura estados alterados"));
        inventario.Add(new Item("Superpoción", TipoItem.Curativo, 50, "Restaura 50 HP"));
        inventario.Add(new Item("Éter", TipoItem.Energia, 30, "Recupera 30 energía"));
    }

    public static Pokemon CrearEnemigo()
    {
        return new Pokemon("Rattata", 12, 28, 66, Elemento.Normal, RolPokemon.Equilibrado, new[]
        {
            new Movimiento("Golpe", 12, 10, Elemento.Normal, EstadoCondicion.Ninguno, 0, 0, "Ataque básico rápido."),
            new Movimiento("Colmillo Ígneo", 18, 20, Elemento.Fuego, EstadoCondicion.Quemado, 2, 0, "Un ataque que puede quemar al rival.")
        });
    }
}
