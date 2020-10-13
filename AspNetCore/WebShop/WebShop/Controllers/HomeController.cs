using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using WebShop.Data.Interfaces;
using WebShop.ViewModels;

namespace WebShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;
        public HomeController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
    
        public ViewResult Index()
        {
            var homeViewModel = new HomeViewModel
            {
                OnSaleProducts = _productRepository.OnSaleProducts,
                HighLightProducts = _productRepository.HighLightProducts
            };
            return View(homeViewModel);
        }
    }
}
