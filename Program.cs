using EcoCodeLab.Data;
using EcoCodeLab.Ui;

Console.WriteLine("Inicializando EcoCodeLab...");
Console.WriteLine(new string('─', 60));

GestorArchivo.AsegurarDirectorio();

try
{
    var configBase = GestorArchivo.CargarConfiguracionAlgoritmos();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Configuración cargada: {configBase.Count} algoritmos base detectados.");
    Console.ResetColor();

    foreach (var cfg in configBase) Console.WriteLine($"   - {cfg}");

    Console.WriteLine(new string('─', 60));
    Console.WriteLine(" Los archivos se guardarán en la carpeta 'output' junto al ejecutable.");
    Console.WriteLine(" El reporte se genera automáticamente al salir del programa.");
    Console.WriteLine(new string('─', 60));

    MenuConsola.Iniciar(configBase);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(" Sesión finalizada.");
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($" Archivos generados en: {GestorArchivo.ObtenerRutaReporte().Replace("reporte_eficiencia.txt", "")}");
    Console.ResetColor();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n Error crítico en la aplicación: {ex.Message}");
    Console.WriteLine($"   Stack Trace: {ex.StackTrace}");
    Console.ResetColor();
}