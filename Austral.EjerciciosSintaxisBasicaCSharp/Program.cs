using System;
using System.Collections.Generic;
// =====================
// 1. Variables y Tipos
// =====================

// a) Declarar una variable con el nombre de una empresa y mostrarla por consola.
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;

string nombreEmpresa = "Samsung";

// b) Declarar una variable con la cantidad de empleados y mostrarla por consola.
int cantidadEmpleados = 100;

// c) Declarar una variable decimal con el ingreso mensual estimado.
decimal ingresoMensual = 1000000047.9m;

// d) Mostrar por consola un mensaje que diga el nombre de la empresa, cantidad e empleados e ingreso.
Console.WriteLine($"La empresa {nombreEmpresa} posee {cantidadEmpleados} empleados y muestra un ingreso mensual de {ingresoMensual} pesos");


// ==============
// 2. Operadores
// ==============

// a) Declarar dos precios de productos y calcular el total de los dos con IVA.
int precioProducto1 = 10;
int precioProducto2 = 20;
double preciosConIVA = (precioProducto1 * 1.21) + (precioProducto2 * 1.21);
Console.WriteLine(preciosConIVA);
// b) En base a la siguiente variable -> int ingresoAnual = 1500;
//    Hacer otra variable que represente el ingreso mensual y mostrarla por consola.
int ingresoAnual = 1500;
double ingresoMensual1 = ingresoAnual / 12;
Console.WriteLine($"El ingreso mensual de la empresa es {ingresoMensual1}");
// c) Crear una variable que represente si el ingreso anual es mayor a 1000 o no.
bool ingresoMayorMil = ingresoAnual > 1000;
Console.WriteLine(ingresoMayorMil);
// d) Calcular cuánto gana una empresa por mes si su ingreso anual es 1500
//    y tiene que pagar 12% de impuestos al estado.
double ingresoAnualBruto= ingresoMensual1 - (ingresoMensual1 * 0.12);
Console.WriteLine(ingresoAnualBruto);

// ==========================
// 3. Estructuras de Control
// ==========================

// a) En base a la cantidad de empleados de una empresa, mostrar por consola el tamaño de la misma:
//     - Si tiene 10 o menos empleados → "Startup"
//     - Si tiene Entre 11 y 50 → "Pyme"
//     - Si tiene más de 50 → "Big"
if (cantidadEmpleados <= 10)
{
    Console.WriteLine("Startup");
}
else if (cantidadEmpleados >= 11 && cantidadEmpleados <= 50) 
        {
    Console.WriteLine("Pyme");
}
else // aca no va condicion pq en definitiva se entiende q no
{
    Console.WriteLine("Big"); 
}

// b) En base al monto de inversión de una empresa, clasificar la inversión como:
//     - Si es menor a 10,000 → "Baja"
//     - Si está entre 10,000 y 100,000 → "Media"
//     - Si es mayor a 100,000 → "Alta"
int inversionEmpresa = 20000;
if(inversionEmpresa < 10000)
{
    Console.WriteLine("Baja");
}
else if (inversionEmpresa >= 10000 && inversionEmpresa <= 100000)
{
    Console.WriteLine("Media");
}
else
{
    Console.WriteLine("Alta");
}

// c) Según el tipo de cliente ("mayorista" o "minorista"), mostrar el precio final de un producto con descuento si corresponde:
//     - Si es mayorista → 20% de descuento
//     - Si es minorista → precio completo
string empresaCliente1 = "mayorista";
int precioPorducto3 = 100;
double precioMayorista = precioPorducto3 - (precioPorducto3 * 0.2);
if (empresaCliente1 == "mayorista")
{
    Console.WriteLine(precioMayorista);
}
else
{
    Console.WriteLine(precioPorducto3);
}


// d) Una distribuidora tiene 20 unidades de cerveza en stock. Un cliente solicita 25 unidades.
//    Verificar si hay suficiente stock para concretar la venta:
//     - Si alcanza, mostrar por consola: "Venta confirmada. Cervezas en stock suficientes."
//     - Si no alcanza, mostrar: "No hay suficientes cervezas en stock. Faltan X unidades."
//       (donde X debe calcularse dinámicamente en base a las variables)

int stockCervezas = 20;
int demandaCervezas = 25;
int diferenciaStock = demandaCervezas - stockCervezas;
if (stockCervezas == demandaCervezas)
{
    Console.WriteLine("Venta confirmada. Cervezas en stock suficientes.");
}
else
{
    Console.WriteLine($"No hay suficientes cervezas en stock. Faltan {diferenciaStock} unidades.");
}


