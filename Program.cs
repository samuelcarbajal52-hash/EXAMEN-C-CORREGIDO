using System;

abstract class Animal
{
    public abstract string Descripcion();
    public abstract double Caracteristicas();
}
class Mamifero : Animal
{
    public override string Descripcion()
    {
        return "Animal de sangre caliente que amamanta a sus crías";
    }

    public override double Caracteristicas()
    {
        return 2 + 4;
    }
}

class Anfibio : Animal
{
    public override string Descripcion()
    {
        return "Animal capaz de vivir tanto en el agua como en la tierra";
    }

    public override double Caracteristicas()
    {
        return 3.0 / 5.0;
    }
}

class Reptil : Animal
{
    public override string Descripcion()
    {
        return "Animal de sangre fría que posee escamas";
    }

    public override double Caracteristicas()
    {
        return Math.Pow(2, 4) / (23.0 / 5.0);
    }
}

class Programa
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Menú de Animales");
        Console.WriteLine("1️⃣ Mamífero");
        Console.WriteLine("2️⃣ Anfibio");
        Console.WriteLine("3️⃣ Reptil");
        Console.Write("Seleccione una opción (1-3): ");

        if (!int.TryParse(Console.ReadLine(), out int opcion))
        {
            Console.WriteLine("Entrada inválida. Debe ser un número.");
            return;
        }

        Animal seleccion;

        switch (opcion)
        {
            case 1:
                seleccion = new Mamifero();
                break;
            case 2:
                seleccion = new Anfibio();
                break;
            case 3:
                seleccion = new Reptil();
                break;
            default:
                Console.WriteLine("Opción no válida.");
                return;
        }

        Console.WriteLine("\n--- Resultado ---");
        Console.WriteLine(" Descripción: " + seleccion.Descripcion());
        Console.WriteLine(" Características (operación aritmética): " + seleccion.Caracteristicas());
    }
}
