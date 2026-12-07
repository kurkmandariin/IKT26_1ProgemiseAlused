namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja foreach");

            //var on muutuja
            //miks on see vajalik
            //kui toimub andmete otsing, siis tavalises nimekirjas on
            //tuleb kogu nimekiri läbi otsida, aga Dictionary puhul
            //otsib esimese Key väärtuse abil ülesse ja on kiirem
            //Sobib nt toote ja hinna andmete kuvamiseks, riigikoodi või riigi nime
            //hoidmiseks
            var countries = new Dictionary<string, string>()
            {
                //kaks muutujat on siin, esimene on Key ja teine on väärtus
                {"fi", "Finland" },
                {"se", "Sweden" },
                {"de", "Germany" },
                {"fr", "France" },
                {"es", "Spain" },
            };

            //Küsi kasutajalt riigikoodi.
            //Kui kood on sõnastikus, kuva vastava riig nimi.
            //Kui koodi ei leidu, kuva teade: "Sellist riiki ei leitud."
            //Kuva foreach-tsükliga kõik riigikoodid ja riikide nimed.
            Console.WriteLine("Sisesta riigikood");
            string code = Console.ReadLine();

            //
            if (countries.ContainsKey(code))
            {
                Console.WriteLine("Riik on: " + countries[code]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei ole");
            }
            Console.WriteLine("-------------------------------");
            foreach (var country in countries)
            {
                if (country.Key == code)
                {
                    Console.WriteLine(country.Value);
                }
            }
        }
    }
}
