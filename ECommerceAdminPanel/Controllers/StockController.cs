using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Hangfire;
using ECommerceAdminPanel.Business.Services.Abstract;
using ECommerceAdminPanel.Entities.Models;
using System.Threading.Tasks;

namespace ECommerceAdminPanel.Web.Controllers
{
    public class StockController : Controller
    {
        private readonly IStockService _stockService;
        private readonly IProductService _productService;

        public StockController(IStockService stockService, IProductService productService)
        {
            _stockService = stockService;
            _productService = productService;
        }

        public async Task<IActionResult> Index() => View(await _stockService.GetAllStocksWithProductNamesAsync());

        public async Task<IActionResult> Create()
        {
            var products = await _productService.GetAllProductsAsync();
            if (products.Count == 0)
            {
                TempData["ErrorMessage"] = "Henüz ürün yok!";
                return RedirectToAction("Index", "Product");
            }

            ViewBag.Products = new SelectList(products, "ProductID", "ProductName");
            return View(new ProductStock());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductStock stock)
        {
            await _stockService.AddStockAsync(stock);

            // Hangfire enqueue: manuel stok ekleme sonrası
            BackgroundJob.Enqueue<IStockService>(x => x.NotifyStockChangeAsync(stock.StockID, stock.Quantity));

            TempData["SuccessMessage"] = "Stok eklendi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var stock = await _stockService.GetStockByIdAsync(id);
            if (stock == null) return NotFound();

            var products = await _productService.GetAllProductsAsync();
            ViewBag.Products = new SelectList(products, "ProductID", "ProductName", stock.ProductID);
            return View(stock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductStock stock)
        {
            if (!ModelState.IsValid)
            {
                var products = await _productService.GetAllProductsAsync();
                ViewBag.Products = new SelectList(products, "ProductID", "ProductName", stock.ProductID);
                return View(stock);
            }

            await _stockService.UpdateStockAsync(stock);

            // Hangfire enqueue: manuel güncelleme sonrası
            BackgroundJob.Enqueue<IStockService>(x => x.NotifyStockChangeAsync(stock.StockID, stock.Quantity));

            TempData["SuccessMessage"] = "Stok güncellendi!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            int deletedUserId = 1;
            await _stockService.SoftDeleteStockAsync(id, deletedUserId);
            TempData["SuccessMessage"] = "Stok silindi!";
            return RedirectToAction(nameof(Index));
        }
    }
}
