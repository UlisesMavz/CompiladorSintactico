namespace PRACTICA2
{
    public static class ExtensionCadena
    {
        // Reemplaza la primera ocurrencia de un caracter en una cadena
        public static string RemplazarCaracter(this string cadena, string busqueda, string remplazo)
        {
            int pos = cadena.IndexOf(busqueda, StringComparison.Ordinal);
            if (pos < 0) return cadena; // Si no encuentra coincidencia, retorna original
            return cadena.Substring(0, pos) + remplazo + cadena.Substring(pos + busqueda.Length);
        }
    }

    // Analizador sintáctico que implementa un parser descendente recursivo
    class AnalizadorSintactico
    { 
        private readonly List<Token> _tokens;   // Lista de tokens a analizar
        private int _posicionActual;            // Índice del token actual 
        private Token _tokenActual;             // Token siendo procesado
        private string _derivacionActual;       // Producción actual
        private int _contadorDerivaciones = 1;  // Contador para numerar derivaciones

        // Constructor que inicializa el analizador con la lista de tokens
        public AnalizadorSintactico(List<Token> tokensList)
        {
            _tokens = tokensList;
            _posicionActual = 0;                // Comienza en primer token
            _derivacionActual = "S";            // Símbolo inicial de la gramática
            _tokenActual = new Token();         // Token vacío inicial
            Avanzar();                          // Obtiene primer token real
        }

        // Avanza al siguiente token en la lista
        private void Avanzar()
        {
            if (_posicionActual < _tokens.Count)                        // Si hay más tokens
                _tokenActual = _tokens[_posicionActual++];              // Toma token actual y avanza índice
            else                                                        // Toma token actual y avanza índice
                _tokenActual = new Token { Tipo = "ES", Lexema = "" };  // ES : Error Sintáctico 
        }

        // Verifica si el token actual coincide con el tipo esperado
        private void Coincide(string tipo)
        {
            if (_tokenActual.Tipo != tipo) // Si no coincide
                throw new Exception($"Error sintáctico: Se esperaba {tipo}, se encontró {_tokenActual.Tipo}");
            Avanzar(); // Avanza al siguiente token si coincide
        }

        // Registra y muestra la derivación actual en el proceso de análisis
        private void RegistrarDerivacion(string produccion)
        {
            Console.WriteLine($"{_contadorDerivaciones}.- " + _derivacionActual + " =>");
            _contadorDerivaciones++;
            _derivacionActual = produccion;
        }

        // Método principal que inicia el análisis sintáctico
        public NodoAst Analizar()
        {
            Console.WriteLine("\nDerivaciones completas:");

            NodoAst? arbol = S(); // Construye árbol desde símbolo inicial S
            
            // Validaciones finales
            if (arbol == null)
                throw new Exception("Error sintáctico: El árbol de análisis es nulo.");

            if (_tokenActual.Tipo != "ES")
                throw new Exception($"\nCadena NO aceptada por la gramática \nError sintáctico: Token inesperado '{_tokenActual.Lexema}'");
            
            // Muestra resultados
            Console.WriteLine("\n"+ _derivacionActual);
            Console.WriteLine("\nCadena aceptada por la gramática\n");
            return arbol; // Retorna árbol construido
        }

        // Regla S: Maneja expresiones aritméticas con paréntesis y operadores
        // S → (S)OS | (S)QS | (S) | NQS | NOS | N
        private NodoAst? S()
        {
            NodoAst? nodo = null;
            
            // Caso 1: Expresión entre paréntesis
            if (_tokenActual.Tipo == "PA")
            {
                // Buscar el operador después del cierre del paréntesis
                // Análisis anticipado para determinar la producción correcta
                int balance = 1;
                int i = _posicionActual;
                while (i < _tokens.Count && balance > 0)
                {
                    if (_tokens[i].Tipo == "PA" )balance++;
                    else if (_tokens[i].Tipo == "PC") balance--;
                    i++;
                }

                // Determina qué producción aplicar según el token después del ')'
                // i apunta al token justo después del ')'
                Token? siguiente = (i < _tokens.Count) ? _tokens[i] : null;
                // Derivación: S → (S)OS | (S)QS | (S)
                if (siguiente != null && (siguiente.Lexema == "*" || siguiente.Lexema == "/" || siguiente.Lexema == "%"))
                {
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "(S)OS"));
                }else if (siguiente != null && (siguiente.Lexema == "+" || siguiente.Lexema == "-"))
                {
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "(S)QS"));
                }else
                {
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "(S)"));
                }
                
                // Procesa la expresión entre paréntesis
                Coincide("PA"); // Consume '('
                nodo = S();         // Contenido interno dentro del parentesis
                Coincide("PC"); // Consume ')'

                // Maneja operadores después del paréntesis
                if (_tokenActual.Tipo == "OA")
                {
                    string operador = _tokenActual.Lexema;
                    Coincide("OA"); // Consume el operador

                    string simboloGramatical = (operador == "+" || operador == "-") ? "Q" : "O";
                    
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter(simboloGramatical, " " + operador + " "));
                    
                    // Construye nodo operador con subárbol izquierdo y derecho
                    NodoAst? nodoDerecho = S();
                    nodo = new NodoAst(operador, "OA") { Izquierdo = nodo, Derecho = nodoDerecho };
                }
            }
            // Caso 2: Derivación S → NQS | NOS | N
            else if (_tokenActual.Tipo == "NE" || _tokenActual.Tipo == "ND" || _tokenActual.Tipo == "NX" || _tokenActual.Tipo == "ID")
            {
                string tipoToken = _tokenActual.Tipo;
                nodo = N(); // Procesa n | id

                string reemplazoN = (tipoToken == "ID") ? " id " : " n ";
                
                // Determina producción según operador siguiente
                if (_tokenActual.Tipo == "OA")
                {
                    string operador = _tokenActual.Lexema;

                    if (operador == "+" || operador == "-")
                        RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "NQS"));
                    else
                        RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "NOS"));
                }
                else
                {
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter("S", "N"));
                }

                RegistrarDerivacion(_derivacionActual.RemplazarCaracter("N", reemplazoN));

                // Maneja operadores después del número/identificador
                if (_tokenActual.Tipo == "OA")
                {
                    string operador = _tokenActual.Lexema;
                    Coincide("OA"); // Consume operador

                    string simboloGramatical = (operador == "+" || operador == "-") ? "Q" : "O";
                    RegistrarDerivacion(_derivacionActual.RemplazarCaracter(simboloGramatical, " " + operador + " "));

                    NodoAst? nodoDerecho = S();
                    nodo = new NodoAst(operador, "OA") { Izquierdo = nodo, Derecho = nodoDerecho };
                }
            }
            else if (_tokenActual.Tipo != "ES")
            {
                throw new Exception($"Error sintáctico: Token inesperado '{_tokenActual.Lexema}'");
            }

            return nodo;
        }
        
        // Regla N: Maneja números e identificadores
        private NodoAst N()
        {
            if (_tokenActual.Tipo == "NE" || _tokenActual.Tipo == "ND" || _tokenActual.Tipo == "NX")
            {
                NodoAst nodo = new NodoAst(_tokenActual.Lexema, _tokenActual.Tipo);
                Avanzar();
                return nodo;
            }
            else if (_tokenActual.Tipo == "ID")
            {
                NodoAst nodo = new NodoAst(_tokenActual.Lexema, _tokenActual.Tipo);
                Avanzar();
                return nodo;
            }
            throw new Exception($"Error sintáctico: Se esperaba número o identificador, se encontró {_tokenActual.Tipo}");
        }
    }
}