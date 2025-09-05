using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using iSoftScienceTech.Models;
using iSoftScienceTech.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
//using NPOI.SS.Formula.Functions;


namespace iSoftScienceTech.Pages.Mandate
{
    public class MandateModel : PageModel
    {
        const string SessionKeyUserInfo = "_UserInfo";
        const string SessionKeyUserInfoList = "_UserInfoList";
        const string SessionKeyMobileNo = "_MobileNo";
        const string SessionKeyCLHB = "_CLHB";
        const string SessionKeyMandateID = "_MandateID";
        const string SessionKeyFormData = "_FormData";
        const string SessionKeyBankList = "_BankList";
        private readonly IConfiguration _configuration;
        private readonly string _encryptionKey = string.Empty;
        private readonly string _Utilcode = string.Empty;
        private readonly string _ShortCode = string.Empty;
        private readonly string _MerchantCategoryCode = string.Empty;
        private readonly string _InstType = string.Empty;
        private readonly string _Purpose = string.Empty;
        private readonly ILogger _logger;
        List<GetuserDetailsInfo>? lstGetUserDetails = new List<GetuserDetailsInfo>();
        FillUserInfo? fillInfo = new FillUserInfo();
        List<FillUserInfo> lstfillInfo = new List<FillUserInfo>();
        //public List<SelectListItem> Options { get; set; }
        public List<BankInfo>? lstBankInfo = new List<BankInfo>();

        public MandateModel(IConfiguration configuration, ILogger<MandateModel> logger)
        {
            _configuration = configuration;
            _encryptionKey = _configuration["Encryption:Key"];
            _Utilcode = _configuration["ConfigCodes:UtilCode"];
            _ShortCode = _configuration["ConfigCodes:ShortCode"];
            _MerchantCategoryCode = _configuration["ConfigCodes:MerchantCategoryCode"];
            _InstType = _configuration["ConfigCodes:InstType"];
            _Purpose = _configuration["ConfigCodes:Purpose"];
            _logger = logger;
        }
        public string? Customer_Mobile { get; set; } = string.Empty;

        public Dictionary<string, string> formdata { get; set; }

        public void AdmSelectList(string userId)
        {
            List<GetuserDetailsInfo>? lstUser = HttpContext.Session.Get<List<GetuserDetailsInfo>>(SessionKeyUserInfoList);
            if (lstUser != null && lstUser.Count > 0)
            {
                GetuserDetailsInfo? gtinfo = lstUser.FirstOrDefault(row => row.UserID == userId);
                if (gtinfo != null)
                {
                    FillUserDetails(gtinfo); //--- For filling user details post UserId select in Dropdown----//
                    if (HttpContext.Session.Get<FillUserInfo>(SessionKeyUserInfo) != default)
                        HttpContext.Session.Remove("SessionKeyUserInfo");
                    HttpContext.Session.Set<FillUserInfo>(SessionKeyUserInfo, fillInfo);
                }
            }
        }

        public void FillUserDetails(GetuserDetailsInfo info)
        {

            fillInfo.CLHB_UserProfile = info.CLHB_UserProfile;
            fillInfo.UserID = info.UserID;
            string[] subValAddDetails = info.AdditionalDetails.Split('|');
            fillInfo.Sub_UserId = subValAddDetails[1];
            fillInfo.Sub_UserName = subValAddDetails[0];
            fillInfo.Customer_DebitAmount = info.Customer_DebitAmount;
            fillInfo.Customer_Name = info.Customer_Name;
            fillInfo.Purpose = _configuration["ConfigCodes:Purpose"];
            fillInfo.InstitutionID = info.InstitutionID;
            fillInfo.CorporateID = info.CorporateID;
            fillInfo.InstitutionName = info.InstitutionName;
            fillInfo.Customer_TelNo = info.Customer_TelNo;
            fillInfo.Customer_EmailId = info.Customer_EmailId;
            fillInfo.Customer_Mobile = info.Customer_Mobile;
            fillInfo.Customer_AccountNo = info.AccountNo;
            fillInfo.AccountNo = info.AccountNo;
            fillInfo.Customer_MaxAmount = string.Empty;
            fillInfo.Customer_DebitAmount = info.Customer_DebitAmount;
            fillInfo.AccountType = info.AccountType;
            fillInfo.BankName = info.BankName;
            fillInfo.AccountHolderName = info.AccountHolderName;
            fillInfo.IFSCCode = info.IFSCCode;
            fillInfo.Customer_DebitFrequency = "MNTH";
            fillInfo.Customer_SequenceType = "RCUR";
            fillInfo.Customer_Reference1 = "";
            fillInfo.Customer_Reference2 = "";
            fillInfo.TransactionStatus = "Requested";
            fillInfo.Channel = "Net";
            fillInfo.Filler5 = "S";
            fillInfo.Filler6 = ""; //===== Write code to get the code====//           

        }

