using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.IO;
using System;
using System.Data;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel; // For .xlsx files
using iSoftScienceTech.Models;
using iSoftScienceTech.Data;
using Microsoft.Data.SqlClient;

namespace iSoftScienceTech.Pages.Admin
{
    public class UploadEntityModel : PageModel
    {

        private readonly DatabaseContext _DatabaseContext;
        private readonly ILogger _logger;

        public UploadEntityModel(DatabaseContext DatabaseContext,ILogger<UploadEntityModel> logger)
        {
            _DatabaseContext = DatabaseContext;
            _logger = logger;
        }
        [BindProperty]
        public IFormFile UploadedExcelFile { get; set; }
        public string ActionResultMessage { get; private set; }



        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (UploadedExcelFile == null || UploadedExcelFile.Length <= 0)
            {
                // Handle invalid file
                // Set appropriate error message
                return Page();
            }

            try
            {
                using (var stream = new FileStream(UploadedExcelFile.FileName, FileMode.Open))
                {
                    IWorkbook workbook = new XSSFWorkbook(stream); // For .xlsx files
                    ISheet sheet = workbook.GetSheetAt(0); // Assuming the first sheet

                    // Read data from the sheet
                    DataTable dt = new DataTable();
                    IRow headerRow = sheet.GetRow(0);
                    int cellCount = headerRow.LastCellNum;

                    // Create columns in DataTable based on header row
                    for (int i = 0; i < cellCount; i++)
                    {
                        dt.Columns.Add(headerRow.GetCell(i).StringCellValue);
                    }

                    // Read data rows
                    for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                    {
                        IRow dataRow = sheet.GetRow(rowIndex);
                        DataRow newRow = dt.NewRow();

                        for (int colIndex = 0; colIndex < cellCount; colIndex++)
                        {
                            newRow[colIndex] = dataRow.GetCell(colIndex)?.ToString();
                        }

                        dt.Rows.Add(newRow);
                    }                                

                    //For Loading feed to table//
                    LoadFeed(dt);

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Exception from Upload Entity for worsheet processing!", ex);
            }

            return Page();
        }

        public void LoadFeed(DataTable fileDate)
        {
            try
            {
                foreach (DataRow row in fileDate.Rows)
                {
                    string query = "[dbo].[usp_InsertUserProfile]";
                    var parameters = new[]
                    {
                        new SqlParameter("@UserID",row[1].ToString()),
                        new SqlParameter("@Name", row[3].ToString()),
                        new SqlParameter("@Email",row[6].ToString()),
                        new SqlParameter("@PhoneNumber1", row[4].ToString()),
                        new SqlParameter("@PhoneNumber2", row[5].ToString()),
                        new SqlParameter("@Address",""),
                        new SqlParameter("@Amount",row[8].ToString()),
                        new SqlParameter("@InstitutionID", row[0].ToString()),
                        new SqlParameter("@AdditionalDetails", row[2].ToString()+"|"+ row[7].ToString())
                    };

                    _DatabaseContext.FeedDataSPROC_SQLDB(query, parameters);
                    ActionResultMessage="Entity File Uploaded Successfully!!";                 

                }
            }
            catch (System.Exception ex)
            {
                ActionResultMessage="Upload Error: Entity File Fail to Load!!"; 
                _logger.LogError("{0}: Exception from Entity File Upload- {1}", DateTime.UtcNow.ToLongTimeString(), ex.Message);                                
                
            }

        }


    }
}
