using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Composite_Compu
{
    class Program
    {
        static void Main(string[] args)
        {
            // Raíz: Venta de Computadoras
            Categoria ventaComputadoras = new Categoria("Venta de Computadoras");

            // Categorías de gama para las Computadoras
            Categoria alta = new Categoria("Alta");
            Categoria media = new Categoria("Media");
            Categoria economica = new Categoria("Económica");

            ventaComputadoras.AgregarHijo(alta);
            ventaComputadoras.AgregarHijo(media);
            ventaComputadoras.AgregarHijo(economica);

            // --- Configuración de la gama ALTA ---
            Categoria cpuAlta = new Categoria("CPU");
            cpuAlta.AgregarHijo(new Producto("AMD Ryzen 9 9950X3D", "CPU", 700));
            cpuAlta.AgregarHijo(new Producto("Intel CPU Core i9-14900k 3.2GHz", "CPU", 650));
            cpuAlta.AgregarHijo(new Producto("AMD Ryzen 9 9900X", "CPU", 600));
            alta.AgregarHijo(cpuAlta);

            Categoria gpuAlta = new Categoria("GPU");
            gpuAlta.AgregarHijo(new Producto("NVIDIA GeForce RTX 5090", "GPU", 2000));
            gpuAlta.AgregarHijo(new Producto("NVIDIA GeForce RTX 5080", "GPU", 1500));
            gpuAlta.AgregarHijo(new Producto("AMD Radeon RX 7900 XT", "GPU", 1200)); 
            alta.AgregarHijo(gpuAlta);

            Categoria ramAlta = new Categoria("RAM");
            ramAlta.AgregarHijo(new Producto("Patriot ViperElite 5 Ultra", "RAM", 300));
            ramAlta.AgregarHijo(new Producto("Kingston CQDIMM 128G", "RAM", 450));
            ramAlta.AgregarHijo(new Producto("Corsair Dominator Platinum RGB 32GB", "RAM", 200));
            alta.AgregarHijo(ramAlta);

            // --- Configuración de la gama MEDIA ---
            Categoria cpuMedia = new Categoria("CPU");
            cpuMedia.AgregarHijo(new Producto("AMD Ryzen 5 9600X", "CPU", 250));
            cpuMedia.AgregarHijo(new Producto("Intel Core i5-12400F", "CPU", 180));
            cpuMedia.AgregarHijo(new Producto("AMD Ryzen 5 7600X", "CPU", 220));
            media.AgregarHijo(cpuMedia);

            Categoria gpuMedia = new Categoria("GPU");
            gpuMedia.AgregarHijo(new Producto("NVIDIA RTX 5060 Ti", "GPU", 400));
            gpuMedia.AgregarHijo(new Producto("Radeon RX 9070", "GPU", 500));
            gpuMedia.AgregarHijo(new Producto("Intel Arc B580", "GPU", 300));
            media.AgregarHijo(gpuMedia);

            Categoria ramMedia = new Categoria("RAM");
            ramMedia.AgregarHijo(new Producto("DDR5 (96GB) 7200 MHz", "RAM", 350));
            ramMedia.AgregarHijo(new Producto("Kingston 32GB 5600 MHz", "RAM", 150));
            // Otro del diagrama: "um RGB 32GB (5600 MHz)" probablemente es un producto similar
            ramMedia.AgregarHijo(new Producto("Corsair Vengeance RGB 32GB 5600 MHz", "RAM", 160));
            media.AgregarHijo(ramMedia);

            // --- Configuración de la gama ECONÓMICA ---
            Categoria cpuEconomica = new Categoria("CPU");
            cpuEconomica.AgregarHijo(new Producto("AMD Athlon 3000G", "CPU", 50));
            cpuEconomica.AgregarHijo(new Producto("Intel Celeron G5905", "CPU", 45));
            cpuEconomica.AgregarHijo(new Producto("AMD Ryzen 3 4100", "CPU", 70));
            cpuEconomica.AgregarHijo(new Producto("Atermiter X", "CPU", 40)); // Según diagrama
            economica.AgregarHijo(cpuEconomica);

            Categoria ramEconomica = new Categoria("RAM");
            ramEconomica.AgregarHijo(new Producto("Kingston Fury Beast 8GB DDR4", "RAM", 35));
            ramEconomica.AgregarHijo(new Producto("Corsair Vengeance LPX 8GB DDR4", "RAM", 38));
            ramEconomica.AgregarHijo(new Producto("TeamGroup T-Force Delta RGB 8GB DDR4", "RAM", 42));
            ramEconomica.AgregarHijo(new Producto("Silicon Power 8GB DDR4", "RAM", 33));
            ramEconomica.AgregarHijo(new Producto("Hiksemi DDR4 8GB", "RAM", 30));
            // También hay RAM DDR3 de 4GB en página 4, podríamos agregarlas
            ramEconomica.AgregarHijo(new Producto("XMP DDR3 4GB", "RAM", 20));
            ramEconomica.AgregarHijo(new Producto("DDR4 4GB", "RAM", 25));
            economica.AgregarHijo(ramEconomica);

            // Nota: En la gama económica no se listan GPUs en el diagrama, pero podría agregarse si se desea

            // Mostrar toda la estructura
            Console.WriteLine("=== Estructura de la venta de COpmutadoras ===\n");
            ventaComputadoras.Mostrar(0);

            // Ejemplo de filtrado por tipo de componente
            Console.WriteLine("\n\n=== Filtrado por Tipo de Componenete ===\n");
            ventaComputadoras.MostrarProductosPorTipo("CPU");
            ventaComputadoras.MostrarProductosPorTipo("GPU");
            ventaComputadoras.MostrarProductosPorTipo("RAM");

            Console.ReadKey();




        }
    }
}
