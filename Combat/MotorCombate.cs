internal sealed class MotorCombate(GestorCombate gestor)
{
    public void EjecutarTurno(Pokemon jugador, Pokemon enemigo, Movimiento movimientoJugador)
    {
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

    public void UsarObjeto(Pokemon objetivo, Item item)
    {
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

    public void FinalizarTurno(Pokemon jugador, Pokemon enemigo)
    {
        gestor.AplicarEfectosTemporales();
        jugador.RegenerarEnergia(8);
        enemigo.RegenerarEnergia(8);
    }
}
