using NTPS5.BsnsOps.Model;
using S5NTP.ErrorPublisher;
using System.Data;

namespace MMSReportGenerator.utility
{
    /// <summary>
    /// Holds higher priority in the service 
    /// This singleton class instantiate as soon as the service is started.
    /// This initiates all the background tasks and look up methods before listener task starts.
    /// </summary>
    public sealed class JSONCollector
    {
        private static JSONCollector instance = null;
        private static readonly object padlock = new object();
        public static List<AlarmOptions> alarmOptions = null;
        private static Addresses addresses = null;
        private static ApplicationDefaults appDflts = null;

        public static JSONCollector GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new JSONCollector();
                }
                return instance;
            }
        }

        public JSONCollector()
        {

        }

        public static bool SaveJSONFile(string pJsonPath, string content)
        {
            bool successFlag = false;
            try
            {
                if (pJsonPath != null)
                {
                    if (!Directory.Exists(pJsonPath[0..(pJsonPath.LastIndexOf("\\"))]))
                    {
                        Directory.CreateDirectory(pJsonPath[0..(pJsonPath.LastIndexOf("\\"))]);
                    }
                    if (content != null && content != "")
                    {
                        if (!File.Exists(pJsonPath))
                        {
                            FileStream fs1 = File.Create(pJsonPath);
                            fs1.Close();
                        }
                        else
                        {
                            File.Delete(pJsonPath);
                            FileStream fs1 = File.Create(pJsonPath);
                            fs1.Close();
                        }
                        using (StreamWriter fs = new StreamWriter(pJsonPath, true))
                        {
                            fs.WriteLine(content);
                        }
                        successFlag = true;
                    }
                    else
                    {
                        successFlag = false;
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SaveJSONFile", "SaveJSONFile");
                successFlag = false;
            }
            return successFlag;
        }

        public static bool DeletePeriodSalesData(string pJsonPath)
        {
            bool successFlag = false;
            try
            {
                if (Directory.Exists(pJsonPath))
                {
                    Directory.Delete(pJsonPath, true);
                    successFlag = true;
                }
                else
                {
                    successFlag = false;
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - DeletePeriodSalesData", "DeletePeriodSalesData");
                successFlag = false;
            }
            return successFlag;
        }
    }
}
