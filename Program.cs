
using System;
using System.Text.RegularExpressions;

// Registro que agrupa los datos de cada contacto
public record Contacto(
    string Nombre,
    string Telefono,
    string Correo,
    int Edad,
    char Categoria,
    bool Favorito
);

// Clase encargada de administrar los contactos
public class AgendaTelefonica
{
    // Vector de contactos
    private Contacto?[] contactos = new Contacto?[100];
    private int cantidad = 0;

    // Matriz: categorias y favoritos
    private int[,] matriz = new int[3, 2];

    public void Registrar()
    {
        if (cantidad >= contactos.Length)
        {
            Console.WriteLine("La agenda esta llena.");
            return;
        }

        Console.WriteLine("\n--- REGISTRAR CONTACTO ---");

        string nombre;

        do
        {
            Console.Write("Nombres y apellidos: ");
            nombre = Console.ReadLine()?.Trim() ?? "";

            if (nombre == "")
                Console.WriteLine("El nombre es obligatorio.");

        } while (nombre == "");

        string telefono;

        do
        {
            Console.Write("Telefono (10 digitos): ");
            telefono = Console.ReadLine() ?? "";

            if (!Regex.IsMatch(telefono, @"^[0-9]{10}$"))
                Console.WriteLine("Telefono incorrecto.");

        } while (!Regex.IsMatch(telefono, @"^[0-9]{10}$"));

        string correo;

        do
        {
            Console.Write("Correo electronico: ");
            correo = Console.ReadLine()?.Trim() ?? "";

            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                Console.WriteLine("Correo incorrecto.");

        } while (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"));

        int edad;

        // Conversion y validacion de datos
        while (true)
        {
            Console.Write("Edad: ");

            if (int.TryParse(Console.ReadLine(), out edad)
                && edad >= 0 && edad <= 120)
                break;

            Console.WriteLine("Ingrese una edad valida.");
        }

        char categoria;

        while (true)
        {
            Console.Write("Categoria (F: Familia, T: Trabajo, O: Otro): ");

            if (char.TryParse(
                (Console.ReadLine() ?? "").ToUpper(), out categoria)
                && (categoria == 'F' || categoria == 'T'
                || categoria == 'O'))
                break;

            Console.WriteLine("Categoria incorrecta.");
        }

        string respuesta;

        do
        {
            Console.Write("Es favorito? (S/N): ");
            respuesta = (Console.ReadLine() ?? "").ToUpper();

        } while (respuesta != "S" && respuesta != "N");

        bool favorito = respuesta == "S";

        contactos[cantidad] = new Contacto(
            nombre, telefono, correo, edad, categoria, favorito
        );

        cantidad++;

        Console.WriteLine("\nContacto registrado correctamente.");
    }

    public void Visualizar()
    {
        Console.WriteLine("\n--- LISTA DE CONTACTOS ---");

        if (cantidad == 0)
        {
            Console.WriteLine("No existen contactos registrados.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            MostrarContacto(contactos[i]!);
        }
    }

    public void Consultar()
    {
        Console.WriteLine("\n--- CONSULTAR CONTACTO ---");
        Console.Write("Ingrese nombre o telefono: ");

        string busqueda = Console.ReadLine()?.Trim() ?? "";

        if (busqueda == "")
        {
            Console.WriteLine("Ingrese un criterio de busqueda.");
            return;
        }

        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            Contacto c = contactos[i]!;

            if (c.Nombre.Contains(busqueda,
                StringComparison.OrdinalIgnoreCase)
                || c.Telefono.Contains(busqueda))
            {
                MostrarContacto(c);
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("Contacto no encontrado.");
    }

    private void MostrarContacto(Contacto c)
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Nombre: {c.Nombre}");
        Console.WriteLine($"Telefono: {c.Telefono}");
        Console.WriteLine($"Correo: {c.Correo}");
        Console.WriteLine($"Edad: {c.Edad}");
        Console.WriteLine($"Categoria: {NombreCategoria(c.Categoria)}");
        Console.WriteLine($"Favorito: {(c.Favorito ? "Si" : "No")}");
    }

    private string NombreCategoria(char categoria)
    {
        return categoria switch
        {
            'F' => "Familia",
            'T' => "Trabajo",
            _ => "Otro"
        };
    }

    public void Reporte()
    {
        Console.WriteLine("\n--- REPORTE DE RESUMEN ---");

        Array.Clear(matriz, 0, matriz.Length);

        int sumaEdades = 0;

        for (int i = 0; i < cantidad; i++)
        {
            Contacto c = contactos[i]!;

            int fila = c.Categoria switch
            {
                'F' => 0,
                'T' => 1,
                _ => 2
            };

            int columna = c.Favorito ? 0 : 1;

            matriz[fila, columna]++;
            sumaEdades += c.Edad;
        }

        string[] categorias = { "Familia", "Trabajo", "Otro" };

        Console.WriteLine("Categoria    Favoritos    No favoritos");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(
                $"{categorias[i],-12} {matriz[i, 0],-12} {matriz[i, 1]}"
            );
        }

        // Conversion a tipo real
        double promedio = cantidad > 0
            ? (double)sumaEdades / cantidad
            : 0;

        Console.WriteLine($"\nTotal de contactos: {cantidad}");
        Console.WriteLine($"Promedio de edad: {promedio:F2}");
    }
}

// Clase encargada del menu principal
public class MenuPrincipal
{
    private readonly AgendaTelefonica agenda = new AgendaTelefonica();

    public void Ejecutar()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       AGENDA TELEFONICA");
            Console.WriteLine("================================");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Consultar contacto");
            Console.WriteLine("4. Reporte de resumen");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese un numero valido.");
                continue;
            }

            try
            {
                switch (opcion)
                {
                    case 1:
                        agenda.Registrar();
                        break;

                    case 2:
                        agenda.Visualizar();
                        break;

                    case 3:
                        agenda.Consultar();
                        break;

                    case 4:
                        agenda.Reporte();
                        break;

                    case 5:
                        Console.WriteLine("Gracias por utilizar la agenda.");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

        } while (opcion != 5);
    }

    public static void Main()
    {
        MenuPrincipal menu = new MenuPrincipal();
        menu.Ejecutar();
    }
}
