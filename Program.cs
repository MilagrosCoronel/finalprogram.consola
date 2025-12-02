namespace finalprogram.consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
            Random rnd = new Random();

            int totalChico = 0;
            int totalGrande = 0;
            int totalGeneral = 0;

            Console.WriteLine("=== SISTEMA DE PRODUCCIÓN SEMANAL DE ENVASES ===\n");

            // RECORRER LOS 7 DÍAS
            for (int d = 0; d < 7; d++)
            {
                Console.WriteLine($"\n==============================");
                Console.WriteLine($"DÍA {d + 1}: {dias[d]}");
                Console.WriteLine("==============================\n");

                int totalDia = 0;
                bool continuar = true;
                int registroDia = 1;

                while (continuar)
                {
                    Console.WriteLine("¿Cómo desea ingresar el registro?");
                    Console.WriteLine("1) Manual");
                    Console.WriteLine("2) Aleatorio");
                    Console.Write("Opción: ");

                    string opcion = Console.ReadLine();

                    string tipo = "";
                    int cantidad = 0;

                    // OPCIÓN MANUAL
                    if (opcion == "1")
                    {
                        // tipo
                        do
                        {
                            Console.Write("Tipo de envase (chico/grande): ");
                            tipo = Console.ReadLine().ToLower();
                        } while (tipo != "chico" && tipo != "grande");

                        // cantidad
                        bool ok = false;
                        while (!ok)
                        {
                            Console.Write("Cantidad producida (10 a 500): ");
                            ok = int.TryParse(Console.ReadLine(), out cantidad)
                                 && cantidad >= 10 && cantidad <= 500;

                            if (!ok)
                                Console.WriteLine("Dato inválido. Intente nuevamente.");
                        }
                    }
                    // OPCIÓN RANDOM
                    else if (opcion == "2")
                    {
                        tipo = rnd.Next(0, 2) == 0 ? "chico" : "grande";
                        cantidad = rnd.Next(10, 501);

                        Console.WriteLine($"\n--- Registro aleatorio generado ---");
                        Console.WriteLine($"Tipo: {tipo}");
                        Console.WriteLine($"Cantidad: {cantidad}");
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida.");
                        continue;
                    }

                    // CÁLCULOS
                    int paquetes = cantidad / 12;
                    int cajas = cantidad / 24;
                    string clasif = Clasificar(cantidad);

                    // SUMAR TOTALES
                    if (tipo == "chico") totalChico += cantidad;
                    else totalGrande += cantidad;

                    totalGeneral += cantidad;
                    totalDia += cantidad;

                    // MOSTRAR REGISTRO
                    Console.WriteLine("\n--- REGISTRO INGRESADO ---");
                    Console.WriteLine($"Registro N°:      {registroDia}");
                    Console.WriteLine($"Tipo de envase:   {tipo}");
                    Console.WriteLine($"Cantidad:         {cantidad}");
                    Console.WriteLine($"Paquetes (12u):   {paquetes}");
                    Console.WriteLine($"Cajas (24u):      {cajas}");
                    Console.WriteLine($"Clasificación:    {clasif}");
                    Console.WriteLine("---------------------------------\n");

                    registroDia++;

                    // ¿OTRO REGISTRO?
                    string rta;
                    do
                    {
                        Console.Write("¿Desea ingresar otro registro? (S/N): ");
                        rta = Console.ReadLine().ToUpper();
                    } while (rta != "S" && rta != "N");

                    if (rta == "N")
                        continuar = false;
                }

                // RESUMEN DIARIO
                Console.WriteLine($"\n>>> RESUMEN DEL {dias[d]} <<<");
                Console.WriteLine($"Producción total del día: {totalDia} unidades");
            }

            // RESUMEN SEMANAL
            Console.WriteLine("\n=======================================");
            Console.WriteLine("         RESUMEN GENERAL SEMANAL       ");
            Console.WriteLine("=======================================\n");

            Console.WriteLine($"Total envases CHICO:  {totalChico}");
            Console.WriteLine($"Total envases GRANDE: {totalGrande}");
            Console.WriteLine($"Producción total:     {totalGeneral}");

            double promedio = totalGeneral / 7.0;
            Console.WriteLine($"Promedio semanal:     {promedio:F2} unidades");

            Console.WriteLine("\nFIN DEL PROGRAMA.");
        }

        // FUNCIÓN BONIFICADA
        static string Clasificar(int cantidad)
        {
            if (cantidad <= 50) return "Baja";
            else if (cantidad <= 200) return "Media";
            else return "Alta";
        }
    }
}
    

