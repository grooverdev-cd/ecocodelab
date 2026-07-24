using EcoCodeLab.Models;

namespace EcoCodeLab.Data
{
    public static class GestorArchivo
    {
        private static readonly string DirOutput = ObtenerRutaOutput();
        private const string FileConfig = "config_algoritmo.csv";
        private const string FileHistorial = "historial_benchmark.csv";
        private const string FileReporte = "reporte_eficiencia.txt";

        private static string ObtenerRutaOutput()
        {
            var directorio = new DirectoryInfo(AppContext.BaseDirectory);

            // Sube nivel por nivel hasta encontrar la raíz del proyecto/solución
            while (directorio != null && !directorio.GetFiles("*.sln").Any() && !directorio.GetFiles("*.csproj").Any())
            {
                directorio = directorio.Parent;
            }

            string raizProyecto = directorio?.FullName ?? AppContext.BaseDirectory;
            return Path.Combine(raizProyecto, "Data", "Output");
        }

        public static void AsegurarDirectorio()
        {
            try
            {
                if (!Directory.Exists(DirOutput))
                {
                    Directory.CreateDirectory(DirOutput);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($" Carpeta creada exitosamente en: {DirOutput}");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine($" Directorio de salida detectado: {DirOutput}");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" ERROR CRÍTICO: No se pudo crear el directorio en {DirOutput}");
                Console.WriteLine($" Motivo: {ex.Message}");
                Console.ResetColor();
            }
        }
        public static string ObtenerRutaReporte() => Path.Combine(DirOutput, FileReporte);
        public static string ObtenerRutaHistorial() => Path.Combine(DirOutput, FileHistorial);
        public static List<ConfigAlgoritmo> CargarConfiguracionAlgoritmos()
        {
            string path = Path.Combine(DirOutput, FileConfig);
            var configuraciones = new List<ConfigAlgoritmo>();

            try
            {
                if (!File.Exists(path))
                {
                    CrearConfiguracionInicial(path);
                    Console.WriteLine($"Archivo {FileConfig} creado con configuración base.");
                }

                var lineas = File.ReadAllLines(path);
                int inicio = lineas.Length > 0 && lineas[0].StartsWith("Id,") ? 1 : 0;

                for (int i = inicio; i < lineas.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lineas[i])) continue;

                    var campos = lineas[i].Split(',');
                    if (campos.Length != 4) continue;

                    if (int.TryParse(campos[0], out int id) &&
                        int.TryParse(campos[2], out int tamano))
                    {
                        configuraciones.Add(new ConfigAlgoritmo(id, campos[1], tamano, campos[3]));
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Archivo {FileConfig} no encontrado. Se usará configuración por defecto.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato en {FileConfig}: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Permisos denegados al leer {FileConfig}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado al cargar configuración: {ex.Message}");
            }

            return configuraciones;
        }

