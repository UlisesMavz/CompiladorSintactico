namespace PRACTICA2
{
    static class Menu
    {
        public static void Iniciar() 
        {
            MostrarEncabezado();        
            SolicitarYProcesarArchivo();
        }

        private static void MostrarEncabezado()
        {
            const string encabezado = """
                                        ANALIZADOR DE EXPRESIONES ARITMÉTICAS
                                      =======================================
                                      Instrucciones:
                                      1. Ingrese la ruta/nombre del archivo con expresiones
                                      2. El archivo debe contener una expresión por línea
                                      3. Operadores permitidos: + - * / %
                                      4. Ejemplos de formato:
                                         -6 * 4 + 2 / -1.372E+11
                                         -6 * (4 - ((( 1.2 + 5.5 ) - 1) * 10 ) / aux1)
                                      =======================================
                                      """;
            Console.WriteLine(encabezado);
        }
        
        private static void SolicitarYProcesarArchivo()
        {
            while (true)
            {
                Console.Write("\nIngrese la ruta del archivo (o 'salir'): ");
                string? input = Console.ReadLine();

                if (input == null || string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Por favor ingrese un nombre de archivo válido.");
                    continue;
                }

                if (input.ToLower() == "salir")
                {
                    break;
                }

                try
                {
                    if (!File.Exists(input))
                    {
                        Console.WriteLine($"Error: No se encontró el archivo '{input}'");
                        continue;
                    }

                    string[] lineas = File.ReadAllLines(input);
                    Console.WriteLine($"\nProcesando {lineas.Length} expresiones desde el archivo...\n");

                    foreach (string linea in lineas)
                    {
                        if (string.IsNullOrWhiteSpace(linea))
                        {
                            continue; // Saltar líneas vacías
                        }

                        Console.WriteLine($"\nExpresión: {linea}");
                        
                        try
                        {
                            ProcesadorExpresiones.ProcesarOperacionAritmetica(linea);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al procesar: {ex.Message}");
                        }
                    }

                    Console.WriteLine("\nProcesamiento de archivo terminado.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            Console.WriteLine("\nPrograma terminado.");
        }
    }
}