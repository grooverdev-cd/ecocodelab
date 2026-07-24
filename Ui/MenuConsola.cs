using EcoCodeLab.Core;
using EcoCodeLab.Data;
using EcoCodeLab.Models;
using System.Diagnostics;

namespace EcoCodeLab.Ui
{
    public static class MenuConsola
    {
        private static CasoPrueba[] _casos = new CasoPrueba[10];
        private static MetricaImpacto[] _metricas = new MetricaImpacto[10];
        private static double[,] _matrizBenchmark = new double[5, 6];
        private static long[] _operacionesAcumuladas = new long[7];

        private static int _idxCasos = 0;
        private static int _idxMetricas = 0;
        private static List<ConfigAlgoritmo> _configBase = [];

        private static readonly string[] OpcionesMenu = ["1", "2", "3", "4", "5", "6", "0"];

        public static void Iniciar(List<ConfigAlgoritmo> configBase)
        {
            _configBase = configBase;
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                MostrarEncabezado();
                MostrarMenu();

                string opcion = Validador.LeerOpcionMenu(OpcionesMenu);

                switch (opcion)
                {
                    case "1": BenchmarkOrdenamiento(); break;
                    case "2": BenchmarkBusqueda(); break;
                    case "3": BenchmarkMatrices(); break;
                    case "4": MostrarHistorial(); break;
                    case "5": GenerarReporte(); break;
                    case "6": MostrarConfiguracionTeorica(); break;
                    case "0":
                        if (_idxCasos > 0)
                        {
                            Console.WriteLine("\nGuardando estado y generando reporte final...");
                            GenerarReporte();
                        }
                        salir = true;
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey(true);
                }
            }
        }
        private static void BenchmarkOrdenamiento()
        {
            Console.WriteLine("\nBENCHMARK DE ORDENAMIENTO");
            Console.WriteLine("Ordenación Burbuja O(n²) vs Ordenación Rápida O(n log n)");

            int tamSugerido = ObtenerTamanoSugerido("BubbleSort");
            int n = Validador.LeerEnteroEnRango(
                $"  Tamaño del arreglo (N) [sugerido: {tamSugerido}]: ", 100, 10_000);

            int[] data = GenerarDatosAleatorios(n);

            Console.WriteLine("\nEjecutando Ordenación Burbuja O(n²)...");
            var sw = Stopwatch.StartNew();
            var (_, opsBubble) = AlgoritmoBenchmark.BubbleSort(data);
            sw.Stop();
            RegistrarCaso("BubbleSort", n, opsBubble, sw.Elapsed.TotalMilliseconds, false);

            // Quick Sort
            Console.WriteLine("\nEjecutando Ordenación Rápida O(n log n)...");
            sw.Restart();
            var (_, opsQuick) = AlgoritmoBenchmark.QuickSort(data);
            sw.Stop();
            RegistrarCaso("QuickSort", n, opsQuick, sw.Elapsed.TotalMilliseconds, true);

            ActualizarMatrizBenchmark(0, n, opsBubble);
            ActualizarMatrizBenchmark(1, n, opsQuick);
        }

        private static void BenchmarkBusqueda()
        {
            Console.WriteLine("\nBENCHMARK DE BÚSQUEDA");
            Console.WriteLine("Búsqueda Lineal O(n) vs Búsqueda Binaria O(log n)");

            int tamSugerido = ObtenerTamanoSugerido("BusquedaLineal");
            int n = Validador.LeerEnteroEnRango(
                $"  Tamaño del arreglo (N) [sugerido: {tamSugerido}]: ", 100, 100_000);

            int[] data = GenerarDatosAleatorios(n);
            Array.Sort(data); // Necesario para Búsqueda Binaria
            int target = data[Random.Shared.Next(n)];

            Console.WriteLine("\nEjecutando Búsqueda Lineal O(n)...");
            var sw = Stopwatch.StartNew();
            var (_, opsLin) = AlgoritmoBenchmark.BusquedaLineal(data, target);
            sw.Stop();
            RegistrarCaso("BusqLineal", n, opsLin, sw.Elapsed.TotalMilliseconds, false);

            Console.WriteLine("\nEjecutando Búsqueda Binaria O(log n)...");
            sw.Restart();
            var (_, opsBin) = AlgoritmoBenchmark.BusquedaBinaria(data, target);
            sw.Stop();
            RegistrarCaso("BusqBinaria", n, opsBin, sw.Elapsed.TotalMilliseconds, true);

            ActualizarMatrizBenchmark(2, n, opsLin);
            ActualizarMatrizBenchmark(3, n, opsBin);
        }

