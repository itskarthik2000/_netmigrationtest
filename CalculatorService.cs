using System.ServiceModel;
using Newtonsoft.Json;
using log4net;
using AutoMapper;

namespace WcfSample
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    public class CalculatorService : ICalculatorService
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof(CalculatorService));

        public int Add(int a, int b)
        {
            logger.Info($"Adding {a} + {b}");
            return a + b;
        }

        public string GetMessage(string name)
        {
            var result = new { Message = $"Hello, {name}!", Timestamp = System.DateTime.Now };
            return JsonConvert.SerializeObject(result);
        }
    }
}
