namespace ProvaArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = 6;

            int[] numeri;  //dichiarazione
            numeri= new int[N]; //creazione


            int[] numeri2= new int[N]; //dichiarazione e creazione

            //input utente - devo separarla da tutto il resto. Mi serve solo per l'input
            for (int i = 0; i < N; i++)
            {
                numeri[i]= Convert.ToInt32(Console.ReadLine());
            }
            for (int i = 0; i < N; i++)
            {
                Console.Write("[" + numeri[i] + "]");
            }
        }
    }
}
