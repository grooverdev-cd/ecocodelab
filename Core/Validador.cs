namespace EcoCodeLab.Core
{
    public static class Validador
    {
        /// <summary>
        /// Solicita al usuario un entero dentro de un rango [min, max] con reintentos ilimitados.
        /// </summary>
        /// <param name="mensaje">Texto a mostrar al usuario.</param>
        /// <param name="min">Valor mínimo aceptado (inclusive).</param>
        /// <param name="max">Valor máximo aceptado (inclusive).</param>
        /// <returns>Entero validado dentro del rango.</returns>
        public static int LeerEnteroEnRango(string mensaje, int min, int max)
        {
            int valor;
            do
            {
                Console.Write(mensaje);
                string? entrada = Console.ReadLine();

                if (!int.TryParse(entrada, out valor))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Entrada no válida. Debe ser un número entero.");
                    Console.ResetColor();
                    continue;
                }

                if (valor < min || valor > max)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"El valor debe estar entre {min} y {max}.");
                    Console.ResetColor();
                }
            } while (valor < min || valor > max);

            return valor;
        }

        /// <summary>
        /// Solicita al usuario un entero positivo (mayor o igual a 1).
        /// </summary>
        public static int LeerEnteroPositivo(string mensaje)
        {
            return LeerEnteroEnRango(mensaje, 1, int.MaxValue);
        }

        /// <summary>
        /// Solicita al usuario una opción de menú válida dentro de un conjunto de opciones.
        /// </summary>
        /// <param name="opcionesValidas">Array de cadenas que representan las opciones válidas.</param>
        /// <returns>La opción seleccionada por el usuario.</returns>
        public static string LeerOpcionMenu(string[] opcionesValidas)
        {
            string? opcion;
            do
            {
                Console.Write("\nSeleccione una opción: ");
                opcion = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(opcion) || !opcionesValidas.Contains(opcion))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Opción inválida. Valores permitidos: {string.Join(", ", opcionesValidas)}");
                    Console.ResetColor();
                }
            } while (string.IsNullOrEmpty(opcion) || !opcionesValidas.Contains(opcion));

            return opcion;
        }

        /// <summary>
        /// Valida que un arreglo no sea nulo ni vacío.
        /// </summary>
        public static bool EsArregloValido<T>(T[]? arreglo)
        {
            return arreglo is not null && arreglo.Length > 0;
        }

        /// <summary>
        /// Valida que los índices de una matriz bidimensional estén dentro de los límites.
        /// </summary>
        public static bool IndicesMatrizValidos(double[,] matriz, int fila, int columna)
        {
            if (matriz is null) return false;
            return fila >= 0 && fila < matriz.GetLength(0) &&
                   columna >= 0 && columna < matriz.GetLength(1);
        }

        /// <summary>
        /// Valida que un nombre de algoritmo no esté vacío ni supere una longitud máxima.
        /// </summary>
        public static bool EsNombreAlgoritmoValido(string? nombre, int maxLength = 50)
        {
            return !string.IsNullOrWhiteSpace(nombre) && nombre.Trim().Length <= maxLength;
        }
    }
}
