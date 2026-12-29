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
