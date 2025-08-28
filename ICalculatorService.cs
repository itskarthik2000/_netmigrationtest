using System.ServiceModel;

namespace WcfSample
{
    [ServiceContract]
    public interface ICalculatorService
    {
        [OperationContract]
        int Add(int a, int b);

        [OperationContract]
        string GetMessage(string name);
    }
}