        private static void BenchmarkMatrices()
        {
            Console.WriteLine("\nBENCHMARK DE MATRICES");
            Console.WriteLine("Multiplicación Clásica O(n³)");

            int tamSugerido = ObtenerTamanoSugerido("MultMatrices");
            int n = Validador.LeerEnteroEnRango(
                $"  Dimensión de matrices (NxN) [sugerido: {tamSugerido}]: ", 10, 500);

            double[,] A = GenerarMatrizAleatoria(n);
            double[,] B = GenerarMatrizAleatoria(n);

            Console.WriteLine($"\n  ⏳ Multiplicando matrices {n}×{n}...");
            var sw = Stopwatch.StartNew();
            var (_, ops) = AlgoritmoBenchmark.MultiplicarMatrices(A, B);
            sw.Stop();
            RegistrarCaso("MultMatrices", n, ops, sw.Elapsed.TotalMilliseconds, false);

            ActualizarMatrizBenchmark(4, n, ops);
        }
        private static void RegistrarCaso(string nombre, int tamano, long ops, double tiempo, bool esOptimo)
        {
            if (_idxCasos >= _casos.Length) Array.Resize(ref _casos, _casos.Length * 2);
            if (_idxMetricas >= _metricas.Length) Array.Resize(ref _metricas, _metricas.Length * 2);

            var caso = new CasoPrueba(_idxCasos + 1, nombre, tamano, ops, tiempo, esOptimo);
            _casos[_idxCasos++] = caso;

            // Persistencia incremental
            GestorArchivo.GuardarHistorial(caso);

            // Cálculo de huella digital
            double huella = CalculadoraHuella.CalcularGramosCO2(tiempo);
            string nivel = CalculadoraHuella.ClasificarEficiencia(huella, ops);
            _metricas[_idxMetricas++] = new MetricaImpacto(_idxMetricas, huella, nivel);

            // Registro de operaciones acumuladas por día de la semana
            int diaSemana = (int)DateTime.Now.DayOfWeek;
            if (diaSemana >= 0 && diaSemana < _operacionesAcumuladas.Length)
                _operacionesAcumuladas[diaSemana] += ops;

            // Salida en consola
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n {caso}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Huella Digital: {huella:F6} gCO2 | Nivel: {nivel}");
            Console.ResetColor();

            // Alertas automáticas
            string? alerta = CalculadoraHuella.GenerarAlerta(nombre, huella, ops, tamano);
            if (alerta is not null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n  {alerta}");
                Console.ResetColor();
            }
        }
        private static void MostrarHistorial()
        {
            Console.WriteLine("\nHISTORIAL DE MÉTRICAS DE IMPACTO");

            if (_idxMetricas == 0)
            {
                Console.WriteLine(" No hay métricas registradas. Ejecute un benchmark primero.");
                return;
            }

            Console.WriteLine($"  {"ID",-4} {"Fecha",-20} {"gCO2",-14} {"Nivel"}");
            Console.WriteLine(new string('-', 60));

            for (int i = 0; i < _idxMetricas; i++)
            {
                var m = _metricas[i];
                Console.WriteLine($"  {m.Id,-4} {m.FechaEvaluacion:dd-MM-yyyy HH:mm:ss,-20} " +
                                  $"{m.HuellaDigitalGramosCO2:F6,-14} {m.NivelEficiencia}");
            }

            Console.WriteLine("\n  Operaciones acumuladas por día de la semana:");
            string[] dias = ["Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb"];
            for (int i = 0; i < _operacionesAcumuladas.Length; i++)
            {
                if (_operacionesAcumuladas[i] > 0)
                    Console.WriteLine($"    {dias[i]}: {_operacionesAcumuladas[i]:N0} ops");
            }
        }

