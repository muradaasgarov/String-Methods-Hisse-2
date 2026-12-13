Console.Write("Bir cumle daxil edin: ");
string cumle = Console.ReadLine();

Console.Write("Axtarilan sozu daxil edin: ");
string soz = Console.ReadLine();

if (cumle.Contains(soz))
{
    Console.WriteLine("Soz cumlede var");
}
else
{
    Console.WriteLine("Soz cumlede yoxdur");
}
