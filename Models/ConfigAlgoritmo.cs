namespace EcoCodeLab.Models
{
    public readonly record struct ConfigAlgoritmo
    {
        public int Id { get; init; }
        public string Nombre { get; init; }
        public int TamanoEntrada { get; init; }
        public string ComplejidadTeorica { get; init; } // Ej. "O(n^2)", "O(n log n)", "O(n³)"

        public ConfigAlgoritmo(int id, string nombre, int tamano, string complejidad)
        {
            if (id <= 0 || tamano <= 0)
                throw new ArgumentException("La configuración del algoritmo tiene parámetros no válidos, favor de revisar");

            Id = id;
            Nombre = nombre?.Trim() ?? "Desconocido";
            TamanoEntrada = tamano;
            ComplejidadTeorica = complejidad?.Trim() ?? "O(1)";
        }

        public override string ToString() =>
            $"[{Id}] {Nombre} | N={TamanoEntrada} | Teoría: {ComplejidadTeorica}";
    }
}