        private static void MostrarConfiguracionTeorica()
        {
            Console.WriteLine("CONFIGURACIÓN TEÓRICA DE ALGORITMOS");
            Console.WriteLine("(Cargada desde output/config_algoritmo.csv)\n");

            foreach (var cfg in _configBase)
                Console.WriteLine($"  {cfg}");
        }

        private static void GenerarReporte()
        {
            Console.WriteLine("\nGenerando reporte de eficiencia...");

            bool exito = GestorArchivo.GenerarReporteTexto(
                _casos, _idxCasos,
                _metricas, _idxMetricas,
                _matrizBenchmark,
                _configBase);

            if (exito)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Reporte generado exitosamente.");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"Ubicación: {GestorArchivo.ObtenerRutaReporte()}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No se pudo generar el reporte. Revise los permisos del directorio.");
                Console.ResetColor();
            }

            // Reflexión transversal en consola (Funcionalidad 5.10)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nREFLEXIÓN GREEN COMPUTING:");
            Console.WriteLine(" Cada milisegundo de CPU optimizado reduce la huella de carbono.");
            Console.WriteLine(" ODS 9: Innovación | ODS 12: Consumo Responsable | ODS 13: Acción Climática");
            Console.ResetColor();
        }
        private static void MostrarEncabezado()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    EcoCodeLab: Validador de Eficiencia Algorítmica       ║");
            Console.WriteLine("║   .NET 10 / C# 14 | Green Computing Benchmarking         ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("[1] Benchmark de Ordenamiento (Burbuja vs Rápida)");
            Console.WriteLine("[2] Benchmark de Búsqueda (Lineal vs Binaria)");
            Console.WriteLine("[3] Benchmark de Matrices (Multiplicación O(n³))");
            Console.WriteLine("[4] Ver Historial y Métricas de Impacto");
            Console.WriteLine("[5] Generar Reporte de Eficiencia (TXT)");
            Console.WriteLine("[6] Ver Configuración Teórica de Algoritmos");
            Console.WriteLine("[0] Salir y Guardar Estado");
        }

        private static int ObtenerTamanoSugerido(string nombreAlgoritmo)
        {
            foreach (var cfg in _configBase)
            {
                if (cfg.Nombre.Equals(nombreAlgoritmo, StringComparison.OrdinalIgnoreCase))
                    return cfg.TamanoEntrada;
            }
            return 1000; // Por Defecto
        }

        private static void ActualizarMatrizBenchmark(int filaAlgoritmo, int tamanoEntrada, long ops)
        {
            int columna = tamanoEntrada switch
            {
                <= 100 => 0,
                <= 500 => 1,
                <= 1000 => 2,
                <= 2000 => 3,
                <= 5000 => 4,
                _ => 5
            };

            if (Validador.IndicesMatrizValidos(_matrizBenchmark, filaAlgoritmo, columna))
                _matrizBenchmark[filaAlgoritmo, columna] = ops;
        }

        private static int[] GenerarDatosAleatorios(int n)
        {
            int[] arr = new int[n];
            for (int i = 0; i < n; i++) arr[i] = Random.Shared.Next(1, 100_000);
            return arr;
        }

        private static double[,] GenerarMatrizAleatoria(int n)
        {
            double[,] m = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    m[i, j] = Random.Shared.NextDouble() * 10;
            return m;
        }
    }
}
