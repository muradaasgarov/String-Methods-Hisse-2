Console.Write("Bir soz daxil edin: ");
string soz = Console.ReadLine();

Console.Write("Bir simvol daxil edin: ");
char simvol = Convert.ToChar(Console.ReadLine());

int index = soz.IndexOf(simvol);

if (index == -1)
{
    Console.WriteLine("Bu simvol sozde yoxdur");
}
else
{
    int yer = index + 1;
    Console.WriteLine("Simvol sozde ilk defe " + yer + "-ci yerdedir");
}
