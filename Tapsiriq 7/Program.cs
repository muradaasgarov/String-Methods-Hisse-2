Console.Write("Bir cumle daxil edin: ");
string cumle = Console.ReadLine();

Console.Write("Hansi sozu deyismek isteyirsiniz: ");
string kohneSoz = Console.ReadLine();

Console.Write("Hansi sozle evez edilsin: ");
string yeniSoz = Console.ReadLine();

string yeni = cumle.Replace(kohneSoz, yeniSoz);

Console.WriteLine("Yeni cumle: " + yeni);
