int n;
int acuMulti;

Console.WriteLine("Ingrese un numero");
n = Convert.ToInt32(Console.ReadLine());
if (n != 0)
{
   for (int i = 1; i <= 12; i++)
{
    acuMulti = n * i;
    Console.WriteLine($"{n} x {i} = {acuMulti}");
}
}
else
{
    Console.WriteLine("El numero ingresado es 0, no se puede realizar la tabla de multiplicar");
}
