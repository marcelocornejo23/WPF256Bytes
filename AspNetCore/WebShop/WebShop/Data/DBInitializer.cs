using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

using SQLitePCL;

using WebShop.Data.Models;
using WebShop.Models;
using WebShop.Data.Interfaces;
using WebShop.ViewModels;

namespace WebShop.Data
{
    public class DbInitializer
    {
        public static void Seed(IApplicationBuilder app)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                var context = serviceScope.ServiceProvider.GetService<WebShopDbContext>();

                if (!context.Parameters.Any())
                {
                    context.AddRange
                    (
                    #region Parameter
                        new Parameter
                        {
                            ApplicationName="WhiskyShop",
                            CompanyName="WhiskyShop",
                            CompanyEmail="marcelo.cornejo@256bytes.com.ar",
                            CompanyFacebook="WhiskyShop",
                            CompanyInstagram="@WhiskyShop",
                            CompanyTwitter= "@WhiskyShop",
                            CompanyWhatsApp = "3412637692",
                            CompanyPhone ="3412637692",
                            CompanyLogoUrl="Images/Company/LogoWebShop.png",
                            DevelopmentName = "256Bytes.com.ar",
                            DevelopmentEmail = "marcelo.cornejo@256bytes.com.ar",
                            DevelopmentFacebook = "256BytesAR",
                            DevelopmentInstagram = "@256BytesAR",
                            DevelopmentTwitter = "@256BytesAR",
                            DevelopmentWhatsApp = "3412637693",
                            DevelopmentPhone = "3412637693",
                            DevelopmentLogoUrl = "Images/Development/Logo256Bytes.png",
                        }
                    #endregion
                    );
                }

                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(Categories.Select(c => c.Value));
                }

