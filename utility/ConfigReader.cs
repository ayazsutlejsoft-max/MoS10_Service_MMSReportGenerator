using NTPS5.BsnsOps.Model;

namespace MMSReportGenerator.utility
{
    /// <summary>
    /// Holds higher priority in the service 
    /// This singleton class instantiate as soon as the service is started.
    /// This initiates all the background tasks and look up methods before listener task starts.
    /// </summary>
    public sealed class ConfigReader
    {
        private static ConfigReader instance = null;
        private static readonly object padlock = new object();
        public static List<AlarmOptions> alarmOptions = null;
        private static Addresses addresses = null;
        private static ApplicationDefaults appDflts = null;

        public static ConfigReader GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new ConfigReader();
                }
                return instance;
            }
        }

        /// <summary>
        /// Default Constructor: Initates 
        /// 1. Initates all look up methods whose values are used across the service.
        /// 2. Starts long running threads to capture incoming traffic and send response/UI commands back to bar
        /// 3. Creates the IncomingQueue collectors 
        /// 4. Triggers Alarm instance to run in background
        /// 5. Runs BarCommandQueueLogger and KeepAlive Tasks
        /// </summary>
        public ConfigReader()
        {
            getBarConfig();
        }
        public static ApplicationDefaults getBarConfig()
        {
            if(appDflts == null)
            {
                appDflts = ReadConfigFile();
            }

            return appDflts;
        }

        private static ApplicationDefaults ReadConfigFile()
        {
            ApplicationDefaults appDflts = new();
            appDflts.ConnectionStrings = new ConfigurationModel
            {
                DBConnection = System.Configuration.ConfigurationManager.
                        ConnectionStrings["STE.S5NTP"].ConnectionString
            };
            appDflts.TimeOut = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["TIMEOUT"]);
            appDflts.LogMode = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGMODE"]);
            appDflts.ERPATH = System.Configuration.ConfigurationManager.AppSettings["ERPATH"];
            appDflts.LOGERROR = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGERROR"]);
            appDflts.AUTOREPORTPATH = System.Configuration.ConfigurationManager.AppSettings["AUTOREPORTPATH"];
            appDflts.LOGFILESIZEMB = System.Configuration.ConfigurationManager.AppSettings["LOGFILESIZEMB"];
            appDflts.POSTDATAPATH = System.Configuration.ConfigurationManager.AppSettings["POSTDATAPATH"];
            return appDflts;
        }
    }
}
