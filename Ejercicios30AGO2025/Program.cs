/*using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear lista de productos
        List<string> productos = new List<string> { "Manzana", "Pan", "Leche", "Arroz", "Huevos" };

        Console.Write("Ingrese el nombre del producto a buscar: ");
        string buscar = Console.ReadLine();

        // Usar .Find() para localizar
        string encontrado = productos.Find(p => p.Equals(buscar, StringComparison.OrdinalIgnoreCase));

        if (encontrado != null)
        {
            Console.WriteLine($"✅ El producto '{encontrado}' está disponible.");
        }
        else
        {
            Console.WriteLine("❌ El producto no está en la lista.");
        }
    }
}
*/

/*using System;
using System.Collections.Generic;

class Producto
{
    public string Nombre { get; set; }
    public double Precio { get; set; }
}

class Program
{
    static void Main()
    {
        // Lista de productos
        List<Producto> productos = new List<Producto>
        {
            new Producto { Nombre = "Celular", Precio = 2500 },
            new Producto { Nombre = "Cargador", Precio = 80 },
            new Producto { Nombre = "Laptop", Precio = 5500 },
            new Producto { Nombre = "Mouse", Precio = 150 }
        };

        Console.WriteLine("📌 Productos con precio mayor a Q100:");
        foreach (var p in productos.FindAll(p => p.Precio > 100))
        {
            Console.WriteLine($"- {p.Nombre} : Q{p.Precio}");
        }
    }
}
*/


using System;
using System.Collections.Generic;
using System.Linq;

class Estudiante
{
    public string Nombre { get; set; }
    public int Nota { get; set; }
}

class Program
{
    static void Main()
    {
        // Lista de estudiantes
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante { Nombre = "Ana", Nota = 85 },
            new Estudiante { Nombre = "Luis", Nota = 45 },
            new Estudiante { Nombre = "María", Nota = 70 },
            new Estudiante { Nombre = "José", Nota = 60 }
        };

        Console.WriteLine("📌 Estudiantes aprobados (nota ≥ 61):");
        foreach (var e in estudiantes.FindAll(e => e.Nota >= 61))
        {
            Console.WriteLine($"- {e.Nombre} : {e.Nota}");
        }

        // Calcular promedio general
        double promedio = estudiantes.Average(e => e.Nota);
        Console.WriteLine($"\n📊 Promedio general: {promedio:F2}");
    }
}
