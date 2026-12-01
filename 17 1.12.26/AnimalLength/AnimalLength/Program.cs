namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            //1. masiivi tegemine
            string[] animalName = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };

            //2. programm peab aru saama sõna pikkusest
            int longerName = animalName[0].Length;
            string longerNameString = animalName[0];

            //3. for loop tuleb teha, et saaks nimede pikkust omavahel võrrelda
            //for loopi sees tuleks kasutada if-i
            for (int i = 0; i < animalName.Length; i++)
            {
                //tuleb kasutada if-i
                //ja selle sees vaadatakse, kas longerName on väiksem võrreldes
                //uue nimega, mida hakatakse võrdlema
                if (longerName < animalName[i].Length)
                {
                    longerName = animalName[i].Length;
                    longerNameString = animalName[i];
                }

                int animalLength = AnimalLength(animalName[i]);
                Console.WriteLine(animalName[i] + " = ");
                Console.WriteLine(animalLength);
                Console.WriteLine();
            }

            Console.WriteLine("Pikim nimi oli {0} ja mille nime pikkus oli {1}", longerNameString, longerName);
        }

        //meetod
        static int AnimalLength(string animalName)
        {
            return animalName.Length;
        }
    }
}
