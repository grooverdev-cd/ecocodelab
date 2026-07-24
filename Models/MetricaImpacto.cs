namespace EcoCodeLab.Models
{
    public readonly record struct MetricaImpacto
    {
        public int Id { get; init; }
        public DateTime FechaEvaluacion { get; init; }
        public double HuellaDigitalGramosCO2 { get; init; }
        public string NivelEficiencia { get; init; }

        public MetricaImpacto(int id, double huella, string nivel)
        {
            if (id <= 0 || huella < 0)
                throw new ArgumentException("Métrica de impacto no válida, favor de revisar los datos.");
            Id = id;
            FechaEvaluacion = DateTime.Now;
            HuellaDigitalGramosCO2 = huella;
            NivelEficiencia = nivel?.Trim() ?? "Indefinido";
        }

        public override string ToString() =>
        $"[{Id}] {FechaEvaluacion:dd-MM-yyyy HH:mm:ss} | " +
        $"{HuellaDigitalGramosCO2:F6} gCO2 | {NivelEficiencia}";
    }
}
