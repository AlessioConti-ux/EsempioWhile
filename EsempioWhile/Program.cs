namespace Esempio_while
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int numeroUtente;
            int numeroCasuale;
            int tentativi = 0;
            bool vittoria = false;

            Console.Write("Inserisci un numero da 1 a 100: ");
            numeroUtente = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");


            // continua finché i tentativi sono meno di 5 e il numero non è ancora stato indovinato
            while (tentativi < 5 && vittoria == false)
            {

                numeroCasuale = rnd.Next(1, 101); // Generazione del numero casuale tra 1 e 100
                tentativi = tentativi + 1;

                Console.WriteLine("Tentativo " + tentativi + ": numero generato = " + numeroCasuale);

                if (numeroCasuale == numeroUtente)
                {
                    vittoria = true;  // Se il numero è uguale, l'utente ha vinto
                }
            }

            if (vittoria == true)
            {
                Console.WriteLine("");
                Console.WriteLine("Il numero e stato indovinato!");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("Non e stato indovinato il numero in 5 tentativi.");
            }
        }
    }
}

