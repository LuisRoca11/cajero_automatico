// Crear un cajero automatico


class cajero_automatico
{
    string opcion="";
    double saldo = 10000;
    void Menu()
    {
        do
        {
            Console.Clear();
            Console.WriteLine(@"=====SELECCIONES UNA OPERACION=====
1. CONSULTAR SALDO
2. DEPOSITAR
3. RETIRAR
4. SALIR");
            Console.Write("SELECCIONE UNA OPCION: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    ConsultarSaldo();
                    break;
                case "2":
                    Depositar();
                    break;
                case "3":
                    Retirar();
                    break;
                case "4":
                    Salir();
                    break;
                default:
                    Console.WriteLine("OPCION NO VALIDA. PRESIONE ENTER PARA CONTINUAR...");
                    Console.ReadKey();
                    break;
            }
        }
        while (opcion != "4");

        void ConsultarSaldo()
        {
            Console.Clear();
            Console.WriteLine($"SUSALDO ES: {saldo}");
            OtraOperacion();
        }

        void Depositar()
        {
            Console.Write("INGRESE EL MONTO A DEPOSITAR: ");
            double monto = double.Parse(Console.ReadLine());
            if (monto <= 0)
            {
                Console.WriteLine("MONTO INVALIDO...");
                Depositar();
            }
            else
            {
                saldo += monto;
                Console.WriteLine($"DEPOSITO. NUEVO SALDO: {saldo}");
                OtraOperacion();
            }
        }

        void Retirar()
        {
            Console.Write("INGRESE EL MONTO A RETIRAR: ");
            double retiro = double.Parse(Console.ReadLine());
            if (retiro <= 0)
            {
                Console.WriteLine("MONTO INVALIDO...");
                Retirar();
            }
            if (retiro > saldo)
            {
                Console.WriteLine("SALDO INSUFICIENTE...");
            }
            else
            {
                saldo -= retiro;
                Console.WriteLine($"A RETIRADO: {retiro} Y SU SALDO ES: {saldo}");
                OtraOperacion();
            }
        }

        void Salir()
        {
            Console.WriteLine(@"===================================
GRACIAS POR USAR NUESTROS SERVICIOS
===================================");
            Environment.Exit(0);
        }

        void OtraOperacion()
        {
            Console.WriteLine("\n¿DESEA REALIZAR OTRA OPERACION? (1=SI/2=NO)");
            string respuesta = Console.ReadLine();
            if (respuesta == "1")
            {
                Menu();
            }
            else
            {
                Salir();
            }

        }

    }

    static void Main(string[] args)
    {
        cajero_automatico ca = new cajero_automatico();
        ca.Menu();

        
    }
}
