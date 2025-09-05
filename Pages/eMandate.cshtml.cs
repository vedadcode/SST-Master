using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace iSoftScienceTech.Pages
{
    public class eMandateModel : PageModel
    {
        public void OnGet()
        {
            // Retrieve data from Azure SQL database here.
        
        /*using (SqlConnection conn = new SqlConnection("YourConnectionString"))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM YourTable", conn))
            {
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Process data here.
                }
            }
        }*/
        }
    }
}