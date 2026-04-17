using Microsoft.AspNetCore.Mvc;
using MMSReportGenerator.utility;
using S5NTP.ErrorPublisher;
using Ste.MMS.Model.comm;
using Ste.MMS.Model.Comp;
using Ste.MMS.Model.POSAPI;
using Ste.MMS.Model.POSExport;
using System.Data;

namespace MMSReportGenerator
{
    //[Route("POS")]
    public class HomeController : ControllerBase
    {
        [Route("POS/GenSessionForLoc")]
        [HttpPost]
        public SessionHandshake GenSessionForLoc([FromBody] SessionAuthentication session)
        {
            SessionHandshake sshs = new();
            try
            {
                if (session.APIKey != null || session.APIKey != "")
                {
                    string strsstkn = Guid.NewGuid().ToString("n").Substring(0, 16);
                    SessionCollector.sessionToken = strsstkn;
                    SessionCollector.APIKey = session.APIKey;
                    sshs.SessionId = strsstkn;
                    sshs.ErrorDesc = "Session generated successfully";
                    Constants.ErrLogger.Debug(": [GenSessionForLoc : HomeController] " + " Handshake is done");

                    JSONCollector.SaveJSONFile(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\", ""); //Folder is created
                }
                else
                {
                    sshs.ErrorDesc = "Session generation failed.";
                }

            }
            catch (Exception ex)
            {
                //S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                //DataSet dstDB = new();
                //dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GenSessionForLoc", this.GetType().Name);
                Constants.ErrLogger.Debug(": [GenSessionForLoc : HomeController] " + ex.Message);
            }

            return sshs;
        }

        [Route("POS/MapMstrPrdLst")]
        [HttpPost]
        public Comretvalues MapMstrPrdLst([FromBody] POSMasterProduct mstrPrdLst)
        {
            Comretvalues cmrt = new();
            try
            {
                if (mstrPrdLst != null)
                {
                    if(mstrPrdLst.SessionId == null)
                        cmrt.Comm_ErrorDesc = "Session token is not passed";


                    if (mstrPrdLst.APIKey != null && mstrPrdLst.SessionId != null)
                    {
                        if(mstrPrdLst.APIKey == SessionCollector.APIKey && mstrPrdLst.SessionId == SessionCollector.sessionToken)
                        {
                            Constants.ErrLogger.Debug(": [MapMstrPrdLst : HomeController] " + " Product list is received");
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(mstrPrdLst).ToString();
                            bool flag = JSONCollector.SaveJSONFile(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\" + mstrPrdLst.MonthRcrd_YearMonth + "\\" + "MasterProductList.txt", json);

                            if (flag)
                            {
                                cmrt.Comm_ErrorDesc = "Success";
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "API data incorrect";
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "Invalid Session";
                }
                
            }
            catch (Exception ex)
            {
                Constants.ErrLogger.Debug(": [MapMstrPrdLst : HomeController] " + ex.Message);
            }

            return cmrt;
        }

        [Route("POS/DAS4Export")]
        [HttpPost]
        public Comretvalues DAS4Export([FromBody] POSDAS4 dailyAnlys)
        {
            Comretvalues cmrt = new();
            try
            {
                if (dailyAnlys != null)
                {
                    if (dailyAnlys.SessionId == null)
                        cmrt.Comm_ErrorDesc = "Session token is not passed";


                    if (dailyAnlys.APIKey != null && dailyAnlys.SessionId != null)
                    {
                        if (dailyAnlys.APIKey == SessionCollector.APIKey && dailyAnlys.SessionId == SessionCollector.sessionToken)
                        {
                            Constants.ErrLogger.Debug(": [DAS4Export : HomeController] " + " Daily Analysis is received");
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(dailyAnlys).ToString();
                            bool flag = JSONCollector.SaveJSONFile(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\" + dailyAnlys.MonthRcrd_YearMonth + "\\" + "DailySaleAnaLysis.txt", json);

                            if (flag)
                            {
                                cmrt.Comm_ErrorDesc = "Success";
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "API data incorrect";
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "Invalid Session";
                }
               
            }
            catch (Exception ex)
            {
                Constants.ErrLogger.Debug(": [DAS4Export : HomeController] " + ex.Message);
            }

            return cmrt;
        }

        [Route("POS/PSExport")]
        [HttpPost]
        public Comretvalues PSExport([FromBody] POSPS periodSales)
        {
            Comretvalues cmrt = new();
            try
            {
                if (periodSales != null)
                {
                    if (periodSales.SessionId == null)
                        cmrt.Comm_ErrorDesc = "Session token is not passed";


                    if (periodSales.APIKey != null && periodSales.SessionId != null)
                    {
                        if (periodSales.APIKey == SessionCollector.APIKey && periodSales.SessionId == SessionCollector.sessionToken)
                        {
                            Constants.ErrLogger.Debug(": [PSExport : HomeController] " + " Period Sales is received");
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(periodSales).ToString();
                            bool flag = JSONCollector.SaveJSONFile(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\" + periodSales.MonthRcrd_YearMonth + "\\" + "ProductSales.txt", json);

                            if (flag)
                            {
                                cmrt.Comm_ErrorDesc = "Success";
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "API data incorrect";
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "Invalid Session";
                }
                
            }
            catch (Exception ex)
            {
                Constants.ErrLogger.Debug(": [PSExport : HomeController] " + ex.Message);
            }

            return cmrt;
        }

        [Route("POS/RFExport")]
        [HttpPost]
        public Comretvalues RFExport([FromBody] POSRA refillObj)
        {
            Comretvalues cmrt = new();
            try
            {
                if (refillObj != null)
                {
                    if (refillObj.SessionId == null)
                        cmrt.Comm_ErrorDesc = "Session token is not passed";


                    if (refillObj.APIKey != null && refillObj.SessionId != null)
                    {
                        if (refillObj.APIKey == SessionCollector.APIKey && refillObj.SessionId == SessionCollector.sessionToken)
                        {
                            Constants.ErrLogger.Debug(": [RFExport : HomeController] " + " Refill Activity is received");
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(refillObj).ToString();
                            bool flag = JSONCollector.SaveJSONFile(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\" + refillObj.MonthRcrd_YearMonth + "\\" + "RefilActivity.txt", json);

                            if (flag)
                            {
                                cmrt.Comm_ErrorDesc = "Success";
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "API data incorrect";
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "Invalid Session";
                }
            }
            catch (Exception ex)
            {
                Constants.ErrLogger.Debug(": [RFExport : HomeController] " + ex.Message);
            }

            return cmrt;
        }

        [Route("POS/DltEOMData")]
        [HttpPost]
        public Comretvalues DltEOMData([FromBody] SessionAuthentication dltObj)
        {
            Comretvalues cmrt = new();
            try
            {
                if (dltObj != null)
                {
                    if (dltObj.SessionId == null)
                        cmrt.Comm_ErrorDesc = "Session token is not passed";


                    if (dltObj.APIKey != null && dltObj.SessionId != null)
                    {
                        if (dltObj.APIKey == SessionCollector.APIKey && dltObj.SessionId == SessionCollector.sessionToken)
                        {
                            Constants.ErrLogger.Debug(": [DltEOMData : HomeController] " + " Delete EOM is requested");
                            string json = Newtonsoft.Json.JsonConvert.SerializeObject(dltObj).ToString();
                            bool flag = JSONCollector.DeletePeriodSalesData(ConfigReader.getBarConfig().AUTOREPORTPATH + SessionCollector.APIKey + "\\" + dltObj.MonthRcrd_YearMonth);

                            if (flag)
                            {
                                cmrt.Comm_ErrorDesc = "Success";
                            }
                            else
                            {
                                cmrt.Comm_ErrorDesc = "API data incorrect";
                            }
                        }
                        else
                        {
                            cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                        }
                    }
                    else
                    {
                        cmrt.Comm_ErrorDesc = "API key or Session Token is incorrect.";
                    }
                }
                else
                {
                    cmrt.Comm_ErrorDesc = "Invalid Session";
                }
            }
            catch (Exception ex)
            {
                Constants.ErrLogger.Debug(": [DltEOMData : HomeController] " + ex.Message);
            }

            return cmrt;
        }
    }

}