// ==========
// 4. Bucles
// ==========

// a) Mostrar los primeros 10 números naturales usando un for.
for (int i = 1;i <= 10; i++)
{
    Console.WriteLine(i);
}

// b) Dado este array que representa las ventas de una empresa:
int[] ventasMensuales = { 1000, 1200, 950, 1100 };
int suma = 0;
//    Sumar las ventas mensuales con un foreach y mostrar el total por consola.
foreach (int i in ventasMensuales)
{
    suma += i;
    //suma + i puede ser 
    // osea va sumando de a unos cada uno de los numeros dentro del array de ventas mensuales y las va mentiendo en la variable suma y dsp mostramos suma
}
Console.WriteLine("Total ventas mensuales = " + suma);


// c) Hacer una cuenta regresiva del 5 al 1 con while.
int contador = 5;
while(contador >= 1)
{
    Console.WriteLine(contador);
    contador--;
}
// d) Simular un login: pedir usuario hasta que ingrese "admin" con do-while.

 

// =============
// 5. Funciones
// =============

// a) Crear una función que reciba el ingreso mensual y devuelva el anual.
//    Llamar a la función y mostrar el resultado en consola.

        double CalcularIngresoAnual(double ingresoMensual)
        {
            return ingresoMensual * 12;
        }
double calculoIngresoAnual = CalcularIngresoAnual(5000);
Console.WriteLine(calculoIngresoAnual);

// b) Crear una función que reciba una edad y devuelva si es mayor o menor de edad.
//    Llamar a la función y mostrar el resultado en consola.
string EsMayorEdad(int edad)
{
    if (edad < 18)
    {
        string menorDeEdad = "Es menor de edad.";
        return menorDeEdad;

    }
    else
    {
        string mayorDeEdad = "Es mayor de edad";
        return mayorDeEdad;
    }
}
string edad = EsMayorEdad(15);
Console.WriteLine(edad);

//otra forma de hacerlo es
Console.WriteLine("IngreseEdad");
int edad2 = Convert.ToInt32(Console.ReadLine());
string VerificarEdad(int edad)
{
    if(edad < 18)
    {
        string minoriaDeEdad = "Es menor de edad";
        return minoriaDeEdad;
    }
    else
    {
        string mayoriaDeEdad = "Es mayor de edad";
        return mayoriaDeEdad;
    }
}
Console.WriteLine(VerificarEdad(edad2));

// c) Crear una función que reciba el precio y el tipo de cliente y devuelva el precio final con o sin descuento.
//    Llamar a la función y mostrar el resultado en consola.
double PrecioFinal (double precio, string tipoCliente)
{
    if (tipoCliente == "mayorista")
    {
        return precio * 0.8;
    }
    else
    {
        return precio;
    }
}
double precio = PrecioFinal(900000, "mayorista");
Console.WriteLine(precio);


// ===================
// 6. Listas y arrays
// ===================

// a) Crear un array con nombres de 3 productos y mostrarlos por consola.
string[] productos = { "computadora", "teclado", "mouse" };
for (int i = 0; i < productos.Length; i++)
{
    Console.WriteLine(productos[i]);
}

// b) Crear un array con los ingresos trimestrales (double) y calcular el total anual.
double[] ingresosTrimestrales = { 2000, 3000, 5000};
double ingresos = 0;
for (int i = 0; i<ingresosTrimestrales.Length; i++)
{
  ingresos = ingresos + ingresosTrimestrales[i];
}
Console.WriteLine(ingresos);
// c) Mostrar el producto más vendido de un array con cantidades vendidas.
string[] productosVendidos = {"papel", "boligoma", "lapices"};
int[] cantidadesProductosVendidos = { 60, 92, 108 };
int indiceMayor = 0;
 for (int i = 0; i<cantidadesProductosVendidos.Length; i++)
{
    if (cantidadesProductosVendidos[i] > cantidadesProductosVendidos[indiceMayor])
    {
        indiceMayor = i;
    }
    
}
Console.WriteLine("El producto más vendido es: " + productosVendidos[indiceMayor] +
                 " con " + cantidadesProductosVendidos[indiceMayor] + " unidades vendidas.");

// d) Crear una lista de precios y calcular el promedio.
//    Usar List<double> para practicar con listas.
List<double> precios = new List<double> { 1500, 2300, 500, 1200 };

double sumaPrecios = 0;
for (int i = 0; i < precios.Count; i++)
{
    sumaPrecios += precios[i];
}

double promedio = sumaPrecios / precios.Count;

Console.WriteLine("El promedio de precios es: " + promedio);