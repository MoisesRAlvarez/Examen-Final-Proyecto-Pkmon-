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
