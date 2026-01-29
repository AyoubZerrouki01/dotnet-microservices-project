namespace webservices.Business
{
    public class SoapService : ITest
    {
        public int mult(int a, int b)
        {
            return a*b;
        }

        public int somme(int a, int b)
        {
            return a + b;
        }
    }
}
