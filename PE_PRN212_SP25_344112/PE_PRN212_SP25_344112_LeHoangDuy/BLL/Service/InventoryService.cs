using DAL.Entities;
using DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class InventoryService
    {
        private readonly InventoryRepository _repo;
        public InventoryService()
        {
            _repo = new InventoryRepository();
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync()
        {
            return await _repo.GetAllAsync() ?? [];
        }

        public async Task<IEnumerable<Inventory>> SearchAsync(string key)
        {
            return await _repo.SearchAsync(key) ?? [];
        }

        public async Task DeleteAsync(int id)
        {
            await _repo.DeleteAsync(id);
        }
        public async Task AddAsync(string? plantId, string? quantity, string? arrivalDate,
           string? price, string? shelfLife, string? supplier)
        {
            if (string.IsNullOrEmpty(plantId) || string.IsNullOrEmpty(quantity) ||
                string.IsNullOrEmpty(price) || string.IsNullOrEmpty(shelfLife) ||
                string.IsNullOrEmpty(supplier) || string.IsNullOrEmpty(arrivalDate))
            {
                throw new ArgumentException("All fields are required.");
            }

            if (!int.TryParse(quantity, out var parsedQuantity))
            {
                throw new ArgumentException("Invalid quantity format.");
            }
            if (parsedQuantity < 0)
            {
                throw new ArgumentException("Quantity must be greater or equal zero");
            }
            var flagQuantity = 9999999999999999;
            if (parsedQuantity > flagQuantity)
            {
                throw new ArgumentException("Invalid Quantity");
            }
            if (!DateOnly.TryParse(arrivalDate, out var parsedArrivalDate))
            {
                throw new ArgumentException("Invalid start time format.");
            }

            if (!decimal.TryParse(price, out var parsedPrice))
            {
                throw new ArgumentException("Invalid price format.");
            }
            if (parsedPrice < 0)
            {
                throw new ArgumentException("Price must be greater or equal zero");
            }
            if (!int.TryParse(shelfLife, out var parsedShelfLife))
            {
                throw new ArgumentException("Invalid shelf life format.");
            }
            if (parsedPrice <= 0)
            {
                throw new ArgumentException("Price must be greater than zero");
            }

            if (!IsValidTestTitle(supplier))
            {
                throw new ArgumentException("Invalid supplier format.");
            }
            if (supplier.Length < 20 || supplier.Length > 100)
            {
                throw new ArgumentException("Supplier length must be bettwen 20 and 100");
            }
            if (!int.TryParse(plantId, out var parsedPlantId))
            {
                throw new ArgumentException("Invalid plantId ID format.");
            }

            var inventories = await _repo.GetAllAsync();

            var inventorie = new Inventory
            {
                InventoryId = inventories.Any() ? inventories.Max(mt => mt.InventoryId) + 1 : 1,
                Quantity = parsedQuantity,
                Price = parsedPrice,
                ArrivalDate = parsedArrivalDate,
                ShelfLife = parsedShelfLife,
                Supplier = supplier,
                PlantId = parsedPlantId
            };

            await _repo.AddAsync(inventorie);
        }

        public async Task UpdateAsync(string? id, string? plantId, string? quantity, string? arrivalDate,
           string? price, string? shelfLife, string? supplier)
        {
            if (string.IsNullOrEmpty(plantId) || string.IsNullOrEmpty(quantity) ||
                string.IsNullOrEmpty(price) || string.IsNullOrEmpty(shelfLife) ||
                string.IsNullOrEmpty(supplier) || string.IsNullOrEmpty(arrivalDate) || string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("All fields are required.");
            }
            if (!int.TryParse(id, out var parsedId))
            {
                throw new ArgumentException("Invalid id format.");
            }
            if (!int.TryParse(quantity, out var parsedQuantity))
            {
                throw new ArgumentException("Invalid quantity format.");
            }
            var flagQuantity = 9999999999999999;
            if(parsedQuantity > flagQuantity)
            {
                throw new ArgumentException("Invalid Quantity");
            }
            if (parsedQuantity < 0)
            {
                throw new ArgumentException("Quantity must be greater or equal zero");
            }

            if (!DateOnly.TryParse(arrivalDate, out var parsedArrivalDate))
            {
                throw new ArgumentException("Invalid start time format.");
            }

            if (!decimal.TryParse(price, out var parsedPrice))
            {
                throw new ArgumentException("Invalid price format.");
            }
            if (parsedPrice < 0)
            {
                throw new ArgumentException("Price must be greater or equal zero");
            }
            if (!int.TryParse(shelfLife, out var parsedShelfLife))
            {
                throw new ArgumentException("Invalid shelf life format.");
            }
            if (parsedPrice <= 0)
            {
                throw new ArgumentException("Price must be greater than zero");
            }

            if (!IsValidTestTitle(supplier))
            {
                throw new ArgumentException("Invalid supplier format.");
            }
            if (!int.TryParse(plantId, out var parsedPlantId))
            {
                throw new ArgumentException("Invalid plantId ID format.");
            }

            var inventorie = new Inventory
            {
                InventoryId = parsedId,
                Quantity = parsedQuantity,
                Price = parsedPrice,
                ArrivalDate = parsedArrivalDate,
                ShelfLife = parsedShelfLife,
                Supplier = supplier,
                PlantId = parsedPlantId
            };

            await _repo.updateAsync(inventorie);
        }

        private bool IsValidTestTitle(string supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier))
                return false;

            if (supplier.Length < 20 || supplier.Length > 100)
                return false;

            if (Regex.IsMatch(supplier, @"[$%^@]"))
                return false;

            string[] words = supplier.Split(" ", StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
            {
                char first = word[0];
                if (!char.IsUpper(first) && (first < '1' || first > '9'))
                    return false;
            }

            return true;
        }
    }
}
