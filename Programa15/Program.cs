namespace Programa15;

class Program
{
    static void Main(string[] args)
    {
        
        MostrarCapacidadesDeFormato();
    }

    private static double _pi = Math.PI;
    private static int _idProceso = 255;
    private static DateTime _momentoEstatico = DateTime.Now;

    static void MostrarCapacidadesDeFormato()
    {
        // Uso de alineación, formatos numéricos y literales
        Console.WriteLine($$"""
            --- FORMATO TÉCNICO ---
            
            1. ALINEACIÓN Y PRECISIÓN:
               - Derecha (15 esp): { _pi, 15:F4 }
               - Izquierda (15 esp):{ _pi, -15:F2 }
            
            2. FORMATOS NUMÉRICOS:
               - Hexadecimal:       { _idProceso:X4 } (ID: {_idProceso})
               - Moneda Local:      { 1500.99:C }
               - Porcentaje:        { 0.755:P1 }
            
            3. FECHAS Y TIEMPO:
               - Formato Corto:     { _momentoEstatico:d }
               - Personalizado:     { _momentoEstatico:HH:mm 'hs'}
            
            4. ESCAPE DE CARACTERES:
               - Llaves literales:  {{ Esto no es código }}
               - Símbolo de peso:   $100.00
            ------------------------
            """);
    }

}
