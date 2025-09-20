namespace es_19._18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list1 = new();
            List<int> list2 = new();
            if(Uguali(list1, list2)==true)
                Console.WriteLine("Le liste sono uguali");
            else
                Console.WriteLine("Le liste non sono uguali");

        }
        static bool Uguali(List<int> list1, List<int> list2)
        {
            int n1, n2;
            do
            {
                Console.WriteLine("inserisci i valori della prima lista(0 per terminare)");

                while (!int.TryParse(Console.ReadLine(), out n1))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                if (n1 != 0)
                    list1.Add(n1);
            } while (n1 != 0);
            do
            {
                Console.WriteLine("Inserisci i valori della seconda lista(0 per terminare)");
                while (!int.TryParse(Console.ReadLine(), out n2))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                if (n2 != 0)
                    list2.Add(n2);
            } while (n2 != 0);
            return list1.SequenceEqual(list2);
        }
    }
}
