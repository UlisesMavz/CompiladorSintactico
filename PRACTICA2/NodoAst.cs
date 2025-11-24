namespace PRACTICA2
{
    // Definición de la clase NodoAst
    class NodoAst
    {
        
        public string Valor { get; set; }           // valor del nodo
        public string Tipo { get; set; }            // tipo del nodo
        public NodoAst? Izquierdo { get; set; }     // hijo izquierdo
        public NodoAst? Derecho { get; set; }       // hijo derecho


        // Constructor de la clase NodoAst
        public NodoAst(string valor, string tipo)   
        {
            
            Valor = valor;
            Tipo = tipo;
            Izquierdo = null;
            Derecho = null;
        }

    }
}