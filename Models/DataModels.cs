using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iSoftScienceTech.Models
{
    public class DataModels
    {

    }

    public class GetuserDetailsInfo
    {
        public string Utilcode { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public string Customer_Name { get; set; } = string.Empty;
        public string Customer_TelNo { get; set; } = string.Empty;
        public string Customer_Mobile { get; set; } = string.Empty;
        public string Customer_EmailId { get; set; } = string.Empty;
        public string Customer_DebitAmount { get; set; } = string.Empty;
        public byte[] CLHB_UserProfile { get; set; } = { 0x01, 0x02, 0x03 };
        public string UserID { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string InstitutionID { get; set; } = string.Empty;
        public string InstitutionName { get; set; } = string.Empty;
        public string AccountNo { get; set; } = string.Empty;
        public string AccountHolderName { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string IFSCCode { get; set; } = string.Empty;
        public string CorporateID { get; set; } = string.Empty;
        public string CorporateName { get; set; } = string.Empty;
        public string AdditionalDetails { get; set; } = string.Empty;
    }

    public class FillUserInfo
    {
        public string Utilcode { get; set; } = string.Empty;
        public string ShortCode { get; set; } = string.Empty;
        public string Customer_Name { get; set; } = string.Empty;
        public string Customer_TelNo { get; set; } = string.Empty;
        public string Customer_Mobile { get; set; } = string.Empty;
        public string Customer_EmailId { get; set; } = string.Empty;
        public string Customer_DebitAmount { get; set; } = string.Empty;
        public byte[] CLHB_UserProfile { get; set; } = { 0x01, 0x02, 0x03 };
        public string UserID { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string InstitutionID { get; set; } = string.Empty;
        public string InstitutionName { get; set; } = string.Empty;
        public string AccountNo { get; set; } = string.Empty;
        public string AccountHolderName { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        //public List<BankInfo>? lstBankInfo { get; set; }
        public string IFSCCode { get; set; } = string.Empty;
        public string CorporateID { get; set; } = string.Empty;
        public string CorporateName { get; set; } = string.Empty;
        public string AdditionalDetails { get; set; } = string.Empty;

        //===================Added for User details on Page============//        
        public string Sub_UserId { get; set; } = string.Empty;//-- Class in case of School         
        public string Sub_UserName { get; set; } = string.Empty;//---- Student Name in case of School       
        public string Purpose { get; set; } = string.Empty;

        //================= Mandate Submit==============//
        public string MandateID { get; set; } = string.Empty;
        public string UMRNNumber { get; set; } = string.Empty;
        public string MsgId { get; set; } = string.Empty;
        public string CheckSum { get; set; } = string.Empty;
        public string Customer_AccountNo { get; set; } = string.Empty;
        public string Customer_StartDate { get; set; } = string.Empty;
        public string Customer_ExpiryDate { get; set; } = string.Empty;
        public string Customer_MaxAmount { get; set; } = string.Empty;
        public string Customer_DebitFrequency { get; set; } = string.Empty;
        public string Customer_SequenceType { get; set; } = string.Empty;
        public string Customer_Reference1 { get; set; } = string.Empty;
        public string Customer_Reference2 { get; set; } = string.Empty;
        public string Customer_InstructedMemberId { get; set; } = string.Empty;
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
        public string TransactionStatus { get; set; } = "Requested";
        public string SelectedUsrId { get; set; } = string.Empty;
    }




    public static class MandateModelInfo
    {
        public static string MandateID { get; set; } = string.Empty;
        public static string MsgId { get; set; } = string.Empty;
        public static string CheckSum { get; set; } = string.Empty;
        public static string Utilcode { get; set; } = string.Empty;
        public static string ShortCode { get; set; } = string.Empty;
        public static string Merchant_PartyName { get; set; } = string.Empty;
        public static string Merchant_Category_Code { get; set; } = string.Empty;
        public static string Merchant_Category_Desc { get; set; } = string.Empty;
        public static string Merchant_CreditorName { get; set; } = string.Empty;
        public static string Merchant_CreditorAccountNo { get; set; } = string.Empty;
        public static string Customer_Name { get; set; } = string.Empty;
        public static string Customer_TelNo { get; set; } = string.Empty;
        public static string Customer_Mobile { get; set; } = string.Empty;
        public static string Customer_EmailId { get; set; } = string.Empty;
        public static string Customer_AccountNo { get; set; } = string.Empty;
        public static string Customer_StartDate { get; set; } = string.Empty;
        public static string Customer_ExpiryDate { get; set; } = string.Empty;
        public static string Customer_DebitAmount { get; set; } = string.Empty;
        public static string Customer_MaxAmount { get; set; } = string.Empty;
        public static string Customer_DebitFrequency { get; set; } = string.Empty;
        public static string Customer_SequenceType { get; set; } = string.Empty;
        public static string IFSCCode { get; set; } = string.Empty;
        public static string Customer_Reference1 { get; set; } = string.Empty;
        public static string Customer_Reference2 { get; set; } = string.Empty;
        public static string Customer_InstructedMemberId { get; set; } = string.Empty;
        public static string Channel { get; set; } = string.Empty;
        public static string Filler1 { get; set; } = string.Empty;
        public static string Filler2 { get; set; } = string.Empty;
        public static string Filler3 { get; set; } = string.Empty;
        public static string Filler4 { get; set; } = string.Empty;
        public static string Filler5 { get; set; } = string.Empty;
        public static string Filler6 { get; set; } = string.Empty;
        public static string Filler7 { get; set; } = string.Empty;
        public static string Filler8 { get; set; } = string.Empty;
        public static string Filler9 { get; set; } = string.Empty;
        public static string Filler10 { get; set; } = string.Empty;
        public static string TranDate { get; set; } = string.Empty;
        public static string TranStatus { get; set; } = string.Empty;
        public static string RecordStatus { get; set; } = string.Empty;
        public static string InsertedDate { get; set; } = string.Empty;
        public static string InsertedBy { get; set; } = string.Empty;
        public static string UpdatedDate { get; set; } = string.Empty;
        public static string UpdatedBy { get; set; } = string.Empty;

    }

    public class SubmitParamsInfo
    {
        public string SelectedUserId { get; set; } = string.Empty;
        public string StartDate { get; set; } = string.Empty;
        public string EndDate { get; set; } = string.Empty;
        public string AccountHolderName { get; set; } = string.Empty;
        public string AccountNo { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string IfscCode { get; set; } = string.Empty;
        public string VerficationMode { get; set; } = string.Empty;
    }

    public class BankInfo
    {
        public string BANKID { get; set; } = string.Empty;
        public string BANKNAME { get; set; } = string.Empty;
    }


}

