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
