using System;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Threading;


namespace PractiquitaTostadora;

public class Tostadora { 

    public event Action TostandoPan;

    public async Task Tostar(int milisegundos) {

        Console.WriteLine("Metiendo el pan a la tostadora");

        await Task.Delay(milisegundos);

        Console.WriteLine("La tostadora esta lista");


      TostandoPan?.Invoke();
       
    }


}

public class program {

    static async Task Main(string[] args) {

        Console.WriteLine("inicio del programa");

        Tostadora miTostadora = new Tostadora();

        miTostadora.TostandoPan += () =>
        {

            Console.WriteLine("Corre Pariguayo Saca el pan que se quema");


        };
        await miTostadora.Tostar(3000);

        Console.WriteLine("Pan Listo ");


    }



}
