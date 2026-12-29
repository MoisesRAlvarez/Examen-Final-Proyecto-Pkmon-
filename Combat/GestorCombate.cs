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
