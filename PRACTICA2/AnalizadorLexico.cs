namespace PRACTICA2
{
    // Definir los estados del autómata
    enum Estado
    {
        q0, q1, q2, q3, q4, q5, q6, q7, q8, q9,
        q10, q11, q12, q13, q14, q15, Error
    }

    static class AnalizadorLexico
    {
        private static readonly string[] _palabrasReservadas =
        {
            "auto", "break", "case", "char", "const", "continue", "default", "do", "double", "else", "enum", "extern",
            "float", "for", "goto", "if", "inline", "int", "long", "register", "restrict", "return", "short", "signed",
            "sizeof", "static", "struct", "switch", "typedef", "union", "unsigned", "void", "volatile", "while", "_Bool",
            "_Complex", "_Imaginary", "_Atomic", "_Generic", "_Noreturn", "_Static_assert", "_Thread_local"
        };

        public static bool EsPalabraReservada(string cadena)
        {
            return _palabrasReservadas.Contains(cadena.ToLower());
        }

        public static void ClasificarCadena(string cadena)
        {
            Estado estado = Estado.q0;
            int posicion = 0;
            while (posicion < cadena.Length)
            {
                char c = cadena[posicion];
                switch (estado)
                {
                    case Estado.q0:
                        if (c == '+' || c == '-') estado = Estado.q1;
                        else if (char.IsDigit(c)) estado = Estado.q2;
                        else if (c == '*' || c == '/' || c == '%') estado = Estado.q12;
                        else if (c == '>' || c == '<') estado = Estado.q9;
                        else if (c == '=') estado = Estado.q11;
                        else if (char.IsLetter(c)) estado = Estado.q8;
                        else if (c == '&') estado = Estado.q13;
                        else if (c == '|') estado = Estado.q15;
                        else if (c == '!') estado = Estado.q14;
                        else estado = Estado.Error;
                        break;

                    case Estado.q1:
                        if (char.IsDigit(c)) estado = Estado.q2;
                        else estado = Estado.Error;
                        break;

                    case Estado.q2:
                        if (char.IsDigit(c)) estado = Estado.q2;
                        else if (c == '.') estado = Estado.q3;
                        else estado = Estado.Error;
                        break;

                    case Estado.q3:
                        if (char.IsDigit(c)) estado = Estado.q4;
                        else estado = Estado.Error;
                        break;

                    case Estado.q4:
                        if (char.IsDigit(c)) estado = Estado.q4;
                        else if (c == 'E' || c == 'e') estado = Estado.q5;
                        else estado = Estado.Error;
                        break;

                    case Estado.q5:
                        if (c == '+' || c == '-') estado = Estado.q6;
                        else estado = Estado.Error;
                        break;

                    case Estado.q6:
                        if (char.IsDigit(c)) estado = Estado.q7;
                        else estado = Estado.Error;
                        break;

                    case Estado.q7:
                        if (char.IsDigit(c)) estado = Estado.q7;
                        else estado = Estado.Error;
                        break;

                    case Estado.q8:
                        if (char.IsLetterOrDigit(c)) estado = Estado.q8;
                        else estado = Estado.Error;
                        break;

                    case Estado.q9:
                        if (c == '=') estado = Estado.q10;
                        else estado = Estado.Error;
                        break;

                    case Estado.q10:
                        estado = Estado.Error;
                        break;

                    case Estado.q11:
                        if (c == '=') estado = Estado.q10;
                        else estado = Estado.Error;
                        break;

                    case Estado.q12:
                        if (c == '+' || c == '-') estado = Estado.q13;
                        else if (char.IsDigit(c)) estado = Estado.q14;
                        else estado = Estado.Error;
                        break;

                    case Estado.q13:
                        if (c == '&') estado = Estado.q14;
                        else estado = Estado.Error;
                        break;

                    case Estado.q14:
                        if (c == '=') estado = Estado.q10;
                        else estado = Estado.Error;
                        break;

                    case Estado.q15:
                        if (c == '|') estado = Estado.q14;
                        else estado = Estado.Error;
                        break;
           
                    default:
                        estado = Estado.Error;
                        break;
                }
                posicion++;
            }

            if (estado == Estado.q8)
            {
                TablaSimbolos.AgregarTs(cadena, EsPalabraReservada(cadena) ? "PR" : "ID");                      //Palabra reservada o Identificador
                //TablaSimbolos.AgregarTs(cadena, "ID");
            }
            else if (estado == Estado.q2) TablaSimbolos.AgregarTs(cadena, "NE");                                // Numero entero
            else if (estado == Estado.q4) TablaSimbolos.AgregarTs(cadena, "ND");                                // Numero Decimal
            else if (estado == Estado.q7) TablaSimbolos.AgregarTs(cadena, "NX");                                // Numero Exponencial
            else if ((estado == Estado.q12) || (estado == Estado.q1)) TablaSimbolos.AgregarTs(cadena, "OA");    // Operador Aritmetico
            else if ((estado == Estado.q10) || (estado == Estado.q9)) TablaSimbolos.AgregarTs(cadena, "OR");    // Operador Relacional
            else if (estado == Estado.q14) TablaSimbolos.AgregarTs(cadena, "OL");                               // Operador Logico
            else if (cadena == "(") TablaSimbolos.AgregarTs(cadena, "PA");                                      // Parentesis Abierto
            else if (cadena == ")") TablaSimbolos.AgregarTs(cadena, "PC");                                      // Parentesis Cerrado
            else TablaSimbolos.AgregarTs(cadena, "ERROR");
        }
    }
}