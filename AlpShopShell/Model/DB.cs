using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AlpShopShell
{
    internal static class DB
    {
        private const string CategoriesFile = "categories.json";
        private const string ProductsFile = "products.json";
        private const string UsersFile = "users.json";
        public static List<User> Users { get; private set; } = new();

        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        public static ObservableCollection<Category> Categories { get; private set; } = new();
        public static ObservableCollection<Product> Products { get; private set; } = new();

        private static string GetPath(string fileName)
            => Path.Combine(FileSystem.AppDataDirectory, fileName);

        public static async Task InitializeAsync()
        {
            // ---------- USERS ----------
            var users = await LoadAsync<List<User>>(UsersFile);

            if (users == null || users.Count == 0)
            {
                Users = new List<User>
        {
            new User
            {
                Login = "admin",
                Password = "admin",
                IsAdmin = true
            }
        };

                await SaveUsersAsync();
            }
            else
            {
                Users = users;

                // Проверяем, есть ли админ
                var admin = Users.FirstOrDefault(u =>
                    u.Login.Equals("admin", StringComparison.OrdinalIgnoreCase));

                if (admin == null)
                {
                    Users.Add(new User
                    {
                        Login = "admin",
                        Password = "admin",
                        IsAdmin = true
                    });
                }
                else
                {
                    // Если admin уже был создан раньше без роли админа,
                    // принудительно делаем его администратором
                    admin.Password = "admin";
                    admin.IsAdmin = true;
                }

                await SaveUsersAsync();
            }

            // ---------- CATEGORIES ----------
            var categories = await LoadAsync<List<Category>>(CategoriesFile);

            if (categories == null || categories.Count == 0)
            {
                Categories = new ObservableCollection<Category>
        {
            new Category
            {
                Name = "Каски",
                Description = "Защита головы"
            },
            new Category
            {
                Name = "Верёвки",
                Description = "Для страховки и маршрутов"
            },
            new Category
            {
                Name = "Карабины",
                Description = "Соединительные элементы"
            }
        };

                await SaveCategoriesAsync();
            }
            else
            {
                Categories = new ObservableCollection<Category>(categories);
            }

            // ---------- PRODUCTS ----------
            var products = await LoadAsync<List<Product>>(ProductsFile);

            if (products == null || products.Count == 0)
            {
                var helmetCategory = Categories.FirstOrDefault(c => c.Name == "Каски");
                var ropeCategory = Categories.FirstOrDefault(c => c.Name == "Верёвки");
                var carabinerCategory = Categories.FirstOrDefault(c => c.Name == "Карабины");

                Products = new ObservableCollection<Product>
        {
            new Product
            {
                Name = "Каска Petzl",
                CategoryId = helmetCategory?.Id ?? "",
                Price = 4500,
                Description = "Надёжная каска для альпинизма"
            },
            new Product
            {
                Name = "Верёвка 60м",
                CategoryId = ropeCategory?.Id ?? "",
                Price = 12500,
                Description = "Динамическая верёвка"
            },
            new Product
            {
                Name = "Карабин HMS",
                CategoryId = carabinerCategory?.Id ?? "",
                Price = 900,
                Description = "Классический карабин"
            }
        };

                await SaveProductsAsync();
            }
            else
            {
                Products = new ObservableCollection<Product>(products);
            }
        }

        public static Task SaveUsersAsync()
    => SaveAsync(UsersFile, Users);
        public static Task SaveCategoriesAsync()
            => SaveAsync(CategoriesFile, Categories.ToList());

        public static Task SaveProductsAsync()
            => SaveAsync(ProductsFile, Products.ToList());

        private static async Task SaveAsync<T>(string fileName, T data)
        {
            var path = GetPath(fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            var json = JsonSerializer.Serialize(data, Options);
            await File.WriteAllTextAsync(path, json);
        }

        private static async Task<T?> LoadAsync<T>(string fileName)
        {
            var path = GetPath(fileName);
            if (!File.Exists(path))
                return default;

            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<T>(json, Options);
        }


        public static Task<List<Category>> GetCategoriesAsync()
            => Task.FromResult(Categories.ToList());

        public static Task<Category?> GetCategoryByIdAsync(string id)
            => Task.FromResult(Categories.FirstOrDefault(c => c.Id == id));

        public static async Task AddCategoryAsync(Category category)
        {
            Categories.Add(category);
            await SaveCategoriesAsync();
        }

        public static async Task UpdateCategoryAsync(Category category)
        {
            var existing = Categories.FirstOrDefault(c => c.Id == category.Id);
            if (existing == null) return;

            existing.Name = category.Name;
            existing.Description = category.Description;

            await SaveCategoriesAsync();
        }

        public static bool IsCategoryLinked(string categoryId)
        {
            return Products.Any(p => p.CategoryId == categoryId);
        }

        public static async Task<bool> DeleteCategoryAsync(string id)
        {
            if (IsCategoryLinked(id))
                return false;

            var category = Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return false;

            Categories.Remove(category);
            await SaveCategoriesAsync();
            return true;
        }

        // PRODUCT CRUD

        public static Task<List<Product>> GetProductsAsync()
            => Task.FromResult(Products.ToList());

        public static Task<Product?> GetProductByIdAsync(string id)
            => Task.FromResult(Products.FirstOrDefault(p => p.Id == id));

        public static async Task AddProductAsync(Product product)
        {
            Products.Add(product);
            await SaveProductsAsync();
        }

        public static async Task UpdateProductAsync(Product product)
        {
            var existing = Products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null) return;

            existing.Name = product.Name;
            existing.CategoryId = product.CategoryId;
            existing.Price = product.Price;
            existing.Description = product.Description;
            existing.ImageFile = product.ImageFile;

            await SaveProductsAsync();
        }

        public static async Task<bool> DeleteProductAsync(string id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return false;

            Products.Remove(product);
            await SaveProductsAsync();
            return true;
        }

        public static string GetCategoryName(string categoryId)
        {
            return Categories.FirstOrDefault(c => c.Id == categoryId)?.Name ?? "Без категории";
        }
    }
}
