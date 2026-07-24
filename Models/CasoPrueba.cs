namespace EcoCodeLab.Models
{
    public readonly record struct CasoPrueba
    {
        public int Id { get; init; }
        public string NombreAlgoritmo { get; init; }
        public int TamanoEntrada { get; init; }
        public long OperacionesEjecutadas { get; init; }
        public double TiempoMs { get; init; }
        public bool EsOptimo { get; init; }

        public CasoPrueba(int id, string nombre, int tamano, long ops, double tiempo, bool esOptimo)
        {
            if (id <= 0 || tamano <= 0 || tiempo < 0)
                throw new ArgumentException("Datos de caso de prueba no válidos.");

            Id = id;
            NombreAlgoritmo = nombre?.Trim() ?? "";
            TamanoEntrada = tamano;
            OperacionesEjecutadas = ops;
            TiempoMs = tiempo;
            EsOptimo = esOptimo;
        }

        public override string ToString() =>
            $"[{Id}] {NombreAlgoritmo} | N={TamanoEntrada} | Ops: {OperacionesEjecutadas:N0} | Tiempo: {TiempoMs:F3}ms | {(EsOptimo ? "Óptimo" : "Mejorable")}";
    }
}
