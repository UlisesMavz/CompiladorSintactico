namespace PRACTICA2;

class Token
{
    public string Lexema { get; set; } = string.Empty;  // Valor textual del token
    public string Tipo { get; set; } = string.Empty;    // Categoría del token (NE, ND, OA, etc.)
    public int Numero { get; set; }                     // Número de identificación
    public Token? Siguiente { get; set; }               // Referencia al siguiente token en lista enlazada
}

static class TablaSimbolos
{
    private static Token? _inicio;                      // Primer token en la tabla
    private static Token? _fin;                         // Último token en la tabla
    private static int _contador = 1;                   // Contador para numeración de tokens

    // Agrega un nuevo token a la tabla de símbolos
    public static void AgregarTs(string lexema, string tipo)
    {
        Token aux = new Token { Lexema = lexema, Tipo = tipo, Numero = _contador++, Siguiente = null };
            
        if (_inicio == null) // Si la tabla está vacía
        {
            _inicio = _fin = aux;
        }
        else // Agrega al final de la lista
        {
            if (_fin != null)
            {
                _fin.Siguiente = aux;
                _fin = aux;
            }
        }
    }

    public static void ImprimirTs()
    {
        Console.WriteLine("\nTabla de Símbolos.");
        Console.WriteLine("------------------------------------------------------");
        Console.WriteLine(" No. | Lexema               | Tipo");
        Console.WriteLine("------------------------------------------------------");

        Token? aux = _inicio;
            
        while (aux != null) // Recorre todos los tokens
        {
            Console.WriteLine($" {aux.Numero,-3} | {aux.Lexema,-20} | {aux.Tipo,-20}");
            aux = aux.Siguiente;
        }
        Console.WriteLine("------------------------------------------------------");
    }

    // Obtiene solo los tokens relevantes para el análisis sintáctico
    public static List<Token> ObtenerTokensExpresion()
    {
        List<Token> tokens = new List<Token>();
        Token? actual = _inicio;

        while (actual != null)
        {
            // Filtra solo los tipos de tokens necesarios para expresiones
            if (actual.Tipo == "NE" || actual.Tipo == "ND" || actual.Tipo == "NX"    ||
                actual.Tipo == "OA" || actual.Tipo == "ID" || actual.Tipo == "ERROR" ||
                actual.Tipo == "PA" || actual.Tipo == "PC" )
            {
                tokens.Add(actual);
            }
            actual = actual.Siguiente;
        }

        return tokens;
    }

    // Reinicia la tabla de símbolos para nueva expresión
    public static void Resetear()
    {
        _inicio = _fin = null;
        _contador = 1;
    }
}

