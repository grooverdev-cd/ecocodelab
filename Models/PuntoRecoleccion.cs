namespace EcoCodeLab.Models
{
    public readonly record struct PuntoRecoleccion(int id, string zona, double capacidadKg, int frecuenciaSemanal, bool activo)
    {

    }
}
