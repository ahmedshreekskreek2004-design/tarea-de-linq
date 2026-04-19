using System.ComponentModel.DataAnnotations;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
//         Console.WriteLine("Hello, World!");
//         ApiGenrica<Client> opjeto1=new ApiGenrica<Client>();
//         Client c=new Client(14,"saleem");
//         opjeto1.Add(c);
//         ApiGenrica<Producto> opjeto2=new ApiGenrica<Producto>();
//         Producto p=new Producto("twex",14);
//         opjeto2.Add(p);
//         opjeto1.listall();
//         opjeto2.listall();

//     }
// }
// public class ApiGenrica<T>
// {
//     List<T> data=new List<T>();

//     public void Add(T item)
//     {
//         data.Add(item);
//     }
//     public void listall()
//     {
//         foreach (T item in data)
//         {
//             System.Console.WriteLine(item);
//         }
//     }
   
// }
// public class Client
// {
//     public int Edad{get;set;}
//     public string Nombre{get;set;}

//         public Client(int edad,string nombre)
//     {
//         Edad=edad;
//         Nombre=nombre;
//     }
//     public override string ToString()
//     {
//         return $"NOMBRE :{Nombre},EDAD:{Edad}";
//     }

// }
// public class Producto
// {
//      public string NombrePRODUCTO{get;set;}
//     public int Precio{get;set;}
//     public Producto(string nombrePRODUCTO,int precio)
//     {
//         NombrePRODUCTO=nombrePRODUCTO;
//         Precio=precio;
//     }
//      public override string ToString()
//     {
//         return $"NOMBRE DE PRODUCTO :{NombrePRODUCTO},EDAD DE PRODUCTO:{Precio}";
//     }
// List<int>nomeros=new List<int>{12,13,45,54,324,654,32,67,43,51};
// var filtra=from nomero in nomeros where nomero>50 orderby nomero ascending select nomero;
// foreach (var nomero in filtra)
// {
//     System.Console.WriteLine(nomero);
// }
// List<string>nombres=new List<string>{"ahmed","mohsen","albert","marc"};
// var filtra1=from nombre in nombres where nombre.Contains('e')  select nombre;
// foreach (var nombre in filtra1)
//         {
//             System.Console.WriteLine(nombre);
//         }
// List<string>nombres=new List<string>{"ahmed","mohsen","albert","marc"};
// var filtra1=from nombre in nombres orderby nombre.Length  ascending select nombre;
// foreach (var nombre in filtra1)
//         {
//             System.Console.WriteLine(nombre);
//         }
// List<producto>productos=new List<producto>{(nombres:"ahmed",precio:24)};
// var filtra1=from nombre in nombres orderby nombre.Length  ascending select nombre;
// foreach (var nombre in filtra1)
//         {
//             System.Console.WriteLine(nombre);
//         }
//  Obtener empleados menores de 20 años  
// Haz una media de edad de todos los empleados  
// Ordena la lista de empleados por departamento en orden ascendente  
//  Selecciona el empleado de mayor edad 
//  Selecciona el primer empleado que tenga más de 30 años 
//  Selecciona los 2 primeros empleados 




List<Empleado> empleados = new List<Empleado> 
{ 
    new Empleado ("Laura", 28, "Marketing"), 
    new Empleado ("Carlos", 35, "Ventas"), 
    new Empleado ("Sofía", 23, "Marketing"), 
    new Empleado ("Javier", 42, "Finanzas"), 
    new Empleado ("Marta", 31, "Ventas") 
}; 
// var empleadosMas20= from empleado in empleados where
//                     empleado.Edad>20 
//                     select empleado;

//             foreach (var item in empleadosMas20 )
//             {
//                 System.Console.WriteLine($"empleado mas de 20es {item.Nombre}");
//             }

     //● Haz una media de edad de todos los empleados  

 
// var empleadosMedia= from empleado in empleados
//                    let edad= empleado.Edad
//                    select edad;
//                    var suma=0;
//                  var calcador=0;
//                   foreach (var item in empleadosMedia)
//                   {
//                 suma=suma+item;
//                 calcador++;
//                   }
//                   System.Console.WriteLine($"la midia de edad equal{suma/calcador}");

//● Ordena la lista de empleados por departamento en orden ascendente  
    // var departamentoAsceding=from emleado in empleados
    //  orderby  emleado.Departamento  ascending
    // select emleado;
    // foreach (var item in departamentoAsceding)
    // {
    //     System.Console.WriteLine(item.Departamento);
    // }

    // Selecciona el empleado de mayor edad 
    // var empleadoMasEdad=from empleado in empleados
    //                     orderby empleado.Edad descending 
    //                     select empleado;
    //                var elmayor= empleadoMasEdad.First();
    //                System.Console.WriteLine(elmayor.Edad);
                        
        // var empleadosMasDe30=from empleado in empleados
        //                         where empleado.Edad>30
        //                         select empleado;
        //                         var laprimeraDeMas30= empleadosMasDe30.First();
        //                         System.Console.WriteLine($"{laprimeraDeMas30.Nombre} {laprimeraDeMas30.Edad}");

       // ● Selecciona los 2 primeros empleados 
       var los2Primeros=empleados.Take(2);
       foreach (var item in los2Primeros)
       {
                System.Console.WriteLine( item.Nombre);
       }





                   
                   




}}
public class Empleado 
{ 
    public string Nombre { get; set; } 
    public int Edad { get; set; } 
    public string Departamento { get; set; } 
 
    public Empleado(string nombre, int edad, string 
departamento) 
    { 
        Nombre = nombre; 
        Edad = edad; 
        Departamento = departamento; 
    } 
} 
// public class producto
// {
//     public string Nombre{get;set;}
//     public int Precio{get;set;}
// }

