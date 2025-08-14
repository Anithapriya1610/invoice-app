using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using InvoiceApp.Services;
using InvoiceApp.Models;
using System.Linq;
namespace InvoiceApp.Pages.Invoices
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext context;
        public List<Invoice> invoiceList = new();
        public IndexModel(ApplicationDbContext context)
        {
            this.context = context;
        }
        public void OnGet()
        {
            invoiceList = context.Invoices
                        .OrderByDescending(i => i.Id)
                        .ToList();
        }
    }
}