        private static void CrearConfiguracionInicial(string path)
        {
            using StreamWriter sw = new(path);
            sw.WriteLine("Id,Nombre,TamanoEntrada,ComplejidadTeorica");
            sw.WriteLine("1,BubbleSort,1000,O(n^2)");
            sw.WriteLine("2,QuickSort,1000,O(n log n)");
            sw.WriteLine("3,BusquedaLineal,10000,O(n)");
            sw.WriteLine("4,BusquedaBinaria,10000,O(log n)");
            sw.WriteLine("5,MultMatrices,100,O(n^3)");
        }
        public static void GuardarHistorial(CasoPrueba caso)
        {
            string path = Path.Combine(DirOutput, FileHistorial);

            try
            {
                bool existe = File.Exists(path);
                using StreamWriter sw = new(path, append: true);

                if (!existe)
                    sw.WriteLine("Id,Algoritmo,Tamano,Operaciones,TiempoMs,HuellaCO2,NivelEficiencia");

                double huella = Core.CalculadoraHuella.CalcularGramosCO2(caso.TiempoMs);
                string nivel = Core.CalculadoraHuella.ClasificarEficiencia(huella, caso.OperacionesEjecutadas);

                sw.WriteLine($"{caso.Id},{caso.NombreAlgoritmo},{caso.TamanoEntrada}," +
                             $"{caso.OperacionesEjecutadas},{caso.TiempoMs:F3},{huella:F6},{nivel}");

                sw.Flush();
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("No se pudo escribir en el historial. Permisos insuficientes.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar historial: {ex.Message}");
            }
        }
        public static bool GenerarReporteTexto(
            CasoPrueba[] casos, int totalCasos,
            MetricaImpacto[] metricas, int totalMetricas,
            double[,] matrizBenchmark,
            List<ConfigAlgoritmo> configBase)
        {
            string path = Path.Combine(DirOutput, FileReporte);

            try
            {
                using FileStream fs = new(path, FileMode.Create, FileAccess.Write, FileShare.None);
                using StreamWriter sw = new(fs);

                sw.WriteLine("╔═════════════════════════════════════════════════════════════════╗");
                sw.WriteLine("║   REPORTE DE EFICIENCIA ALGORÍTMICA Y HUELLA DIGITAL            ║");
                sw.WriteLine("║   EcoCodeLab — Validador de Impacto Digital                     ║");
                sw.WriteLine("╚═════════════════════════════════════════════════════════════════╝");
                sw.WriteLine($"Fecha de generación: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sw.WriteLine(new string('═', 68));
                sw.WriteLine("\n[1] CONFIGURACIÓN TEÓRICA DE ALGORITMOS:");
                sw.WriteLine(new string('-', 50));
                
                foreach (var cfg in configBase) sw.WriteLine($"  {cfg}");
                
                sw.WriteLine($"\n[2] CASOS DE PRUEBA EJECUTADOS ({totalCasos} registros):");
                sw.WriteLine(new string('-', 50));
                
                for (int i = 0; i < totalCasos; i++)
                    sw.WriteLine($"  {casos[i]}");

                sw.WriteLine("\n[3] MATRIZ DE BENCHMARK (Operaciones ejecutadas):");
                sw.WriteLine(new string('-', 50));
                
                int[] tamanios = [100, 500, 1000, 2000, 5000, 10000];
                
                sw.Write("  Algoritmo   |");
                
                foreach (int t in tamanios) sw.Write($" {t,7} |");
                
                sw.WriteLine();
                sw.WriteLine(new string('-', 68));

                for (int i = 0; i < matrizBenchmark.GetLength(0); i++)
                {
                    sw.Write($"  Alg_{i + 1,-8}|");
                    for (int j = 0; j < matrizBenchmark.GetLength(1); j++)
                        sw.Write($" {matrizBenchmark[i, j],7:N0} |");
                    sw.WriteLine();
                }
                sw.WriteLine("\n[4] IMPACTO AMBIENTAL ACUMULADO:");
                sw.WriteLine(new string('-', 50));
                
                double totalCO2 = 0;
                for (int i = 0; i < totalMetricas; i++)
                    totalCO2 += metricas[i].HuellaDigitalGramosCO2;

                sw.WriteLine($"Total de evaluaciones realizadas: {totalMetricas}");
                sw.WriteLine($"Huella de Carbono Acumulada:      {totalCO2:F6} gCO2");
                sw.WriteLine($"Equivalente en árboles/año:       ~{totalCO2 / 22000:F8} (1 árbol ≈ 22kg CO2/año)");
                sw.WriteLine("\n[5] REFLEXIÓN TRANSVERSAL — GREEN COMPUTING:");
                sw.WriteLine(new string('-', 50));
                sw.WriteLine("La optimización algorítmica no solo reduce el tiempo de respuesta,");
                sw.WriteLine("sino que disminuye la carga en los centros de datos, ahorrando energía");
                sw.WriteLine("y agua utilizada en sistemas de refrigeración.");
                sw.WriteLine("Código eficiente = Código sostenible.");
                sw.WriteLine();
                sw.WriteLine("ODS 9:  Industria, Innovación e Infraestructura");
                sw.WriteLine("ODS 12: Producción y Consumo Responsables");
                sw.WriteLine("ODS 13: Acción por el Clima");
                sw.WriteLine();
                sw.WriteLine("  ── Fin del Reporte ──");
                sw.Flush();

                if (File.Exists(path) && new FileInfo(path).Length > 0) { return true; }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"El archivo se creó pero está vacío en: {path}");
                    Console.ResetColor();
                    return false;
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No se pudo generar el reporte. Permisos insuficientes en: {path}");
                Console.ResetColor();
                return false;
            }
            catch (IOException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error de E/S al generar reporte: {ex.Message}");
                Console.ResetColor();
                return false;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error inesperado al generar reporte: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }
    }
}
