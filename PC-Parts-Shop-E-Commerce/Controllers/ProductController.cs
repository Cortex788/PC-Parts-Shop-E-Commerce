using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PC_Parts_Shop_E_Commerce.Data;
using PC_Parts_Shop_E_Commerce.Data.Models;
using PC_Parts_Shop_E_Commerce.ModelsViews;

namespace PC_Parts_Shop_E_Commerce.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public ProductController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await dbContext.Products
                .AsNoTracking()
                .Where(item => item.Id == id)
                .Select(item => new ProductDetailsViewModel
                {
                    Id = item.Id,
                    Name = item.ProductName,
                    Description = item.Description,
                    Brand = item.Brand!.Name,
                    Category = item.Category!.Name,
                    Price = item.Price,
                    StockQuantity = item.StockQuantity,
                    ImageURL = item.ImageURL
                })
                .FirstOrDefaultAsync();

            if (product is null)
            {
                return NotFound();
            }

            switch (product.Category)
            {
                case "CPU":
                    var cpu = await dbContext.CPUs.AsNoTracking()
                        .FirstOrDefaultAsync(item => item.ProductId == id);
                    if (cpu is not null)
                    {
                        product.Specifications = new Dictionary<string, string>
                        {
                            ["Cores"] = cpu.Cores.ToString(),
                            ["Threads"] = cpu.Threads.ToString(),
                            ["Base clock"] = $"{cpu.BaseClock} MHz",
                            ["Boost clock"] = $"{cpu.BoostClock} MHz",
                            ["Socket"] = cpu.SocketType,
                            ["Integrated graphics"] = cpu.IntegratedGraphics ?? "Dedicated graphics required"
                        };
                    }
                    break;
                case "GPU":
                    var gpu = await dbContext.GPUs.AsNoTracking()
                        .FirstOrDefaultAsync(item => item.ProductId == id);
                    if (gpu is not null)
                    {
                        product.Specifications = new Dictionary<string, string>
                        {
                            ["Chipset"] = gpu.Chipset,
                            ["VRAM"] = $"{gpu.VRAM} GB",
                            ["Memory type"] = gpu.MemoryType,
                            ["Memory clock"] = $"{gpu.MemoryClock} MHz",
                            ["Length"] = $"{gpu.Length} mm",
                            ["Cores"] = gpu.Cores.ToString()
                        };
                    }
                    break;
                case "RAM":
                    var ram = await dbContext.RAMs.AsNoTracking()
                        .FirstOrDefaultAsync(item => item.ProductId == id);
                    if (ram is not null)
                    {
                        product.Specifications = new Dictionary<string, string>
                        {
                            ["Capacity"] = $"{ram.Capacity} GB",
                            ["Memory type"] = ram.MemoryType,
                            ["Memory speed"] = $"{ram.MemorySpeed} MHz"
                        };
                    }
                    break;
                case "Motherboard":
                    var motherboard = await dbContext.Motherboards.AsNoTracking()
                        .FirstOrDefaultAsync(item => item.ProductId == id);
                    if (motherboard is not null)
                    {
                        product.Specifications = new Dictionary<string, string>
                        {
                            ["Chipset"] = motherboard.Chipset,
                            ["Form factor"] = motherboard.FormFactor.ToString(),
                            ["Socket"] = motherboard.Socket,
                            ["Memory type"] = motherboard.MemoryType.ToString(),
                            ["Memory slots"] = motherboard.MemorySlots.ToString()
                        };
                    }
                    break;
            }

            return View(product);
        }

        public async Task<IActionResult> GPU(string? sort, int? brandId, string? productModel)
        {
            var query = dbContext.GPUs.AsQueryable();
            query = ApplyFilters(query, brandId);

            var gpus = query.Select(gpu => new GpuCardViewModel
        {
            Id = gpu.ProductId,
            Name = gpu.Product.ProductName,
            Brand = gpu.Product.Brand.Name,
            Price = gpu.Product.Price,
            StockQuantity = gpu.Product.StockQuantity,
            ImageURL = gpu.Product.ImageURL,
            Chipset = gpu.Chipset,
            VRAM = gpu.VRAM,
            MemoryType = gpu.MemoryType,
            MemoryClock = gpu.MemoryClock
        })
        .ApplySort(sort)
        .ToList();

            ViewData["Filter"] = await BuildFilterAsync(2, "GPU", sort, brandId);
            return View(gpus);
        }

        public async Task<IActionResult> CPU(string? sort, int? brandId)
        {
            var query = dbContext.CPUs.AsQueryable();
            query = ApplyFilters(query, brandId);

            var cpus = query
                .Select(cpu => new CpuCardViewModel
                {
                    Id = cpu.ProductId,
                    Name = cpu.Product.ProductName,
                    Brand = cpu.Product.Brand.Name,
                    Price = cpu.Product.Price,
                    StockQuantity = cpu.Product.StockQuantity,
                    ImageURL = cpu.Product.ImageURL,
                    Cores = cpu.Cores,
                    Threads = cpu.Threads,
                    BaseClock = cpu.BaseClock,
                    BoostClock = cpu.BoostClock,
                    SocketType = cpu.SocketType,
                    IntegratedGraphics = cpu.IntegratedGraphics
                })
                .ApplySort(sort)
                .ToList();

            ViewData["Filter"] = await BuildFilterAsync(1, "CPU", sort, brandId);
            return View(cpus);
        }

        public async Task<IActionResult> RAM(string? sort, int? brandId)
        {
            var query = dbContext.RAMs.AsQueryable();
            query = ApplyFilters(query, brandId);

            var rams = query
                .Select(ram => new RamCardViewModel
                {
                    Id = ram.ProductId,
                    Name = ram.Product.ProductName,
                    Brand = ram.Product.Brand.Name,
                    Price = ram.Product.Price,
                    StockQuantity = ram.Product.StockQuantity,
                    ImageURL = ram.Product.ImageURL,
                    Capacity = ram.Capacity,
                    MemoryType = ram.MemoryType,
                    MemorySpeed = ram.MemorySpeed
                })
                .ApplySort(sort)
                .ToList();

            ViewData["Filter"] = await BuildFilterAsync(3, "RAM", sort, brandId);
            return View(rams);
        }

        public async Task<IActionResult> Motherboard(string? sort, int? brandId)
        {
            var query = dbContext.Motherboards.AsQueryable();
            query = ApplyFilters(query, brandId);

            var motherboards = query
                .Select(mb => new MotherboardCardViewModel
                {
                    Id = mb.ProductId,
                    Name = mb.Product.ProductName,
                    Brand = mb.Product.Brand.Name,
                    Price = mb.Product.Price,
                    StockQuantity = mb.Product.StockQuantity,
                    ImageURL = mb.Product.ImageURL,
                    Chipset = mb.Chipset,
                    FormFactor = mb.FormFactor,
                    Socket = mb.Socket,
                    MemoryType = mb.MemoryType,
                    MemorySlots = mb.MemorySlots
                })
                .ApplySort(sort)
                .ToList();

            ViewData["Filter"] = await BuildFilterAsync(4, "Motherboard", sort, brandId);
            return View(motherboards);
        }

        private static IQueryable<GPU> ApplyFilters(IQueryable<GPU> query, int? brandId)
        {
            if (brandId.HasValue)
            {
                query = query.Where(gpu => gpu.Product!.BrandId == brandId.Value);
            }

           

            return query;
        }

        private static IQueryable<CPU> ApplyFilters(IQueryable<CPU> query, int? brandId)
        {
            if (brandId.HasValue)
            {
                query = query.Where(cpu => cpu.Product!.BrandId == brandId.Value);
            }


            return query;
        }

        private static IQueryable<Data.Models.RAM> ApplyFilters(IQueryable<Data.Models.RAM> query, int? brandId)
        {
            if (brandId.HasValue)
            {
                query = query.Where(ram => ram.Product!.BrandId == brandId.Value);
            }

            return query;
        }

        private static IQueryable<Motherboard> ApplyFilters(IQueryable<Motherboard> query, int? brandId)
        {
            if (brandId.HasValue)
            {
                query = query.Where(motherboard => motherboard.Product!.BrandId == brandId.Value);
            }


            return query;
        }

        private async Task<ProductFilterViewModel> BuildFilterAsync(
            int categoryId,
            string action,
            string? sort,
            int? brandId)
        {
            var products = dbContext.Products
                .Where(product => product.CategoryId == categoryId);

            var brands = await products
                .Where(product => product.Brand != null)
                .Select(product => new { product.BrandId, BrandName = product.Brand!.Name })
                .Distinct()
                .OrderBy(brand => brand.BrandName)
                .ToListAsync();

            var productModels = await products
                .Select(product => product.ProductName)
                .Distinct()
                .OrderBy(name => name)
                .ToListAsync();

            return new ProductFilterViewModel
            {
                Action = action,
                Sort = sort,
                BrandId = brandId,
                Brands = brands.Select(brand => new SelectListItem
                {
                    Value = brand.BrandId.ToString(),
                    Text = brand.BrandName,
                    Selected = brand.BrandId == brandId
                })
            };
        }
    }

    internal static class ProductQueryExtensions
    {
        public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, string? sort)
            where T : ProductCardViewModel
        {
            return sort switch
            {
                "price_asc" => query.OrderBy(product => product.Price),
                "price_desc" => query.OrderByDescending(product => product.Price),
                _ => query
            };
        }
    }
}
