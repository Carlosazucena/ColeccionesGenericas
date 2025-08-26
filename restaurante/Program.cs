
namespace RestaurantePedidos
{

    class Platillo
    {
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }

        public override string ToString()
        {
            return $"{Nombre} - {Categoria} - ${Precio:F2}";
        }
    }


    class Pedido
    {
        public int Numero { get; set; }
        public List<Platillo> Platillos { get; set; } = new List<Platillo>();

        public override string ToString()
        {
            string platillosStr = string.Join(", ", Platillos);
            return $"Pedido #{Numero}: {platillosStr}";
        }
    }

    class Program
    {
        static List<Platillo> menu = new List<Platillo>();
        static Queue<Pedido> pedidosEnEspera = new Queue<Pedido>();
        static Stack<Pedido> historialPedidos = new Stack<Pedido>();
        static int contadorPedidos = 1;

        static void Main()
        {
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n===  Pedidos del Restaurante ===");
                Console.WriteLine("1. Agregar plato al menú");
                Console.WriteLine("2. Eliminar platlo del menú");
                Console.WriteLine("3. Ver menú");
                Console.WriteLine("4. Realizar pedido");
                Console.WriteLine("5. Ver próximo pedido");
                Console.WriteLine("6. Atender pedido");
                Console.WriteLine("7. Ver último pedido entregado");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        AgregarPlatillo();
                        break;
                    case "2":
                        EliminarPlatillo();
                        break;
                    case "3":
                        MostrarMenu();
                        break;
                    case "4":
                        RealizarPedido();
                        break;
                    case "5":
                        VerProximoPedido();
                        break;
                    case "6":
                        AtenderPedido();
                        break;
                    case "7":
                        VerUltimoPedidoEntregado();
                        break;
                    case "8":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }

        static void AgregarPlatillo()
        {
            Console.Write("Nombre del platillo: ");
            string nombre = Console.ReadLine();

            Console.Write("Categoría: ");
            string categoria = Console.ReadLine();

            Console.Write("Precio: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal precio))
            {
                menu.Add(new Platillo { Nombre = nombre, Categoria = categoria, Precio = precio });
                Console.WriteLine("Platillo agregado correctamente.");
            }
            else
            {
                Console.WriteLine("Precio inválido.");
            }
        }

        static void EliminarPlatillo()
        {
            MostrarMenu();
            Console.Write("Ingrese el número del platillo a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= menu.Count)
            {
                menu.RemoveAt(index - 1);
                Console.WriteLine("Platillo eliminado.");
            }
            else
            {
                Console.WriteLine("Índice inválido.");
            }
        }

        static void MostrarMenu()
        {
            Console.WriteLine("\n--- Menú del Restaurante ---");
            if (menu.Count == 0)
            {
                Console.WriteLine("No hay platillos disponibles.");
                return;
            }

            for (int i = 0; i < menu.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {menu[i]}");
            }
        }

        static void RealizarPedido()
        {
            if (menu.Count == 0)
            {
                Console.WriteLine("No hay platillos en el menú.");
                return;
            }

            List<Platillo> platillosSeleccionados = new List<Platillo>();
            string input;
            do
            {
                MostrarMenu();
                Console.Write("Seleccione el número del platillo (o 0 para finalizar): ");
                input = Console.ReadLine();

                if (int.TryParse(input, out int index) && index > 0 && index <= menu.Count)
                {
                    platillosSeleccionados.Add(menu[index - 1]);
                    Console.WriteLine("Platillo agregado al pedido.");
                }
                else if (index != 0)
                {
                    Console.WriteLine("Selección inválida.");
                }

            } while (input != "0");

            if (platillosSeleccionados.Count > 0)
            {
                Pedido nuevoPedido = new Pedido
                {
                    Numero = contadorPedidos++,
                    Platillos = platillosSeleccionados
                };
                pedidosEnEspera.Enqueue(nuevoPedido);
                Console.WriteLine($"Pedido #{nuevoPedido.Numero} realizado.");
            }
            else
            {
                Console.WriteLine("No se seleccionaron platillos. Pedido cancelado.");
            }
        }

        static void VerProximoPedido()
        {
            if (pedidosEnEspera.Count > 0)
            {
                Console.WriteLine("\nPróximo pedido en espera:");
                Console.WriteLine(pedidosEnEspera.Peek());
            }
            else
            {
                Console.WriteLine("No hay pedidos en espera.");
            }
        }

        static void AtenderPedido()
        {
            if (pedidosEnEspera.Count > 0)
            {
                Pedido atendido = pedidosEnEspera.Dequeue();
                historialPedidos.Push(atendido);
                Console.WriteLine($"Pedido #{atendido.Numero} atendido.");
            }
            else
            {
                Console.WriteLine("No hay pedidos en espera.");
            }
        }

        static void VerUltimoPedidoEntregado()
        {
            if (historialPedidos.Count > 0)
            {
                Console.WriteLine("\nÚltimo pedido entregado:");
                Console.WriteLine(historialPedidos.Peek());
            }
            else
            {
                Console.WriteLine("No hay pedidos entregados.");
            }
        }
    }
}

