Imports System

Module Module1

    Sub Main()

        Dim radio As Double
        Dim altura As Double
        Dim area As Double
        Dim volumen As Double

        Console.Write("Ingrese el radio del cilindro: ")
        radio = Console.ReadLine()

        Console.Write("Ingrese la altura del cilindro: ")
        altura = Console.ReadLine()

        area = 2 * Math.PI * radio * (altura + radio)
        volumen = Math.PI * radio * radio * altura

        Console.WriteLine("El area del cilindro es: " & area)
        Console.WriteLine("El volumen del cilindro es: " & volumen)

        Console.ReadKey()

    End Sub

End Module