        // Method for getting user details with institution from DB
        public void GetUserDetailsByPhone()
        {
            try
            {
                if (HttpContext.Session.Get<string>(SessionKeyMobileNo) != default)
                {
                    Customer_Mobile = HttpContext.Session.Get<string>(SessionKeyMobileNo);

                    string query = "[dbo].[usp_GetMandateUserDetailsByPhone]";
                    var parameters = new[]
                    {
                    new SqlParameter("@PhoneNo", Customer_Mobile)
                    };

                    DatabaseContext DBCnt = new DatabaseContext(_configuration);
                    lstGetUserDetails = DBCnt.GetDataSPROC_SQLDB<GetuserDetailsInfo>(query, parameters);

                    //----- For filling user details into Session--------//
                    if (HttpContext.Session.Get<List<GetuserDetailsInfo>>(SessionKeyUserInfoList) != default)
                    {
                        HttpContext.Session.Remove("SessionKeyUserInfoList");
                    }
                    HttpContext.Session.Set<List<GetuserDetailsInfo>>(SessionKeyUserInfoList, lstGetUserDetails);
                }
            }
            catch (System.Exception ex)
            {
                _logger.LogError("{0}: Exception from Mandate Request User Details Search! {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);
            }
        }

        // Method for inserting Mandate Request into table
        public void DBLoadMandateRequest()
        {
            if (fillInfo != null)
            {
                try
                {
                    string query = "[dbo].[usp_InsertMandateRequest]";

                    var parameters = new[]
                    {
                    new SqlParameter("@MandateID", fillInfo.MandateID),
                    new SqlParameter("@UMRNNumber", fillInfo.UMRNNumber),
                    new SqlParameter("@Purpose", fillInfo.Purpose),
                    new SqlParameter("@InstitutionID", fillInfo.InstitutionID),
                    new SqlParameter("@CorporateID", fillInfo.CorporateID),
                    new SqlParameter("@CLHB_UserProfile", fillInfo.CLHB_UserProfile),
                    new SqlParameter("@MsgId", fillInfo.MsgId),
                    new SqlParameter("@CheckSum", fillInfo.CheckSum),
                    new SqlParameter("@Customer_StartDate", fillInfo.Customer_StartDate),
                    new SqlParameter("@Customer_ExpiryDate", fillInfo.Customer_ExpiryDate),
                    new SqlParameter("@Customer_DebitAmount", fillInfo.Customer_DebitAmount),
                    new SqlParameter("@Customer_MaxAmount", fillInfo.Customer_MaxAmount),
                    new SqlParameter("@Customer_DebitFrequency", fillInfo.Customer_DebitFrequency),
                    new SqlParameter("@Customer_SequenceType", fillInfo.Customer_SequenceType),
                    new SqlParameter("@Customer_Reference1", fillInfo.Customer_Reference1),
                    new SqlParameter("@Customer_Reference2", fillInfo.Customer_Reference2),
                    new SqlParameter("@Channel", fillInfo.Channel),
                    new SqlParameter("@Filler1", fillInfo.Filler1),
                    new SqlParameter("@Filler2", fillInfo.Filler2),
                    new SqlParameter("@Filler3", fillInfo.Filler3),
                    new SqlParameter("@Filler4", fillInfo.Filler4),
                    new SqlParameter("@Filler5", fillInfo.Filler5),
                    new SqlParameter("@Filler6", fillInfo.Filler6),
                    new SqlParameter("@Filler7", fillInfo.Filler7),
                    new SqlParameter("@Filler8", fillInfo.Filler8),
                    new SqlParameter("@Filler9", fillInfo.Filler9),
                    new SqlParameter("@Filler10", fillInfo.Filler10),
                    new SqlParameter("@TransactionStatus", fillInfo.TransactionStatus),
                    new SqlParameter("@AccountHolderName", fillInfo.AccountHolderName),
                    new SqlParameter("@AccountNo", fillInfo.AccountNo),
                    new SqlParameter("@AccountType", fillInfo.AccountType),
                    new SqlParameter("@BankName", fillInfo.BankName),
                    new SqlParameter("@IFSCCode", fillInfo.IFSCCode)
                };

                    DatabaseContext DBCnt = new DatabaseContext(_configuration);
                    DBCnt.FeedDataSPROC_SQLDB(query, parameters);
                }
                catch (System.Exception ex)
                {
                    _logger.LogError("{0}: Exception from Mandate Request Load to DB! {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);
                }
            }
        }

        public void GetBankList()
        {
            if (HttpContext.Session.Get<string[]>(SessionKeyBankList) == default)
            {
                try
                {
                    string query = "[dbo].[GetLiveBankList]";
                    var parameters = new[]
                    {
                        new SqlParameter("@Flag", "active"),

                    };
                    DatabaseContext DBCnt = new DatabaseContext(_configuration);
                    lstBankInfo = DBCnt.GetDataSPROC_SQLDB<BankInfo>(query, parameters);

                    HttpContext.Session.Set<List<BankInfo>>(SessionKeyBankList, lstBankInfo);

                }
                catch (Exception ex)
                {
                    _logger.LogError("{0}: Exception from Mandate OnGet- {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);
                }
            }
        }


        public IActionResult OnPostSearch([FromBody] string mobileNumber)
        {
            // Fetch user details based on mobile number
            Customer_Mobile = mobileNumber;
            if (HttpContext.Session.Get<string>(SessionKeyMobileNo) != default)
                HttpContext.Session.Remove("SessionKeyMobileNo");

            HttpContext.Session.Set<string>(SessionKeyMobileNo, Customer_Mobile);

            GetUserDetailsByPhone();
            var userGetList = HttpContext.Session.Get<List<GetuserDetailsInfo>>(SessionKeyUserInfoList);
            return new JsonResult(userGetList);
        }

        public IActionResult OnPostUserDetails([FromBody] string selectedUserId)
        {
            // Fetch user details based on userId
            AdmSelectList(selectedUserId);
            var userDetails = fillInfo;
            return new JsonResult(userDetails);

        }

        public IActionResult OnPostBankList([FromBody] string selectedUserId)
        {
            // Fetch BankName list
            if (HttpContext.Session.Get<List<BankInfo>>(SessionKeyBankList) != default)
                lstBankInfo = HttpContext.Session.Get<List<BankInfo>>(SessionKeyBankList);
            else
                GetBankList();
            var lstBank = lstBankInfo;
            return new JsonResult(lstBank);

        }

        public IActionResult OnPostMandateRequestInsert([FromBody] SubmitParamsInfo paramsinfo)
        {
            _logger.LogInformation("{DT}: Mandate page OnPost Method called.", DateTime.UtcNow.ToLongTimeString());
            var encryptionHelper = new AesEncryptionHelper(_encryptionKey, _encryptionKey);

            if (HttpContext.Session.Get<FillUserInfo>(SessionKeyUserInfo) != default)
            {
                fillInfo = HttpContext.Session.Get<FillUserInfo>(SessionKeyUserInfo);
            }

            if (fillInfo != null)
            {
                fillInfo.MsgId = DateTime.Now.ToString("ddMMyyyyHHmmssfff");
                fillInfo.MandateID = fillInfo.MsgId;
                //----- For filling MeesageID into Session--------//
                if (HttpContext.Session.Get<string>(SessionKeyMandateID) != default)
                    HttpContext.Session.Remove("SessionKeyFormData");
                HttpContext.Session.Set<string>(SessionKeyMandateID, fillInfo.MandateID);

                fillInfo.Customer_StartDate = paramsinfo.StartDate;
                fillInfo.Customer_ExpiryDate = paramsinfo.EndDate;
                fillInfo.AccountHolderName = paramsinfo.AccountHolderName;
                fillInfo.AccountNo = paramsinfo.AccountNo;
                fillInfo.Customer_AccountNo = paramsinfo.AccountNo;
                fillInfo.AccountType = paramsinfo.AccountType;
                fillInfo.BankName = paramsinfo.BankName;
                fillInfo.IFSCCode = paramsinfo.IfscCode;
                fillInfo.Channel = paramsinfo.VerficationMode;
                fillInfo.Filler5 = (paramsinfo.AccountType == "Savings") ? "S" : "C";
                fillInfo.CheckSum = encryptionHelper.GenerateChecksum(encryptionHelper.Encrypt(fillInfo.Customer_AccountNo), fillInfo.Customer_StartDate, fillInfo.Customer_ExpiryDate, fillInfo.Customer_DebitAmount, fillInfo.Customer_MaxAmount);

                // Add to Dictionary and Encrypt fields as needed
                //Dictionary<string, string> formdata = new Dictionary<string, string>
                formdata = new Dictionary<string, string>
            {
                { "encryptedUtilCode", encryptionHelper.Encrypt(_Utilcode)},
                { "encryptedShortCode", encryptionHelper.Encrypt(_ShortCode) },
                { "merchantCategoryCode", _MerchantCategoryCode },
                { "encryptedChecksum", fillInfo.CheckSum },
                { "msgId", fillInfo.MsgId },
                { "encryptedCustomerName", encryptionHelper.Encrypt(fillInfo.AccountHolderName)},
                { "encryptedCustomerTelephoneNo", encryptionHelper.Encrypt(fillInfo.Customer_TelNo)}, //Later change to Customer_TelNo
                { "encryptedCustomerEmailId", encryptionHelper.Encrypt(fillInfo.Customer_EmailId) },
                { "encryptedCustomerMobile", encryptionHelper.Encrypt(fillInfo.Customer_Mobile)},
                { "encryptedCustomerAccountNo", encryptionHelper.Encrypt(fillInfo.Customer_AccountNo)},
                { "customerStartDate", fillInfo.Customer_StartDate },
                { "customerExpiryDate", fillInfo.Customer_ExpiryDate },
                { "customerDebitAmount", fillInfo.Customer_DebitAmount },
                { "customerMaxAmount", fillInfo.Customer_MaxAmount},
                { "customerDebitFrequency", fillInfo.Customer_DebitFrequency },
                { "customerSequenceType", fillInfo.Customer_SequenceType },
                { "CustomerIFSC", fillInfo.IFSCCode },
                { "channel", fillInfo.Channel },
                { "filler5", fillInfo.Filler5 },
                { "filler6", fillInfo.Filler6 }
            };

                try
                {
                    if (HttpContext.Session.Get<FillUserInfo>(SessionKeyUserInfo) != default)
                        HttpContext.Session.Remove("SessionKeyUserInfo");
                    HttpContext.Session.Set<FillUserInfo>(SessionKeyUserInfo, fillInfo);

                    DBLoadMandateRequest(); // Method Call for inserting Mandate Request into table
                    //----- For filling FormData Dictionary to Bank Redirect details into Session--------//
                    if (HttpContext.Session.Get<Dictionary<string, string>>(SessionKeyFormData) != default)
                    {
                        HttpContext.Session.Remove("SessionKeyFormData");
                    }
                    HttpContext.Session.Set<Dictionary<string, string>>(SessionKeyFormData, formdata);

                    //return RedirectToPage("/Mandate/MandateRedirect", formdata);
                    return new JsonResult(fillInfo.MandateID);
                }
                catch (Exception ex)
                {
                    _logger.LogError("{0}: Exception from Mandate Insert- {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);
                    return RedirectToPage("/Error");
                }

            }
            else
                return new JsonResult("Mandate Request Intrupted!!");
        }


    }
}
