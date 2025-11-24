using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PRACTICA2
{
    public class CodigoTresDirecciones
    {
        public class Variable
        {
            public string Tipo { get; set; } = "float";
            public double Valor { get; set; } = 0;
            public bool Inicializada { get; set; } = false;
        }

        public class FilaTabla
        {
            public string Temporal { get; set; }
            public string Operando1 { get; set; }
            public string Operando2 { get; set; }
            public string Operador { get; set; }
            public string ASM { get; set; }
        }

        private Dictionary<string, Variable> variables;
        private List<FilaTabla> tabla;
        private int tempCount;
        private Dictionary<string, double> valoresTemporales;

        public CodigoTresDirecciones(Dictionary<string, Variable> variables)
        {
            this.variables = variables;
            this.tabla = new List<FilaTabla>();
            this.tempCount = 1;
            this.valoresTemporales = new Dictionary<string, double>();
        }

        // Nodo para el árbol de sintaxis
        private class NodoAST
        {
            public string Valor;
            public NodoAST? Izq;
            public NodoAST? Der;
            public NodoAST(string valor, NodoAST? izq = null, NodoAST? der = null)
            {
                Valor = valor;
                Izq = izq;
                Der = der;
            }
        }

        // Tokeniza la expresión en números, variables, operadores y paréntesis
        private List<string> Tokenizar(string expr)
        {
            var tokens = new List<string>();
            int i = 0;
            while (i < expr.Length)
            {
                if (char.IsWhiteSpace(expr[i])) { i++; continue; }
                if (char.IsLetter(expr[i]))
                {
                    int start = i;
                    while (i < expr.Length && (char.IsLetterOrDigit(expr[i]) || expr[i] == '_')) i++;
                    tokens.Add(expr.Substring(start, i - start));
                }
                else if (char.IsDigit(expr[i]))
                {
                    int start = i;
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.')) i++;
                    tokens.Add(expr.Substring(start, i - start));
                }
                else if ("+-*/%()".Contains(expr[i]))
                {
                    tokens.Add(expr[i].ToString());
                    i++;
                }
                else { i++; }
            }
            return tokens;
        }

        // Parser recursivo descendente para la precedencia: Exp = Term (+/- Term)*
        private NodoAST ParseExpresion(List<string> tokens, ref int pos)
        {
            NodoAST nodo = ParseTermino(tokens, ref pos);
            while (pos < tokens.Count && (tokens[pos] == "+" || tokens[pos] == "-"))
            {
                string op = tokens[pos++];
                NodoAST der = ParseTermino(tokens, ref pos);
                nodo = new NodoAST(op, nodo, der);
            }
            return nodo;
        }
        // Term = Factor (*, /, % Factor)*
        private NodoAST ParseTermino(List<string> tokens, ref int pos)
        {
            NodoAST nodo = ParseFactor(tokens, ref pos);
            while (pos < tokens.Count && (tokens[pos] == "*" || tokens[pos] == "/" || tokens[pos] == "%"))
            {
                string op = tokens[pos++];
                NodoAST der = ParseFactor(tokens, ref pos);
                nodo = new NodoAST(op, nodo, der);
            }
            return nodo;
        }
        // Factor = (Exp) | número | variable
        private NodoAST ParseFactor(List<string> tokens, ref int pos)
        {
            if (tokens[pos] == "(")
            {
                pos++; // Salta '('
                NodoAST nodo = ParseExpresion(tokens, ref pos);
                if (pos < tokens.Count && tokens[pos] == ")") pos++; // Salta ')'
                return nodo;
            }
            else
            {
                string val = tokens[pos++];
                return new NodoAST(val);
            }
        }

        // Genera el código de tres direcciones recorriendo el árbol en postorden
        private string GenerarTresDireccionesAST(NodoAST nodo)
        {
            if (nodo.Izq == null && nodo.Der == null)
                return nodo.Valor;
            string izq = GenerarTresDireccionesAST(nodo.Izq!);
            string der = GenerarTresDireccionesAST(nodo.Der!);
            string temp = $"T{tempCount}";
            string asm = nodo.Valor switch { "+" => "ADD", "-" => "SUB", "*" => "MUL", "/" => "DIV", "%" => "MOD", _ => "NOP" };
            tabla.Add(new FilaTabla
            {
                Temporal = temp,
                Operando1 = izq,
                Operando2 = der,
                Operador = nodo.Valor,
                ASM = asm
            });
            // Calcular el valor del temporal
            double v1 = ObtenerValorValor(izq);
            double v2 = ObtenerValorValor(der);
            double vres = nodo.Valor switch
            {
                "+" => v1 + v2,
                "-" => v1 - v2,
                "*" => v1 * v2,
                "/" => v2 != 0 ? v1 / v2 : double.NaN,
                "%" => v2 != 0 ? v1 % v2 : double.NaN,
                _ => double.NaN
            };
            valoresTemporales[temp] = vres;
            tempCount++;
            return temp;
        }

        // Nuevo Analizar usando AST
        public (List<FilaTabla> tabla, double resultado, string variableDestino) Analizar(string linea)
        {
            string sinPuntoComa = linea.TrimEnd(';');
            var partes = sinPuntoComa.Split('=');
            string variableDestino = partes[0].Trim();
            string expresion = partes[1].Trim();

            var tokens = Tokenizar(expresion);
            int pos = 0;
            NodoAST raiz = ParseExpresion(tokens, ref pos);
            string tempFinal = GenerarTresDireccionesAST(raiz);
            // Asignación final
            tabla.Add(new FilaTabla
            {
                Temporal = $"T{tempCount}",
                Operando1 = variableDestino,
                Operando2 = tempFinal,
                Operador = "=",
                ASM = "MOV"
            });
            double resultado = ObtenerValor(tempFinal);
            variables[variableDestino] = new Variable { Tipo = "float", Valor = resultado, Inicializada = true };
            return (tabla, resultado, variableDestino);
        }

        // Obtiene el valor de un operando (temporal, variable o número) para la tabla
        private double ObtenerValor(string op)
        {
            if (valoresTemporales.ContainsKey(op))
                return valoresTemporales[op];
            if (variables.ContainsKey(op) && variables[op].Inicializada)
                return variables[op].Valor;
            if (double.TryParse(op, NumberStyles.Any, CultureInfo.InvariantCulture, out double v))
                return v;
            return double.NaN;
        }

        // Obtiene el valor de un operando (temporal, variable o número) para el cálculo
        private double ObtenerValorValor(string op)
        {
            if (valoresTemporales.ContainsKey(op))
                return valoresTemporales[op];
            if (variables.ContainsKey(op) && variables[op].Inicializada)
                return variables[op].Valor;
            if (double.TryParse(op, NumberStyles.Any, CultureInfo.InvariantCulture, out double v))
                return v;
            return double.NaN;
        }

        // Imprime la tabla con el formato solicitado
        public static void ImprimirTabla(List<FilaTabla> tabla)
        {
            string separador = "+-----------+-----------+-----------+----------+-------+";
            string encabezado = "| TEMPORALES| Operando1 | Operando2 | Operador |  ASM  |";
            Console.WriteLine($"{separador}\n{encabezado}\n{separador}");
            foreach (var fila in tabla)
            {
                Console.WriteLine($"|{fila.Temporal,10} |{fila.Operando1,10} |{fila.Operando2,10} |{fila.Operador,9} |{fila.ASM,6} |");
            }
            Console.WriteLine(separador);
        }
    }
} 