                if (!context.Products.Any())
                {
                    context.AddRange
                    (
                    #region ScotchSingleMalt
                        new Product
                        {
                            ProductName = "CLYNELISH 14 AÑOS",
                            Price = 5400M,
                            ShortDescription = "CLYNELISH 14 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Clynelish14.png"
                        },
                        new Product
                        {
                            ProductName = "THE CLASSIC LADDIE",
                            Price = 6250M,
                            ShortDescription = "THE CLASSIC LADDIE",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/TheClassicLaddie.png"
                        },
                        new Product
                        {
                            ProductName = "CRAGGANMORE 12 AÑOS",
                            Price = 5500M,
                            ShortDescription = "CRAGGANMORE 12 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Cragganmore12.png"
                        },
                        new Product
                        {
                            ProductName = "TALISKER 10 AÑOS",
                            Price = 5190M,
                            ShortDescription = "TALISKER 10 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Talisker10.png"
                        },
                        new Product
                        {
                            ProductName = "GLENKINCHIE 12 AÑOS",
                            Price = 5450M,
                            ShortDescription = "GLENKINCHIE 12 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Glenkinchie12.png"
                        },
                        new Product
                        {
                            ProductName = "ARDBERG 10 AÑOS",
                            Price = 10500M,
                            ShortDescription = "ARDBERG 10 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Ardberg10.png"
                        },
                        new Product
                        {
                            ProductName = "LAPHROAIG 10 AÑOS",
                            Price = 6300M,
                            ShortDescription = "LAPHROAIG 10 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Laphroaig10.png"
                        },
                        new Product
                        {
                            ProductName = "LAGAVULIN 16 AÑOS",
                            Price = 16300M,
                            ShortDescription = "LAGAVULIN 16 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/Lagavulin16.png"
                        },
                        new Product
                        {
                            ProductName = "GLENMORANGIE ORIGINAL 10 AÑOS",
                            Price = 8200M,
                            ShortDescription = "GLENMORANGIE ORIGINAL 10 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/GlenmorangieOriginal.png"
                        },
                        new Product
                        {
                            ProductName = "THE GLENROTHES 10 AÑOS",
                            Price = 14500M,
                            ShortDescription = "THE GLENROTHES 10 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/TheGlenrothes10.png"
                        },
                        new Product
                        {
                            ProductName = "THE MACALLAN DOUBLE CASK 12 AÑOS",
                            Price = 9500M,
                            ShortDescription = "THE MACALLAN DOUBLE CASK 12 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/MacallanDoubleCask12.png"
                        },
                        new Product
                        {
                            ProductName = "MONKEY SHOULDER",
                            Price = 3600M,
                            ShortDescription = "MONKEY SHOULDER",
                            LongDescription = "",
                            Category = Categories["Scotch Single Malt"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchSingleMalt/MonkeyShoulder.png"
                        },
                    #endregion

                    #region ScotchBlended
                        new Product
                        {
                            ProductName = "OLD PARR 12 AÑOS",
                            Price = 2500M,
                            ShortDescription = "OLD PARR 12 AÑOS",
                            LongDescription = "",
                            Category = Categories["Scotch Blended"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchBlended/OldParr12.png"
                        },
                        new Product
                        {
                            ProductName = "GRANT'S TRIPLE WOOD",
                            Price = 1550M,
                            ShortDescription = "GRANT'S TRIPLE WOOD",
                            LongDescription = "",
                            Category = Categories["Scotch Blended"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/ScotchBlended/GrantsTripleWood.png"
                        },
                    #endregion

                    #region IrishWhiskeys
                        new Product
                        {
                            ProductName = "CONNEMARA ORIGINAL",
                            Price = 10000M,
                            ShortDescription = "CONNEMARA ORIGINAL",
                            LongDescription = "",
                            Category = Categories["Irish Whiskeys"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/Irish/Connemara.png"
                        },
                        new Product
                        {
                            ProductName = "TULLAMORE DEW",
                            Price = 2600M,
                            ShortDescription = "TULLAMORE DEW",
                            LongDescription = "",
                            Category = Categories["Irish Whiskeys"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/Irish/TullamoreDew.png"
                        },
                        new Product
                        {
                            ProductName = "PACK JAMESON",
                            Price = 8500M,
                            ShortDescription = "PACK JAMESON",
                            LongDescription = "",
                            Category = Categories["Irish Whiskeys"],
                            ImageUrl = "",
                            OnSale = true,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/Irish/Jameson.png"
                        },
                    #endregion

                    #region American Whiskeys
                        new Product
                        {
                            ProductName = "FOUR ROSES SMALL BATCH",
                            Price = 12500M,
                            ShortDescription = "FOUR ROSES SMALL BATCH",
                            LongDescription = "",
                            Category = Categories["American Whiskeys"],
                            ImageUrl = "",
                            OnSale = false,
                            HighLight = true,
                            ImageThumbnailUrl = "Images/Whiskys/American/FourRosesSmallBatch.png"
                        },
                        new Product
                        {
                            ProductName = "JIM BEAM BLACK",
                            Price = 3000M,
                            ShortDescription = "JIM BEAM BLACK - 750ML",
                            LongDescription = "",
                            Category = Categories["American Whiskeys"],
                            ImageUrl = "El whisky Jim Beam Black es un bourbon que se ha preservado más tiempo en barrica de lo normal, lo que le da un sabor elegante, suave y refinado.El bourbon se mantiene en barricas de roble blanco durante más años para liberar su cuerpo y sabor con suaves notas de caramelo y roble.</ br > Tiene una graduación alcohólica del 43 %</ br >< b > Vista:</ b > color ámbar</ br >< b > Nariz:</ b > aromas de turrón de maní, miel, y especias delicadas.</ br >< b > Boca:</ b > el roble domina el paladar pero también se perciben caramelo, frutos secos y notas de granos.</ br >< b > Final:</ b > de buena longitud, notas de roble, carbón ahumado y vainilla persistente.",
                            OnSale = false,
                            HighLight = false,
                            ImageThumbnailUrl = "Images/Whiskys/American/JimBeamBlack.png"
                        }
                        #endregion
                    );
                }

                context.SaveChanges();
            }
        }

        #region Category
        private static Dictionary<string, Category> categories;
        public static Dictionary<string, Category> Categories
        {
            get
            {
                if (categories == null)
                {
                    var genresList = new Category[]
                    {
                        new Category { CategoryName = "Scotch Single Malt", Description="Scotch Single Malt", ImageCarousellUrl="Images/ScotchSingleMalt.jpg" },
                        new Category { CategoryName = "Scotch Blended", Description="Scotch Blended", ImageCarousellUrl="Images/ScotchBlended.jpg" },
                        new Category { CategoryName = "Irish Whiskeys", Description="Irish Whiskeys", ImageCarousellUrl="Images/IrishWhiskeys.jpg" },
                        new Category { CategoryName = "American Whiskeys", Description="American Whiskeys", ImageCarousellUrl="Images/AmericanWhiskey.jpg" }
                    };

                    categories = new Dictionary<string, Category>();

                    foreach (Category genre in genresList)
                    {
                        categories.Add(genre.CategoryName, genre);
                    }
                }

                return categories;
            }
        }
        #endregion
    }
}
