//using Enclave.UdpPerf;
using MMSReportGenerator.utility;

namespace MMSReportGenerator
{
    public class Worker : BackgroundService
    {
        //static UDPPcktCollector udpClctr = new();

        /// <summary>
        /// default method to grap the IP and port info to initiate the UDPclient listener
        /// invokes the default PMS constructor and timers for background processes
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                //bootstrap the XMLConfigurator for Log4Net
                Log4NetHelper.GetLog4NetInstnc();
            }
            catch (Exception)
            {

            }

        }
    }
}

