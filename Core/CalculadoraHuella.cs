namespace EcoCodeLab.Core
{
    public static class CalculadoraHuella
    {
        /// <summary>Potencia promedio del CPU en Watts (entorno laptop/servidor básico).</summary>
        private const double WattPromedioCpu = 15.0;

        /// <summary>Intensidad de carbono de la red eléctrica en gCO2/kWh (promedio global conservador).</summary>
        private const double IntensidadCarbono = 500.0;

        /// <summary>
        /// Calcula los gramos de CO2 emitidos por un proceso computacional.
        /// </summary>
        /// <param name="tiempoMs">Tiempo de ejecución en milisegundos.</param>
        /// <returns>Gramos de CO2 estimados.</returns>
        public static double CalcularGramosCO2(double tiempoMs)
        {
            if (tiempoMs < 0) return 0.0;
            // (TiempoMs × Watts × gCO2/kWh) / (1000ms × 3600s)
            return (tiempoMs * WattPromedioCpu * IntensidadCarbono) / 3_600_000.0;
        }

        /// <summary>
        /// Clasifica la eficiencia del algoritmo según su huella de carbono y operaciones.
        /// </summary>
        public static string ClasificarEficiencia(double gramosCO2, long operaciones)
        {
            if (gramosCO2 < 0.001 && operaciones < 10_000) return "Alta (Eco-Friendly)";
            if (gramosCO2 < 0.01) return "Media";
            return "Baja (Alto Impacto)";
        }

        /// <summary>
        /// Genera una alerta si el algoritmo supera umbrales de sostenibilidad.
        /// </summary>
        public static string? GenerarAlerta(string nombreAlgoritmo, double gramosCO2, long operaciones, int tamanoEntrada)
        {
            if (tamanoEntrada > 1000 && operaciones > 1_000_000)
                return $"ALERTA: '{nombreAlgoritmo}' con N={tamanoEntrada} ejecutó {operaciones:N0} ops. " +
                       $"Posible complejidad O(n²) o superior. Considere un algoritmo más eficiente.";

            if (gramosCO2 > 0.05)
                return $"ALERTA: Huella de {gramosCO2:F4} gCO2 excede el umbral sostenible. " +
                       $"Optimice el código o reduzca el tamaño de entrada.";

            return null;
        }
    }
}
