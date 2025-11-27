using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using SQLiteNetExtensions.Extensions;
using Bendea_Darius_Lab7.Models;

namespace Bendea_Darius_Lab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ShopList>().Wait();
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<ListProduct>().Wait();
            _database.CreateTableAsync<Shop>().Wait();
        }

        
        public Task<int> DeleteShopAsync(Shop shop)
        {
            return _database.DeleteAsync(shop);
        }

        
        public Task<List<Shop>> GetShopsAsync()
        {
            return _database.Table<Shop>().ToListAsync();
        }

        public Task<int> SaveShopAsync(Shop shop)
        {
            if (shop.ID != 0)
            {
                return _database.UpdateAsync(shop);
            }
            else
            {
                return _database.InsertAsync(shop);
            }
        }

        
        public Task<int> SaveShopListAsync(ShopList list)
        {
            if (list.ID != 0)
                return _database.UpdateAsync(list);
            else
                return _database.InsertAsync(list);
        }

        public Task<int> DeleteShopListAsync(ShopList list)
        {
            return _database.DeleteAsync(list);
        }

        public Task<List<ShopList>> GetShopListsAsync()
        {
            return _database.Table<ShopList>().ToListAsync();
        }

       
        public Task<int> SaveProductAsync(Product product)
        {
            if (product.ID != 0)
                return _database.UpdateAsync(product);
            else
                return _database.InsertAsync(product);
        }

        public Task<int> DeleteProductAsync(Product product)
        {
            return _database.DeleteAsync(product);
        }

        public Task<List<Product>> GetProductsAsync()
        {
            return _database.Table<Product>().ToListAsync();
        }

        
        public Task<int> SaveListProductAsync(ListProduct listp)
        {
            if (listp.ID != 0)
                return _database.UpdateAsync(listp);
            else
                return _database.InsertAsync(listp);
        }

        public Task<int> DeleteListProductAsync(ListProduct listp)
        {
            return _database.DeleteAsync(listp);
        }

        public Task<List<Product>> GetListProductsAsync(int shopListID)
        {
            return _database.QueryAsync<Product>(
                "SELECT P.ID, P.Description FROM Product P " +
                "INNER JOIN ListProduct LP ON P.ID = LP.ProductID " +
                "WHERE LP.ShopListID = ?",
                shopListID);
        }

        public Task<List<ListProduct>> GetListProductLinksAsync(int shopListID)
        {
            return _database.Table<ListProduct>()
                            .Where(lp => lp.ShopListID == shopListID)
                            .ToListAsync();
        }

        public async Task<ListProduct> GetListProductAsync(int shopListId, int productId)
        {
            return await _database.Table<ListProduct>()
                                 .Where(lp => lp.ShopListID == shopListId && lp.ProductID == productId)
                                 .FirstOrDefaultAsync();
        }

        public async Task<bool> ProductExistsInListAsync(int shopListId, int productId)
        {
            var existing = await _database.Table<ListProduct>()
                                         .Where(lp => lp.ShopListID == shopListId && lp.ProductID == productId)
                                         .FirstOrDefaultAsync();
            return existing != null;
        }

        public async Task<List<Product>> GetAllProductsWithStatusAsync(int shopListId)
        {
            var allProducts = await GetProductsAsync();
            var listProducts = await GetListProductsAsync(shopListId);

            foreach (var product in allProducts)
            {
                product.IsInList = listProducts.Any(lp => lp.ID == product.ID);
            }

            return allProducts;
        }
    }
}