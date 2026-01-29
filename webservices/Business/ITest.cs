using System.ServiceModel;

namespace webservices.Business
{

    [ServiceContract]
    public interface ITest
    {
        [OperationContract]
        public int somme(int a, int b);
        [OperationContract]
        public int mult(int a, int b);
    }
}
