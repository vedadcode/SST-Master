using Microsoft.AspNetCore.Mvc.RazorPages;
using iSoftScienceTech.Models;
using iSoftScienceTech.Data;
using NPOI.SS.Formula.Functions;
using Microsoft.Data.SqlClient;

namespace iSoftScienceTech.Pages
{
    public class BankResponseModel : PageModel
    {

        private readonly ILogger<BankResponseModel> _logger;
        public string? MandateID { get; set; } = string.Empty;
        const string SessionKeyMandateID = "_MandateID";
        private readonly IConfiguration _configuration;
        public BankResponseModel(IConfiguration configuration, ILogger<BankResponseModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public void OnPost()
        {
            // Enable CORS for all origins
            Response.Headers.Append("Access-Control-Allow-Origin", "*");
            // Retrieve the values from the form
            var checkSumVal = Request.Form["CheckSumVal"];
            var mandateRespDoc = Request.Form["MandateRespDoc"];

            // Process the data (you can parse the JSON if needed)
            Console.WriteLine($"Received a post request. CheckSumVal: {checkSumVal}, MandateRespDoc: {mandateRespDoc}");

            if (string.IsNullOrEmpty(checkSumVal))
                checkSumVal = string.Empty;

            if (string.IsNullOrEmpty(mandateRespDoc))
                mandateRespDoc = string.Empty;

            // Handle the MandateRespDoc JSON response
            try
            {
                var json = Newtonsoft.Json.JsonConvert.DeserializeObject<MandateResponse>(mandateRespDoc);
                if (json.Status == "Success")
                {
                    // Mandate submitted successfully                    
                    Console.WriteLine("Mandate submitted successfully at Bank!");
                    DBLoadMandateRequestStatusUpdate(json.Status, checkSumVal, mandateRespDoc);
                }
                else if (json.Status == "Failed")
                {
                    // Mandate submission failed
                    Console.WriteLine($"Mandate submission failed. Error Code: {json.Errors[0].Error_Code}, Error Message: {json.Errors[0].Error_Message}");
                    DBLoadMandateRequestStatusUpdate(json.Status, checkSumVal, mandateRespDoc);
                }
                else
                {
                    // Unknown status received
                    Console.WriteLine("Unknown status received.");
                }
            }
            catch (Newtonsoft.Json.JsonException)
            {
                // Error parsing JSON
                _logger.LogError("Error parsing MandateRespDoc JSON.");
            }
        }


        // Method for inserting Mandate Request into table
        public void DBLoadMandateRequestStatusUpdate(string ResponseStatus, string checkSumVal, string mandateRespDoc)
        {
            if (!string.IsNullOrEmpty(ResponseStatus))
            {
                try
                {

                    string query = "[dbo].[usp_UpdateMandateRequestStatus]";

                    if (HttpContext.Session.Get<string>(SessionKeyMandateID) != default)
                    {
                        MandateID = HttpContext.Session.Get<string>(SessionKeyMandateID);
                        var parameters = new[]
                        {
                            new SqlParameter("@MandateID", MandateID),
                            new SqlParameter("@TransactionStatus", ResponseStatus),
                            new SqlParameter("@Bank_Response_CheckSum", checkSumVal),
                            new SqlParameter("@Bank_Response_Doc", mandateRespDoc),
                         };
                        DatabaseContext DBCnt = new DatabaseContext(_configuration);
                        DBCnt.FeedDataSPROC_SQLDB(query, parameters);

                    }
                    else
                    {
                        _logger.LogError("{0}: Exception from Mandate Request Bank Response Page to DB Mandate Id from session is missing!", DateTime.UtcNow.ToLongTimeString());
                    }

                }
                catch (System.Exception ex)
                {
                    _logger.LogError("{0}: Exception from Mandate Request Bank Response Page to DB! {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);
                }
            }
        }

    }

    public class MandateResponse
    {
        public string Status { get; set; }
        public string MsgId { get; set; }
        public string RefId { get; set; }
        public List<ErrorInfo> Errors { get; set; }
        // Other properties as needed
    }

    public class ErrorInfo
    {
        public string Error_Code { get; set; }
        public string Error_Message { get; set; }
    }
}