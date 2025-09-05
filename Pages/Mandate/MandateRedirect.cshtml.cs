using System.Dynamic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using iSoftScienceTech.Data;

namespace iSoftScienceTech.Pages.Mandate
{
    public class MandateRedirectModel : PageModel
    {

        const string SessionKeyFormData = "_FormData";
        public string EncryptedUtilCode { get; set; } = string.Empty;
        public string EncryptedShortCode { get; set; } = string.Empty;
        public string MerchantCategoryCode { get; set; } = string.Empty;
        public string EncryptedChecksum { get; set; } = string.Empty;
        public string MsgId { get; set; } = string.Empty; //set this on run time

        public string EncryptedCustomerName { get; set; } = string.Empty;
        public string EncryptedCustomerTelephoneNo { get; set; } = string.Empty;
        public string EncryptedCustomerEmailId { get; set; } = string.Empty;
        public string EncryptedCustomerMobile { get; set; } = string.Empty;
        public string EncryptedCustomerAccountNo { get; set; } = string.Empty;
        public string CustomerStartDate { get; set; } = string.Empty;
        public string CustomerExpiryDate { get; set; } = string.Empty;
        public string CustomerDebitAmount { get; set; } = string.Empty;
        public string CustomerMaxAmount { get; set; } = string.Empty;
        public string CustomerDebitFrequency { get; set; } = string.Empty;
        public string CustomerSequenceType { get; set; } = string.Empty;
        public string CustomerIFSC { get; set; } = string.Empty;
        public string EncryptedCustomerRef1 { get; set; } = string.Empty;
        public string EncryptedCustomerRef2 { get; set; } = string.Empty;

        public string Channel { get; set; } = string.Empty;
        public string Filler1 { get; set; } = string.Empty;
        public string Filler2 { get; set; } = string.Empty;
        public string Filler3 { get; set; } = string.Empty;
        public string Filler4 { get; set; } = string.Empty;
        public string Filler5 { get; set; } = string.Empty;
        public string Filler6 { get; set; } = string.Empty;
        public string Filler7 { get; set; } = string.Empty;
        public string Filler8 { get; set; } = string.Empty;
        public string Filler9 { get; set; } = string.Empty;
        public string Filler10 { get; set; } = string.Empty;

        public Dictionary<string, string> formData { get; set; }

       /* public void OnGet(Dictionary<string, string> formData)
        {
            if (formData != null)
            {
                EncryptedUtilCode = formData.GetValueOrDefault("encryptedUtilCode").ToLower();
                EncryptedShortCode = formData.GetValueOrDefault("encryptedShortCode").ToLower();
                MerchantCategoryCode = formData.GetValueOrDefault("merchantCategoryCode");
                EncryptedChecksum = formData.GetValueOrDefault("encryptedChecksum").ToLower();
                MsgId = formData.GetValueOrDefault("msgId");

                EncryptedCustomerName = formData.GetValueOrDefault("encryptedCustomerName").ToLower();
                EncryptedCustomerTelephoneNo = formData.GetValueOrDefault("encryptedCustomerTelephoneNo");//formData.GetValueOrDefault("encryptedCustomerTelephoneNo").GetValueOrDefault();
                EncryptedCustomerEmailId = formData.GetValueOrDefault("encryptedCustomerEmailId").ToLower();
                EncryptedCustomerMobile = formData.GetValueOrDefault("encryptedCustomerMobile").ToLower();
                EncryptedCustomerAccountNo = formData.GetValueOrDefault("encryptedCustomerAccountNo").ToLower();
                CustomerStartDate = formData.GetValueOrDefault("customerStartDate");
                CustomerExpiryDate = formData.GetValueOrDefault("customerExpiryDate");
                CustomerDebitAmount = formData.GetValueOrDefault("customerDebitAmount");
                CustomerMaxAmount = formData.GetValueOrDefault("customerMaxAmount");
                CustomerDebitFrequency = formData.GetValueOrDefault("customerDebitFrequency");
                CustomerSequenceType = formData.GetValueOrDefault("customerSequenceType");
                CustomerIFSC = string.Empty;
                EncryptedCustomerRef1 = string.Empty;
                EncryptedCustomerRef2 = string.Empty;

                Channel = formData.GetValueOrDefault("channel");
                Filler1 = string.Empty;
                Filler2 = string.Empty;
                Filler3 = string.Empty;
                Filler4 = string.Empty;
                Filler5 = formData.GetValueOrDefault("filler5");
                Filler6 = string.Empty;
                Filler7 = string.Empty;
                Filler8 = string.Empty;
                Filler9 = string.Empty;
                Filler10 = string.Empty;
            }
        }*/

        

        public void OnGet()
        {

            if (HttpContext.Session.Get<Dictionary<string, string>>(SessionKeyFormData) != default)
            {
                formData = HttpContext.Session.Get<Dictionary<string, string>>(SessionKeyFormData);
            }

            if (formData != null)
            {
                EncryptedUtilCode = formData.GetValueOrDefault("encryptedUtilCode").ToLower();
                EncryptedShortCode = formData.GetValueOrDefault("encryptedShortCode").ToLower();
                MerchantCategoryCode = formData.GetValueOrDefault("merchantCategoryCode");
                EncryptedChecksum = formData.GetValueOrDefault("encryptedChecksum").ToLower();
                MsgId = formData.GetValueOrDefault("msgId");

                EncryptedCustomerName = formData.GetValueOrDefault("encryptedCustomerName").ToLower();
                EncryptedCustomerTelephoneNo = formData.GetValueOrDefault("encryptedCustomerTelephoneNo");//formData.GetValueOrDefault("encryptedCustomerTelephoneNo").GetValueOrDefault();
                EncryptedCustomerEmailId = formData.GetValueOrDefault("encryptedCustomerEmailId").ToLower();
                EncryptedCustomerMobile = formData.GetValueOrDefault("encryptedCustomerMobile").ToLower();
                EncryptedCustomerAccountNo = formData.GetValueOrDefault("encryptedCustomerAccountNo").ToLower();
                CustomerStartDate = formData.GetValueOrDefault("customerStartDate");
                CustomerExpiryDate = formData.GetValueOrDefault("customerExpiryDate");
                CustomerDebitAmount = formData.GetValueOrDefault("customerDebitAmount");
                CustomerMaxAmount = formData.GetValueOrDefault("customerMaxAmount");
                CustomerDebitFrequency = formData.GetValueOrDefault("customerDebitFrequency");
                CustomerSequenceType = formData.GetValueOrDefault("customerSequenceType");
                CustomerIFSC = formData.GetValueOrDefault("CustomerIFSC");;
                EncryptedCustomerRef1 = string.Empty;
                EncryptedCustomerRef2 = string.Empty;

                Channel = formData.GetValueOrDefault("channel");
                Filler1 = string.Empty;
                Filler2 = string.Empty;
                Filler3 = string.Empty;
                Filler4 = string.Empty;
                Filler5 = formData.GetValueOrDefault("filler5");
                Filler6 = string.Empty;
                Filler7 = string.Empty;
                Filler8 = string.Empty;
                Filler9 = string.Empty;
                Filler10 = string.Empty;
            }
        }

        /*public IActionResult OnPost()
        {
            return Redirect("/Mandate/BankResponse");
        }*/

    }
}