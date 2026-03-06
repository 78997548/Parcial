using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1Programacion1G2
{

    // CLASE BASE: Vehiculo

    public class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Vehículo:");
            Console.WriteLine("Marca: " + Marca);
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Año: " + Anio);
        }

        public virtual void Encender()
        {
            Console.WriteLine("El vehículo se está encendiendo...");
        }
    }


    // CLASE HIJA: Carro

    public class Carro : Vehiculo
    {
        // Atributo adicional
        public int NumeroPuertas { get; set; }

        // Constructor que usa 'base' para heredar del padre
        public Carro(string marca, string modelo, int anio, int numeroPuertas)
            : base(marca, modelo, anio)
        {
            NumeroPuertas = numeroPuertas;
        }

        // Sobrescribir MostrarInformacion()
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Número de puertas: " + NumeroPuertas);
        }

        // Sobrescribir Encender()
        public override void Encender()
        {
            Console.WriteLine($"El carro {Marca} {Modelo} está encendiendo el motor con llave...");
        }
    }


    // CLASE HIJA: Moto

    public class Moto : Vehiculo
    {
        // Atributo adicional
        public int Cilindraje { get; set; }

        // Constructor que usa 'base' para heredar del padre
        public Moto(string marca, string modelo, int anio, int cilindraje)
            : base(marca, modelo, anio)
        {
            Cilindraje = cilindraje;
        }

        // Sobrescribir MostrarInformacion()
        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Cilindraje: " + Cilindraje + "cc");
        }

        // Sobrescribir Encender()
        public override void Encender()
        {
            Console.WriteLine($"La moto {Marca} {Modelo} se está encendiendo por arranque eléctrico...");
        }
    }

 
    // PROGRAMA PRINCIPAL

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================");
            Console.WriteLine();

            // TODO: Crear una lista de tipo Vehiculo
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();

            // TODO: Crear al menos DOS objetos de clases hijas
            Carro miCarro = new Carro("Mitsubishi", "Lancer", 2011, 4);
            Moto miMoto = new Moto("Serpento", "Naga 200R", 2024, 200);

            // TODO: Agregar los objetos a la lista
            listaVehiculos.Add(miCarro);
            listaVehiculos.Add(miMoto);

            // TODO: Recorrer la lista usando foreach
            foreach (Vehiculo v in listaVehiculos)
            {
                // TODO: Llamar a los métodos
                v.MostrarInformacion();
                v.Encender();
                Console.WriteLine("------------------------------------");
            }

            Console.WriteLine();
            Console.WriteLine("Programa finalizado.");
            Console.ReadKey();
        }
    }
}