static class ProcesadorExpresiones
{
    public static void ProcesarOperacionAritmetica(string expresion)
    {
        Console.WriteLine("\n" + expresion); // Mostrar la expresión original ingresada

        TablaSimbolos.Resetear(); // Limpiar tabla para nueva expresión

        try
        {
            int i = 0;
            while (i < expresion.Length)
            {
                // Saltar espacios en blanco
                if (char.IsWhiteSpace(expresion[i]))
                {
                    i++;
                    continue;
                }

                // Manejo de paréntesis
                if (expresion[i] == '(' || expresion[i] == ')')
                {
                    string token = expresion.Substring(i, 1);
                    AnalizadorLexico.ClasificarCadena(token);
                    i++;
                    continue;
                }

                // Manejo de signos +, -
                if ((expresion[i] == '+' || expresion[i] == '-') && 
                    (i == 0 || (!char.IsDigit(expresion[i - 1]) && expresion[i - 1] != 'E' && expresion[i - 1] != 'e' && !char.IsLetter(expresion[i - 1]) && expresion[i - 1] != ')')))
                {
                    int start = i;
                    i++;
                    // Capturar todo el número con signo
                    while (i < expresion.Length && (char.IsDigit(expresion[i]) || expresion[i] == '.' ||
                                                    expresion[i] == 'E' || expresion[i] == 'e' ||
                                                    (expresion[i] == '+' || expresion[i] == '-')))
                    {
                        i++;
                    }
                    string token = expresion.Substring(start, i - start);
                    AnalizadorLexico.ClasificarCadena(token);
                }
                // Operadores aritméticos
                else if (expresion[i] == '*' || expresion[i] == '/' || expresion[i] == '%' || expresion[i] == '+' || expresion[i] == '-')
                {
                    string token = expresion.Substring(i, 1);
                    AnalizadorLexico.ClasificarCadena(token);
                    i++;
                }
                // Números (enteros, decimales, exponenciales)
                else if (char.IsDigit(expresion[i]) || expresion[i] == '.')
                {
                    int start = i;
                    bool contieneLetra = false;
                    int puntos = 0;
                    bool notacionCientificaValida = true;

                    while (i < expresion.Length && (char.IsDigit(expresion[i]) || expresion[i] == '.' ||
                                                    expresion[i] == 'E' || expresion[i] == 'e' ||
                                                    (expresion[i] == '+' || expresion[i] == '-') || 
                                                    char.IsLetter(expresion[i])))
                    {
                        if (char.IsLetter(expresion[i])) 
                            contieneLetra = true;
                            
                        if (expresion[i] == '.') puntos++;
                            
                        // Validar numeros exponenciales NX
                        if ((expresion[i] == 'E' || expresion[i] == 'e') && 
                            (i + 1 >= expresion.Length || 
                             (!char.IsDigit(expresion[i+1]) && 
                              expresion[i+1] != '+' && 
                              expresion[i+1] != '-')))
                        {
                            notacionCientificaValida = false;
                        }

                        i++;
                    }

                    string token = expresion.Substring(start, i - start);

                    // Condiciones de error:
                    bool esError = contieneLetra || 
                                   puntos > 1 || 
                                   !notacionCientificaValida ||
                                   (token.StartsWith(".") && token.Length > 1 && !char.IsDigit(token[1])) ||
                                   (token.EndsWith("."));

                    if (esError)
                    {
                        AnalizadorLexico.ClasificarCadena(token);
                        if (TablaSimbolos.ObtenerTokensExpresion().Last().Tipo != "ERROR")
                        {
                            throw new Exception($"Número no válido: '{token}'\nCadena NO aceptada por la gramatica");
                        }
                    }
                    else
                    {
                        AnalizadorLexico.ClasificarCadena(token);
                    }
                }
                // Identificadores
                else if (char.IsLetter(expresion[i]))
                {
                    int start = i;
                    bool tieneNotacionCientifica = false;
                    bool tienePunto = false;
                        
                    while (i < expresion.Length && 
                           (char.IsLetterOrDigit(expresion[i]) || 
                            expresion[i] == '.' || 
                            expresion[i] == 'E' || 
                            expresion[i] == 'e' ||
                            expresion[i] == '+' || 
                            expresion[i] == '-'))
                    {
                        if (expresion[i] == '.') tienePunto = true;
                            
                        // Detectar notación científica
                        if ((expresion[i] == 'E' || expresion[i] == 'e') && 
                            i + 1 < expresion.Length && 
                            (expresion[i+1] == '+' || expresion[i+1] == '-' || char.IsDigit(expresion[i+1])))
                        {
                            tieneNotacionCientifica = true;
                        }
                        i++;
                    }

                    string token = expresion.Substring(start, i - start);
                        
                    // Marcar como error si tiene punto o notación científica
                    if (tienePunto || tieneNotacionCientifica || AnalizadorLexico.EsPalabraReservada(token))
                    {
                        AnalizadorLexico.ClasificarCadena(token);
                            
                        var ultimoToken = TablaSimbolos.ObtenerTokensExpresion().LastOrDefault();
                        if (ultimoToken == null || ultimoToken.Tipo != "ERROR")
                        {
                            throw new Exception($"Token no válido: '{token}'\nCadena NO aceptada por la gramatica");
                        }
                    }
                    else
                    {
                        AnalizadorLexico.ClasificarCadena(token);
                    }
                }
                else
                {
                    throw new Exception($"Carácter no válido en la expresión: '{expresion[i]}'");
                }
            }

            TablaSimbolos.ImprimirTs(); // Mostrar tabla de símbolos

            List<Token> tokensSintacticos = TablaSimbolos.ObtenerTokensExpresion();

            // Verificar si hay tokens de error
            if (TablaSimbolos.ObtenerTokensExpresion().Any(t => t.Tipo == "ERROR"))
            {
                Console.WriteLine("\nToken ERROR\nCadena NO aceptada por la gramatica");
                return;
            }
            // Validar que haya tokens para analizar
            if (tokensSintacticos.Count == 0)
            {
                Console.WriteLine("\nNo se encontraron tokens válidos para una expresión aritmética.");
                return;
            }
                
            // Mostrar representación simplificada e iniciar análisis sintáctico
            Console.WriteLine("\nIniciando análisis sintáctico...");
            Console.WriteLine("\n" + GenerarRepresentacion(tokensSintacticos));
                    
            AnalizadorSintactico parser = new AnalizadorSintactico(tokensSintacticos);
            NodoAst arbol = parser.Analizar();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message}");
        }
    }

    private static string GenerarRepresentacion(List<Token> tokens)
    {
        string resultado = "";
        foreach (var token in tokens)
        {
            switch (token.Tipo)
            {
                case "NE":
                case "ND":
                case "NX":
                    resultado += " n ";
                    break;
                case "ID":
                    resultado += " id ";
                    break;
                case "OA":
                    resultado += token.Lexema + " ";
                    break;
                case "PA":
                    resultado += token.Lexema + " ";
                    break;
                case "PC":
                    resultado += token.Lexema + " ";
                    break;
            }
        }
        return resultado.Trim();
    }
}